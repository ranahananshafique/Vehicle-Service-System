using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class ServiceRequestForm : Form
    {
        private int customerId;

        public ServiceRequestForm(int custId)
        {
            InitializeComponent();
            this.customerId = custId;
            LoadVehicles();
            LoadRequests();
        }

        // Loads vehicles belonging to the logged-in customer
        private void LoadVehicles()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT VehicleID, VehicleNumber FROM Vehicles WHERE CustomerID=@cid", conn);
                da.SelectCommand.Parameters.AddWithValue("@cid", customerId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbVehicle.DataSource = dt;
                cmbVehicle.DisplayMember = "VehicleNumber";
                cmbVehicle.ValueMember = "VehicleID";
            }
        }

        // Loads service requests for the logged-in customer's vehicles
        private void LoadRequests()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT sr.RequestID, v.VehicleNumber, sr.ProblemDescription, sr.Priority, sr.Status, sr.RequestDate FROM ServiceRequests sr INNER JOIN Vehicles v ON sr.VehicleID=v.VehicleID WHERE v.CustomerID=@cid ORDER BY sr.RequestDate DESC", conn);
                da.SelectCommand.Parameters.AddWithValue("@cid", customerId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRequests.DataSource = dt;
            }
        }

        // Submits a new service request with status set to Pending
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbVehicle.SelectedValue == null || string.IsNullOrWhiteSpace(txtProblem.Text))
            {
                MessageBox.Show("Select a vehicle and describe the problem.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ServiceRequests (VehicleID, ProblemDescription, Priority, Status, RequestDate) VALUES (@vid, @desc, @pri, 'Pending', GETDATE())", conn);
                cmd.Parameters.AddWithValue("@vid", cmbVehicle.SelectedValue);
                cmd.Parameters.AddWithValue("@desc", txtProblem.Text.Trim());
                cmd.Parameters.AddWithValue("@pri", cmbPriority.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Service request submitted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtProblem.Clear();
                LoadRequests();
            }
        }
    }
}
