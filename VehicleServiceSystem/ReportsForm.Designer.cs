namespace VehicleServiceSystem
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnRevenue = new System.Windows.Forms.Button();
            this.btnPending = new System.Windows.Forms.Button();
            this.btnWorkload = new System.Windows.Forms.Button();
            this.reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();

            System.Drawing.Font bf = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(200, 30); this.lblTitle.Text = "Reports";

            this.btnRevenue.Font = bf; this.btnRevenue.BackColor = System.Drawing.Color.SteelBlue; this.btnRevenue.ForeColor = System.Drawing.Color.White; this.btnRevenue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevenue.Location = new System.Drawing.Point(20, 50); this.btnRevenue.Size = new System.Drawing.Size(200, 35); this.btnRevenue.Text = "Service Revenue";
            this.btnRevenue.Click += new System.EventHandler(this.btnRevenue_Click);

            this.btnPending.Font = bf; this.btnPending.BackColor = System.Drawing.Color.SteelBlue; this.btnPending.ForeColor = System.Drawing.Color.White; this.btnPending.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPending.Location = new System.Drawing.Point(230, 50); this.btnPending.Size = new System.Drawing.Size(200, 35); this.btnPending.Text = "Pending Services";
            this.btnPending.Click += new System.EventHandler(this.btnPending_Click);

            this.btnWorkload.Font = bf; this.btnWorkload.BackColor = System.Drawing.Color.SteelBlue; this.btnWorkload.ForeColor = System.Drawing.Color.White; this.btnWorkload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWorkload.Location = new System.Drawing.Point(440, 50); this.btnWorkload.Size = new System.Drawing.Size(200, 35); this.btnWorkload.Text = "Mechanic Workload";
            this.btnWorkload.Click += new System.EventHandler(this.btnWorkload_Click);

            this.reportViewer.Location = new System.Drawing.Point(20, 100);
            this.reportViewer.Size = new System.Drawing.Size(940, 450);
            this.reportViewer.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;

            this.ClientSize = new System.Drawing.Size(980, 570);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnRevenue); this.Controls.Add(this.btnPending); this.Controls.Add(this.btnWorkload);
            this.Controls.Add(this.reportViewer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "ReportsForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Reports";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnRevenue, btnPending, btnWorkload;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}
