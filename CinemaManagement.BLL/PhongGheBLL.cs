using System;
using System.Data;
using CinemaManagement.DAL;

namespace CinemaManagement.BLL
{
    // Tầng nghiệp vụ (BLL) - class thường khởi tạo bằng new PhongGheBLL() giống BanVeBLL của nhóm.
    public class PhongGheBLL
    {
        private readonly PhongGheDAL _dal = new PhongGheDAL();

        public DataTable GetAllRap() => _dal.GetAllRap();
        public DataTable GetAllLoaiGhe() => _dal.GetAllLoaiGhe();
        public DataTable GetAllPhong() => _dal.GetAllPhong();
        public DataTable GetGheByPhong(int maPhong) => _dal.GetGheByPhong(maPhong);
        public DataTable GetBaoCaoPhongGhe() => _dal.GetBaoCaoPhongGhe();
        public DataTable GetDashboardSummary() => _dal.GetDashboardSummary();

        public bool AddPhong(int maRap, string tenPhong, string loaiPhong,
                             int soHang, int soCot, bool trangThai,
                             out int newMaPhong, out string err)
        {
            newMaPhong = 0;
            err = "";
            tenPhong = (tenPhong ?? "").Trim();

            if (string.IsNullOrEmpty(tenPhong))
            {
                err = "Vui lòng nhập tên phòng chiếu!";
                return false;
            }
            if (soHang < 1 || soHang > 26 || soCot < 1)
            {
                err = "Số hàng phải từ 1–26 và số cột phải lớn hơn 0!";
                return false;
            }

            try
            {
                if (_dal.ExistsTenPhong(maRap, tenPhong, 0))
                {
                    err = "Tên phòng này đã tồn tại trong rạp đang chọn!";
                    return false;
                }

                newMaPhong = _dal.AddPhongAndSeats(maRap, tenPhong, loaiPhong, soHang, soCot, trangThai);
                return true;
            }
            catch (Exception ex)
            {
                err = "Lỗi khi thêm phòng: " + ex.Message;
                return false;
            }
        }

        public bool UpdatePhong(int maPhong, int maRap, string tenPhong, string loaiPhong,
                                int soHang, int soCot, bool trangThai,
                                bool sinhLaiGhe, out string err)
        {
            err = "";
            tenPhong = (tenPhong ?? "").Trim();

            if (maPhong <= 0)
            {
                err = "Phòng chiếu không hợp lệ!";
                return false;
            }
            if (string.IsNullOrEmpty(tenPhong))
            {
                err = "Vui lòng nhập tên phòng chiếu!";
                return false;
            }

            try
            {
                if (_dal.ExistsTenPhong(maRap, tenPhong, maPhong))
                {
                    err = "Tên phòng này đã tồn tại trong rạp đang chọn!";
                    return false;
                }

                if (sinhLaiGhe)
                {
                    if (soHang < 1 || soHang > 26 || soCot < 1)
                    {
                        err = "Số hàng phải từ 1–26 và số cột phải lớn hơn 0!";
                        return false;
                    }
                    if (_dal.HasGheSuatChieu(maPhong))
                    {
                        err = "Không thể sinh lại ghế vì phòng đã tạo ghế suất chiếu!";
                        return false;
                    }
                }

                _dal.UpdatePhong(maPhong, maRap, tenPhong, loaiPhong, soHang, soCot, trangThai, sinhLaiGhe);
                return true;
            }
            catch (Exception ex)
            {
                err = "Lỗi khi cập nhật phòng: " + ex.Message;
                return false;
            }
        }

        public bool DeletePhong(int maPhong, out string err)
        {
            err = "";
            if (maPhong <= 0)
            {
                err = "Vui lòng chọn phòng cần xóa!";
                return false;
            }

            try
            {
                if (_dal.HasSuatChieu(maPhong) || _dal.HasGheSuatChieu(maPhong))
                {
                    err = "Không thể xóa phòng vì đã có suất chiếu hoặc ghế suất chiếu liên quan!";
                    return false;
                }

                _dal.DeletePhong(maPhong);
                return true;
            }
            catch (Exception ex)
            {
                err = "Lỗi khi xóa phòng: " + ex.Message;
                return false;
            }
        }

        public bool UpdateGhe(int maGhe, int maLoaiGhe, bool trangThai, out string err)
        {
            err = "";
            if (maGhe <= 0 || maLoaiGhe <= 0)
            {
                err = "Thông tin ghế hoặc loại ghế không hợp lệ!";
                return false;
            }

            try
            {
                _dal.UpdateGhe(maGhe, maLoaiGhe, trangThai);
                return true;
            }
            catch (Exception ex)
            {
                err = "Lỗi khi cập nhật ghế: " + ex.Message;
                return false;
            }
        }
    }
}
