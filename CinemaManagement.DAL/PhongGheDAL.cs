using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CinemaManagement.DAL.Entities;

namespace CinemaManagement.DAL
{
    // Tầng truy xuất dữ liệu (DAL) cho phân hệ Phòng chiếu & Ghế - sử dụng Entity Framework 6.
    // Không còn dùng ADO.NET / DbHelper.cs ở phân hệ này.
    public class PhongGheDAL
    {
        public DataTable GetAllRap()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaRap", typeof(int));
            dt.Columns.Add("TenRap", typeof(string));
            dt.Columns.Add("DiaChi", typeof(string));
            dt.Columns.Add("TrangThai", typeof(bool));

            using (var db = new CinemaEfContext())
            {
                var list = db.RapChieu.OrderBy(r => r.MaRap).ToList();
                foreach (var r in list)
                    dt.Rows.Add(r.MaRap, r.TenRap, r.DiaChi, r.TrangThai);
            }
            return dt;
        }

        public DataTable GetAllLoaiGhe()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaLoaiGhe", typeof(int));
            dt.Columns.Add("TenLoaiGhe", typeof(string));
            dt.Columns.Add("PhuThu", typeof(decimal));
            dt.Columns.Add("MoTa", typeof(string));

            using (var db = new CinemaEfContext())
            {
                var list = db.LoaiGhe.OrderBy(l => l.MaLoaiGhe).ToList();
                foreach (var l in list)
                    dt.Rows.Add(l.MaLoaiGhe, l.TenLoaiGhe, l.PhuThu, l.MoTa ?? "");
            }
            return dt;
        }

        public DataTable GetAllPhong()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaPhong", typeof(int));
            dt.Columns.Add("MaRap", typeof(int));
            dt.Columns.Add("TenRap", typeof(string));
            dt.Columns.Add("TenPhong", typeof(string));
            dt.Columns.Add("LoaiPhong", typeof(string));
            dt.Columns.Add("SoHang", typeof(int));
            dt.Columns.Add("SoCot", typeof(int));
            dt.Columns.Add("TongSoGhe", typeof(int));
            dt.Columns.Add("TrangThai", typeof(bool));
            dt.Columns.Add("TrangThaiHienThi", typeof(string));

            using (var db = new CinemaEfContext())
            {
                var query = (from p in db.PhongChieu
                             join r in db.RapChieu on p.MaRap equals r.MaRap
                             orderby p.MaRap, p.MaPhong
                             select new
                             {
                                 p.MaPhong,
                                 p.MaRap,
                                 r.TenRap,
                                 p.TenPhong,
                                 p.LoaiPhong,
                                 p.SoHang,
                                 p.SoCot,
                                 TongSoGhe = db.Ghe.Count(g => g.MaPhong == p.MaPhong),
                                 p.TrangThai
                             }).ToList();

                foreach (var item in query)
                {
                    dt.Rows.Add(
                        item.MaPhong,
                        item.MaRap,
                        item.TenRap,
                        item.TenPhong,
                        item.LoaiPhong,
                        item.SoHang,
                        item.SoCot,
                        item.TongSoGhe,
                        item.TrangThai,
                        item.TrangThai ? "Hoạt động" : "Bảo trì");
                }
            }
            return dt;
        }

        public DataTable GetGheByPhong(int maPhong)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaGhe", typeof(int));
            dt.Columns.Add("MaPhong", typeof(int));
            dt.Columns.Add("MaLoaiGhe", typeof(int));
            dt.Columns.Add("TenLoaiGhe", typeof(string));
            dt.Columns.Add("PhuThu", typeof(decimal));
            dt.Columns.Add("HangGhe", typeof(string));
            dt.Columns.Add("CotGhe", typeof(int));
            dt.Columns.Add("TenGhe", typeof(string));
            dt.Columns.Add("TrangThai", typeof(bool));
            dt.Columns.Add("TrangThaiHienThi", typeof(string));

            using (var db = new CinemaEfContext())
            {
                var query = (from g in db.Ghe
                             join lg in db.LoaiGhe on g.MaLoaiGhe equals lg.MaLoaiGhe
                             where g.MaPhong == maPhong
                             orderby g.HangGhe, g.CotGhe
                             select new
                             {
                                 g.MaGhe,
                                 g.MaPhong,
                                 g.MaLoaiGhe,
                                 lg.TenLoaiGhe,
                                 lg.PhuThu,
                                 g.HangGhe,
                                 g.CotGhe,
                                 g.TenGhe,
                                 g.TrangThai
                             }).ToList();

                foreach (var item in query)
                {
                    dt.Rows.Add(
                        item.MaGhe,
                        item.MaPhong,
                        item.MaLoaiGhe,
                        item.TenLoaiGhe,
                        item.PhuThu,
                        (item.HangGhe ?? "").Trim(),
                        item.CotGhe,
                        item.TenGhe,
                        item.TrangThai,
                        item.TrangThai ? "Hoạt động" : "Hỏng");
                }
            }
            return dt;
        }

        // Dữ liệu nguồn cho Report 3 (ReportPhongGhe.rdlc) theo luồng GUI -> BLL -> DAL (EF6)
        public DataTable GetBaoCaoPhongGhe()
        {
            DataTable dt = new DataTable("DataSetPhongGhe");
            dt.Columns.Add("TenRap", typeof(string));
            dt.Columns.Add("TenPhong", typeof(string));
            dt.Columns.Add("LoaiPhong", typeof(string));
            dt.Columns.Add("KichThuoc", typeof(string));
            dt.Columns.Add("TongSoGhe", typeof(int));
            dt.Columns.Add("SoGheThuong", typeof(int));
            dt.Columns.Add("SoGheVIP", typeof(int));
            dt.Columns.Add("SoGheDoi", typeof(int));
            dt.Columns.Add("SoGheHong", typeof(int));

            using (var db = new CinemaEfContext())
            {
                var phongs = (from p in db.PhongChieu
                              join r in db.RapChieu on p.MaRap equals r.MaRap
                              orderby r.TenRap, p.TenPhong
                              select new
                              {
                                  p.MaPhong,
                                  r.TenRap,
                                  p.TenPhong,
                                  p.LoaiPhong,
                                  p.SoHang,
                                  p.SoCot
                              }).ToList();

                var allGhe = (from g in db.Ghe
                              join lg in db.LoaiGhe on g.MaLoaiGhe equals lg.MaLoaiGhe
                              select new
                              {
                                  g.MaPhong,
                                  g.TrangThai,
                                  lg.TenLoaiGhe
                              }).ToList();

                foreach (var p in phongs)
                {
                    var ghePhong = allGhe.Where(x => x.MaPhong == p.MaPhong).ToList();
                    int tong = ghePhong.Count;
                    int hong = ghePhong.Count(x => !x.TrangThai);
                    int vip = ghePhong.Count(x => x.TrangThai && (x.TenLoaiGhe ?? "").ToLower().Contains("vip"));
                    int doi = ghePhong.Count(x => x.TrangThai && (x.TenLoaiGhe ?? "").ToLower().Contains("đôi"));
                    int thuong = tong - hong - vip - doi;

                    dt.Rows.Add(
                        p.TenRap,
                        p.TenPhong,
                        p.LoaiPhong,
                        string.Format("{0}×{1}", p.SoHang, p.SoCot),
                        tong,
                        thuong,
                        vip,
                        doi,
                        hong);
                }
            }
            return dt;
        }

        public bool ExistsTenPhong(int maRap, string tenPhong, int excludeMaPhong)
        {
            using (var db = new CinemaEfContext())
            {
                return db.PhongChieu.Any(p =>
                    p.MaRap == maRap &&
                    p.TenPhong == tenPhong &&
                    p.MaPhong != excludeMaPhong);
            }
        }

        public bool HasSuatChieu(int maPhong)
        {
            using (var db = new CinemaEfContext())
            {
                return db.SuatChieu.Any(s => s.MaPhong == maPhong);
            }
        }

        public bool HasGheSuatChieu(int maPhong)
        {
            using (var db = new CinemaEfContext())
            {
                return (from gs in db.GheSuatChieu
                        join g in db.Ghe on gs.MaGhe equals g.MaGhe
                        where g.MaPhong == maPhong
                        select gs.MaGheSuat).Any();
            }
        }

        public int AddPhongAndSeats(int maRap, string tenPhong, string loaiPhong,
                                    int soHang, int soCot, bool trangThai)
        {
            using (var db = new CinemaEfContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var phong = new PhongChieuEntity
                    {
                        MaRap = maRap,
                        TenPhong = tenPhong,
                        LoaiPhong = loaiPhong,
                        SoHang = soHang,
                        SoCot = soCot,
                        TrangThai = trangThai
                    };
                    db.PhongChieu.Add(phong);
                    db.SaveChanges();

                    InsertSeatsInternal(db, phong.MaPhong, soHang, soCot);
                    db.SaveChanges();

                    tran.Commit();
                    return phong.MaPhong;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public void UpdatePhong(int maPhong, int maRap, string tenPhong, string loaiPhong,
                                int soHang, int soCot, bool trangThai, bool sinhLaiGhe)
        {
            using (var db = new CinemaEfContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var phong = db.PhongChieu.Find(maPhong);
                    if (phong == null)
                        throw new InvalidOperationException("Không tìm thấy phòng chiếu cần cập nhật.");

                    phong.MaRap = maRap;
                    phong.TenPhong = tenPhong;
                    phong.LoaiPhong = loaiPhong;
                    phong.TrangThai = trangThai;

                    if (sinhLaiGhe)
                    {
                        phong.SoHang = soHang;
                        phong.SoCot = soCot;
                        db.SaveChanges();

                        var gheCu = db.Ghe.Where(g => g.MaPhong == maPhong).ToList();
                        db.Ghe.RemoveRange(gheCu);
                        db.SaveChanges();

                        InsertSeatsInternal(db, maPhong, soHang, soCot);
                    }

                    db.SaveChanges();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public void DeletePhong(int maPhong)
        {
            using (var db = new CinemaEfContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var gheCu = db.Ghe.Where(g => g.MaPhong == maPhong).ToList();
                    db.Ghe.RemoveRange(gheCu);
                    db.SaveChanges();

                    var phong = db.PhongChieu.Find(maPhong);
                    if (phong != null)
                    {
                        db.PhongChieu.Remove(phong);
                        db.SaveChanges();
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

        private void InsertSeatsInternal(CinemaEfContext db, int maPhong, int soHang, int soCot)
        {
            var loaiGhes = db.LoaiGhe.OrderBy(x => x.MaLoaiGhe).ToList();
            int idThuong = TimMaLoaiGhe(loaiGhes, "thường", 1);
            int idVip = TimMaLoaiGhe(loaiGhes, "vip", idThuong);
            int idDoi = TimMaLoaiGhe(loaiGhes, "đôi", idVip);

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

                for (int c = 1; c <= soCot; c++)
                {
                    db.Ghe.Add(new GheEntity
                    {
                        MaPhong = maPhong,
                        MaLoaiGhe = maLoai,
                        HangGhe = hang,
                        CotGhe = c,
                        TrangThai = true
                    });
                }
            }
        }

        private int TimMaLoaiGhe(List<LoaiGheEntity> list, string tuKhoa, int macDinh)
        {
            if (list == null || list.Count == 0) return macDinh;
            var found = list.FirstOrDefault(x => (x.TenLoaiGhe ?? "").ToLower().Contains(tuKhoa));
            return found != null ? found.MaLoaiGhe : list[0].MaLoaiGhe;
        }

        public void UpdateGhe(int maGhe, int maLoaiGhe, bool trangThai)
        {
            using (var db = new CinemaEfContext())
            {
                var ghe = db.Ghe.Find(maGhe);
                if (ghe == null)
                    throw new InvalidOperationException("Không tìm thấy ghế cần cập nhật.");

                ghe.MaLoaiGhe = maLoaiGhe;
                ghe.TrangThai = trangThai;
                db.SaveChanges();
            }
        }

        public DataTable GetDashboardSummary()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("TongDoanhThu", typeof(decimal));
            dt.Columns.Add("VeDaPhatHanh", typeof(int));
            dt.Columns.Add("PhimDangChieu", typeof(int));
            dt.Columns.Add("TongSoPhong", typeof(int));
            dt.Columns.Add("TongSoGheHoatDong", typeof(int));

            using (var db = new CinemaEfContext())
            {
                decimal tongDoanhThu = db.ThanhToan
                    .Where(t => t.TrangThai == "Thành công")
                    .Sum(t => (decimal?)t.SoTien) ?? 0m;
                int veDaPhatHanh = db.Ve.Count(v => v.TrangThai == "Đã phát hành");
                int phimDangChieu = db.Phim.Count(p => p.TrangThai == "Đang chiếu");
                int tongSoPhong = db.PhongChieu.Count(p => p.TrangThai);
                int tongSoGheHoatDong = db.Ghe.Count(g => g.TrangThai);

                dt.Rows.Add(tongDoanhThu, veDaPhatHanh, phimDangChieu, tongSoPhong, tongSoGheHoatDong);
            }
            return dt;
        }
    }
}
