namespace VehicleServiceSystem
{
    partial class MechanicForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblSpec = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbSpecialization = new System.Windows.Forms.ComboBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvMechanics = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).BeginInit();
            this.SuspendLayout();

            int lx = 20, tx = 130, tw = 185;
            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);
            System.Drawing.Font bf = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(300, 30); this.lblTitle.Text = "Mechanic Management";

            this.lblName.Font = f; this.lblName.Location = new System.Drawing.Point(lx, 55); this.lblName.Size = new System.Drawing.Size(100, 25); this.lblName.Text = "Name:";
            this.txtName.Font = f; this.txtName.Location = new System.Drawing.Point(tx, 53); this.txtName.Size = new System.Drawing.Size(tw, 25);

            this.lblSpec.Font = f; this.lblSpec.Location = new System.Drawing.Point(lx, 90); this.lblSpec.Size = new System.Drawing.Size(110, 25); this.lblSpec.Text = "Specialization:";
            this.cmbSpecialization.Font = f; this.cmbSpecialization.Location = new System.Drawing.Point(tx, 88); this.cmbSpecialization.Size = new System.Drawing.Size(tw, 25);
            this.cmbSpecialization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialization.Items.AddRange(new object[] { "Engine", "Electrical", "Transmission", "Body Work", "General" });
            this.cmbSpecialization.SelectedIndex = 0;

            this.lblContact.Font = f; this.lblContact.Location = new System.Drawing.Point(lx, 125); this.lblContact.Size = new System.Drawing.Size(100, 25); this.lblContact.Text = "Contact:";
            this.txtContact.Font = f; this.txtContact.Location = new System.Drawing.Point(tx, 123); this.txtContact.Size = new System.Drawing.Size(tw, 25);

            int by = 170;
            this.btnAdd.Font = bf; this.btnAdd.BackColor = System.Drawing.Color.SteelBlue; this.btnAdd.ForeColor = System.Drawing.Color.White; this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(20, by); this.btnAdd.Size = new System.Drawing.Size(70, 32); this.btnAdd.Text = "Add"; this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Font = bf; this.btnUpdate.BackColor = System.Drawing.Color.SteelBlue; this.btnUpdate.ForeColor = System.Drawing.Color.White; this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Location = new System.Drawing.Point(95, by); this.btnUpdate.Size = new System.Drawing.Size(70, 32); this.btnUpdate.Text = "Update"; this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Font = bf; this.btnDelete.BackColor = System.Drawing.Color.IndianRed; this.btnDelete.ForeColor = System.Drawing.Color.White; this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(170, by); this.btnDelete.Size = new System.Drawing.Size(70, 32); this.btnDelete.Text = "Delete"; this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Font = bf; this.btnClear.BackColor = System.Drawing.Color.Gray; this.btnClear.ForeColor = System.Drawing.Color.White; this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(245, by); this.btnClear.Size = new System.Drawing.Size(70, 32); this.btnClear.Text = "Clear"; this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.dgvMechanics.Location = new System.Drawing.Point(330, 50);
            this.dgvMechanics.Size = new System.Drawing.Size(540, 380);
            this.dgvMechanics.AllowUserToAddRows = false; this.dgvMechanics.AllowUserToDeleteRows = false; this.dgvMechanics.ReadOnly = true;
            this.dgvMechanics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMechanics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMechanics.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMechanics_CellClick);

            this.ClientSize = new System.Drawing.Size(890, 450);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblName); this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblSpec); this.Controls.Add(this.cmbSpecialization);
            this.Controls.Add(this.lblContact); this.Controls.Add(this.txtContact);
            this.Controls.Add(this.btnAdd); this.Controls.Add(this.btnUpdate); this.Controls.Add(this.btnDelete); this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvMechanics);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "MechanicForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Mechanic Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblName, lblSpec, lblContact;
        private System.Windows.Forms.TextBox txtName, txtContact;
        private System.Windows.Forms.ComboBox cmbSpecialization;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnClear;
        private System.Windows.Forms.DataGridView dgvMechanics;
    }
}
