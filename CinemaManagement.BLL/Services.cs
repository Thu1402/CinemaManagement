using System;
using System.Collections.Generic;
using System.Data;
using CinemaManagement.DAL;
using CinemaManagement.DTO;

namespace CinemaManagement.BLL
{
    static class KiemTra
    {
        public static void Dung(bool dieuKien, string loi)
        {
            if (!dieuKien) throw new ArgumentException(loi);
        }
    }

    public static class PhienDangNhap
    {
        public static NhanVien NhanVien { get; internal set; }
        public static bool LaQuanLy => NhanVien?.VaiTro == "Quản lý";
    }

    public class NhanVienBLL
    {
        readonly NhanVienDAL dal = new NhanVienDAL();

        public bool DangNhap(string ten, string matKhau)
        {
            KiemTra.Dung(!string.IsNullOrWhiteSpace(ten) && !string.IsNullOrEmpty(matKhau),
                "Nhập tên đăng nhập và mật khẩu.");
            PhienDangNhap.NhanVien = dal.DangNhap(ten.Trim(), matKhau);
            return PhienDangNhap.NhanVien != null;
        }

        public List<NhanVien> DanhSach() => dal.DanhSach();

        public void Luu(NhanVien nv)
        {
            KiemTra.Dung(PhienDangNhap.LaQuanLy, "Chỉ quản lý được sửa nhân viên.");
            KiemTra.Dung(!string.IsNullOrWhiteSpace(nv.HoTen), "Thiếu họ tên.");
            KiemTra.Dung(!string.IsNullOrWhiteSpace(nv.TenDangNhap), "Thiếu tên đăng nhập.");
            KiemTra.Dung(nv.Luong >= 0, "Lương không hợp lệ.");
            dal.Luu(nv);
        }

        public void KhoaTaiKhoan(int ma)
        {
            KiemTra.Dung(PhienDangNhap.LaQuanLy, "Chỉ quản lý được khóa tài khoản.");
            KiemTra.Dung(ma != PhienDangNhap.NhanVien.MaNV, "Không thể tự khóa mình.");
            dal.KhoaTaiKhoan(ma);
        }
    }

    public class PhimBLL
    {
        readonly PhimDAL dal = new PhimDAL();
        public List<Phim> TimKiem(string tuKhoa = "") => dal.TimKiem(tuKhoa ?? "");
        public void Xoa(int ma) => dal.Xoa(ma);   // lỗi nếu phim đã có suất chiếu
        public void Luu(Phim p)
        {
            KiemTra.Dung(!string.IsNullOrWhiteSpace(p.TenPhim), "Thiếu tên phim.");
            KiemTra.Dung(!string.IsNullOrWhiteSpace(p.TheLoai), "Thiếu thể loại.");
            KiemTra.Dung(p.ThoiLuong > 0, "Thời lượng phải lớn hơn 0.");
            dal.Luu(p);
        }
    }

    public class KhachHangBLL
    {
        readonly KhachHangDAL dal = new KhachHangDAL();
        public List<KhachHang> TimKiem(string tuKhoa = "") => dal.TimKiem(tuKhoa ?? "");
        public void Luu(KhachHang k)
        {
            KiemTra.Dung(!string.IsNullOrWhiteSpace(k.HoTen), "Thiếu họ tên.");
            KiemTra.Dung(!string.IsNullOrWhiteSpace(k.SoDienThoai), "Thiếu số điện thoại.");
            dal.Luu(k);
        }
        public void Xoa(int ma)
        {
            KiemTra.Dung(ma > 0, "Vui lòng chọn khách hàng cần xóa.");
            dal.Xoa(ma);
        }
    }


    public class PhongBLL
    {
        readonly PhongDAL dal = new PhongDAL();
        public List<PhongChieu> DanhSach() => dal.DanhSach();
        public List<Ghe> GheCuaPhong(int ma) => dal.GheCuaPhong(ma);
        public void ThemPhong(PhongChieu p)
        {
            KiemTra.Dung(!string.IsNullOrWhiteSpace(p.TenPhong), "Thiếu tên phòng.");
            KiemTra.Dung(p.SoHang > 0 && p.SoHang <= 26 && p.SoCot > 0 && p.SoCot <= 99,
                "Số hàng 1-26, số cột 1-99.");
            dal.ThemPhong(p);
        }
    }

    public class SuatChieuBLL
    {
        readonly SuatChieuDAL dal = new SuatChieuDAL();
        public void Them(SuatChieu s)
        {
            KiemTra.Dung(s.ThoiGianKetThuc > s.ThoiGianBatDau, "Giờ kết thúc phải sau giờ bắt đầu.");
            KiemTra.Dung(s.GiaVeCoBan > 0, "Giá vé phải lớn hơn 0.");
            KiemTra.Dung(!dal.TrungLich(s.MaPhong, s.ThoiGianBatDau, s.ThoiGianKetThuc),
                "Phòng đã có suất chiếu trong khung giờ này.");
            dal.Them(s);
        }
    }

    public class BanVeBLL
    {
        readonly BanVeDAL dal = new BanVeDAL();
        public DataTable SuatTheoNgay(DateTime ngay) => dal.SuatTheoNgay(ngay);
        public DataTable GheCuaSuat(int maSuat) => dal.GheCuaSuat(maSuat);
        public DataTable SanPham() => dal.SanPham();

        public int ThanhToan(DonBanVe d)
        {
            KiemTra.Dung(PhienDangNhap.NhanVien != null, "Chưa đăng nhập.");
            KiemTra.Dung(d.MaGheSuat.Count > 0, "Chưa chọn ghế.");
            foreach (var sl in d.SanPham.Values) KiemTra.Dung(sl > 0, "Số lượng không hợp lệ.");
            d.MaNV = PhienDangNhap.NhanVien.MaNV;
            return dal.ThanhToan(d);
        }
    }

    public class BaoCaoBLL
    {
        readonly BaoCaoDAL dal = new BaoCaoDAL();
        public DataTable NhanVien() => dal.NhanVien();
        public DataTable PhongGhe() => dal.PhongGhe();
        public DataTable LichChieu(DateTime tu, DateTime den) { Kt(tu, den); return dal.LichChieu(tu, den); }
        public DataTable HoaDon(DateTime tu, DateTime den) { Kt(tu, den); return dal.HoaDon(tu, den); }
        public DataTable ChiTietHoaDon(int ma) => dal.ChiTietHoaDon(ma);
        public DataTable DoanhThu(DateTime tu, DateTime den) { Kt(tu, den); return dal.DoanhThu(tu, den); }
        public DataTable PhimNoiBat(DateTime tu, DateTime den) { Kt(tu, den); return dal.PhimNoiBat(tu, den); }
        static void Kt(DateTime tu, DateTime den) =>
            KiemTra.Dung(tu.Date <= den.Date, "Từ ngày phải trước đến ngày.");
    }
}
