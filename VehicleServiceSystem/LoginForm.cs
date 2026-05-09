using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // Validates credentials from database and redirects to the correct dashboard
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = 0;
            string role = "";

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT UserID, Role FROM Users WHERE Username=@u AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    userId = Convert.ToInt32(reader["UserID"]);
                    role = reader["Role"].ToString();
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            this.Hide();

            if (role == "Admin")
            {
                new AdminDashboard().ShowDialog();
            }
            else if (role == "Customer")
            {
                int custId = GetLinkedId("SELECT CustomerID FROM Customers WHERE UserID=@uid", userId);
                new ServiceRequestForm(custId).ShowDialog();
            }
            else if (role == "Mechanic")
            {
                int mechId = GetLinkedId("SELECT MechanicID FROM Mechanics WHERE UserID=@uid", userId);
                new MechanicWorkForm(mechId).ShowDialog();
            }

            txtUsername.Clear();
            txtPassword.Clear();
            this.Show();
        }

        // Gets a linked ID (CustomerID or MechanicID) for the logged-in user
        private int GetLinkedId(string query, int userId)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }
}
