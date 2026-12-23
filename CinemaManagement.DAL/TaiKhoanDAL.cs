using CinemaManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.CinemaManagement.DAL
{
    public class TaiKhoanDAL
    {
        private readonly string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=CinemaDB;Integrated Security=True;TrustServerCertificate=True";



        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau, string vaiTro)
        {
            const string query = @"SELECT MaNV, HoTen, ChucVu, TenDangNhap, VaiTro
                                   FROM NhanVien
                                   WHERE TenDangNhap = @TenDangNhap
                                     AND MatKhau = @MatKhau
                                     AND VaiTro = @VaiTro
                                     AND TrangThai = 1";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                command.Parameters.AddWithValue("@MatKhau", matKhau);
                command.Parameters.AddWithValue("@VaiTro", vaiTro);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new TaiKhoanDTO
                        {
                            MaNV = Convert.ToInt32(reader["MaNV"]),
                            TenDangNhap = reader["TenDangNhap"].ToString(),
                            HoTen = reader["HoTen"].ToString(),
                            ChucVu = reader["ChucVu"].ToString(),
                            VaiTro = reader["VaiTro"].ToString()
                        };
                    }
                }
            }

            return null;
        }
    }
}
