using System.Collections.Generic;
using Cinema.DAL;
using Cinema.DTO;

namespace Cinema.BLL
{
    public class PhimBLL
    {
        private readonly PhimDAL _phimDAL = new PhimDAL();

        public List<PhimDTO> LayTatCa(string tuKhoa = "", string theLoai = "")
            => _phimDAL.LayTatCa(tuKhoa, theLoai);

        public int LayThoiLuong(int maPhim)
            => _phimDAL.LayThoiLuong(maPhim);

        public bool Them(PhimDTO p, out string thongBao)
        {
            if (!KiemTraHopLe(p, out thongBao)) return false;

            bool ok = _phimDAL.Them(p);
            thongBao = ok ? "Thêm phim thành công." : "Thêm phim thất bại.";
            return ok;
        }

        public bool Sua(PhimDTO p, out string thongBao)
        {
            if (p.MaPhim <= 0)
            {
                thongBao = "Vui lòng chọn phim cần sửa.";
                return false;
            }
            if (!KiemTraHopLe(p, out thongBao)) return false;

            bool ok = _phimDAL.Sua(p);
            thongBao = ok ? "Cập nhật phim thành công." : "Cập nhật phim thất bại.";
            return ok;
        }

        public bool Xoa(int maPhim, out string thongBao)
        {
            if (maPhim <= 0)
            {
                thongBao = "Vui lòng chọn phim cần xóa.";
                return false;
            }
            if (_phimDAL.DaCoSuatChieu(maPhim))
            {
                thongBao = "Không thể xóa vì phim đã có suất chiếu. Hãy chuyển trạng thái phim sang 'Ngừng chiếu'.";
                return false;
            }

            bool ok = _phimDAL.Xoa(maPhim);
            thongBao = ok ? "Xóa phim thành công." : "Xóa phim thất bại.";
            return ok;
        }

        private bool KiemTraHopLe(PhimDTO p, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(p.TenPhim))
            {
                thongBao = "Tên phim không được để trống.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(p.TheLoai))
            {
                thongBao = "Thể loại không được để trống.";
                return false;
            }
            if (p.ThoiLuong <= 0)
            {
                thongBao = "Thời lượng phim phải lớn hơn 0 phút.";
                return false;
            }
            if (p.NgayKhoiChieu.HasValue && p.NgayKetThuc.HasValue && p.NgayKetThuc.Value.Date < p.NgayKhoiChieu.Value.Date)
            {
                thongBao = "Ngày kết thúc phải lớn hơn hoặc bằng ngày khởi chiếu.";
                return false;
            }
            thongBao = string.Empty;
            return true;
        }
    }
}