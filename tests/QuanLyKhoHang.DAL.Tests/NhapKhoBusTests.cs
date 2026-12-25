using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Unit")]
public sealed class NhapKhoBusTests
{
    private readonly NhapKhoBUS bus = new(new KhongGhiDao());

    [Theory]
    [InlineData(0, 1, 5000)]
    [InlineData(1, 0, 5000)]
    [InlineData(1, -1, 5000)]
    [InlineData(1, 1, -1)]
    public async Task TuChoiDongKhongHopLe(int ma, int soLuong, int donGia)
    {
        var dong = new ChiTietNhap { MaSanPham = ma, SoLuong = soLuong, DonGia = donGia };
        await Assert.ThrowsAsync<ArgumentException>(() =>
            bus.TaoPhieuNhapAsync(new NhapKho { ChiTietNhaps = [dong] }));
    }

    [Fact]
    public async Task TuChoiPhieuRongVaDuLieuVuotGioiHan()
    {
        var phieu = new NhapKho();
        await Assert.ThrowsAsync<ArgumentException>(() => bus.TaoPhieuNhapAsync(phieu));
        var dong = new ChiTietNhap { MaSanPham = 1, SoLuong = 1, DonGia = 1.005m };
        phieu.ChiTietNhaps.Add(dong);
        await Assert.ThrowsAsync<ArgumentException>(() => bus.TaoPhieuNhapAsync(phieu));
        dong.DonGia = 0;
        phieu.GhiChu = new string('a', 256);
        await Assert.ThrowsAsync<ArgumentException>(() => bus.TaoPhieuNhapAsync(phieu));
        phieu.GhiChu = null;
        phieu.ChiTietNhaps.Add(new ChiTietNhap { MaSanPham = 1, SoLuong = int.MaxValue });
        await Assert.ThrowsAsync<ArgumentException>(() => bus.TaoPhieuNhapAsync(phieu));
    }

    [Fact]
    public void TuChoiNgayDaoNguoc()
    {
        Assert.Throws<ArgumentException>(() => { _ = bus.LocTheoNgayAsync(DateTime.Today, DateTime.Today.AddDays(-1)); });
    }

    // BUS phải dừng trước khi gọi DAO cho các đầu vào sai.
    private sealed class KhongGhiDao : INhapKhoDAO
    {
        public Task<int> InsertReceiptAsync(NhapKho nhap) => throw new NotSupportedException();
        public Task<List<NhapKho>> GetAllAsync() => throw new NotSupportedException();
        public Task<List<NhapKho>> GetByDateAsync(DateTime tu, DateTime truoc) => throw new NotSupportedException();
        public Task<NhapKho?> GetByIdAsync(int ma) => throw new NotSupportedException();
        public Task<List<ChiTietNhap>> GetDetailsAsync(int ma) => throw new NotSupportedException();
    }
}
