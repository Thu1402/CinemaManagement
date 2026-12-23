using System;

namespace Cinema.DTO
{
    public class SuatChieuDTO
    {
        public int MaSuat { get; set; }
        public int MaPhim { get; set; }
        public string TenPhim { get; set; } // Dùng để hiển thị trên DataGridView
        public int MaPhong { get; set; }
        public string TenPhong { get; set; }
        public string TenRap { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVeCoBan { get; set; }
        public string DinhDang { get; set; }
        public string TrangThai { get; set; }
    }
}