using System.Data.SqlClient;

namespace PurchaseManagementSystem
{
    internal static class Db
    {
        // Change this if your SQL Server instance or database name is different.
        internal static readonly string ConnectionString =
            @"Data Source=LAPTOP-74DQCRB4\SQLEXPRESS;Initial Catalog=PurchaseManagementDB;Integrated Security=True;TrustServerCertificate=True";

        internal static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
