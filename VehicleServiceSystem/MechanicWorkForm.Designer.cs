namespace VehicleServiceSystem
{
    partial class MechanicWorkForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.dgvTasks = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).BeginInit();
            this.SuspendLayout();

            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(300, 30); this.lblTitle.Text = "My Assigned Tasks";

            this.lblStatus.Font = f; this.lblStatus.Location = new System.Drawing.Point(20, 55); this.lblStatus.Size = new System.Drawing.Size(100, 25); this.lblStatus.Text = "Set Status:";
            this.cmbStatus.Font = f; this.cmbStatus.Location = new System.Drawing.Point(125, 53); this.cmbStatus.Size = new System.Drawing.Size(180, 25);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "In Progress", "Completed", "Delivered" });
            this.cmbStatus.SelectedIndex = 0;

            this.btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStatus.BackColor = System.Drawing.Color.SteelBlue; this.btnUpdateStatus.ForeColor = System.Drawing.Color.White; this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.Location = new System.Drawing.Point(320, 50); this.btnUpdateStatus.Size = new System.Drawing.Size(150, 32); this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);

            this.dgvTasks.Location = new System.Drawing.Point(20, 100);
            this.dgvTasks.Size = new System.Drawing.Size(845, 340);
            this.dgvTasks.AllowUserToAddRows = false; this.dgvTasks.AllowUserToDeleteRows = false; this.dgvTasks.ReadOnly = true;
            this.dgvTasks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTasks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTasks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTasks_CellClick);

            this.ClientSize = new System.Drawing.Size(890, 460);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblStatus); this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnUpdateStatus); this.Controls.Add(this.dgvTasks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "MechanicWorkForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Mechanic - My Tasks";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.DataGridView dgvTasks;
    }
}
