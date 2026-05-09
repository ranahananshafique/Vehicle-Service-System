namespace VehicleServiceSystem
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblDashTitle = new System.Windows.Forms.Label();
            this.lblTotalCustomers = new System.Windows.Forms.Label();
            this.lblTotalRequests = new System.Windows.Forms.Label();
            this.lblPendingServices = new System.Windows.Forms.Label();
            this.lblUnpaidBills = new System.Windows.Forms.Label();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnVehicles = new System.Windows.Forms.Button();
            this.btnMechanics = new System.Windows.Forms.Button();
            this.btnServiceOrders = new System.Windows.Forms.Button();
            this.btnManageRequests = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblDashTitle
            this.lblDashTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashTitle.Location = new System.Drawing.Point(20, 15);
            this.lblDashTitle.Size = new System.Drawing.Size(500, 40);
            this.lblDashTitle.Text = "Admin Dashboard";

            // pnlSummary
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(240, 240, 245);
            this.pnlSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSummary.Location = new System.Drawing.Point(25, 65);
            this.pnlSummary.Size = new System.Drawing.Size(730, 80);
            this.pnlSummary.Controls.Add(this.lblTotalCustomers);
            this.pnlSummary.Controls.Add(this.lblTotalRequests);
            this.pnlSummary.Controls.Add(this.lblPendingServices);
            this.pnlSummary.Controls.Add(this.lblUnpaidBills);

            // lblTotalCustomers
            this.lblTotalCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCustomers.Location = new System.Drawing.Point(10, 10);
            this.lblTotalCustomers.Size = new System.Drawing.Size(170, 25);
            this.lblTotalCustomers.Text = "Total Customers: 0";

            // lblTotalRequests
            this.lblTotalRequests.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalRequests.Location = new System.Drawing.Point(190, 10);
            this.lblTotalRequests.Size = new System.Drawing.Size(200, 25);
            this.lblTotalRequests.Text = "Total Service Requests: 0";

            // lblPendingServices
            this.lblPendingServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPendingServices.Location = new System.Drawing.Point(10, 42);
            this.lblPendingServices.Size = new System.Drawing.Size(170, 25);
            this.lblPendingServices.Text = "Pending Services: 0";

            // lblUnpaidBills
            this.lblUnpaidBills.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnpaidBills.Location = new System.Drawing.Point(190, 42);
            this.lblUnpaidBills.Size = new System.Drawing.Size(200, 25);
            this.lblUnpaidBills.Text = "Unpaid Bills: 0";

            int btnW = 220, btnH = 50, startY = 170, gap = 15, leftX = 70, rightX = 400;
            System.Drawing.Font btnFont = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            System.Drawing.Color btnColor = System.Drawing.Color.SteelBlue;

            // btnCustomers
            this.btnCustomers.BackColor = btnColor;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = btnFont;
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Location = new System.Drawing.Point(leftX, startY);
            this.btnCustomers.Size = new System.Drawing.Size(btnW, btnH);
            this.btnCustomers.Text = "Manage Customers";
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // btnVehicles
            this.btnVehicles.BackColor = btnColor;
            this.btnVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVehicles.Font = btnFont;
            this.btnVehicles.ForeColor = System.Drawing.Color.White;
            this.btnVehicles.Location = new System.Drawing.Point(rightX, startY);
            this.btnVehicles.Size = new System.Drawing.Size(btnW, btnH);
            this.btnVehicles.Text = "Manage Vehicles";
            this.btnVehicles.Click += new System.EventHandler(this.btnVehicles_Click);

            // btnMechanics
            this.btnMechanics.BackColor = btnColor;
            this.btnMechanics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMechanics.Font = btnFont;
            this.btnMechanics.ForeColor = System.Drawing.Color.White;
            this.btnMechanics.Location = new System.Drawing.Point(leftX, startY + btnH + gap);
            this.btnMechanics.Size = new System.Drawing.Size(btnW, btnH);
            this.btnMechanics.Text = "Manage Mechanics";
            this.btnMechanics.Click += new System.EventHandler(this.btnMechanics_Click);

            // btnServiceOrders
            this.btnServiceOrders.BackColor = btnColor;
            this.btnServiceOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceOrders.Font = btnFont;
            this.btnServiceOrders.ForeColor = System.Drawing.Color.White;
            this.btnServiceOrders.Location = new System.Drawing.Point(rightX, startY + btnH + gap);
            this.btnServiceOrders.Size = new System.Drawing.Size(btnW, btnH);
            this.btnServiceOrders.Text = "Service Orders";
            this.btnServiceOrders.Click += new System.EventHandler(this.btnServiceOrders_Click);

            // btnManageRequests
            this.btnManageRequests.BackColor = btnColor;
            this.btnManageRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageRequests.Font = btnFont;
            this.btnManageRequests.ForeColor = System.Drawing.Color.White;
            this.btnManageRequests.Location = new System.Drawing.Point(leftX, startY + 2 * (btnH + gap));
            this.btnManageRequests.Size = new System.Drawing.Size(btnW, btnH);
            this.btnManageRequests.Text = "Service Requests";
            this.btnManageRequests.Click += new System.EventHandler(this.btnManageRequests_Click);

            // btnPayments
            this.btnPayments.BackColor = btnColor;
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = btnFont;
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Location = new System.Drawing.Point(rightX, startY + 2 * (btnH + gap));
            this.btnPayments.Size = new System.Drawing.Size(btnW, btnH);
            this.btnPayments.Text = "Payments";
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);

            // btnReports
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(60, 130, 80);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = btnFont;
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(leftX, startY + 3 * (btnH + gap));
            this.btnReports.Size = new System.Drawing.Size(btnW, btnH);
            this.btnReports.Text = "View Reports";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.IndianRed;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = btnFont;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(rightX, startY + 3 * (btnH + gap));
            this.btnLogout.Size = new System.Drawing.Size(btnW, btnH);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // AdminDashboard
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblDashTitle);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.btnVehicles);
            this.Controls.Add(this.btnMechanics);
            this.Controls.Add(this.btnServiceOrders);
            this.Controls.Add(this.btnManageRequests);
            this.Controls.Add(this.btnPayments);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnLogout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - Vehicle Service System";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblDashTitle;
        private System.Windows.Forms.Label lblTotalCustomers;
        private System.Windows.Forms.Label lblTotalRequests;
        private System.Windows.Forms.Label lblPendingServices;
        private System.Windows.Forms.Label lblUnpaidBills;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnMechanics;
        private System.Windows.Forms.Button btnServiceOrders;
        private System.Windows.Forms.Button btnManageRequests;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
    }
}
