using System;
using System.Collections.Generic;
using Cinema3.DAL;
using Cinema3.DTO;

namespace Cinema3.BLL
{
    public static class PhongGheBLL
    {
        public static List<RapChieuDTO> GetAllRap()
        {
            return PhongGheDAL.GetAllRap();
        }

        public static List<LoaiGheDTO> GetAllLoaiGhe()
        {
            return PhongGheDAL.GetAllLoaiGhe();
        }

        public static List<PhongChieuDTO> GetAllPhong()
        {
            return PhongGheDAL.GetAllPhong();
        }

        public static List<GheDTO> GetGheByPhong(int maPhong)
        {
            return PhongGheDAL.GetGheByPhong(maPhong);
        }

        public static bool AddPhong(PhongChieuDTO p, out int newMaPhong, out string error)
        {
            newMaPhong = 0;
            error = "";

            if (p.MaRap <= 0)
            {
                error = "Vui lòng chọn rạp chiếu!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(p.TenPhong))
            {
                error = "Tên phòng không được để trống!";
                return false;
            }
            if (p.SoHang < 1 || p.SoHang > 15 || p.SoCot < 1 || p.SoCot > 20)
            {
                error = "Số hàng phải từ 1–15 và số cột từ 1–20!";
                return false;
            }

            p.TenPhong = p.TenPhong.Trim();

            try
            {
                if (PhongGheDAL.ExistsTenPhong(p.MaRap, p.TenPhong, 0))
                {
                    error = "Tên phòng đã tồn tại trong rạp chiếu này!";
                    return false;
                }

                newMaPhong = PhongGheDAL.AddPhongAndSeats(p);
                return true;
            }
            catch (Exception ex)
            {
                error = "Lỗi khi thêm phòng: " + ex.Message;
                return false;
            }
        }

        public static bool UpdatePhong(PhongChieuDTO p, bool sinhLaiGhe, out string error)
        {
            error = "";

            if (p.MaPhong <= 0)
            {
                error = "Vui lòng chọn một phòng chiếu trong danh sách!";
                return false;
            }
            if (p.MaRap <= 0)
            {
                error = "Vui lòng chọn rạp chiếu!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(p.TenPhong))
            {
                error = "Tên phòng không được để trống!";
                return false;
            }

            p.TenPhong = p.TenPhong.Trim();

            try
            {
                if (PhongGheDAL.ExistsTenPhong(p.MaRap, p.TenPhong, p.MaPhong))
                {
                    error = "Tên phòng đã tồn tại trong rạp chiếu này!";
                    return false;
                }

                if (sinhLaiGhe && PhongGheDAL.HasGheSuatChieu(p.MaPhong))
                {
                    error = "Phòng này đã được tạo ghế cho suất chiếu (GheSuatChieu) nên không thể sinh lại sơ đồ ghế!\nBạn vẫn có thể sửa thông tin phòng hoặc đổi trạng thái từng ghế.";
                    return false;
                }

                PhongGheDAL.UpdatePhong(p, sinhLaiGhe);
                return true;
            }
            catch (Exception ex)
            {
                error = "Lỗi khi cập nhật phòng: " + ex.Message;
                return false;
            }
        }

        public static bool DeletePhong(int maPhong, out string error)
        {
            error = "";
            if (maPhong <= 0)
            {
                error = "Vui lòng chọn phòng cần xóa!";
                return false;
            }

            try
            {
                if (PhongGheDAL.HasSuatChieu(maPhong))
                {
                    error = "Phòng này đã có suất chiếu (SuatChieu) nên không thể xóa!\nHãy chuyển trạng thái phòng sang 'Bảo trì'.";
                    return false;
                }

                PhongGheDAL.DeletePhong(maPhong);
                return true;
            }
            catch (Exception ex)
            {
                error = "Lỗi khi xóa phòng: " + ex.Message;
                return false;
            }
        }

        public static bool UpdateGhe(int maGhe, int maLoaiGhe, bool trangThai, out string error)
        {
            error = "";
            if (maGhe <= 0)
            {
                error = "Vui lòng chọn ghế cần cập nhật!";
                return false;
            }
            if (maLoaiGhe <= 0)
            {
                error = "Vui lòng chọn loại ghế!";
                return false;
            }

            try
            {
                PhongGheDAL.UpdateGhe(maGhe, maLoaiGhe, trangThai);
                return true;
            }
            catch (Exception ex)
            {
                error = "Lỗi khi cập nhật ghế: " + ex.Message;
                return false;
            }
        }

        public static DashboardSummaryDTO GetDashboardSummary()
        {
            return PhongGheDAL.GetDashboardSummary();
        }
    }
}