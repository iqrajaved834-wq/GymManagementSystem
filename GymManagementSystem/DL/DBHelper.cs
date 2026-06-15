using Microsoft.Data.SqlClient;

namespace GymManagementSystem.DL
{
    public class DBHelper
    {
        private static readonly string connectionString =
     @"Data Source=DESKTOP-8TPUEED\SQLEXPRESS01;
              Initial Catalog=GymManagementDB;
              Integrated Security=True;
              TrustServerCertificate=True;";


        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}