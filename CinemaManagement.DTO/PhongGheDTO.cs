using System;

namespace CinemaManagement.DTO
{
    // Giữ lại lớp DTO để đảm bảo đầy đủ mô hình 3 lớp kèm DTO theo báo cáo nhóm.
    // Lưu ý: PhongGheBLL trả về DataTable để đồng bộ cách gọi với BanVeBLL (frmBanVe.cs)
    // và dễ truyền thẳng vào ReportViewer (.rdlc). Có thể dùng các lớp DTO này khi nhóm chuẩn hóa DTO.

    public class RapChieuDTO
    {
        public int MaRap { get; set; }
        public string TenRap { get; set; }
        public string DiaChi { get; set; }
        public bool TrangThai { get; set; }
    }

    public class LoaiGheDTO
    {
        public int MaLoaiGhe { get; set; }
        public string TenLoaiGhe { get; set; }
        public decimal PhuThu { get; set; }
        public string MoTa { get; set; }
    }

    public class PhongChieuDTO
    {
        public int MaPhong { get; set; }
        public int MaRap { get; set; }
        public string TenRap { get; set; }
        public string TenPhong { get; set; }
        public string LoaiPhong { get; set; }
        public int SoHang { get; set; }
        public int SoCot { get; set; }
        public int TongSoGhe { get; set; }
        public bool TrangThai { get; set; }
        public string TrangThaiHienThi => TrangThai ? "Hoạt động" : "Bảo trì";
    }

    public class GheDTO
    {
        public int MaGhe { get; set; }
        public int MaPhong { get; set; }
        public int MaLoaiGhe { get; set; }
        public string TenLoaiGhe { get; set; }
        public decimal PhuThu { get; set; }
        public string HangGhe { get; set; }
        public int CotGhe { get; set; }
        public string TenGhe { get; set; }
        public bool TrangThai { get; set; }
        public string TrangThaiHienThi => TrangThai ? "Hoạt động" : "Hỏng";
    }

    public class DashboardSummaryDTO
    {
        public decimal TongDoanhThu { get; set; }
        public int VeDaPhatHanh { get; set; }
        public int PhimDangChieu { get; set; }
        public int TongSoPhong { get; set; }
        public int TongSoGheHoatDong { get; set; }
    }

    public class BaoCaoPhongGheDTO
    {
        public string TenRap { get; set; }
        public string TenPhong { get; set; }
        public string LoaiPhong { get; set; }
        public string KichThuoc { get; set; }
        public int TongSoGhe { get; set; }
        public int SoGheThuong { get; set; }
        public int SoGheVIP { get; set; }
        public int SoGheDoi { get; set; }
        public int SoGheHong { get; set; }
    }
}
