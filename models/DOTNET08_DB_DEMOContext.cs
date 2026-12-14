//ef-dbcontext

using Microsoft.EntityFrameworkCore;

namespace be_webapi.Models {
    public class DOTNET08_DB_DEMOContext : DbContext {
        public DOTNET08_DB_DEMOContext() { }
        public DOTNET08_DB_DEMOContext(DbContextOptions<DOTNET08_DB_DEMOContext> options) : base (options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // optionsBuilder.UseSqlServer("Server=127.0.0.1,1439;Database=DOTNET08_DB_DEMO;User Id=sa;Password=Cybersoft@123;TrustServerCertificate=True");
        }

        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
    }
}