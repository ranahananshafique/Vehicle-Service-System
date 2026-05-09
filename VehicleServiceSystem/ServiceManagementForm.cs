using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class ServiceManagementForm : Form
    {
        public ServiceManagementForm()
        {
            InitializeComponent();
            LoadMechanics();
            LoadRequests();
        }

        // Loads all service requests into the DataGridView
        private void LoadRequests()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT sr.RequestID, v.VehicleNumber, sr.ProblemDescription, sr.Priority, sr.Status, sr.RequestDate FROM ServiceRequests sr INNER JOIN Vehicles v ON sr.VehicleID=v.VehicleID ORDER BY sr.RequestDate DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRequests.DataSource = dt;
            }
        }

        // Fills the mechanic dropdown
        private void LoadMechanics()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT MechanicID, Name + ' (' + Specialization + ')' AS Display FROM Mechanics", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbMechanic.DataSource = dt;
                cmbMechanic.DisplayMember = "Display";
                cmbMechanic.ValueMember = "MechanicID";
            }
        }

        // Assigns the selected mechanic to the selected request and creates a service order
        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null) { MessageBox.Show("Select a request first."); return; }
            if (cmbMechanic.SelectedValue == null) { MessageBox.Show("Select a mechanic."); return; }

            int requestId = Convert.ToInt32(dgvRequests.CurrentRow.Cells["RequestID"].Value);
            string currentStatus = dgvRequests.CurrentRow.Cells["Status"].Value.ToString();

            if (currentStatus != "Pending")
            {
                MessageBox.Show("Only pending requests can be assigned.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int mechId = Convert.ToInt32(cmbMechanic.SelectedValue);

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdUpdate = new SqlCommand("UPDATE ServiceRequests SET Status='In Progress' WHERE RequestID=@rid", conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@rid", requestId);
                    cmdUpdate.ExecuteNonQuery();

                    SqlCommand cmdVeh = new SqlCommand("SELECT VehicleID FROM ServiceRequests WHERE RequestID=@rid", conn, tran);
                    cmdVeh.Parameters.AddWithValue("@rid", requestId);
                    int vehicleId = Convert.ToInt32(cmdVeh.ExecuteScalar());

                    SqlCommand cmdOrder = new SqlCommand(
                        "INSERT INTO ServiceOrders (VehicleID, RequestID, MechanicID, ServiceType, EstimatedCost, ServiceDate, Status) VALUES (@vid, @rid, @mid, 'Assigned from Request', 0, GETDATE(), 'In Progress')", conn, tran);
                    cmdOrder.Parameters.AddWithValue("@vid", vehicleId);
                    cmdOrder.Parameters.AddWithValue("@rid", requestId);
                    cmdOrder.Parameters.AddWithValue("@mid", mechId);
                    cmdOrder.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Mechanic assigned and service order created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRequests();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
