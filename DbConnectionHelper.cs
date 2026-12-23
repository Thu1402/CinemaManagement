using System.Data.SqlClient;

namespace Cinema.DAL
{
    public static class DbConnectionHelper
    {
        public static string ConnectionString =
            @"Data Source=.;Initial Catalog=CinemaDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}