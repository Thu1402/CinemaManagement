using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.CinemaManagement.DAL
{
    public class NhanVienDAL
    {
        private readonly string cnn = @"Data Source=.\SQLEXPRESS;Initial Catalog=CinemaDB;Integrated Security=True;TrustServerCertificate=True";
        public bool Login(string username, string password, string vaiTro)
        {
            const string sql = "SELECT COUNT(1) FROM NhanVien WHERE TenDangNhap=@u AND MatKhau=@p AND VaiTro=@v AND TrangThai=1";
            using (SqlConnection c = new SqlConnection(cnn)) using (SqlCommand cmd = new SqlCommand(sql, c))
            { cmd.Parameters.AddWithValue("@u", username); cmd.Parameters.AddWithValue("@p", password); cmd.Parameters.AddWithValue("@v", vaiTro); c.Open(); return Convert.ToInt32(cmd.ExecuteScalar()) > 0; }
        }
        public DataTable GetDanhSachRap(string maRap, string tenRap)
        {
            const string sql = "SELECT MaRap, TenRap FROM RapChieu WHERE TrangThai=1";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cnn)) { DataTable t = new DataTable(); da.Fill(t); return t; }
        }
        public DataTable GetDanhSachNhanVien(string keyword = "")
        {
            const string sql = @"SELECT * FROM NhanVien WHERE HoTen LIKE @kw OR TenDangNhap LIKE @kw OR SoDienThoai LIKE @kw";
            using (SqlConnection c = new SqlConnection(cnn)) using (SqlCommand cmd = new SqlCommand(sql, c))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%"); DataTable t = new DataTable(); da.Fill(t); return t; }
        }
        public void insertNhanvien(string maRap, string hoTen, DateTime ngaySinh, string gioiTinh, string soDienThoai, string email, string chucVu, string tenDangNhap, string matKhau, string vaiTro, bool trangThai, decimal luong, DateTime ngayVaoLam)
        { const string sql = @"INSERT INTO NhanVien(MaRap,HoTen,NgaySinh,GioiTinh,SoDienThoai,Email,ChucVu,TenDangNhap,MatKhau,VaiTro,TrangThai,Luong,NgayVaoLam) VALUES(@r,@h,@ns,@gt,@sdt,@e,@cv,@tk,@mk,@vt,@tt,@l,@nvl)"; Execute(sql, maRap, hoTen, ngaySinh, gioiTinh, soDienThoai, email, chucVu, tenDangNhap, matKhau, vaiTro, trangThai, luong, ngayVaoLam); }
        public void updateNhanvien(int maNV, string maRap, string hoTen, DateTime ngaySinh, string gioiTinh, string soDienThoai, string email, string chucVu, string tenDangNhap, string matKhau, string vaiTro, bool trangThai, decimal luong, DateTime ngayVaoLam)
        { const string sql = @"UPDATE NhanVien SET MaRap=@r,HoTen=@h,NgaySinh=@ns,GioiTinh=@gt,SoDienThoai=@sdt,Email=@e,ChucVu=@cv,TenDangNhap=@tk,MatKhau=@mk,VaiTro=@vt,TrangThai=@tt,Luong=@l,NgayVaoLam=@nvl WHERE MaNV=@id"; Execute(sql, maRap, hoTen, ngaySinh, gioiTinh, soDienThoai, email, chucVu, tenDangNhap, matKhau, vaiTro, trangThai, luong, ngayVaoLam, maNV); }
        public void resetMatKhau(int maNV, string matKhau)
        { using (SqlConnection c = new SqlConnection(cnn)) using (SqlCommand cmd = new SqlCommand("UPDATE NhanVien SET MatKhau=@p WHERE MaNV=@id", c)) { cmd.Parameters.AddWithValue("@p", matKhau); cmd.Parameters.AddWithValue("@id", maNV); c.Open(); cmd.ExecuteNonQuery(); } }
        public void khoaTaiKhoan(int maNV, bool trangThai)
        { using (SqlConnection c = new SqlConnection(cnn)) using (SqlCommand cmd = new SqlCommand("UPDATE NhanVien SET TrangThai=@t WHERE MaNV=@id", c)) { cmd.Parameters.AddWithValue("@t", trangThai); cmd.Parameters.AddWithValue("@id", maNV); c.Open(); cmd.ExecuteNonQuery(); } }
        private void Execute(string sql, params object[] values)
        { using (SqlConnection c = new SqlConnection(cnn)) using (SqlCommand cmd = new SqlCommand(sql, c)) { string[] names = { "@r", "@h", "@ns", "@gt", "@sdt", "@e", "@cv", "@tk", "@mk", "@vt", "@tt", "@l", "@nvl", "@id", "@p", "@t" }; for (int i = 0; i < values.Length; i++) cmd.Parameters.AddWithValue(names[i], values[i] ?? DBNull.Value); c.Open(); cmd.ExecuteNonQuery(); } }
    }
}
