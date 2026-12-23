using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Cinema.DTO;

namespace Cinema.DAL
{
    public class SuatChieuDAL
    {
        public List<PhongChieuDTO> LayDanhSachPhong()
        {
            var list = new List<PhongChieuDTO>();
            string sql = @"
                SELECT pc.MaPhong, pc.LoaiPhong,
                       rc.TenRap + N' - ' + pc.TenPhong + N' (' + pc.LoaiPhong + N')' AS TenHienThi
                FROM dbo.PhongChieu pc
                JOIN dbo.RapChieu rc ON rc.MaRap = pc.MaRap
                WHERE pc.TrangThai = 1 AND rc.TrangThai = 1
                ORDER BY rc.MaRap, pc.MaPhong";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new PhongChieuDTO
                        {
                            MaPhong = (int)rd["MaPhong"],
                            LoaiPhong = rd["LoaiPhong"].ToString(),
                            TenHienThi = rd["TenHienThi"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<SuatChieuDTO> LayDanhSach(DateTime? ngayChieu = null, int? maPhong = null)
        {
            var list = new List<SuatChieuDTO>();
            string sql = @"
                SELECT sc.MaSuat, sc.MaPhim, p.TenPhim, sc.MaPhong, pc.TenPhong, rc.TenRap,
                       sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVeCoBan, sc.DinhDang, sc.TrangThai
                FROM dbo.SuatChieu sc
                JOIN dbo.Phim p ON p.MaPhim = sc.MaPhim
                JOIN dbo.PhongChieu pc ON pc.MaPhong = sc.MaPhong
                JOIN dbo.RapChieu rc ON rc.MaRap = pc.MaRap
                WHERE (@NgayChieu IS NULL OR CAST(sc.ThoiGianBatDau AS DATE) = @NgayChieu)
                  AND (@MaPhong IS NULL OR sc.MaPhong = @MaPhong)
                ORDER BY sc.ThoiGianBatDau ASC";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NgayChieu", ngayChieu.HasValue ? (object)ngayChieu.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong.HasValue ? (object)maPhong.Value : DBNull.Value);
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new SuatChieuDTO
                        {
                            MaSuat = (int)rd["MaSuat"],
                            MaPhim = (int)rd["MaPhim"],
                            TenPhim = rd["TenPhim"].ToString(),
                            MaPhong = (int)rd["MaPhong"],
                            TenPhong = rd["TenPhong"].ToString(),
                            TenRap = rd["TenRap"].ToString(),
                            ThoiGianBatDau = Convert.ToDateTime(rd["ThoiGianBatDau"]),
                            ThoiGianKetThuc = Convert.ToDateTime(rd["ThoiGianKetThuc"]),
                            GiaVeCoBan = Convert.ToDecimal(rd["GiaVeCoBan"]),
                            DinhDang = rd["DinhDang"].ToString(),
                            TrangThai = rd["TrangThai"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public bool KiemTraTrungLich(int maPhong, DateTime batDau, DateTime ketThuc, int? maSuatBoQua = null)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.SuatChieu
                WHERE MaPhong = @MaPhong
                  AND (@MaSuatBoQua IS NULL OR MaSuat <> @MaSuatBoQua)
                  AND ThoiGianBatDau < @KetThuc
                  AND ThoiGianKetThuc > @BatDau";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                cmd.Parameters.AddWithValue("@BatDau", batDau);
                cmd.Parameters.AddWithValue("@KetThuc", ketThuc);
                cmd.Parameters.AddWithValue("@MaSuatBoQua", maSuatBoQua.HasValue ? (object)maSuatBoQua.Value : DBNull.Value);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool DaCoGheBanHoacDatVe(int maSuat)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.GheSuatChieu
                WHERE MaSuat = @MaSuat AND TrangThai IN (N'Đã giữ', N'Đã bán')";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaSuat", maSuat);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Them(SuatChieuDTO sc)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlInsert = @"
                            INSERT INTO dbo.SuatChieu (MaPhim, MaPhong, ThoiGianBatDau, ThoiGianKetThuc, GiaVeCoBan, DinhDang, TrangThai)
                            VALUES (@MaPhim, @MaPhong, @BatDau, @KetThuc, @GiaVeCoBan, @DinhDang, @TrangThai);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int maSuatMoi;
                        using (var cmd = new SqlCommand(sqlInsert, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPhim", sc.MaPhim);
                            cmd.Parameters.AddWithValue("@MaPhong", sc.MaPhong);
                            cmd.Parameters.AddWithValue("@BatDau", sc.ThoiGianBatDau);
                            cmd.Parameters.AddWithValue("@KetThuc", sc.ThoiGianKetThuc);
                            cmd.Parameters.AddWithValue("@GiaVeCoBan", sc.GiaVeCoBan);
                            cmd.Parameters.AddWithValue("@DinhDang", sc.DinhDang);
                            cmd.Parameters.AddWithValue("@TrangThai", sc.TrangThai);
                            maSuatMoi = (int)cmd.ExecuteScalar();
                        }

                        // Tự động sinh GheSuatChieu cho suất mới
                        string sqlGhe = @"
                            INSERT INTO dbo.GheSuatChieu (MaSuat, MaGhe, TrangThai, GiaVe)
                            SELECT @MaSuat, g.MaGhe, N'Còn trống', @GiaVeCoBan + lg.PhuThu
                            FROM dbo.Ghe g
                            JOIN dbo.LoaiGhe lg ON lg.MaLoaiGhe = g.MaLoaiGhe
                            WHERE g.MaPhong = @MaPhong AND g.TrangThai = 1";

                        using (var cmdGhe = new SqlCommand(sqlGhe, conn, tran))
                        {
                            cmdGhe.Parameters.AddWithValue("@MaSuat", maSuatMoi);
                            cmdGhe.Parameters.AddWithValue("@GiaVeCoBan", sc.GiaVeCoBan);
                            cmdGhe.Parameters.AddWithValue("@MaPhong", sc.MaPhong);
                            cmdGhe.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool Sua(SuatChieuDTO sc)
        {
            string sql = @"
                UPDATE dbo.SuatChieu
                SET MaPhim = @MaPhim,
                    MaPhong = @MaPhong,
                    ThoiGianBatDau = @BatDau,
                    ThoiGianKetThuc = @KetThuc,
                    GiaVeCoBan = @GiaVeCoBan,
                    DinhDang = @DinhDang,
                    TrangThai = @TrangThai
                WHERE MaSuat = @MaSuat";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaSuat", sc.MaSuat);
                cmd.Parameters.AddWithValue("@MaPhim", sc.MaPhim);
                cmd.Parameters.AddWithValue("@MaPhong", sc.MaPhong);
                cmd.Parameters.AddWithValue("@BatDau", sc.ThoiGianBatDau);
                cmd.Parameters.AddWithValue("@KetThuc", sc.ThoiGianKetThuc);
                cmd.Parameters.AddWithValue("@GiaVeCoBan", sc.GiaVeCoBan);
                cmd.Parameters.AddWithValue("@DinhDang", sc.DinhDang);
                cmd.Parameters.AddWithValue("@TrangThai", sc.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(int maSuat)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd1 = new SqlCommand("DELETE FROM dbo.GheSuatChieu WHERE MaSuat = @MaSuat", conn, tran))
                        {
                            cmd1.Parameters.AddWithValue("@MaSuat", maSuat);
                            cmd1.ExecuteNonQuery();
                        }
                        int rows;
                        using (var cmd2 = new SqlCommand("DELETE FROM dbo.SuatChieu WHERE MaSuat = @MaSuat", conn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@MaSuat", maSuat);
                            rows = cmd2.ExecuteNonQuery();
                        }
                        tran.Commit();
                        return rows > 0;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}