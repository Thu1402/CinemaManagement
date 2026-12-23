using System;
using System.Collections.Generic;
using Cinema.DAL;
using Cinema.DTO;

namespace Cinema.BLL
{
    public class SuatChieuBLL
    {
        private readonly SuatChieuDAL _suatChieuDAL = new SuatChieuDAL();
        private readonly PhimDAL _phimDAL = new PhimDAL();

        // Tùy chọn cộng thêm thời gian dọn phòng (phút) nếu nhóm muốn
        private const int PhutDonPhong = 0;

        public List<PhongChieuDTO> LayDanhSachPhong()
            => _suatChieuDAL.LayDanhSachPhong();

        public List<SuatChieuDTO> LayDanhSach(DateTime? ngayChieu = null, int? maPhong = null)
            => _suatChieuDAL.LayDanhSach(ngayChieu, maPhong);

        public DateTime TinhGioKetThuc(int maPhim, DateTime batDau)
        {
            int thoiLuong = _phimDAL.LayThoiLuong(maPhim);
            return batDau.AddMinutes(thoiLuong + PhutDonPhong);
        }

        public bool KiemTraTrungLich(int maPhong, DateTime batDau, DateTime ketThuc, int? maSuatBoQua = null)
            => _suatChieuDAL.KiemTraTrungLich(maPhong, batDau, ketThuc, maSuatBoQua);

        public bool Them(SuatChieuDTO sc, out string thongBao)
        {
            if (!KiemTraNghiepVu(sc, null, out thongBao)) return false;

            bool ok = _suatChieuDAL.Them(sc);
            thongBao = ok ? "Thêm suất chiếu và khởi tạo sơ đồ ghế thành công." : "Thêm suất chiếu thất bại.";
            return ok;
        }

        public bool Sua(SuatChieuDTO sc, out string thongBao)
        {
            if (sc.MaSuat <= 0)
            {
                thongBao = "Vui lòng chọn suất chiếu cần sửa.";
                return false;
            }
            if (_suatChieuDAL.DaCoGheBanHoacDatVe(sc.MaSuat))
            {
                thongBao = "Suất chiếu này đã có ghế được giữ/bán, không thể sửa giờ hoặc phòng.";
                return false;
            }
            if (!KiemTraNghiepVu(sc, sc.MaSuat, out thongBao)) return false;

            bool ok = _suatChieuDAL.Sua(sc);
            thongBao = ok ? "Cập nhật suất chiếu thành công." : "Cập nhật suất chiếu thất bại.";
            return ok;
        }

        public bool Xoa(int maSuat, out string thongBao)
        {
            if (maSuat <= 0)
            {
                thongBao = "Vui lòng chọn suất chiếu cần xóa.";
                return false;
            }
            if (_suatChieuDAL.DaCoGheBanHoacDatVe(maSuat))
            {
                thongBao = "Không thể xóa suất chiếu đã có vé bán hoặc ghế đang giữ.";
                return false;
            }

            bool ok = _suatChieuDAL.Xoa(maSuat);
            thongBao = ok ? "Xóa suất chiếu thành công." : "Xóa suất chiếu thất bại.";
            return ok;
        }

        private bool KiemTraNghiepVu(SuatChieuDTO sc, int? maSuatBoQua, out string thongBao)
        {
            if (sc.MaPhim <= 0 || sc.MaPhong <= 0)
            {
                thongBao = "Vui lòng chọn phim và phòng chiếu.";
                return false;
            }
            if (sc.GiaVeCoBan <= 0)
            {
                thongBao = "Giá vé cơ bản phải lớn hơn 0.";
                return false;
            }

            // Tự tính lại giờ kết thúc theo thời lượng phim trong DB
            sc.ThoiGianKetThuc = TinhGioKetThuc(sc.MaPhim, sc.ThoiGianBatDau);
            if (sc.ThoiGianKetThuc <= sc.ThoiGianBatDau)
            {
                thongBao = "Thời gian kết thúc phải lớn hơn thời gian bắt đầu.";
                return false;
            }

            if (_suatChieuDAL.KiemTraTrungLich(sc.MaPhong, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, maSuatBoQua))
            {
                thongBao = "Lịch chiếu bị TRÙNG với một suất chiếu khác trong cùng phòng!";
                return false;
            }

            thongBao = string.Empty;
            return true;
        }
    }
}