namespace VehicleServiceSystem
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbServiceOrder = new System.Windows.Forms.ComboBox();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblPaidAmount = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.btnRecordPayment = new System.Windows.Forms.Button();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.SuspendLayout();

            int lx = 20, tx = 130, tw = 200;
            System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10F);
            System.Drawing.Font bf = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10); this.lblTitle.Size = new System.Drawing.Size(300, 30); this.lblTitle.Text = "Payments";

            this.lblOrder.Font = f; this.lblOrder.Location = new System.Drawing.Point(lx, 55); this.lblOrder.Size = new System.Drawing.Size(100, 25); this.lblOrder.Text = "Service Order:";
            this.cmbServiceOrder.Font = f; this.cmbServiceOrder.Location = new System.Drawing.Point(tx, 53); this.cmbServiceOrder.Size = new System.Drawing.Size(tw, 25);
            this.cmbServiceOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServiceOrder.SelectedIndexChanged += new System.EventHandler(this.cmbServiceOrder_SelectedIndexChanged);

            this.lblAmount.Font = f; this.lblAmount.Location = new System.Drawing.Point(lx, 90); this.lblAmount.Size = new System.Drawing.Size(100, 25); this.lblAmount.Text = "Amount:";
            this.txtAmountPaid.Font = f; this.txtAmountPaid.Location = new System.Drawing.Point(tx, 88); this.txtAmountPaid.Size = new System.Drawing.Size(tw, 25);

            this.lblDate.Font = f; this.lblDate.Location = new System.Drawing.Point(lx, 125); this.lblDate.Size = new System.Drawing.Size(100, 25); this.lblDate.Text = "Pay Date:";
            this.dtpPaymentDate.Font = f; this.dtpPaymentDate.Location = new System.Drawing.Point(tx, 123); this.dtpPaymentDate.Size = new System.Drawing.Size(tw, 25);

            this.lblTotalCost.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCost.Location = new System.Drawing.Point(lx, 165); this.lblTotalCost.Size = new System.Drawing.Size(310, 22); this.lblTotalCost.Text = "Total Cost: 0.00";
            this.lblPaidAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaidAmount.Location = new System.Drawing.Point(lx, 190); this.lblPaidAmount.Size = new System.Drawing.Size(310, 22); this.lblPaidAmount.Text = "Paid: 0.00";
            this.lblRemaining.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.ForeColor = System.Drawing.Color.Red;
            this.lblRemaining.Location = new System.Drawing.Point(lx, 215); this.lblRemaining.Size = new System.Drawing.Size(310, 22); this.lblRemaining.Text = "Remaining: 0.00";

            this.btnRecordPayment.Font = bf; this.btnRecordPayment.BackColor = System.Drawing.Color.SteelBlue; this.btnRecordPayment.ForeColor = System.Drawing.Color.White; this.btnRecordPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordPayment.Location = new System.Drawing.Point(20, 250); this.btnRecordPayment.Size = new System.Drawing.Size(150, 35); this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);

            this.dgvPayments.Location = new System.Drawing.Point(350, 50);
            this.dgvPayments.Size = new System.Drawing.Size(530, 380);
            this.dgvPayments.AllowUserToAddRows = false; this.dgvPayments.AllowUserToDeleteRows = false; this.dgvPayments.ReadOnly = true;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.ClientSize = new System.Drawing.Size(900, 450);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblOrder); this.Controls.Add(this.cmbServiceOrder);
            this.Controls.Add(this.lblAmount); this.Controls.Add(this.txtAmountPaid);
            this.Controls.Add(this.lblDate); this.Controls.Add(this.dtpPaymentDate);
            this.Controls.Add(this.lblTotalCost); this.Controls.Add(this.lblPaidAmount); this.Controls.Add(this.lblRemaining);
            this.Controls.Add(this.btnRecordPayment); this.Controls.Add(this.dgvPayments);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Name = "PaymentForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Payments";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblOrder, lblAmount, lblDate, lblTotalCost, lblPaidAmount, lblRemaining;
        private System.Windows.Forms.ComboBox cmbServiceOrder;
        private System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Button btnRecordPayment;
        private System.Windows.Forms.DataGridView dgvPayments;
    }
}
