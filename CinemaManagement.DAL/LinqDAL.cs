using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Linq;
using CinemaManagement.DTO;

namespace CinemaManagement.DAL
{
    // ===== LINQ to SQL: Phim, KhachHang =====
    [Table(Name = "dbo.Phim")]
    class PhimL
    {
        [Column(IsPrimaryKey = true, IsDbGenerated = true)] public int MaPhim;
        [Column] public string TenPhim;
        [Column] public string TheLoai;
        [Column] public int ThoiLuong;
        [Column] public DateTime? NgayKhoiChieu;
        [Column] public DateTime? NgayKetThuc;
        [Column] public string DoTuoi;
        [Column] public string DaoDien;
        [Column] public string MoTa;
        [Column] public string TrangThai;
    }

    [Table(Name = "dbo.KhachHang")]
    class KhachHangL
    {
        [Column(IsPrimaryKey = true, IsDbGenerated = true)] public int MaKH;
        [Column] public string HoTen;
        [Column] public DateTime? NgaySinh;
        [Column] public string GioiTinh;
        [Column] public string SoDienThoai;
        [Column] public string Email;
        [Column] public string DiaChi;
        [Column] public int? MaHang;
        [Column] public int DiemTichLuy;
        [Column] public DateTime NgayDangKy;
    }

    public class PhimDAL
    {
        public List<Phim> TimKiem(string tuKhoa = "")
        {
            using (var db = new DataContext(DbHelper.ChuoiKetNoi))
                return db.GetTable<PhimL>()
                    .Where(x => x.TenPhim.Contains(tuKhoa) || x.TheLoai.Contains(tuKhoa))
                    .Select(x => new Phim
                    {
                        MaPhim = x.MaPhim,
                        TenPhim = x.TenPhim,
                        TheLoai = x.TheLoai,
                        ThoiLuong = x.ThoiLuong,
                        NgayKhoiChieu = x.NgayKhoiChieu,
                        NgayKetThuc = x.NgayKetThuc,
                        DoTuoi = x.DoTuoi,
                        DaoDien = x.DaoDien,
                        MoTa = x.MoTa,
                        TrangThai = x.TrangThai
                    })
                    .ToList();
        }

        public void Luu(Phim p)
        {
            using (var db = new DataContext(DbHelper.ChuoiKetNoi))
            {
                var bang = db.GetTable<PhimL>();
                var x = p.MaPhim == 0 ? new PhimL() : bang.Single(i => i.MaPhim == p.MaPhim);
                x.TenPhim = p.TenPhim; x.TheLoai = p.TheLoai; x.ThoiLuong = p.ThoiLuong;
                x.NgayKhoiChieu = p.NgayKhoiChieu; x.NgayKetThuc = p.NgayKetThuc;
                x.DoTuoi = p.DoTuoi; x.DaoDien = p.DaoDien; x.MoTa = p.MoTa;
                x.TrangThai = p.TrangThai;
                if (p.MaPhim == 0) bang.InsertOnSubmit(x);
                db.SubmitChanges();
            }
        }

        public void Xoa(int ma)
        {
            using (var db = new DataContext(DbHelper.ChuoiKetNoi))
            {
                var bang = db.GetTable<PhimL>();
                bang.DeleteOnSubmit(bang.Single(i => i.MaPhim == ma));
                db.SubmitChanges();
            }
        }
    }

    public class KhachHangDAL
    {
        public List<KhachHang> TimKiem(string tuKhoa = "")
        {
            using (var db = new DataContext(DbHelper.ChuoiKetNoi))
                return db.GetTable<KhachHangL>()
                    .Where(x => x.HoTen.Contains(tuKhoa) || x.SoDienThoai.Contains(tuKhoa))
                    .Select(x => new KhachHang
                    {
                        MaKH = x.MaKH,
                        HoTen = x.HoTen,
                        NgaySinh = x.NgaySinh,
                        GioiTinh = x.GioiTinh,
                        SoDienThoai = x.SoDienThoai,
                        Email = x.Email,
                        DiaChi = x.DiaChi,
                        MaHang = x.MaHang,
                        DiemTichLuy = x.DiemTichLuy,
                        NgayDangKy = x.NgayDangKy
                    })
                    .ToList();
        }

        public void Luu(KhachHang k)
        {
            using (var db = new DataContext(DbHelper.ChuoiKetNoi))
            {
                var bang = db.GetTable<KhachHangL>();
                var x = k.MaKH == 0
                    ? new KhachHangL { NgayDangKy = DateTime.Today, MaHang = 1, DiemTichLuy = 0 }
                    : bang.Single(i => i.MaKH == k.MaKH);
                x.HoTen = k.HoTen; x.NgaySinh = k.NgaySinh; x.GioiTinh = k.GioiTinh;
                x.SoDienThoai = k.SoDienThoai; x.Email = k.Email; x.DiaChi = k.DiaChi;
                if (k.MaKH == 0) bang.InsertOnSubmit(x);
                db.SubmitChanges();
            }
        }

        public void Xoa(int ma)
        {
            using (var db = new DataContext(DbHelper.ChuoiKetNoi))
            {
                var bang = db.GetTable<KhachHangL>();
                bang.DeleteOnSubmit(bang.Single(i => i.MaKH == ma));
                db.SubmitChanges();
            }
        }
    }
}
