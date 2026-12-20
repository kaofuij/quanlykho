using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Configurations;

internal sealed class NhapKhoConfiguration : IEntityTypeConfiguration<NhapKho>
{
    public void Configure(EntityTypeBuilder<NhapKho> builder)
    {
        builder.ToTable("NhapKho");
        builder.HasKey(phieu => phieu.MaNhap);
        builder.Property(phieu => phieu.MaNhap).ValueGeneratedOnAdd();
        builder.Property(phieu => phieu.NgayNhap).HasColumnType("datetime(6)");
        builder.Property(phieu => phieu.GhiChu).HasMaxLength(255);
    }
}
