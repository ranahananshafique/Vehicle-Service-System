namespace VehicleServiceSystem
{
    partial class ServiceManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMechanic = new System.Windows.Forms.Label();
            this.cmbMechanic = new System.Windows.Forms.ComboBox();
            this.btnAssign = new System.Windows.Forms.Button();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.SuspendLayout();

            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(400, 30); this.lblTitle.Text = "Service Request Management";

            this.lblMechanic.Font = f; this.lblMechanic.Location = new System.Drawing.Point(20, 55); this.lblMechanic.Size = new System.Drawing.Size(120, 25); this.lblMechanic.Text = "Assign Mechanic:";
            this.cmbMechanic.Font = f; this.cmbMechanic.Location = new System.Drawing.Point(145, 53); this.cmbMechanic.Size = new System.Drawing.Size(250, 25);
            this.cmbMechanic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnAssign.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAssign.BackColor = System.Drawing.Color.SteelBlue; this.btnAssign.ForeColor = System.Drawing.Color.White; this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.Location = new System.Drawing.Point(410, 50); this.btnAssign.Size = new System.Drawing.Size(150, 32); this.btnAssign.Text = "Assign to Selected";
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);

            this.dgvRequests.Location = new System.Drawing.Point(20, 100);
            this.dgvRequests.Size = new System.Drawing.Size(845, 340);
            this.dgvRequests.AllowUserToAddRows = false; this.dgvRequests.AllowUserToDeleteRows = false; this.dgvRequests.ReadOnly = true;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.ClientSize = new System.Drawing.Size(890, 460);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblMechanic); this.Controls.Add(this.cmbMechanic);
            this.Controls.Add(this.btnAssign); this.Controls.Add(this.dgvRequests);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "ServiceManagementForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Service Request Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblMechanic;
        private System.Windows.Forms.ComboBox cmbMechanic;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.DataGridView dgvRequests;
    }
}
