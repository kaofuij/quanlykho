using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Configurations;

internal sealed class XuatKhoConfiguration : IEntityTypeConfiguration<XuatKho>
{
    public void Configure(EntityTypeBuilder<XuatKho> builder)
    {
        builder.ToTable("XuatKho");
        builder.HasKey(phieu => phieu.MaXuat);
        builder.Property(phieu => phieu.MaXuat).ValueGeneratedOnAdd();
        builder.Property(phieu => phieu.NgayXuat).HasColumnType("datetime(6)");
        builder.Property(phieu => phieu.GhiChu).HasMaxLength(255);
    }
}
