using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Configurations;

internal sealed class SanPhamConfiguration : IEntityTypeConfiguration<SanPham>
{
    public void Configure(EntityTypeBuilder<SanPham> builder)
    {
        builder.ToTable("SanPham", table =>
        {
            table.HasCheckConstraint("CK_SanPham_SoLuongTon", "`SoLuongTon` >= 0");
            table.HasCheckConstraint("CK_SanPham_GiaNhap", "`GiaNhap` >= 0");
            table.HasCheckConstraint("CK_SanPham_GiaBan", "`GiaBan` >= 0");
        });
        builder.HasKey(sanPham => sanPham.MaSanPham);
        builder.Property(sanPham => sanPham.MaSanPham).ValueGeneratedOnAdd();
        builder.Property(sanPham => sanPham.TenSanPham).IsRequired().HasMaxLength(150);
        builder.Property(sanPham => sanPham.DanhMuc).HasMaxLength(100);
        builder.Property(sanPham => sanPham.DonViTinh).HasMaxLength(30);
        builder.Property(sanPham => sanPham.SoLuongTon).HasDefaultValue(0);
        builder.Property(sanPham => sanPham.GiaNhap).HasPrecision(15, 2);
        builder.Property(sanPham => sanPham.GiaBan).HasPrecision(15, 2);
        // false phải được ghi rõ thay vì bị coi là giá trị chưa gán.
        builder.Property(sanPham => sanPham.TrangThai).HasDefaultValue(true).HasSentinel(true);
    }
}
