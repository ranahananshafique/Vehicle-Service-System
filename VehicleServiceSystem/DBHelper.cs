using System.Data.SqlClient;

namespace VehicleServiceSystem
{
    public static class DBHelper
    {
        // Change the server name below to match your SQL Server instance
        private static string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True;";

        // Returns a new SQL connection to the database
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
