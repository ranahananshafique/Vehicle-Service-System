namespace VehicleServiceSystem
{
    partial class VehicleForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVehicleNumber = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtVehicleNumber = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvVehicles = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
            this.SuspendLayout();

            int lx = 20, tx = 130, tw = 185;
            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(300, 30); this.lblTitle.Text = "Vehicle Management";

            this.lblVehicleNumber.Font = f; this.lblVehicleNumber.Location = new System.Drawing.Point(lx, 55); this.lblVehicleNumber.Size = new System.Drawing.Size(110, 25); this.lblVehicleNumber.Text = "Vehicle No:";
            this.txtVehicleNumber.Font = f; this.txtVehicleNumber.Location = new System.Drawing.Point(tx, 53); this.txtVehicleNumber.Size = new System.Drawing.Size(tw, 25);

            this.lblModel.Font = f; this.lblModel.Location = new System.Drawing.Point(lx, 90); this.lblModel.Size = new System.Drawing.Size(110, 25); this.lblModel.Text = "Model:";
            this.txtModel.Font = f; this.txtModel.Location = new System.Drawing.Point(tx, 88); this.txtModel.Size = new System.Drawing.Size(tw, 25);

            this.lblType.Font = f; this.lblType.Location = new System.Drawing.Point(lx, 125); this.lblType.Size = new System.Drawing.Size(110, 25); this.lblType.Text = "Type:";
            this.cmbType.Font = f; this.cmbType.Location = new System.Drawing.Point(tx, 123); this.cmbType.Size = new System.Drawing.Size(tw, 25);
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Items.AddRange(new object[] { "Car", "Bike", "Truck", "Bus", "Other" });
            this.cmbType.SelectedIndex = 0;

            this.lblCustomer.Font = f; this.lblCustomer.Location = new System.Drawing.Point(lx, 160); this.lblCustomer.Size = new System.Drawing.Size(110, 25); this.lblCustomer.Text = "Customer:";
            this.cmbCustomer.Font = f; this.cmbCustomer.Location = new System.Drawing.Point(tx, 158); this.cmbCustomer.Size = new System.Drawing.Size(tw, 25);
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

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

            this.txtSearch.Font = f; this.txtSearch.Location = new System.Drawing.Point(20, 245); this.txtSearch.Size = new System.Drawing.Size(200, 25); this.txtSearch.PlaceholderText = "Search by vehicle no...";
            this.btnSearch.Font = bf; this.btnSearch.BackColor = System.Drawing.Color.FromArgb(60, 130, 80); this.btnSearch.ForeColor = System.Drawing.Color.White; this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(225, 243); this.btnSearch.Size = new System.Drawing.Size(90, 30); this.btnSearch.Text = "Search"; this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.dgvVehicles.Location = new System.Drawing.Point(330, 50);
            this.dgvVehicles.Size = new System.Drawing.Size(540, 380);
            this.dgvVehicles.AllowUserToAddRows = false; this.dgvVehicles.AllowUserToDeleteRows = false; this.dgvVehicles.ReadOnly = true;
            this.dgvVehicles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVehicles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVehicles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVehicles_CellClick);

            this.ClientSize = new System.Drawing.Size(890, 450);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblVehicleNumber); this.Controls.Add(this.txtVehicleNumber);
            this.Controls.Add(this.lblModel); this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblType); this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblCustomer); this.Controls.Add(this.cmbCustomer);
            this.Controls.Add(this.btnAdd); this.Controls.Add(this.btnUpdate); this.Controls.Add(this.btnDelete); this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtSearch); this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvVehicles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "VehicleForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Vehicle Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblVehicleNumber, lblModel, lblType, lblCustomer;
        private System.Windows.Forms.TextBox txtVehicleNumber, txtModel, txtSearch;
        private System.Windows.Forms.ComboBox cmbType, cmbCustomer;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private System.Windows.Forms.DataGridView dgvVehicles;
    }
}
