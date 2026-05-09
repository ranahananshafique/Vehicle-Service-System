using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class MechanicWorkForm : Form
    {
        private int mechanicId;

        public MechanicWorkForm(int mechId)
        {
            InitializeComponent();
            this.mechanicId = mechId;
            LoadTasks();
        }

        // Loads assigned service tasks for this mechanic
        private void LoadTasks()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT so.OrderID, v.VehicleNumber, so.ServiceType, so.EstimatedCost, so.ServiceDate, so.Status, sr.ProblemDescription, sr.Priority FROM ServiceOrders so INNER JOIN Vehicles v ON so.VehicleID=v.VehicleID LEFT JOIN ServiceRequests sr ON so.RequestID=sr.RequestID WHERE so.MechanicID=@mid ORDER BY so.ServiceDate DESC", conn);
                da.SelectCommand.Parameters.AddWithValue("@mid", mechanicId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTasks.DataSource = dt;
            }
        }

        // Updates service status and saves remarks for the selected task
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null) { MessageBox.Show("Select a task first."); return; }

            int orderId = Convert.ToInt32(dgvTasks.CurrentRow.Cells["OrderID"].Value);
            string newStatus = cmbStatus.Text;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdOrder = new SqlCommand("UPDATE ServiceOrders SET Status=@s WHERE OrderID=@id", conn, tran);
                    cmdOrder.Parameters.AddWithValue("@s", newStatus);
                    cmdOrder.Parameters.AddWithValue("@id", orderId);
                    cmdOrder.ExecuteNonQuery();

                    object reqIdObj = new SqlCommand("SELECT RequestID FROM ServiceOrders WHERE OrderID=" + orderId, conn, tran).ExecuteScalar();
                    if (reqIdObj != null && reqIdObj != DBNull.Value)
                    {
                        SqlCommand cmdReq = new SqlCommand("UPDATE ServiceRequests SET Status=@s WHERE RequestID=@rid", conn, tran);
                        cmdReq.Parameters.AddWithValue("@s", newStatus);
                        cmdReq.Parameters.AddWithValue("@rid", Convert.ToInt32(reqIdObj));
                        cmdReq.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Status updated to " + newStatus, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTasks();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Fills the status combo when a row is clicked
        private void dgvTasks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            cmbStatus.Text = dgvTasks.Rows[e.RowIndex].Cells["Status"].Value.ToString();
        }
    }
}
