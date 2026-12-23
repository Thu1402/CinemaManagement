using System;

namespace Cinema.DTO
{
    public class PhimDTO
    {
        public int MaPhim { get; set; }
        public string TenPhim { get; set; }
        public string TheLoai { get; set; }
        public int ThoiLuong { get; set; }
        public DateTime? NgayKhoiChieu { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string DoTuoi { get; set; }
        public string DaoDien { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; }
    }
}