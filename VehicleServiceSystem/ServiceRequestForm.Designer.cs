namespace VehicleServiceSystem
{
    partial class ServiceRequestForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.lblProblem = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.txtProblem = new System.Windows.Forms.TextBox();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.SuspendLayout();

            int lx = 20, tx = 130, tw = 200;
            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(300, 30); this.lblTitle.Text = "Submit Service Request";

            this.lblVehicle.Font = f; this.lblVehicle.Location = new System.Drawing.Point(lx, 55); this.lblVehicle.Size = new System.Drawing.Size(100, 25); this.lblVehicle.Text = "Vehicle:";
            this.cmbVehicle.Font = f; this.cmbVehicle.Location = new System.Drawing.Point(tx, 53); this.cmbVehicle.Size = new System.Drawing.Size(tw, 25);
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblProblem.Font = f; this.lblProblem.Location = new System.Drawing.Point(lx, 90); this.lblProblem.Size = new System.Drawing.Size(100, 25); this.lblProblem.Text = "Problem:";
            this.txtProblem.Font = f; this.txtProblem.Location = new System.Drawing.Point(tx, 88); this.txtProblem.Size = new System.Drawing.Size(tw, 80); this.txtProblem.Multiline = true;

            this.lblPriority.Font = f; this.lblPriority.Location = new System.Drawing.Point(lx, 180); this.lblPriority.Size = new System.Drawing.Size(100, 25); this.lblPriority.Text = "Priority:";
            this.cmbPriority.Font = f; this.cmbPriority.Location = new System.Drawing.Point(tx, 178); this.cmbPriority.Size = new System.Drawing.Size(tw, 25);
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High" });
            this.cmbPriority.SelectedIndex = 1;

            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.BackColor = System.Drawing.Color.SteelBlue; this.btnSubmit.ForeColor = System.Drawing.Color.White; this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Location = new System.Drawing.Point(tx, 215); this.btnSubmit.Size = new System.Drawing.Size(tw, 35); this.btnSubmit.Text = "Submit Request";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            this.dgvRequests.Location = new System.Drawing.Point(350, 50);
            this.dgvRequests.Size = new System.Drawing.Size(520, 380);
            this.dgvRequests.AllowUserToAddRows = false; this.dgvRequests.AllowUserToDeleteRows = false; this.dgvRequests.ReadOnly = true;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.ClientSize = new System.Drawing.Size(890, 450);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblVehicle); this.Controls.Add(this.cmbVehicle);
            this.Controls.Add(this.lblProblem); this.Controls.Add(this.txtProblem);
            this.Controls.Add(this.lblPriority); this.Controls.Add(this.cmbPriority);
            this.Controls.Add(this.btnSubmit); this.Controls.Add(this.dgvRequests);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "ServiceRequestForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Service Request";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblVehicle, lblProblem, lblPriority;
        private System.Windows.Forms.ComboBox cmbVehicle, cmbPriority;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.DataGridView dgvRequests;
    }
}
