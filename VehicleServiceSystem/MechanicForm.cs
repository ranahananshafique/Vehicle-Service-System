using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VehicleServiceSystem
{
    public partial class MechanicForm : Form
    {
        public MechanicForm()
        {
            InitializeComponent();
            LoadData();
        }

        // Loads all mechanics into the DataGridView
        private void LoadData()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT m.MechanicID, m.Name, m.Specialization, m.Contact, u.Username FROM Mechanics m INNER JOIN Users u ON m.UserID = u.UserID", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMechanics.DataSource = dt;
            }
        }

        // Adds a new mechanic and creates a linked user account
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string username = "mech_" + txtName.Text.Trim().Replace(" ", "").ToLower();
                    SqlCommand cmdUser = new SqlCommand(
                        "INSERT INTO Users (Username, Password, Role) OUTPUT INSERTED.UserID VALUES (@u, @p, 'Mechanic')", conn, tran);
                    cmdUser.Parameters.AddWithValue("@u", username);
                    cmdUser.Parameters.AddWithValue("@p", "pass123");
                    int userId = Convert.ToInt32(cmdUser.ExecuteScalar());

                    SqlCommand cmdMech = new SqlCommand(
                        "INSERT INTO Mechanics (UserID, Name, Specialization, Contact) VALUES (@uid, @name, @spec, @contact)", conn, tran);
                    cmdMech.Parameters.AddWithValue("@uid", userId);
                    cmdMech.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmdMech.Parameters.AddWithValue("@spec", cmbSpecialization.Text);
                    cmdMech.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                    cmdMech.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Mechanic added. Login: " + username + " / pass123", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Updates the selected mechanic record
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvMechanics.CurrentRow == null) { MessageBox.Show("Select a mechanic first."); return; }
            if (!ValidateInputs()) return;

            int id = Convert.ToInt32(dgvMechanics.CurrentRow.Cells["MechanicID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Mechanics SET Name=@name, Specialization=@spec, Contact=@contact WHERE MechanicID=@id", conn);
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@spec", cmbSpecialization.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Mechanic updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadData();
            }
        }

        // Deletes the selected mechanic
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMechanics.CurrentRow == null) { MessageBox.Show("Select a mechanic first."); return; }
            if (MessageBox.Show("Delete this mechanic?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int id = Convert.ToInt32(dgvMechanics.CurrentRow.Cells["MechanicID"].Value);
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Mechanics WHERE MechanicID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Mechanic deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadData();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Cannot delete: mechanic has linked records.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Fills fields when a grid row is clicked
        private void dgvMechanics_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvMechanics.Rows[e.RowIndex];
            txtName.Text = row.Cells["Name"].Value.ToString();
            cmbSpecialization.Text = row.Cells["Specialization"].Value.ToString();
            txtContact.Text = row.Cells["Contact"].Value.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); LoadData(); }
        private void ClearFields() { txtName.Clear(); txtContact.Clear(); cmbSpecialization.SelectedIndex = 0; }

        // Validates required fields
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
