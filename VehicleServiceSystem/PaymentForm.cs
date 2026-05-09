using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class PaymentForm : Form
    {
        public PaymentForm()
        {
            InitializeComponent();
            LoadOrders();
            LoadPayments();
        }

        // Fills the service order dropdown with unpaid/partially paid orders
        private void LoadOrders()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT so.OrderID, CAST(so.OrderID AS VARCHAR) + ' - ' + v.VehicleNumber + ' (' + so.ServiceType + ')' AS Display FROM ServiceOrders so INNER JOIN Vehicles v ON so.VehicleID=v.VehicleID", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbServiceOrder.DataSource = dt;
                cmbServiceOrder.DisplayMember = "Display";
                cmbServiceOrder.ValueMember = "OrderID";
            }
        }

        // Loads payment history into the DataGridView
        private void LoadPayments()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT p.PaymentID, p.OrderID, so.ServiceType, so.EstimatedCost AS TotalCost, p.AmountPaid, p.PaymentDate FROM Payments p INNER JOIN ServiceOrders so ON p.OrderID=so.OrderID ORDER BY p.PaymentDate DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPayments.DataSource = dt;
            }
        }

        // Shows total cost, paid amount, and remaining when an order is selected
        private void cmbServiceOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbServiceOrder.SelectedValue == null || cmbServiceOrder.SelectedValue is DataRowView) return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                int orderId = Convert.ToInt32(cmbServiceOrder.SelectedValue);

                SqlCommand cmdCost = new SqlCommand("SELECT EstimatedCost FROM ServiceOrders WHERE OrderID=@id", conn);
                cmdCost.Parameters.AddWithValue("@id", orderId);
                object costObj = cmdCost.ExecuteScalar();
                decimal totalCost = costObj != null ? Convert.ToDecimal(costObj) : 0;

                SqlCommand cmdPaid = new SqlCommand("SELECT ISNULL(SUM(AmountPaid),0) FROM Payments WHERE OrderID=@id", conn);
                cmdPaid.Parameters.AddWithValue("@id", orderId);
                decimal totalPaid = Convert.ToDecimal(cmdPaid.ExecuteScalar());

                lblTotalCost.Text = "Total Cost: " + totalCost.ToString("N2");
                lblPaidAmount.Text = "Paid: " + totalPaid.ToString("N2");
                lblRemaining.Text = "Remaining: " + (totalCost - totalPaid).ToString("N2");
            }
        }

        // Records a payment and prevents overpayment
        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (cmbServiceOrder.SelectedValue == null || cmbServiceOrder.SelectedValue is DataRowView)
            {
                MessageBox.Show("Select a service order.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmountPaid.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid positive amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(cmbServiceOrder.SelectedValue);

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdCost = new SqlCommand("SELECT EstimatedCost FROM ServiceOrders WHERE OrderID=@id", conn, tran);
                    cmdCost.Parameters.AddWithValue("@id", orderId);
                    decimal totalCost = Convert.ToDecimal(cmdCost.ExecuteScalar());

                    SqlCommand cmdPaid = new SqlCommand("SELECT ISNULL(SUM(AmountPaid),0) FROM Payments WHERE OrderID=@id", conn, tran);
                    cmdPaid.Parameters.AddWithValue("@id", orderId);
                    decimal totalPaid = Convert.ToDecimal(cmdPaid.ExecuteScalar());

                    decimal remaining = totalCost - totalPaid;

                    if (amount > remaining)
                    {
                        MessageBox.Show("Amount exceeds remaining balance of " + remaining.ToString("N2"), "Overpayment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tran.Rollback();
                        return;
                    }

                    SqlCommand cmdPay = new SqlCommand(
                        "INSERT INTO Payments (OrderID, AmountPaid, PaymentDate) VALUES (@oid, @amt, @date)", conn, tran);
                    cmdPay.Parameters.AddWithValue("@oid", orderId);
                    cmdPay.Parameters.AddWithValue("@amt", amount);
                    cmdPay.Parameters.AddWithValue("@date", dtpPaymentDate.Value);
                    cmdPay.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Payment recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAmountPaid.Clear();
                    cmbServiceOrder_SelectedIndexChanged(null, null);
                    LoadPayments();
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
