using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            LoadSummary();
        }

        // Loads summary counts from the database into the dashboard labels
        private void LoadSummary()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Customers", conn);
                lblTotalCustomers.Text = "Total Customers: " + cmd1.ExecuteScalar();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM ServiceRequests", conn);
                lblTotalRequests.Text = "Total Service Requests: " + cmd2.ExecuteScalar();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM ServiceOrders WHERE Status='Pending'", conn);
                lblPendingServices.Text = "Pending Services: " + cmd3.ExecuteScalar();

                SqlCommand cmd4 = new SqlCommand(
                    "SELECT COUNT(*) FROM ServiceOrders so WHERE so.EstimatedCost > ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p WHERE p.OrderID = so.OrderID), 0)", conn);
                lblUnpaidBills.Text = "Unpaid Bills: " + cmd4.ExecuteScalar();
            }
        }

        // Opens Customer Management form
        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new CustomerForm().ShowDialog();
            LoadSummary();
        }

        // Opens Vehicle Management form
        private void btnVehicles_Click(object sender, EventArgs e)
        {
            new VehicleForm().ShowDialog();
            LoadSummary();
        }

        // Opens Mechanic Management form
        private void btnMechanics_Click(object sender, EventArgs e)
        {
            new MechanicForm().ShowDialog();
            LoadSummary();
        }

        // Opens Service Order form
        private void btnServiceOrders_Click(object sender, EventArgs e)
        {
            new ServiceOrderForm().ShowDialog();
            LoadSummary();
        }

        // Opens Service Management form to assign mechanics to requests
        private void btnManageRequests_Click(object sender, EventArgs e)
        {
            new ServiceManagementForm().ShowDialog();
            LoadSummary();
        }

        // Opens Payment form
        private void btnPayments_Click(object sender, EventArgs e)
        {
            new PaymentForm().ShowDialog();
            LoadSummary();
        }

        // Opens Reports form
        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }

        // Logs out and closes the dashboard
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
