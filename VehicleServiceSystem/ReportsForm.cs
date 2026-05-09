using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace VehicleServiceSystem
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        // Generates the Service Revenue report
        private void btnRevenue_Click(object sender, EventArgs e)
        {
            DataTable dt = GetData(
                "SELECT so.OrderID, v.VehicleNumber, so.ServiceType, so.EstimatedCost, ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p WHERE p.OrderID=so.OrderID),0) AS TotalPaid, so.EstimatedCost - ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p WHERE p.OrderID=so.OrderID),0) AS Balance, so.Status FROM ServiceOrders so INNER JOIN Vehicles v ON so.VehicleID=v.VehicleID");
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "ServiceRevenueReport.rdlc");
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RevenueData", dt));
            reportViewer.RefreshReport();
        }

        // Generates the Pending Services report
        private void btnPending_Click(object sender, EventArgs e)
        {
            DataTable dt = GetData(
                "SELECT so.OrderID, v.VehicleNumber, so.ServiceType, so.Status, so.ServiceDate, m.Name AS Mechanic FROM ServiceOrders so INNER JOIN Vehicles v ON so.VehicleID=v.VehicleID LEFT JOIN Mechanics m ON so.MechanicID=m.MechanicID WHERE so.Status IN ('Pending','In Progress')");
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "PendingServicesReport.rdlc");
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("PendingData", dt));
            reportViewer.RefreshReport();
        }

        // Generates the Mechanic Workload report
        private void btnWorkload_Click(object sender, EventArgs e)
        {
            DataTable dt = GetData(
                "SELECT m.Name, m.Specialization, COUNT(so.OrderID) AS TotalAssigned, SUM(CASE WHEN so.Status='Completed' OR so.Status='Delivered' THEN 1 ELSE 0 END) AS Completed, SUM(CASE WHEN so.Status='In Progress' THEN 1 ELSE 0 END) AS InProgress, SUM(CASE WHEN so.Status='Pending' THEN 1 ELSE 0 END) AS Pending FROM Mechanics m LEFT JOIN ServiceOrders so ON m.MechanicID=so.MechanicID GROUP BY m.Name, m.Specialization");
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "MechanicWorkloadReport.rdlc");
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("WorkloadData", dt));
            reportViewer.RefreshReport();
        }

        // Runs a query and returns the result as a DataTable
        private DataTable GetData(string query)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
