using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Configurations;

internal sealed class ChiTietXuatConfiguration : IEntityTypeConfiguration<ChiTietXuat>
{
    public void Configure(EntityTypeBuilder<ChiTietXuat> builder)
    {
        builder.ToTable("ChiTietXuat", table =>
        {
            table.HasCheckConstraint("CK_ChiTietXuat_SoLuong", "`SoLuong` > 0");
            table.HasCheckConstraint("CK_ChiTietXuat_DonGia", "`DonGia` >= 0");
        });
        builder.HasKey(chiTiet => chiTiet.MaChiTietXuat);
        builder.Property(chiTiet => chiTiet.MaChiTietXuat).ValueGeneratedOnAdd();
        builder.Property(chiTiet => chiTiet.DonGia).HasPrecision(15, 2);

        builder.HasOne(chiTiet => chiTiet.XuatKho)
            .WithMany(phieu => phieu.ChiTietXuats)
            .HasForeignKey(chiTiet => chiTiet.MaXuat)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(chiTiet => chiTiet.SanPham)
            .WithMany(sanPham => sanPham.ChiTietXuats)
            .HasForeignKey(chiTiet => chiTiet.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
