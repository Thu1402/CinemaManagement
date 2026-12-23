using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using CinemaManagement.DAL.Entities;

namespace CinemaManagement.DAL
{
    // DbContext dùng Entity Framework 6 (Code-First mapping vào DB CinemaDB đã tạo sẵn).
    // Khi nhóm push DbContext EF6 chung (vd: EfDAL / .edmx), có thể thay class này bằng DbContext chung của nhóm.
    public class CinemaEfContext : DbContext
    {
        static CinemaEfContext()
        {
            // Tắt chế độ EF6 tự tạo hoặc migrate DB vì CinemaDB đã được tạo bằng script SQL
            Database.SetInitializer<CinemaEfContext>(null);
        }

        // Đọc connection string tên "CinemaDB" từ App.config
        public CinemaEfContext() : base("name=CinemaDB")
        {
        }

        public DbSet<RapChieuEntity> RapChieu { get; set; }
        public DbSet<LoaiGheEntity> LoaiGhe { get; set; }
        public DbSet<PhongChieuEntity> PhongChieu { get; set; }
        public DbSet<GheEntity> Ghe { get; set; }
        public DbSet<SuatChieuEntity> SuatChieu { get; set; }
        public DbSet<GheSuatChieuEntity> GheSuatChieu { get; set; }
        public DbSet<ThanhToanEntity> ThanhToan { get; set; }
        public DbSet<VeEntity> Ve { get; set; }
        public DbSet<PhimEntity> Phim { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<GheEntity>()
                .Property(g => g.HangGhe)
                .IsFixedLength()
                .IsUnicode(false)
                .HasMaxLength(1);
        }
    }
}
