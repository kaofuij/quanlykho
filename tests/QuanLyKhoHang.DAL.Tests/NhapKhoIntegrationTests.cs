using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Integration")]
public sealed class NhapKhoIntegrationTests(MySqlDatabaseFixture database) : IClassFixture<MySqlDatabaseFixture>
{
    private NhapKhoBUS TaoBus() => new(database.CreateReceiptDao());

    private async Task<int> TaoSanPhamAsync(int ton, bool kinhDoanh = true)
    {
        await using var db = database.CreateContext();
        var sp = new SanPham { TenSanPham = "Bút máy", SoLuongTon = ton, TrangThai = kinhDoanh };
        db.SanPhams.Add(sp);
        await db.SaveChangesAsync();
        return sp.MaSanPham;
    }

    private static ChiTietNhap Dong(int ma, int sl, decimal gia = 5000) =>
        new() { MaSanPham = ma, SoLuong = sl, DonGia = gia };

    private static NhapKho Phieu(params ChiTietNhap[] dong) =>
        new() { NgayNhap = new DateTime(2026, 12, 23, 23, 59, 59), ChiTietNhaps = dong };

    [Fact]
    public async Task NhapNhieuDongTrungMaVaXemLichSuSauKhiNgungBan()
    {
        var bus = TaoBus();
        int a = await TaoSanPhamAsync(20);
        int b = await TaoSanPhamAsync(0);
        var phieu = Phieu(Dong(a, 10), Dong(b, 2, 12000), Dong(a, 5, 6000));
        int ma = await bus.TaoPhieuNhapAsync(phieu);

        await using var db = database.CreateContext();
        var sp = await db.SanPhams.SingleAsync(s => s.MaSanPham == a);
        Assert.Equal(35, sp.SoLuongTon);
        Assert.Equal(2, (await db.SanPhams.SingleAsync(s => s.MaSanPham == b)).SoLuongTon);
        sp.GiaNhap = 9900;
        sp.TrangThai = false;
        await db.SaveChangesAsync();

        var ds = await new SanPhamBUS(database.CreateProductDao()).LayDangKinhDoanhAsync();
        Assert.DoesNotContain(ds, s => s.MaSanPham == a);
        Assert.Contains(ds, s => s.MaSanPham == b);
        var chiTiet = await bus.GetChiTietNhapAsync(ma);
        Assert.Equal(3, chiTiet.Count);
        Assert.All(chiTiet, d => Assert.Equal("Bút máy", d.SanPham.TenSanPham));
        Assert.Equal(104000m, bus.TinhTongTien((await bus.GetByIdAsync(ma))!));
        Assert.Contains(await bus.LocTheoNgayAsync(phieu.NgayNhap, phieu.NgayNhap), p => p.MaNhap == ma);
        var homQua = phieu.NgayNhap.AddDays(-1);
        Assert.DoesNotContain(await bus.LocTheoNgayAsync(homQua, homQua), p => p.MaNhap == ma);
        Assert.Null(await bus.GetByIdAsync(int.MaxValue));
        Assert.Empty(await bus.GetChiTietNhapAsync(int.MaxValue));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RollbackKhiSanPhamThuHaiNgungBanHoacKhongTonTai(bool khongTonTai)
    {
        int a = await TaoSanPhamAsync(20);
        int b = khongTonTai ? int.MaxValue : await TaoSanPhamAsync(0, false);
        var bus = TaoBus();
        await using var db = database.CreateContext();
        int soPhieu = await db.NhapKhos.CountAsync();
        int soDong = await db.ChiTietNhaps.CountAsync();

        // Mã A nhỏ hơn, nên UPDATE của A đã chạy trước khi B báo lỗi.
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            bus.TaoPhieuNhapAsync(Phieu(Dong(a, 15), Dong(b, 2))));

        Assert.Equal(20, (await db.SanPhams.SingleAsync(s => s.MaSanPham == a)).SoLuongTon);
        Assert.Equal(soPhieu, await db.NhapKhos.CountAsync());
        Assert.Equal(soDong, await db.ChiTietNhaps.CountAsync());
    }

    [Fact]
    public async Task HaiPhieuDongThoiKhongMatCapNhat()
    {
        int a = await TaoSanPhamAsync(20);
        var ma = await Task.WhenAll(
            TaoBus().TaoPhieuNhapAsync(Phieu(Dong(a, 5))),
            TaoBus().TaoPhieuNhapAsync(Phieu(Dong(a, 7))));
        Assert.NotEqual(ma[0], ma[1]);
        await using var db = database.CreateContext();
        Assert.Equal(32, (await db.SanPhams.SingleAsync(s => s.MaSanPham == a)).SoLuongTon);
        Assert.Equal(2, await db.ChiTietNhaps.CountAsync(d => d.MaSanPham == a));
    }
}
