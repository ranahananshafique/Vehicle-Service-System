using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            LoadData();
        }

        // Loads all customers into the DataGridView
        private void LoadData()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT c.CustomerID, c.Name, c.CNIC, c.Contact, c.Address, u.Username FROM Customers c INNER JOIN Users u ON c.UserID = u.UserID", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
        }

        // Adds a new customer and creates a linked user account
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string username = "cust_" + txtCNIC.Text.Replace("-", "");
                    SqlCommand cmdUser = new SqlCommand(
                        "INSERT INTO Users (Username, Password, Role) OUTPUT INSERTED.UserID VALUES (@u, @p, 'Customer')", conn, tran);
                    cmdUser.Parameters.AddWithValue("@u", username);
                    cmdUser.Parameters.AddWithValue("@p", "pass123");
                    int userId = Convert.ToInt32(cmdUser.ExecuteScalar());

                    SqlCommand cmdCust = new SqlCommand(
                        "INSERT INTO Customers (UserID, Name, CNIC, Contact, Address) VALUES (@uid, @name, @cnic, @contact, @addr)", conn, tran);
                    cmdCust.Parameters.AddWithValue("@uid", userId);
                    cmdCust.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmdCust.Parameters.AddWithValue("@cnic", txtCNIC.Text.Trim());
                    cmdCust.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                    cmdCust.Parameters.AddWithValue("@addr", txtAddress.Text.Trim());
                    cmdCust.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Customer added. Login: " + username + " / pass123", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Duplicate CNIC or username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Updates the selected customer record
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) { MessageBox.Show("Select a customer first."); return; }
            if (!ValidateInputs()) return;

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Customers SET Name=@name, CNIC=@cnic, Contact=@contact, Address=@addr WHERE CustomerID=@id", conn);
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@cnic", txtCNIC.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Deletes the selected customer
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) { MessageBox.Show("Select a customer first."); return; }

            if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Cannot delete: customer has linked records.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Searches customers by name
        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT c.CustomerID, c.Name, c.CNIC, c.Contact, c.Address, u.Username FROM Customers c INNER JOIN Users u ON c.UserID = u.UserID WHERE c.Name LIKE @s", conn);
                da.SelectCommand.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
        }

        // Fills input fields when a row is selected in the grid
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtCNIC.Text = row.Cells["CNIC"].Value.ToString();
            txtContact.Text = row.Cells["Contact"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
        }

        // Clears all input fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadData();
        }

        private void ClearFields()
        {
            txtName.Clear(); txtCNIC.Clear(); txtContact.Clear(); txtAddress.Clear(); txtSearch.Clear();
        }

        // Validates that no input field is empty
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCNIC.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
