using System;
using System.Collections.Generic;

namespace CinemaManagement.DTO
{
    public class Phim
    {
        public int MaPhim { get; set; }
        public string TenPhim { get; set; }
        public string TheLoai { get; set; }
        public int ThoiLuong { get; set; }
        public DateTime? NgayKhoiChieu { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string DoTuoi { get; set; }
        public string DaoDien { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; } = "Đang chiếu";
    }

    public class KhachHang
    {
        public int MaKH { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public int? MaHang { get; set; }
        public int DiemTichLuy { get; set; }
        public DateTime NgayDangKy { get; set; } = DateTime.Today;
    }

    public class NhanVien
    {
        public int MaNV { get; set; }
        public int MaRap { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string ChucVu { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; } = "Nhân viên bán hàng";
        public DateTime NgayVaoLam { get; set; } = DateTime.Today;
        public decimal Luong { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    public class PhongChieu
    {
        public int MaPhong { get; set; }
        public int MaRap { get; set; }
        public string TenPhong { get; set; }
        public string LoaiPhong { get; set; } = "2D";
        public int SoHang { get; set; }
        public int SoCot { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    public class Ghe
    {
        public int MaGhe { get; set; }
        public int MaPhong { get; set; }
        public int MaLoaiGhe { get; set; }
        public string HangGhe { get; set; }
        public int CotGhe { get; set; }
        public string TenGhe { get; set; }   // cột tự tính trong SQL: A01
        public bool TrangThai { get; set; } = true;
    }

    public class SuatChieu
    {
        public int MaSuat { get; set; }
        public int MaPhim { get; set; }
        public int MaPhong { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVeCoBan { get; set; }
        public string DinhDang { get; set; } = "2D";
        public string TrangThai { get; set; } = "Đang mở bán";
    }

    // Đơn bán vé gửi từ frmBanVe
    public class DonBanVe
    {
        public int MaSuat { get; set; }
        public int MaNV { get; set; }
        public int? MaKH { get; set; }
        public string MaCode { get; set; }              // mã khuyến mãi, có thể trống
        public string PhuongThuc { get; set; } = "Tiền mặt";
        public List<int> MaGheSuat { get; set; } = new List<int>();
        public Dictionary<int, int> SanPham { get; set; } = new Dictionary<int, int>(); // MaSP, SL
    }
}
