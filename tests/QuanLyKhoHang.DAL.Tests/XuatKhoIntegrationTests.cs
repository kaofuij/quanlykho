using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Integration")]
public sealed class XuatKhoIntegrationTests(MySqlDatabaseFixture database) : IClassFixture<MySqlDatabaseFixture>
{
    private XuatKhoBUS TaoBus() => new(database.CreateExportDao());

    private async Task<int> TaoSanPhamAsync(int ton, decimal giaBan = 15000m, bool kinhDoanh = true)
    {
        await using var db = database.CreateContext();
        var sp = new SanPham
        {
            TenSanPham = "Chuột quang",
            SoLuongTon = ton,
            GiaBan = giaBan,
            TrangThai = kinhDoanh
        };
        db.SanPhams.Add(sp);
        await db.SaveChangesAsync();
        return sp.MaSanPham;
    }

    private static ChiTietXuat Dong(int ma, int sl, decimal gia = 15000m) =>
        new() { MaSanPham = ma, SoLuong = sl, DonGia = gia };

    private static XuatKho Phieu(params ChiTietXuat[] dong) =>
        new() { NgayXuat = new DateTime(2026, 12, 24, 14, 30, 0), ChiTietXuats = dong };

    [Fact]
    public async Task XuatNhieuDongTrungMaVaXemLichSuSauKhiDoiGia()
    {
        var bus = TaoBus();
        int a = await TaoSanPhamAsync(35);
        int b = await TaoSanPhamAsync(10);

        int ma = bus.TaoPhieuXuat(Phieu(Dong(a, 4, 15000m), Dong(b, 10, 20000m), Dong(a, 6, 14000m)));

        await using var db = database.CreateContext();
        var spA = await db.SanPhams.SingleAsync(s => s.MaSanPham == a);
        var spB = await db.SanPhams.SingleAsync(s => s.MaSanPham == b);
        Assert.Equal(25, spA.SoLuongTon);
        Assert.Equal(0, spB.SoLuongTon);

        // Đổi giá bán và ngừng kinh doanh sản phẩm không làm sai lệch đơn giá lịch sử đã xuất.
        spA.GiaBan = 99000m;
        spA.TrangThai = false;
        await db.SaveChangesAsync();

        var chiTiet = bus.GetChiTietXuat(ma);
        Assert.Equal(3, chiTiet.Count);
        Assert.Equal(344000m, bus.TinhTongTien(bus.GetById(ma)));
        Assert.Null(bus.GetById(int.MaxValue));
        Assert.Empty(bus.GetChiTietXuat(int.MaxValue));
    }

    [Fact]
    public async Task RollbackKhiDongThuHaiKhongDuTon()
    {
        int a = await TaoSanPhamAsync(20);
        int b = await TaoSanPhamAsync(5);
        var dao = database.CreateExportDao();

        await using var db = database.CreateContext();
        int soPhieu = await db.XuatKhos.CountAsync();
        int soDong = await db.ChiTietXuats.CountAsync();

        Assert.Throws<InvalidOperationException>(() =>
            dao.InsertReceipt(Phieu(Dong(a, 5), Dong(b, 8))));

        Assert.Equal(20, (await db.SanPhams.SingleAsync(s => s.MaSanPham == a)).SoLuongTon);
        Assert.Equal(5, (await db.SanPhams.SingleAsync(s => s.MaSanPham == b)).SoLuongTon);
        Assert.Equal(soPhieu, await db.XuatKhos.CountAsync());
        Assert.Equal(soDong, await db.ChiTietXuats.CountAsync());
    }

    [Fact]
    public async Task HaiPhieuXuatDongThoiTuTon10MoiPhieu7_ChiMotPhieuThanhCongVaTonCuoi3()
    {
        int a = await TaoSanPhamAsync(10);
        var tasks = new[]
        {
            Task.Run(() =>
            {
                try
                {
                    TaoBus().TaoPhieuXuat(Phieu(Dong(a, 7)));
                    return true;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            }),
            Task.Run(() =>
            {
                try
                {
                    TaoBus().TaoPhieuXuat(Phieu(Dong(a, 7)));
                    return true;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            })
        };

        var results = await Task.WhenAll(tasks);

        Assert.Equal(1, results.Count(ok => ok));
        Assert.Equal(1, results.Count(ok => !ok));
        await using var db = database.CreateContext();
        Assert.Equal(3, (await db.SanPhams.SingleAsync(s => s.MaSanPham == a)).SoLuongTon);
    }
}
