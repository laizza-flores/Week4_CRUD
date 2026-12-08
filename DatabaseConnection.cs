using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public static class DatabaseConnection
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=FloresCampusDB;
              Integrated Security=True;
              TrustServerCertificate=True;
              Connect Timeout=5;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}