using Microsoft.Extensions.DependencyInjection;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Unit")]
public sealed class ThongKeBusTests
{
    private readonly InMemoryThongKeDao _dao = new();
    private readonly ThongKeBUS _bus;

    public ThongKeBusTests()
    {
        _bus = new ThongKeBUS(_dao);
    }

    [Theory]
    [InlineData(0, MucCanhBaoTonKho.HetHang, "Hết hàng")]
    [InlineData(1, MucCanhBaoTonKho.SapHetHang, "Sắp hết hàng")]
    [InlineData(10, MucCanhBaoTonKho.SapHetHang, "Sắp hết hàng")]
    [InlineData(11, MucCanhBaoTonKho.BinhThuong, "Bình thường")]
    [InlineData(100, MucCanhBaoTonKho.BinhThuong, "Bình thường")]
    [InlineData(101, MucCanhBaoTonKho.ThuaHang, "Thừa hàng")]
    public void PhanLoaiTonKho_KiemTraCacNguong_PhanLoaiChinhXac(
        int soLuongTon,
        MucCanhBaoTonKho expectedMuc,
        string expectedTinhTrang)
    {
        var (muc, tinhTrang, canhBao) = ThongKeBUS.PhanLoaiTonKho(soLuongTon);

        Assert.Equal(expectedMuc, muc);
        Assert.Equal(expectedTinhTrang, tinhTrang);
        Assert.False(string.IsNullOrWhiteSpace(canhBao));
    }

    [Fact]
    public async Task LayTinhTrangTonKhoAsync_GomCaSanPhamNgungKinhDoanhVaSapXepTheoMucDoCanhBao()
    {
        _dao.Seed(
            new SanPham { MaSanPham = 1, TenSanPham = "Sản phẩm bình thường", SoLuongTon = 25, TrangThai = true },
            new SanPham { MaSanPham = 2, TenSanPham = "Sản phẩm hết hàng", SoLuongTon = 0, TrangThai = false },
            new SanPham { MaSanPham = 3, TenSanPham = "Sản phẩm sắp hết", SoLuongTon = 5, TrangThai = true },
            new SanPham { MaSanPham = 4, TenSanPham = "Sản phẩm thừa hàng", SoLuongTon = 150, TrangThai = true });

        var ketQua = await _bus.LayTinhTrangTonKhoAsync();

        Assert.Equal(4, ketQua.Count);
        Assert.Equal(MucCanhBaoTonKho.HetHang, ketQua[0].MucCanhBao);
        Assert.Equal("Ngừng kinh doanh", ketQua[0].TrangThaiKinhDoanh);
        Assert.Equal(MucCanhBaoTonKho.SapHetHang, ketQua[1].MucCanhBao);
        Assert.Equal(MucCanhBaoTonKho.ThuaHang, ketQua[2].MucCanhBao);
        Assert.Equal(MucCanhBaoTonKho.BinhThuong, ketQua[3].MucCanhBao);
    }

    [Fact]
    public async Task LayCanhBaoTonKhoAsync_ChiTraVeSanPhamHetSapHetVaThuaHang()
    {
        _dao.Seed(
            new SanPham { MaSanPham = 1, TenSanPham = "Bình thường", SoLuongTon = 20, TrangThai = true },
            new SanPham { MaSanPham = 2, TenSanPham = "Hết hàng", SoLuongTon = 0, TrangThai = true },
            new SanPham { MaSanPham = 3, TenSanPham = "Thừa hàng", SoLuongTon = 60, TrangThai = true });

        var canhBao = await _bus.LayCanhBaoTonKhoAsync(nguongThuaHang: 50);

        Assert.Equal(2, canhBao.Count);
        Assert.DoesNotContain(canhBao, x => x.MucCanhBao == MucCanhBaoTonKho.BinhThuong);
        Assert.Contains(canhBao, x => x.MaSanPham == 2 && x.MucCanhBao == MucCanhBaoTonKho.HetHang);
        Assert.Contains(canhBao, x => x.MaSanPham == 3 && x.MucCanhBao == MucCanhBaoTonKho.ThuaHang);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task LayTinhTrangTonKhoAsync_NguongThuaHangKhongHopLe_NemArgumentException(int nguong)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _bus.LayTinhTrangTonKhoAsync(nguong));
    }

    [Fact]
    public async Task LayThongKeNhapAsync_TuNgayLonHonDenNgay_NemArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _bus.LayThongKeNhapAsync(new DateTime(2026, 12, 25), new DateTime(2026, 12, 20)));
    }

    [Fact]
    public void AddQuanLyKho_ResolveThongKeBus_KhongBiLoiAmbiguousConstructor()
    {
        var services = new ServiceCollection();
        services.AddQuanLyKho();
        services.AddSingleton(new AppDbContextFactory("Server=localhost;Database=quanlykho;Uid=root;Pwd=test;"));
        using var provider = services.BuildServiceProvider();

        var bus = provider.GetRequiredService<ThongKeBUS>();

        Assert.NotNull(bus);
    }

    private sealed class InMemoryThongKeDao : IThongKeDAO
    {
        private readonly List<SanPham> _sanPhams = [];

        public void Seed(params SanPham[] items) => _sanPhams.AddRange(items);

        public Task<int> LayTongSanPhamAsync() => Task.FromResult(_sanPhams.Count);

        public Task<int> LayTongTonKhoAsync() => Task.FromResult(_sanPhams.Sum(x => x.SoLuongTon));

        public Task<int> LayTongPhieuNhapAsync() => Task.FromResult(0);

        public Task<int> LayTongPhieuXuatAsync() => Task.FromResult(0);

        public Task<List<BaoCao>> LayThongKeNhapAsync(DateTime tuNgay, DateTime denNgay) =>
            Task.FromResult(new List<BaoCao>());

        public Task<List<BaoCao>> LayThongKeXuatAsync(DateTime tuNgay, DateTime denNgay) =>
            Task.FromResult(new List<BaoCao>());

        public Task<List<SanPham>> LayDanhSachTonKhoAsync() =>
            Task.FromResult(_sanPhams.OrderBy(sp => sp.SoLuongTon).ThenBy(sp => sp.TenSanPham).ToList());
    }
}
