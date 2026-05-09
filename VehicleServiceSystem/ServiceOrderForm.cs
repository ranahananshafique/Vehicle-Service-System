using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class ServiceOrderForm : Form
    {
        public ServiceOrderForm()
        {
            InitializeComponent();
            LoadVehicles();
            LoadData();
        }

        // Loads all service orders into the DataGridView
        private void LoadData()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT so.OrderID, v.VehicleNumber, so.ServiceType, so.EstimatedCost, so.ServiceDate, so.Status, m.Name AS Mechanic FROM ServiceOrders so INNER JOIN Vehicles v ON so.VehicleID=v.VehicleID LEFT JOIN Mechanics m ON so.MechanicID=m.MechanicID", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
            }
        }

        // Fills vehicle dropdown
        private void LoadVehicles()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT VehicleID, VehicleNumber FROM Vehicles", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbVehicle.DataSource = dt;
                cmbVehicle.DisplayMember = "VehicleNumber";
                cmbVehicle.ValueMember = "VehicleID";
            }
        }

        // Creates a new service order
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceType.Text) || string.IsNullOrWhiteSpace(txtEstimatedCost.Text))
            {
                MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal cost;
            if (!decimal.TryParse(txtEstimatedCost.Text, out cost))
            {
                MessageBox.Show("Enter a valid cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ServiceOrders (VehicleID, ServiceType, EstimatedCost, ServiceDate, Status) VALUES (@vid, @type, @cost, @date, 'Pending')", conn);
                cmd.Parameters.AddWithValue("@vid", cmbVehicle.SelectedValue);
                cmd.Parameters.AddWithValue("@type", txtServiceType.Text.Trim());
                cmd.Parameters.AddWithValue("@cost", cost);
                cmd.Parameters.AddWithValue("@date", dtpServiceDate.Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Service order created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadData();
            }
        }

        // Updates the status of the selected service order
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) { MessageBox.Show("Select an order first."); return; }

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE ServiceOrders SET Status=@s WHERE OrderID=@id", conn);
                cmd.Parameters.AddWithValue("@s", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Status updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        // Filters orders by status
        private void btnFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT so.OrderID, v.VehicleNumber, so.ServiceType, so.EstimatedCost, so.ServiceDate, so.Status, m.Name AS Mechanic FROM ServiceOrders so INNER JOIN Vehicles v ON so.VehicleID=v.VehicleID LEFT JOIN Mechanics m ON so.MechanicID=m.MechanicID";
                if (cmbFilterStatus.SelectedIndex > 0)
                    query += " WHERE so.Status=@s";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                if (cmbFilterStatus.SelectedIndex > 0)
                    da.SelectCommand.Parameters.AddWithValue("@s", cmbFilterStatus.Text);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
            }
        }

        // Fills fields when a grid row is clicked
        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
            txtServiceType.Text = row.Cells["ServiceType"].Value.ToString();
            txtEstimatedCost.Text = row.Cells["EstimatedCost"].Value.ToString();
            cmbStatus.Text = row.Cells["Status"].Value.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); LoadData(); }
        private void ClearFields() { txtServiceType.Clear(); txtEstimatedCost.Clear(); cmbStatus.SelectedIndex = 0; }
    }
}
