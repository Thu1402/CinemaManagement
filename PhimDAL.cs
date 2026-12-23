using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Cinema.DTO;

namespace Cinema.DAL
{
    public class PhimDAL
    {
        public List<PhimDTO> LayTatCa(string tuKhoa = "", string theLoai = "")
        {
            var list = new List<PhimDTO>();
            string sql = @"
                SELECT MaPhim, TenPhim, TheLoai, ThoiLuong, NgayKhoiChieu,
                       NgayKetThuc, DoTuoi, DaoDien, MoTa, TrangThai
                FROM dbo.Phim
                WHERE (@TuKhoa = N'' OR TenPhim LIKE N'%' + @TuKhoa + N'%' OR DaoDien LIKE N'%' + @TuKhoa + N'%')
                  AND (@TheLoai = N'' OR TheLoai LIKE N'%' + @TheLoai + N'%')
                ORDER BY MaPhim DESC";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
                cmd.Parameters.AddWithValue("@TheLoai", theLoai ?? "");
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new PhimDTO
                        {
                            MaPhim = (int)rd["MaPhim"],
                            TenPhim = rd["TenPhim"].ToString(),
                            TheLoai = rd["TheLoai"].ToString(),
                            ThoiLuong = (int)rd["ThoiLuong"],
                            NgayKhoiChieu = rd["NgayKhoiChieu"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NgayKhoiChieu"]),
                            NgayKetThuc = rd["NgayKetThuc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NgayKetThuc"]),
                            DoTuoi = rd["DoTuoi"] == DBNull.Value ? "" : rd["DoTuoi"].ToString(),
                            DaoDien = rd["DaoDien"] == DBNull.Value ? "" : rd["DaoDien"].ToString(),
                            MoTa = rd["MoTa"] == DBNull.Value ? "" : rd["MoTa"].ToString(),
                            TrangThai = rd["TrangThai"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public int LayThoiLuong(int maPhim)
        {
            string sql = "SELECT ThoiLuong FROM dbo.Phim WHERE MaPhim = @MaPhim";
            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaPhim", maPhim);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result == null ? 0 : Convert.ToInt32(result);
            }
        }

        public bool Them(PhimDTO p)
        {
            string sql = @"
                INSERT INTO dbo.Phim (TenPhim, TheLoai, ThoiLuong, NgayKhoiChieu, NgayKetThuc, DoTuoi, DaoDien, MoTa, TrangThai)
                VALUES (@TenPhim, @TheLoai, @ThoiLuong, @NgayKhoiChieu, @NgayKetThuc, @DoTuoi, @DaoDien, @MoTa, @TrangThai)";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                GanThamSoPhim(cmd, p);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(PhimDTO p)
        {
            string sql = @"
                UPDATE dbo.Phim
                SET TenPhim = @TenPhim,
                    TheLoai = @TheLoai,
                    ThoiLuong = @ThoiLuong,
                    NgayKhoiChieu = @NgayKhoiChieu,
                    NgayKetThuc = @NgayKetThuc,
                    DoTuoi = @DoTuoi,
                    DaoDien = @DaoDien,
                    MoTa = @MoTa,
                    TrangThai = @TrangThai
                WHERE MaPhim = @MaPhim";

            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaPhim", p.MaPhim);
                GanThamSoPhim(cmd, p);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DaCoSuatChieu(int maPhim)
        {
            string sql = "SELECT COUNT(1) FROM dbo.SuatChieu WHERE MaPhim = @MaPhim";
            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaPhim", maPhim);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Xoa(int maPhim)
        {
            string sql = "DELETE FROM dbo.Phim WHERE MaPhim = @MaPhim";
            using (var conn = DbConnectionHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaPhim", maPhim);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void GanThamSoPhim(SqlCommand cmd, PhimDTO p)
        {
            cmd.Parameters.AddWithValue("@TenPhim", p.TenPhim);
            cmd.Parameters.AddWithValue("@TheLoai", p.TheLoai);
            cmd.Parameters.AddWithValue("@ThoiLuong", p.ThoiLuong);
            cmd.Parameters.AddWithValue("@NgayKhoiChieu", (object)p.NgayKhoiChieu ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NgayKetThuc", (object)p.NgayKetThuc ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DoTuoi", string.IsNullOrWhiteSpace(p.DoTuoi) ? (object)DBNull.Value : p.DoTuoi);
            cmd.Parameters.AddWithValue("@DaoDien", string.IsNullOrWhiteSpace(p.DaoDien) ? (object)DBNull.Value : p.DaoDien);
            cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(p.MoTa) ? (object)DBNull.Value : p.MoTa);
            cmd.Parameters.AddWithValue("@TrangThai", p.TrangThai);
        }
    }
}