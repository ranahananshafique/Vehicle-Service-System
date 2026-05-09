using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class VehicleForm : Form
    {
        public VehicleForm()
        {
            InitializeComponent();
            LoadCustomers();
            LoadData();
        }

        // Loads all vehicles into the DataGridView
        private void LoadData()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT v.VehicleID, v.VehicleNumber, v.Model, v.Type, v.CustomerID, c.Name AS CustomerName FROM Vehicles v INNER JOIN Customers c ON v.CustomerID = c.CustomerID", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVehicles.DataSource = dt;
            }
        }

        // Fills the customer dropdown
        private void LoadCustomers()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT CustomerID, Name FROM Customers", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "Name";
                cmbCustomer.ValueMember = "CustomerID";
            }
        }

        // Adds a new vehicle linked to a customer
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Vehicles (VehicleNumber, Model, Type, CustomerID) VALUES (@vn, @model, @type, @cid)", conn);
                cmd.Parameters.AddWithValue("@vn", txtVehicleNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@cid", cmbCustomer.SelectedValue);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Vehicle added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Duplicate vehicle number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Updates the selected vehicle record
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow == null) { MessageBox.Show("Select a vehicle first."); return; }
            if (!ValidateInputs()) return;

            int id = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Vehicles SET VehicleNumber=@vn, Model=@model, Type=@type, CustomerID=@cid WHERE VehicleID=@id", conn);
                cmd.Parameters.AddWithValue("@vn", txtVehicleNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@cid", cmbCustomer.SelectedValue);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Vehicle updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Deletes the selected vehicle
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow == null) { MessageBox.Show("Select a vehicle first."); return; }
            if (MessageBox.Show("Delete this vehicle?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int id = Convert.ToInt32(dgvVehicles.CurrentRow.Cells["VehicleID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Vehicles WHERE VehicleID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Vehicle deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Cannot delete: vehicle has linked records.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Searches vehicles by vehicle number
        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT v.VehicleID, v.VehicleNumber, v.Model, v.Type, v.CustomerID, c.Name AS CustomerName FROM Vehicles v INNER JOIN Customers c ON v.CustomerID = c.CustomerID WHERE v.VehicleNumber LIKE @s", conn);
                da.SelectCommand.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVehicles.DataSource = dt;
            }
        }

        // Fills input fields when a grid row is clicked
        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];
            txtVehicleNumber.Text = row.Cells["VehicleNumber"].Value.ToString();
            txtModel.Text = row.Cells["Model"].Value.ToString();
            cmbType.Text = row.Cells["Type"].Value.ToString();
            cmbCustomer.SelectedValue = row.Cells["CustomerID"].Value;
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); LoadData(); }
        private void ClearFields() { txtVehicleNumber.Clear(); txtModel.Clear(); cmbType.SelectedIndex = 0; txtSearch.Clear(); }

        // Validates that required fields are filled
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtVehicleNumber.Text) || string.IsNullOrWhiteSpace(txtModel.Text) || cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
