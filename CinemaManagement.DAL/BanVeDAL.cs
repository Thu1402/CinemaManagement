using System;
using System.Data;
using System.Data.SqlClient;
using CinemaManagement.DTO;

namespace CinemaManagement.DAL
{
    // ===== ADO.NET: bán vé trong 1 transaction =====
    public class BanVeDAL
    {
        public DataTable SuatTheoNgay(DateTime ngay) => DbHelper.Query(
            @"SELECT s.MaSuat, p.TenPhim, pc.TenPhong, pc.MaRap, s.ThoiGianBatDau
              FROM SuatChieu s JOIN Phim p ON p.MaPhim = s.MaPhim
              JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
              WHERE CAST(s.ThoiGianBatDau AS date) = @ngay AND s.TrangThai = N'Đang mở bán'",
            DbHelper.P("@ngay", ngay.Date));

        public DataTable GheCuaSuat(int maSuat) => DbHelper.Query(
            @"SELECT gs.MaGheSuat, g.TenGhe, gs.TrangThai, gs.GiaVe
              FROM GheSuatChieu gs JOIN Ghe g ON g.MaGhe = gs.MaGhe
              WHERE gs.MaSuat = @s ORDER BY g.HangGhe, g.CotGhe",
            DbHelper.P("@s", maSuat));

        public DataTable SanPham() => DbHelper.Query(
            "SELECT MaSP, TenSP, DonGia, SoLuongTon FROM SanPham WHERE TrangThai = 1");

        public int ThanhToan(DonBanVe d)
        {
            using (var cn = new SqlConnection(DbHelper.ChuoiKetNoi))
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())   // lỗi giữa chừng thì tự hủy hết
                {
                    SqlCommand Cmd(string sql, params object[] a)
                    {
                        var c = new SqlCommand(sql, cn, tran);
                        for (int i = 0; i < a.Length; i++)
                            c.Parameters.AddWithValue("@p" + i, a[i] ?? DBNull.Value);
                        return c;
                    }

                    int ma = (int)Cmd(@"INSERT DatVe(MaKH, MaNV, MaSuat) OUTPUT INSERTED.MaDatVe
                                        VALUES(@p0, @p1, @p2)", d.MaKH, d.MaNV, d.MaSuat).ExecuteScalar();
                    decimal tienVe = 0, tienSP = 0, giam = 0;

                    foreach (int g in d.MaGheSuat)
                    {
                        object gia = Cmd(@"UPDATE GheSuatChieu SET TrangThai = N'Đã bán'
                            OUTPUT INSERTED.GiaVe
                            WHERE MaGheSuat = @p0 AND MaSuat = @p1 AND TrangThai = N'Còn trống'",
                            g, d.MaSuat).ExecuteScalar();
                        if (gia == null) throw new InvalidOperationException("Ghế vừa được bán, hãy chọn lại.");
                        tienVe += (decimal)gia;
                        Cmd("INSERT Ve(MaDatVe, MaGheSuat, MaVeCode, GiaVe) VALUES(@p0, @p1, @p2, @p3)",
                            ma, g, "VE" + ma + "-" + g, gia).ExecuteNonQuery();
                    }

                    foreach (var sp in d.SanPham)
                    {
                        object gia = Cmd(@"UPDATE SanPham SET SoLuongTon = SoLuongTon - @p1
                            OUTPUT INSERTED.DonGia
                            WHERE MaSP = @p0 AND SoLuongTon >= @p1", sp.Key, sp.Value).ExecuteScalar();
                        if (gia == null) throw new InvalidOperationException("Sản phẩm không đủ tồn kho.");
                        tienSP += (decimal)gia * sp.Value;
                        Cmd("INSERT ChiTietDatHang(MaDatVe, MaSP, SoLuong, DonGia) VALUES(@p0, @p1, @p2, @p3)",
                            ma, sp.Key, sp.Value, gia).ExecuteNonQuery();
                    }

                    decimal tam = tienVe + tienSP;
                    int? maKM = null;
                    if (d.MaKH != null)   // giảm theo hạng thành viên
                    {
                        object tl = Cmd(@"SELECT h.TyLeGiam FROM KhachHang k
                            JOIN HangThanhVien h ON h.MaHang = k.MaHang WHERE k.MaKH = @p0",
                            d.MaKH).ExecuteScalar();
                        if (tl != null) giam = tam * (decimal)tl / 100;
                    }
                    if (!string.IsNullOrWhiteSpace(d.MaCode))
                    {
                        using (var r = Cmd(@"SELECT MaKhuyenMai, LoaiKhuyenMai, GiaTri FROM KhuyenMai
                            WHERE MaCode = @p0 AND TrangThai = 1 AND DieuKienToiThieu <= @p1
                            AND CAST(GETDATE() AS date) BETWEEN NgayBatDau AND NgayKetThuc",
                            d.MaCode, tam).ExecuteReader())
                        {
                            if (!r.Read()) throw new InvalidOperationException("Mã khuyến mãi không hợp lệ.");
                            maKM = r.GetInt32(0);
                            giam += r.GetString(1) == "PhanTram" ? tam * r.GetDecimal(2) / 100 : r.GetDecimal(2);
                        }
                    }
                    giam = Math.Min(giam, tam);
                    decimal tong = tam - giam;

                    Cmd(@"UPDATE DatVe SET MaKhuyenMai = @p1, TongTienVe = @p2, TongTienSanPham = @p3,
                          TienGiam = @p4, TongThanhToan = @p5, TrangThai = N'Đã thanh toán'
                          WHERE MaDatVe = @p0", ma, maKM, tienVe, tienSP, giam, tong).ExecuteNonQuery();
                    if (tong > 0)
                        Cmd("INSERT ThanhToan(MaDatVe, PhuongThuc, SoTien) VALUES(@p0, @p1, @p2)",
                            ma, d.PhuongThuc, tong).ExecuteNonQuery();

                    if (d.MaKH != null)   // 10.000đ = 1 điểm, rồi xét lại hạng
                        Cmd(@"UPDATE KhachHang SET DiemTichLuy = DiemTichLuy + @p1 WHERE MaKH = @p0;
                              UPDATE k SET MaHang = (SELECT TOP 1 MaHang FROM HangThanhVien
                                  WHERE DiemToiThieu <= k.DiemTichLuy ORDER BY DiemToiThieu DESC)
                              FROM KhachHang k WHERE k.MaKH = @p0",
                            d.MaKH, (int)(tong / 10000)).ExecuteNonQuery();

                    tran.Commit();
                    return ma;
                }
            }
        }
    }
}
