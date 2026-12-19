using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

/// <summary>Mô hình dữ liệu dùng chung; migration được quản lý tại project DAL.</summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<SanPham> SanPhams => Set<SanPham>();
    public DbSet<NhapKho> NhapKhos => Set<NhapKho>();
    public DbSet<ChiTietNhap> ChiTietNhaps => Set<ChiTietNhap>();
    public DbSet<XuatKho> XuatKhos => Set<XuatKho>();
    public DbSet<ChiTietXuat> ChiTietXuats => Set<ChiTietXuat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<BaoCao>();
        MySQLModelBuilderExtensions.HasCharSet(modelBuilder, "utf8mb4");
        MySQLModelBuilderExtensions.UseCollation(modelBuilder, "utf8mb4_0900_ai_ci");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
