using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Cinema3.DTO;

namespace Cinema3.DAL
{
    public static class PhongGheDAL
    {
        public static List<RapChieuDTO> GetAllRap()
        {
            string sql = @"SELECT MaRap, TenRap, DiaChi, TrangThai
                           FROM dbo.RapChieu
                           ORDER BY MaRap";
            DataTable dt = DbHelper.Query(sql);
            List<RapChieuDTO> list = new List<RapChieuDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new RapChieuDTO
                {
                    MaRap = Convert.ToInt32(row["MaRap"]),
                    TenRap = row["TenRap"].ToString(),
                    DiaChi = row["DiaChi"].ToString(),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                });
            }
            return list;
        }

        public static List<LoaiGheDTO> GetAllLoaiGhe()
        {
            string sql = @"SELECT MaLoaiGhe, TenLoaiGhe, PhuThu, MoTa
                           FROM dbo.LoaiGhe
                           ORDER BY MaLoaiGhe";
            DataTable dt = DbHelper.Query(sql);
            List<LoaiGheDTO> list = new List<LoaiGheDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoaiGheDTO
                {
                    MaLoaiGhe = Convert.ToInt32(row["MaLoaiGhe"]),
                    TenLoaiGhe = row["TenLoaiGhe"].ToString(),
                    PhuThu = Convert.ToDecimal(row["PhuThu"]),
                    MoTa = row["MoTa"] == DBNull.Value ? "" : row["MoTa"].ToString()
                });
            }
            return list;
        }

        public static List<PhongChieuDTO> GetAllPhong()
        {
            string sql = @"SELECT p.MaPhong, p.MaRap, r.TenRap, p.TenPhong, p.LoaiPhong,
                                  p.SoHang, p.SoCot, p.TrangThai,
                                  (SELECT COUNT(*) FROM dbo.Ghe g WHERE g.MaPhong = p.MaPhong) AS TongSoGhe
                           FROM dbo.PhongChieu p
                           JOIN dbo.RapChieu r ON r.MaRap = p.MaRap
                           ORDER BY p.MaRap, p.MaPhong";
            DataTable dt = DbHelper.Query(sql);
            List<PhongChieuDTO> list = new List<PhongChieuDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new PhongChieuDTO
                {
                    MaPhong = Convert.ToInt32(row["MaPhong"]),
                    MaRap = Convert.ToInt32(row["MaRap"]),
                    TenRap = row["TenRap"].ToString(),
                    TenPhong = row["TenPhong"].ToString(),
                    LoaiPhong = row["LoaiPhong"].ToString(),
                    SoHang = Convert.ToInt32(row["SoHang"]),
                    SoCot = Convert.ToInt32(row["SoCot"]),
                    TongSoGhe = Convert.ToInt32(row["TongSoGhe"]),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                });
            }
            return list;
        }

        public static List<GheDTO> GetGheByPhong(int maPhong)
        {
            string sql = @"SELECT g.MaGhe, g.MaPhong, g.MaLoaiGhe, lg.TenLoaiGhe, lg.PhuThu,
                                  g.HangGhe, g.CotGhe, g.TenGhe, g.TrangThai
                           FROM dbo.Ghe g
                           JOIN dbo.LoaiGhe lg ON lg.MaLoaiGhe = g.MaLoaiGhe
                           WHERE g.MaPhong = @MaPhong
                           ORDER BY g.HangGhe, g.CotGhe";
            DataTable dt = DbHelper.Query(sql, new SqlParameter("@MaPhong", maPhong));
            List<GheDTO> list = new List<GheDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new GheDTO
                {
                    MaGhe = Convert.ToInt32(row["MaGhe"]),
                    MaPhong = Convert.ToInt32(row["MaPhong"]),
                    MaLoaiGhe = Convert.ToInt32(row["MaLoaiGhe"]),
                    TenLoaiGhe = row["TenLoaiGhe"].ToString(),
                    PhuThu = Convert.ToDecimal(row["PhuThu"]),
                    HangGhe = row["HangGhe"].ToString().Trim(),
                    CotGhe = Convert.ToInt32(row["CotGhe"]),
                    TenGhe = row["TenGhe"].ToString(),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                });
            }
            return list;
        }

        public static bool ExistsTenPhong(int maRap, string tenPhong, int excludeMaPhong)
        {
            string sql = @"SELECT COUNT(*)
                           FROM dbo.PhongChieu
                           WHERE MaRap = @MaRap AND TenPhong = @TenPhong AND MaPhong <> @ExcludeMaPhong";
            object result = DbHelper.Scalar(sql,
                new SqlParameter("@MaRap", maRap),
                new SqlParameter("@TenPhong", tenPhong),
                new SqlParameter("@ExcludeMaPhong", excludeMaPhong));
            return Convert.ToInt32(result) > 0;
        }

        public static bool HasSuatChieu(int maPhong)
        {
            object result = DbHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.SuatChieu WHERE MaPhong = @MaPhong",
                new SqlParameter("@MaPhong", maPhong));
            return Convert.ToInt32(result) > 0;
        }

        public static bool HasGheSuatChieu(int maPhong)
        {
            string sql = @"SELECT COUNT(*)
                           FROM dbo.GheSuatChieu gs
                           JOIN dbo.Ghe g ON g.MaGhe = gs.MaGhe
                           WHERE g.MaPhong = @MaPhong";
            object result = DbHelper.Scalar(sql, new SqlParameter("@MaPhong", maPhong));
            return Convert.ToInt32(result) > 0;
        }

        public static int AddPhongAndSeats(PhongChieuDTO p)
        {
            List<LoaiGheDTO> loaiGhes = GetAllLoaiGhe();
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlPhong = @"INSERT INTO dbo.PhongChieu (MaRap, TenPhong, LoaiPhong, SoHang, SoCot, TrangThai)
                                            OUTPUT INSERTED.MaPhong
                                            VALUES (@MaRap, @TenPhong, @LoaiPhong, @SoHang, @SoCot, @TrangThai)";
                        int maPhongMoi;
                        using (SqlCommand cmd = new SqlCommand(sqlPhong, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaRap", p.MaRap);
                            cmd.Parameters.AddWithValue("@TenPhong", p.TenPhong);
                            cmd.Parameters.AddWithValue("@LoaiPhong", p.LoaiPhong);
                            cmd.Parameters.AddWithValue("@SoHang", p.SoHang);
                            cmd.Parameters.AddWithValue("@SoCot", p.SoCot);
                            cmd.Parameters.AddWithValue("@TrangThai", p.TrangThai);
                            maPhongMoi = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        InsertSeatsInternal(conn, tran, maPhongMoi, p.SoHang, p.SoCot, loaiGhes);
                        tran.Commit();
                        return maPhongMoi;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void UpdatePhong(PhongChieuDTO p, bool sinhLaiGhe)
        {
            List<LoaiGheDTO> loaiGhes = sinhLaiGhe ? GetAllLoaiGhe() : null;
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sql = sinhLaiGhe
                            ? @"UPDATE dbo.PhongChieu
                                SET MaRap = @MaRap, TenPhong = @TenPhong, LoaiPhong = @LoaiPhong,
                                    SoHang = @SoHang, SoCot = @SoCot, TrangThai = @TrangThai
                                WHERE MaPhong = @MaPhong"
                            : @"UPDATE dbo.PhongChieu
                                SET MaRap = @MaRap, TenPhong = @TenPhong, LoaiPhong = @LoaiPhong,
                                    TrangThai = @TrangThai
                                WHERE MaPhong = @MaPhong";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPhong", p.MaPhong);
                            cmd.Parameters.AddWithValue("@MaRap", p.MaRap);
                            cmd.Parameters.AddWithValue("@TenPhong", p.TenPhong);
                            cmd.Parameters.AddWithValue("@LoaiPhong", p.LoaiPhong);
                            cmd.Parameters.AddWithValue("@TrangThai", p.TrangThai);
                            if (sinhLaiGhe)
                            {
                                cmd.Parameters.AddWithValue("@SoHang", p.SoHang);
                                cmd.Parameters.AddWithValue("@SoCot", p.SoCot);
                            }
                            cmd.ExecuteNonQuery();
                        }

                        if (sinhLaiGhe)
                        {
                            using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Ghe WHERE MaPhong = @MaPhong", conn, tran))
                            {
                                cmdDel.Parameters.AddWithValue("@MaPhong", p.MaPhong);
                                cmdDel.ExecuteNonQuery();
                            }
                            InsertSeatsInternal(conn, tran, p.MaPhong, p.SoHang, p.SoCot, loaiGhes);
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void DeletePhong(int maPhong)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdGhe = new SqlCommand("DELETE FROM dbo.Ghe WHERE MaPhong = @MaPhong", conn, tran))
                        {
                            cmdGhe.Parameters.AddWithValue("@MaPhong", maPhong);
                            cmdGhe.ExecuteNonQuery();
                        }
                        using (SqlCommand cmdPhong = new SqlCommand("DELETE FROM dbo.PhongChieu WHERE MaPhong = @MaPhong", conn, tran))
                        {
                            cmdPhong.Parameters.AddWithValue("@MaPhong", maPhong);
                            cmdPhong.ExecuteNonQuery();
                        }
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void InsertSeatsInternal(SqlConnection conn, SqlTransaction tran, int maPhong, int soHang, int soCot, List<LoaiGheDTO> loaiGhes)
        {
            int idThuong = TimMaLoaiGhe(loaiGhes, "thường", 1);
            int idVip = TimMaLoaiGhe(loaiGhes, "vip", idThuong);
            int idDoi = TimMaLoaiGhe(loaiGhes, "đôi", idVip);

            string sqlInsert = @"INSERT INTO dbo.Ghe (MaPhong, MaLoaiGhe, HangGhe, CotGhe, TrangThai)
                                 VALUES (@MaPhong, @MaLoaiGhe, @HangGhe, @CotGhe, 1)";
            using (SqlCommand cmd = new SqlCommand(sqlInsert, conn, tran))
            {
                SqlParameter pPhong = cmd.Parameters.Add("@MaPhong", SqlDbType.Int);
                SqlParameter pLoai = cmd.Parameters.Add("@MaLoaiGhe", SqlDbType.Int);
                SqlParameter pHang = cmd.Parameters.Add("@HangGhe", SqlDbType.Char, 1);
                SqlParameter pCot = cmd.Parameters.Add("@CotGhe", SqlDbType.Int);

                pPhong.Value = maPhong;

                for (int r = 0; r < soHang; r++)
                {
                    string hang = ((char)('A' + r)).ToString();
                    int maLoai = idThuong;
                    if (soHang >= 5 && r == soHang - 1)
                        maLoai = idDoi;
                    else if (soHang == 4 && r == soHang - 1)
                        maLoai = idVip;
                    else if (soHang >= 5 && r >= soHang - 3)
                        maLoai = idVip;

                    pLoai.Value = maLoai;
                    pHang.Value = hang;

                    for (int c = 1; c <= soCot; c++)
                    {
                        pCot.Value = c;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static int TimMaLoaiGhe(List<LoaiGheDTO> list, string tuKhoa, int macDinh)
        {
            if (list == null || list.Count == 0) return macDinh;
            LoaiGheDTO found = list.FirstOrDefault(x => x.TenLoaiGhe.ToLower().Contains(tuKhoa));
            return found != null ? found.MaLoaiGhe : list[0].MaLoaiGhe;
        }

        public static void UpdateGhe(int maGhe, int maLoaiGhe, bool trangThai)
        {
            string sql = @"UPDATE dbo.Ghe
                           SET MaLoaiGhe = @MaLoaiGhe, TrangThai = @TrangThai
                           WHERE MaGhe = @MaGhe";
            DbHelper.Execute(sql,
                new SqlParameter("@MaGhe", maGhe),
                new SqlParameter("@MaLoaiGhe", maLoaiGhe),
                new SqlParameter("@TrangThai", trangThai));
        }

        public static DashboardSummaryDTO GetDashboardSummary()
        {
            string sql = @"SELECT
                               ISNULL((SELECT SUM(SoTien) FROM dbo.ThanhToan WHERE TrangThai = N'Thành công'), 0) AS TongDoanhThu,
                               ISNULL((SELECT COUNT(*) FROM dbo.Ve WHERE TrangThai = N'Đã phát hành'), 0) AS VeDaPhatHanh,
                               ISNULL((SELECT COUNT(*) FROM dbo.Phim WHERE TrangThai = N'Đang chiếu'), 0) AS PhimDangChieu,
                               ISNULL((SELECT COUNT(*) FROM dbo.PhongChieu WHERE TrangThai = 1), 0) AS TongSoPhong,
                               ISNULL((SELECT COUNT(*) FROM dbo.Ghe WHERE TrangThai = 1), 0) AS TongSoGheHoatDong";
            DataTable dt = DbHelper.Query(sql);
            DataRow row = dt.Rows[0];
            return new DashboardSummaryDTO
            {
                TongDoanhThu = Convert.ToDecimal(row["TongDoanhThu"]),
                VeDaPhatHanh = Convert.ToInt32(row["VeDaPhatHanh"]),
                PhimDangChieu = Convert.ToInt32(row["PhimDangChieu"]),
                TongSoPhong = Convert.ToInt32(row["TongSoPhong"]),
                TongSoGheHoatDong = Convert.ToInt32(row["TongSoGheHoatDong"])
            };
        }
    }
}