using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace be_webapi.models.db_dotnet_demo_db_first;

public partial class QuanLyNhanVienContext : DbContext
{
    public QuanLyNhanVienContext()
    {
    }

    public QuanLyNhanVienContext(DbContextOptions<QuanLyNhanVienContext> options)
        : base(options)
    {
    }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=db_dotnet_demo_db_first");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC276187F878");

            entity.ToTable("NHAN_VIEN");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DaXoa).HasDefaultValue(false);
            entity.Property(e => e.DiaChi).HasMaxLength(100);
            entity.Property(e => e.Ho).HasMaxLength(50);
            entity.Property(e => e.SoDienThoai).HasMaxLength(20);
            entity.Property(e => e.Ten).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
