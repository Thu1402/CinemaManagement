using System;
using System.Data;

namespace CinemaManagement.DAL
{
    // ===== ADO.NET: hóa đơn, thống kê, dữ liệu 5 report =====
    public class BaoCaoDAL
    {
        public DataTable NhanVien() => DbHelper.Query(
            @"SELECT n.MaNV, n.HoTen, n.SoDienThoai, n.ChucVu, n.TenDangNhap, n.VaiTro,
                     n.TrangThai, r.TenRap
              FROM NhanVien n JOIN RapChieu r ON r.MaRap = n.MaRap");

        public DataTable LichChieu(DateTime tu, DateTime den) => DbHelper.Query(
            @"SELECT r.TenRap, pc.TenPhong, p.TenPhim, s.ThoiGianBatDau, s.ThoiGianKetThuc,
                     s.DinhDang, s.GiaVeCoBan
              FROM SuatChieu s JOIN Phim p ON p.MaPhim = s.MaPhim
              JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
              JOIN RapChieu r ON r.MaRap = pc.MaRap
              WHERE s.ThoiGianBatDau >= @tu AND s.ThoiGianBatDau < @den
              ORDER BY s.ThoiGianBatDau", Khoang(tu, den));

        public DataTable PhongGhe() => DbHelper.Query(
            @"SELECT r.TenRap, pc.TenPhong, pc.LoaiPhong, g.TenGhe, l.TenLoaiGhe
              FROM Ghe g JOIN LoaiGhe l ON l.MaLoaiGhe = g.MaLoaiGhe
              JOIN PhongChieu pc ON pc.MaPhong = g.MaPhong
              JOIN RapChieu r ON r.MaRap = pc.MaRap
              ORDER BY r.TenRap, pc.TenPhong, g.HangGhe, g.CotGhe");

        public DataTable HoaDon(DateTime tu, DateTime den) => DbHelper.Query(
            @"SELECT d.MaDatVe, d.NgayDat, ISNULL(k.HoTen, N'Khách lẻ') AS KhachHang,
                     d.TongTienVe, d.TongTienSanPham, d.TienGiam, d.TongThanhToan, d.TrangThai
              FROM DatVe d LEFT JOIN KhachHang k ON k.MaKH = d.MaKH
              WHERE d.NgayDat >= @tu AND d.NgayDat < @den ORDER BY d.NgayDat DESC", Khoang(tu, den));

        public DataTable ChiTietHoaDon(int ma) => DbHelper.Query(
            @"SELECT N'Vé ghế ' + g.TenGhe AS TenMuc, 1 AS SoLuong, v.GiaVe AS DonGia, v.GiaVe AS ThanhTien
              FROM Ve v JOIN GheSuatChieu gs ON gs.MaGheSuat = v.MaGheSuat
              JOIN Ghe g ON g.MaGhe = gs.MaGhe WHERE v.MaDatVe = @ma
              UNION ALL
              SELECT s.TenSP, c.SoLuong, c.DonGia, c.ThanhTien
              FROM ChiTietDatHang c JOIN SanPham s ON s.MaSP = c.MaSP WHERE c.MaDatVe = @ma",
            DbHelper.P("@ma", ma));

        public DataTable DoanhThu(DateTime tu, DateTime den) => DbHelper.Query(
            @"SELECT CAST(NgayDat AS date) AS Ngay, COUNT(*) AS SoHoaDon,
                     SUM(TongTienVe) AS TienVe, SUM(TongTienSanPham) AS TienSanPham,
                     SUM(TienGiam) AS TienGiam, SUM(TongThanhToan) AS DoanhThu
              FROM DatVe WHERE TrangThai = N'Đã thanh toán' AND NgayDat >= @tu AND NgayDat < @den
              GROUP BY CAST(NgayDat AS date) ORDER BY Ngay", Khoang(tu, den));

        public DataTable PhimNoiBat(DateTime tu, DateTime den) => DbHelper.Query(
            @"SELECT TOP 5 p.TenPhim, COUNT(v.MaVe) AS SoVe, SUM(v.GiaVe) AS TienVe
              FROM Ve v JOIN DatVe d ON d.MaDatVe = v.MaDatVe
              JOIN SuatChieu s ON s.MaSuat = d.MaSuat JOIN Phim p ON p.MaPhim = s.MaPhim
              WHERE d.TrangThai = N'Đã thanh toán' AND d.NgayDat >= @tu AND d.NgayDat < @den
              GROUP BY p.MaPhim, p.TenPhim ORDER BY SoVe DESC", Khoang(tu, den));

        // lấy trọn ngày "đến"
        static System.Data.SqlClient.SqlParameter[] Khoang(DateTime tu, DateTime den) =>
            new[] { DbHelper.P("@tu", tu.Date), DbHelper.P("@den", den.Date.AddDays(1)) };
    }
}
