using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Unit")]
public sealed class XuatKhoBusTests
{
    private readonly InMemoryXuatKhoDao _dao = new();
    private readonly XuatKhoBUS _bus;

    public XuatKhoBusTests()
    {
        _bus = new XuatKhoBUS(_dao);
    }

    [Fact]
    public void TaoPhieuXuat_SoLuongHopLe_GiamTonKhoVaLuuPhieu()
    {
        var sp = _dao.SeedProduct("Chuột không dây", 35, 250_000m);

        var phieu = new XuatKho
        {
            NgayXuat = new DateTime(2026, 12, 24, 10, 0, 0),
            GhiChu = "Xuất bán lẻ",
            ChiTietXuats =
            [
                new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 10, DonGia = 250_000m }
            ]
        };

        int maXuat = _bus.TaoPhieuXuat(phieu);

        Assert.True(maXuat > 0);
        Assert.Equal(25, _bus.GetSanPhamById(sp.MaSanPham)!.SoLuongTon);
        Assert.Single(_bus.GetChiTietXuat(maXuat));
        Assert.Equal(2_500_000m, _bus.TinhTongTien(phieu));
    }

    [Fact]
    public void TaoPhieuXuat_XuatVuotTon_TuChoiVaGiuNguyenTon()
    {
        var sp = _dao.SeedProduct("Bàn phím cơ", 35, 800_000m);

        var phieu = new XuatKho
        {
            ChiTietXuats =
            [
                new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 40, DonGia = 800_000m }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(phieu));
        Assert.Equal(35, _bus.GetSanPhamById(sp.MaSanPham)!.SoLuongTon);
        Assert.Empty(_bus.GetAll());
    }

    [Fact]
    public void TaoPhieuXuat_HaiDongCungSanPhamVuotTon_TuChoi()
    {
        var sp = _dao.SeedProduct("Tai nghe", 10, 500_000m);

        var phieu = new XuatKho
        {
            ChiTietXuats =
            [
                new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 6, DonGia = 500_000m },
                new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 6, DonGia = 480_000m }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(phieu));
        Assert.Equal(10, _bus.GetSanPhamById(sp.MaSanPham)!.SoLuongTon);
        Assert.Empty(_bus.GetAll());
    }

    [Fact]
    public void TaoPhieuXuat_HaiDongCungSanPhamVuaDuTon_TruTonVeKhong()
    {
        var sp = _dao.SeedProduct("Màn hình", 10, 3_000_000m);

        var phieu = new XuatKho
        {
            ChiTietXuats =
            [
                new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 4, DonGia = 3_000_000m },
                new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 6, DonGia = 2_900_000m }
            ]
        };

        int maXuat = _bus.TaoPhieuXuat(phieu);

        Assert.Equal(0, _bus.GetSanPhamById(sp.MaSanPham)!.SoLuongTon);
        Assert.Equal(2, _bus.GetChiTietXuat(maXuat).Count);
        Assert.Equal(29_400_000m, _bus.TinhTongTien(phieu));
    }

    [Theory]
    [InlineData(0, 1, 5000)]
    [InlineData(1, 0, 5000)]
    [InlineData(1, -2, 5000)]
    [InlineData(1, 1, -1)]
    public void TaoPhieuXuat_DongKhongHopLe_TuChoi(int maSP, int soLuong, decimal donGia)
    {
        _dao.SeedProduct("USB 64GB", 20, 150_000m);

        var phieu = new XuatKho
        {
            ChiTietXuats =
            [
                new ChiTietXuat { MaSanPham = maSP, SoLuong = soLuong, DonGia = donGia }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(phieu));
        Assert.Empty(_bus.GetAll());
    }

    [Fact]
    public void TaoPhieuXuat_PhieuRongHoacGhiChuQuaDaiHoacDonGiaQuaHaiSoLe_TuChoi()
    {
        var sp = _dao.SeedProduct("Chuột", 20, 100_000m);

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(new XuatKho()));

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(new XuatKho
        {
            GhiChu = new string('a', 256),
            ChiTietXuats = [new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 1, DonGia = 100_000m }]
        }));

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(new XuatKho
        {
            ChiTietXuats = [new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 1, DonGia = 10.123m }]
        }));
    }

    [Fact]
    public void TaoPhieuXuat_SanPhamNgungKinhDoanh_TuChoi()
    {
        var spNgung = _dao.SeedProduct("Hàng ngừng bán", 50, 100_000m, trangThai: false);

        Assert.False(_bus.KiemTraTonKho(spNgung.MaSanPham, 1));

        var phieu = new XuatKho
        {
            ChiTietXuats =
            [
                new ChiTietXuat { MaSanPham = spNgung.MaSanPham, SoLuong = 1, DonGia = 100_000m }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => _bus.TaoPhieuXuat(phieu));
    }

    [Fact]
    public void KiemTraTonKho_TraVeDungTrangThai()
    {
        var sp = _dao.SeedProduct("Cáp HDMI", 12, 90_000m);

        Assert.True(_bus.KiemTraTonKho(sp.MaSanPham, 1));
        Assert.True(_bus.KiemTraTonKho(sp.MaSanPham, 12));
        Assert.False(_bus.KiemTraTonKho(sp.MaSanPham, 13));
        Assert.False(_bus.KiemTraTonKho(sp.MaSanPham, 0));
        Assert.False(_bus.KiemTraTonKho(9999, 1));
    }

    [Fact]
    public void GetByDateRange_LocDungPhieuTheoKhoangNgay()
    {
        var sp = _dao.SeedProduct("Loa Bluetooth", 30, 400_000m);

        _bus.TaoPhieuXuat(new XuatKho
        {
            NgayXuat = new DateTime(2026, 12, 20, 9, 0, 0),
            GhiChu = "Phiếu cũ",
            ChiTietXuats = [new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 2, DonGia = 400_000m }]
        });
        _bus.TaoPhieuXuat(new XuatKho
        {
            NgayXuat = new DateTime(2026, 12, 24, 15, 30, 0),
            GhiChu = "Phiếu trong khoảng",
            ChiTietXuats = [new ChiTietXuat { MaSanPham = sp.MaSanPham, SoLuong = 3, DonGia = 400_000m }]
        });

        var result = _bus.GetByDateRange(new DateTime(2026, 12, 22), new DateTime(2026, 12, 25));

        Assert.Single(result);
        Assert.Equal("Phiếu trong khoảng", result[0].GhiChu);
        Assert.Throws<InvalidOperationException>(() =>
            _bus.GetByDateRange(new DateTime(2026, 12, 25), new DateTime(2026, 12, 20)));
    }

    private sealed class InMemoryXuatKhoDao : IXuatKhoDAO
    {
        private readonly List<SanPham> _products = [];
        private readonly List<XuatKho> _receipts = [];
        private int _nextProductId = 1;
        private int _nextReceiptId = 1;
        private int _nextDetailId = 1;

        public SanPham SeedProduct(string ten, int ton, decimal giaBan, bool trangThai = true)
        {
            var sp = new SanPham
            {
                MaSanPham = _nextProductId++,
                TenSanPham = ten,
                DanhMuc = "Điện tử",
                DonViTinh = "Cái",
                SoLuongTon = ton,
                GiaNhap = giaBan * 0.7m,
                GiaBan = giaBan,
                TrangThai = trangThai
            };
            _products.Add(sp);
            return sp;
        }

        public List<XuatKho> GetAll() =>
            _receipts.OrderByDescending(x => x.NgayXuat).ThenByDescending(x => x.MaXuat).ToList();

        public List<XuatKho> GetByDateRange(DateTime tuNgay, DateTime denNgay)
        {
            DateTime start = tuNgay.Date;
            DateTime endExclusive = denNgay.Date.AddDays(1);
            return _receipts
                .Where(x => x.NgayXuat >= start && x.NgayXuat < endExclusive)
                .OrderByDescending(x => x.NgayXuat)
                .ThenByDescending(x => x.MaXuat)
                .ToList();
        }

        public XuatKho? GetById(int maXuat) => _receipts.SingleOrDefault(x => x.MaXuat == maXuat);

        public List<ChiTietXuat> GetDetails(int maXuat) =>
            _receipts.SingleOrDefault(x => x.MaXuat == maXuat)?.ChiTietXuats.ToList() ?? [];

        public List<SanPham> GetActiveProducts() =>
            _products.Where(p => p.TrangThai).OrderBy(p => p.TenSanPham).ToList();

        public SanPham? GetProductById(int maSanPham) =>
            _products.SingleOrDefault(p => p.MaSanPham == maSanPham);

        public int InsertReceipt(XuatKho xuat)
        {
            foreach (var group in xuat.ChiTietXuats.GroupBy(d => d.MaSanPham))
            {
                var sp = _products.Single(p => p.MaSanPham == group.Key);
                sp.SoLuongTon -= group.Sum(d => d.SoLuong);
            }

            var saved = new XuatKho
            {
                MaXuat = _nextReceiptId++,
                NgayXuat = xuat.NgayXuat == default ? DateTime.Now : xuat.NgayXuat,
                GhiChu = xuat.GhiChu?.Trim(),
                ChiTietXuats = xuat.ChiTietXuats.Select(d => new ChiTietXuat
                {
                    MaChiTietXuat = _nextDetailId++,
                    MaSanPham = d.MaSanPham,
                    SoLuong = d.SoLuong,
                    DonGia = d.DonGia,
                    SanPham = _products.Single(p => p.MaSanPham == d.MaSanPham)
                }).ToList()
            };
            _receipts.Add(saved);
            return saved.MaXuat;
        }
    }
}
