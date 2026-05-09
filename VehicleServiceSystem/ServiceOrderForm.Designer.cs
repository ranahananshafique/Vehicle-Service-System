namespace VehicleServiceSystem
{
    partial class ServiceOrderForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.lblServiceType = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.txtServiceType = new System.Windows.Forms.TextBox();
            this.txtEstimatedCost = new System.Windows.Forms.TextBox();
            this.dtpServiceDate = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            int lx = 20, tx = 130, tw = 185;
            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);
            System.Drawing.Font bf = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(300, 30); this.lblTitle.Text = "Service Orders";

            this.lblVehicle.Font = f; this.lblVehicle.Location = new System.Drawing.Point(lx, 55); this.lblVehicle.Size = new System.Drawing.Size(100, 25); this.lblVehicle.Text = "Vehicle:";
            this.cmbVehicle.Font = f; this.cmbVehicle.Location = new System.Drawing.Point(tx, 53); this.cmbVehicle.Size = new System.Drawing.Size(tw, 25);
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblServiceType.Font = f; this.lblServiceType.Location = new System.Drawing.Point(lx, 90); this.lblServiceType.Size = new System.Drawing.Size(100, 25); this.lblServiceType.Text = "Service Type:";
            this.txtServiceType.Font = f; this.txtServiceType.Location = new System.Drawing.Point(tx, 88); this.txtServiceType.Size = new System.Drawing.Size(tw, 25);

            this.lblCost.Font = f; this.lblCost.Location = new System.Drawing.Point(lx, 125); this.lblCost.Size = new System.Drawing.Size(110, 25); this.lblCost.Text = "Est. Cost:";
            this.txtEstimatedCost.Font = f; this.txtEstimatedCost.Location = new System.Drawing.Point(tx, 123); this.txtEstimatedCost.Size = new System.Drawing.Size(tw, 25);

            this.lblDate.Font = f; this.lblDate.Location = new System.Drawing.Point(lx, 160); this.lblDate.Size = new System.Drawing.Size(110, 25); this.lblDate.Text = "Service Date:";
            this.dtpServiceDate.Font = f; this.dtpServiceDate.Location = new System.Drawing.Point(tx, 158); this.dtpServiceDate.Size = new System.Drawing.Size(tw, 25);

            this.lblStatus.Font = f; this.lblStatus.Location = new System.Drawing.Point(lx, 195); this.lblStatus.Size = new System.Drawing.Size(100, 25); this.lblStatus.Text = "Status:";
            this.cmbStatus.Font = f; this.cmbStatus.Location = new System.Drawing.Point(tx, 193); this.cmbStatus.Size = new System.Drawing.Size(tw, 25);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed", "Delivered" });
            this.cmbStatus.SelectedIndex = 0;

            int by = 235;
            this.btnCreate.Font = bf; this.btnCreate.BackColor = System.Drawing.Color.SteelBlue; this.btnCreate.ForeColor = System.Drawing.Color.White; this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Location = new System.Drawing.Point(20, by); this.btnCreate.Size = new System.Drawing.Size(90, 32); this.btnCreate.Text = "Create"; this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            this.btnUpdateStatus.Font = bf; this.btnUpdateStatus.BackColor = System.Drawing.Color.SteelBlue; this.btnUpdateStatus.ForeColor = System.Drawing.Color.White; this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.Location = new System.Drawing.Point(115, by); this.btnUpdateStatus.Size = new System.Drawing.Size(105, 32); this.btnUpdateStatus.Text = "Update Status"; this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);

            this.btnClear.Font = bf; this.btnClear.BackColor = System.Drawing.Color.Gray; this.btnClear.ForeColor = System.Drawing.Color.White; this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(225, by); this.btnClear.Size = new System.Drawing.Size(90, 32); this.btnClear.Text = "Clear"; this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.cmbFilterStatus.Font = f; this.cmbFilterStatus.Location = new System.Drawing.Point(20, 280); this.cmbFilterStatus.Size = new System.Drawing.Size(150, 25);
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.Items.AddRange(new object[] { "All", "Pending", "In Progress", "Completed", "Delivered" });
            this.cmbFilterStatus.SelectedIndex = 0;

            this.btnFilter.Font = bf; this.btnFilter.BackColor = System.Drawing.Color.FromArgb(60, 130, 80); this.btnFilter.ForeColor = System.Drawing.Color.White; this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Location = new System.Drawing.Point(175, 278); this.btnFilter.Size = new System.Drawing.Size(70, 30); this.btnFilter.Text = "Filter"; this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            this.dgvOrders.Location = new System.Drawing.Point(330, 50);
            this.dgvOrders.Size = new System.Drawing.Size(555, 400);
            this.dgvOrders.AllowUserToAddRows = false; this.dgvOrders.AllowUserToDeleteRows = false; this.dgvOrders.ReadOnly = true;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellClick);

            this.ClientSize = new System.Drawing.Size(900, 470);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblVehicle); this.Controls.Add(this.cmbVehicle);
            this.Controls.Add(this.lblServiceType); this.Controls.Add(this.txtServiceType);
            this.Controls.Add(this.lblCost); this.Controls.Add(this.txtEstimatedCost);
            this.Controls.Add(this.lblDate); this.Controls.Add(this.dtpServiceDate);
            this.Controls.Add(this.lblStatus); this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnCreate); this.Controls.Add(this.btnUpdateStatus); this.Controls.Add(this.btnClear);
            this.Controls.Add(this.cmbFilterStatus); this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dgvOrders);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "ServiceOrderForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Service Orders";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblVehicle, lblServiceType, lblCost, lblDate, lblStatus;
        private System.Windows.Forms.ComboBox cmbVehicle, cmbStatus, cmbFilterStatus;
        private System.Windows.Forms.TextBox txtServiceType, txtEstimatedCost;
        private System.Windows.Forms.DateTimePicker dtpServiceDate;
        private System.Windows.Forms.Button btnCreate, btnUpdateStatus, btnFilter, btnClear;
        private System.Windows.Forms.DataGridView dgvOrders;
    }
}
