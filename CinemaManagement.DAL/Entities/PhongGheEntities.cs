using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaManagement.DAL.Entities
{
    [Table("RapChieu", Schema = "dbo")]
    public class RapChieuEntity
    {
        [Key]
        public int MaRap { get; set; }
        public string TenRap { get; set; }
        public string DiaChi { get; set; }
        public bool TrangThai { get; set; }
    }

    [Table("LoaiGhe", Schema = "dbo")]
    public class LoaiGheEntity
    {
        [Key]
        public int MaLoaiGhe { get; set; }
        public string TenLoaiGhe { get; set; }
        public decimal PhuThu { get; set; }
        public string MoTa { get; set; }
    }

    [Table("PhongChieu", Schema = "dbo")]
    public class PhongChieuEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhong { get; set; }
        public int MaRap { get; set; }
        public string TenPhong { get; set; }
        public string LoaiPhong { get; set; }
        public int SoHang { get; set; }
        public int SoCot { get; set; }
        public bool TrangThai { get; set; }
    }

    [Table("Ghe", Schema = "dbo")]
    public class GheEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaGhe { get; set; }
        public int MaPhong { get; set; }
        public int MaLoaiGhe { get; set; }
        public string HangGhe { get; set; }
        public int CotGhe { get; set; }

        // Cột tính toán PERSISTED trong SQL Server: đánh dấu Computed để EF6 không gửi giá trị khi INSERT/UPDATE
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string TenGhe { get; set; }

        public bool TrangThai { get; set; }
    }

    [Table("SuatChieu", Schema = "dbo")]
    public class SuatChieuEntity
    {
        [Key]
        public int MaSuat { get; set; }
        public int MaPhong { get; set; }
    }

    [Table("GheSuatChieu", Schema = "dbo")]
    public class GheSuatChieuEntity
    {
        [Key]
        public int MaGheSuat { get; set; }
        public int MaGhe { get; set; }
    }

    [Table("ThanhToan", Schema = "dbo")]
    public class ThanhToanEntity
    {
        // TODO: Đối chiếu đúng tên cột khóa chính của bảng ThanhToan trong CinemaDB gốc của nhóm
        [Key]
        public int MaThanhToan { get; set; }
        public decimal SoTien { get; set; }
        public string TrangThai { get; set; }
    }

    [Table("Ve", Schema = "dbo")]
    public class VeEntity
    {
        // TODO: Đối chiếu đúng tên cột khóa chính của bảng Ve trong CinemaDB gốc của nhóm
        [Key]
        public int MaVe { get; set; }
        public string TrangThai { get; set; }
    }

    [Table("Phim", Schema = "dbo")]
    public class PhimEntity
    {
        [Key]
        public int MaPhim { get; set; }
        public string TrangThai { get; set; }
    }
}
