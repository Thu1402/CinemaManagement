using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CinemaManagement.DAL
{
    // ADO.NET dùng chung
    public static class DbHelper
    {
        public static string ChuoiKetNoi =>
            ConfigurationManager.ConnectionStrings["CinemaDB"].ConnectionString;

        public static DataTable Query(string sql, params SqlParameter[] p)
        {
            using (var cn = new SqlConnection(ChuoiKetNoi))
            using (var da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddRange(p);
                var t = new DataTable();
                da.Fill(t);
                return t;
            }
        }

        public static SqlParameter P(string ten, object giaTri) =>
            new SqlParameter(ten, giaTri ?? System.DBNull.Value);
    }
}
