namespace VehicleServiceSystem
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCNIC = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCNIC = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.SuspendLayout();

            int lx = 20, tx = 110, tw = 200;
            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTitle.Text = "Customer Management";

            this.lblName.Font = f; this.lblName.Location = new System.Drawing.Point(lx, 55); this.lblName.Size = new System.Drawing.Size(80, 25); this.lblName.Text = "Name:";
            this.txtName.Font = f; this.txtName.Location = new System.Drawing.Point(tx, 53); this.txtName.Size = new System.Drawing.Size(tw, 25);

            this.lblCNIC.Font = f; this.lblCNIC.Location = new System.Drawing.Point(lx, 90); this.lblCNIC.Size = new System.Drawing.Size(80, 25); this.lblCNIC.Text = "CNIC:";
            this.txtCNIC.Font = f; this.txtCNIC.Location = new System.Drawing.Point(tx, 88); this.txtCNIC.Size = new System.Drawing.Size(tw, 25);

            this.lblContact.Font = f; this.lblContact.Location = new System.Drawing.Point(lx, 125); this.lblContact.Size = new System.Drawing.Size(80, 25); this.lblContact.Text = "Contact:";
            this.txtContact.Font = f; this.txtContact.Location = new System.Drawing.Point(tx, 123); this.txtContact.Size = new System.Drawing.Size(tw, 25);

            this.lblAddress.Font = f; this.lblAddress.Location = new System.Drawing.Point(lx, 160); this.lblAddress.Size = new System.Drawing.Size(80, 25); this.lblAddress.Text = "Address:";
            this.txtAddress.Font = f; this.txtAddress.Location = new System.Drawing.Point(tx, 158); this.txtAddress.Size = new System.Drawing.Size(tw, 25);

            System.Drawing.Font bf = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            int by = 200;
            this.btnAdd.Font = bf; this.btnAdd.BackColor = System.Drawing.Color.SteelBlue; this.btnAdd.ForeColor = System.Drawing.Color.White; this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(20, by); this.btnAdd.Size = new System.Drawing.Size(70, 32); this.btnAdd.Text = "Add"; this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Font = bf; this.btnUpdate.BackColor = System.Drawing.Color.SteelBlue; this.btnUpdate.ForeColor = System.Drawing.Color.White; this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Location = new System.Drawing.Point(95, by); this.btnUpdate.Size = new System.Drawing.Size(70, 32); this.btnUpdate.Text = "Update"; this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Font = bf; this.btnDelete.BackColor = System.Drawing.Color.IndianRed; this.btnDelete.ForeColor = System.Drawing.Color.White; this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(170, by); this.btnDelete.Size = new System.Drawing.Size(70, 32); this.btnDelete.Text = "Delete"; this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Font = bf; this.btnClear.BackColor = System.Drawing.Color.Gray; this.btnClear.ForeColor = System.Drawing.Color.White; this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(245, by); this.btnClear.Size = new System.Drawing.Size(70, 32); this.btnClear.Text = "Clear"; this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.txtSearch.Font = f; this.txtSearch.Location = new System.Drawing.Point(20, 245); this.txtSearch.Size = new System.Drawing.Size(200, 25); this.txtSearch.PlaceholderText = "Search by name...";
            this.btnSearch.Font = bf; this.btnSearch.BackColor = System.Drawing.Color.FromArgb(60, 130, 80); this.btnSearch.ForeColor = System.Drawing.Color.White; this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(225, 243); this.btnSearch.Size = new System.Drawing.Size(90, 30); this.btnSearch.Text = "Search"; this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.dgvCustomers.Location = new System.Drawing.Point(330, 50);
            this.dgvCustomers.Size = new System.Drawing.Size(540, 380);
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellClick);

            this.ClientSize = new System.Drawing.Size(890, 450);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblName); this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblCNIC); this.Controls.Add(this.txtCNIC);
            this.Controls.Add(this.lblContact); this.Controls.Add(this.txtContact);
            this.Controls.Add(this.lblAddress); this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnAdd); this.Controls.Add(this.btnUpdate); this.Controls.Add(this.btnDelete); this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtSearch); this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvCustomers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CustomerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblName, lblCNIC, lblContact, lblAddress;
        private System.Windows.Forms.TextBox txtName, txtCNIC, txtContact, txtAddress, txtSearch;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private System.Windows.Forms.DataGridView dgvCustomers;
    }
}
