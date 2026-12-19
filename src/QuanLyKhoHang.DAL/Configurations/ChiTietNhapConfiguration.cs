using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Configurations;

internal sealed class ChiTietNhapConfiguration : IEntityTypeConfiguration<ChiTietNhap>
{
    public void Configure(EntityTypeBuilder<ChiTietNhap> builder)
    {
        builder.ToTable("ChiTietNhap", table =>
        {
            table.HasCheckConstraint("CK_ChiTietNhap_SoLuong", "`SoLuong` > 0");
            table.HasCheckConstraint("CK_ChiTietNhap_DonGia", "`DonGia` >= 0");
        });
        builder.HasKey(chiTiet => chiTiet.MaChiTietNhap);
        builder.Property(chiTiet => chiTiet.MaChiTietNhap).ValueGeneratedOnAdd();
        builder.Property(chiTiet => chiTiet.DonGia).HasPrecision(15, 2);

        builder.HasOne(chiTiet => chiTiet.NhapKho)
            .WithMany(phieu => phieu.ChiTietNhaps)
            .HasForeignKey(chiTiet => chiTiet.MaNhap)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(chiTiet => chiTiet.SanPham)
            .WithMany(sanPham => sanPham.ChiTietNhaps)
            .HasForeignKey(chiTiet => chiTiet.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
