using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.DAL
{
    public class ReportNhanVienDAL
    {
        private readonly string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=CinemaDB;Integrated Security=True;TrustServerCertificate=True";

        public DataTable GetReportNhanVien(int? maRap = null)
        {
            string sql = @"SELECT MaNV, MaRap, HoTen, ChucVu, VaiTro, TenDangNhap,
                                  CASE WHEN TrangThai = 1 THEN N'Đang làm việc' ELSE N'Đã khóa' END AS TrangThai
                           FROM NhanVien";
            if (maRap.HasValue)
                sql += " WHERE MaRap = @MaRap";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (maRap.HasValue)
                    cmd.Parameters.AddWithValue("@MaRap", maRap.Value);

                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
