using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using CinemaManagement.DTO;

namespace CinemaManagement.DAL
{
    // ===== Entity Framework 6: NhanVien, PhongChieu, Ghe, SuatChieu =====
    public class CinemaContext : DbContext
    {
        static CinemaContext() { Database.SetInitializer<CinemaContext>(null); } // không đổi DB
        public CinemaContext() : base("name=CinemaDB") { }

        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<PhongChieu> PhongChieus { get; set; }
        public DbSet<Ghe> Ghes { get; set; }
        public DbSet<SuatChieu> SuatChieus { get; set; }

        protected override void OnModelCreating(DbModelBuilder m)
        {
            m.Properties<DateTime>().Configure(c => c.HasColumnType("datetime2"));
            m.Entity<NhanVien>().ToTable("NhanVien").HasKey(x => x.MaNV);
            m.Entity<PhongChieu>().ToTable("PhongChieu").HasKey(x => x.MaPhong);
            m.Entity<Ghe>().ToTable("Ghe").HasKey(x => x.MaGhe);
            m.Entity<Ghe>().Property(x => x.TenGhe)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);
            m.Entity<SuatChieu>().ToTable("SuatChieu").HasKey(x => x.MaSuat);
        }
    }

    public class NhanVienDAL
    {
        public List<NhanVien> DanhSach()
        {
            using (var db = new CinemaContext()) return db.NhanViens.ToList();
        }

        public NhanVien DangNhap(string ten, string matKhau)
        {
            using (var db = new CinemaContext())
                return db.NhanViens.FirstOrDefault(x =>
                    x.TenDangNhap == ten && x.MatKhau == matKhau && x.TrangThai);
        }

        public void Luu(NhanVien nv)
        {
            using (var db = new CinemaContext())
            {
                db.Entry(nv).State = nv.MaNV == 0 ? EntityState.Added : EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void KhoaTaiKhoan(int ma)   // không xóa vì hóa đơn còn tham chiếu
        {
            using (var db = new CinemaContext())
            {
                db.NhanViens.Find(ma).TrangThai = false;
                db.SaveChanges();
            }
        }
    }

    public class PhongDAL
    {
        public List<PhongChieu> DanhSach()
        {
            using (var db = new CinemaContext()) return db.PhongChieus.ToList();
        }

        public List<Ghe> GheCuaPhong(int maPhong)
        {
            using (var db = new CinemaContext())
                return db.Ghes.Where(x => x.MaPhong == maPhong)
                         .OrderBy(x => x.HangGhe).ThenBy(x => x.CotGhe).ToList();
        }

        public void ThemPhong(PhongChieu p)   // tự tạo ghế thường
        {
            using (var db = new CinemaContext())
            using (var tran = db.Database.BeginTransaction())
            {
                db.PhongChieus.Add(p);
                db.SaveChanges();
                for (int h = 0; h < p.SoHang; h++)
                    for (int c = 1; c <= p.SoCot; c++)
                        db.Ghes.Add(new Ghe { MaPhong = p.MaPhong, MaLoaiGhe = 1,
                            HangGhe = ((char)('A' + h)).ToString(), CotGhe = c });
                db.SaveChanges();
                tran.Commit();
            }
        }
    }

    public class SuatChieuDAL
    {
        public bool TrungLich(int maPhong, DateTime tu, DateTime den)
        {
            using (var db = new CinemaContext())
                return db.SuatChieus.Any(x => x.MaPhong == maPhong && x.TrangThai != "Đã hủy"
                    && x.ThoiGianBatDau < den && x.ThoiGianKetThuc > tu);
        }

        public void Them(SuatChieu s)   // tạo luôn ghế của suất chiếu
        {
            using (var db = new CinemaContext())
            using (var tran = db.Database.BeginTransaction())
            {
                db.SuatChieus.Add(s);
                db.SaveChanges();
                db.Database.ExecuteSqlCommand(
                    @"INSERT GheSuatChieu(MaSuat, MaGhe, GiaVe)
                      SELECT @p0, g.MaGhe, @p1 + l.PhuThu
                      FROM Ghe g JOIN LoaiGhe l ON l.MaLoaiGhe = g.MaLoaiGhe
                      WHERE g.MaPhong = @p2 AND g.TrangThai = 1",
                    s.MaSuat, s.GiaVeCoBan, s.MaPhong);
                tran.Commit();
            }
        }
    }
}
