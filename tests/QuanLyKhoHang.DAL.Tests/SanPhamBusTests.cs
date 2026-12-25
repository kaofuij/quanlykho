using System.Globalization;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Unit")]
public sealed class SanPhamBusTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_is_rejected_before_accessing_database(string? name)
    {
        var dao = new RecordingDao();
        var bus = new SanPhamBUS(dao);
        Assert.Throws<ArgumentException>(() => bus.ThemSanPham(new SanPham { TenSanPham = name! }));
        Assert.Equal(0, dao.Calls);
    }

    [Fact]
    public void Name_beyond_schema_limit_is_rejected()
    {
        var dao = new RecordingDao();
        Assert.Throws<ArgumentException>(() => new SanPhamBUS(dao).ThemSanPham(new SanPham { TenSanPham = new string('a', 151) }));
        Assert.Equal(0, dao.Calls);
    }

    [Theory]
    [InlineData("-0.01", "1")]
    [InlineData("1", "-0.01")]
    [InlineData("10000000000000", "1")]
    [InlineData("1", "10000000000000")]
    [InlineData("1.001", "1")]
    [InlineData("1", "1.001")]
    public void Invalid_money_is_rejected_before_accessing_database(string import, string sale)
    {
        var dao = new RecordingDao();
        var product = new SanPham
        {
            TenSanPham = "Hợp lệ",
            GiaNhap = decimal.Parse(import, CultureInfo.InvariantCulture),
            GiaBan = decimal.Parse(sale, CultureInfo.InvariantCulture)
        };
        Assert.Throws<ArgumentException>(() => new SanPhamBUS(dao).ThemSanPham(product));
        Assert.Equal(0, dao.Calls);
    }

    [Theory]
    [InlineData(101, 1)]
    [InlineData(1, 31)]
    public void Optional_fields_respect_schema_limits(int categoryLength, int unitLength)
    {
        var dao = new RecordingDao();
        Assert.Throws<ArgumentException>(() => new SanPhamBUS(dao).ThemSanPham(new SanPham
        {
            TenSanPham = "Sản phẩm", DanhMuc = new string('a', categoryLength), DonViTinh = new string('b', unitLength)
        }));
        Assert.Equal(0, dao.Calls);
    }

    [Fact]
    public void Insert_normalizes_a_copy_and_does_not_accept_stock_or_entity_graph()
    {
        var dao = new RecordingDao();
        var input = new SanPham
        {
            TenSanPham = "  Cà phê  ", DanhMuc = "  Đồ uống ", DonViTinh = " hộp ", SoLuongTon = 777,
            ChiTietNhaps = [new ChiTietNhap { SoLuong = 10 }]
        };
        Assert.Equal(42, new SanPhamBUS(dao).ThemSanPham(input));
        Assert.NotSame(input, dao.LastProduct);
        Assert.Equal("Cà phê", dao.LastProduct!.TenSanPham);
        Assert.Equal("Đồ uống", dao.LastProduct.DanhMuc);
        Assert.Equal("hộp", dao.LastProduct.DonViTinh);
        Assert.Equal(0, dao.LastProduct.SoLuongTon);
        Assert.Empty(dao.LastProduct.ChiTietNhaps);
        Assert.Equal(777, input.SoLuongTon);
        Assert.Equal("  Cà phê  ", input.TenSanPham);
    }

    [Fact]
    public void Valid_boundaries_and_optional_blanks_are_supported()
    {
        var dao = new RecordingDao();
        var bus = new SanPhamBUS(dao);
        bus.ThemSanPham(new SanPham
        {
            TenSanPham = new string('a', 150), DanhMuc = new string('b', 100), DonViTinh = new string('c', 30),
            GiaNhap = SanPhamBUS.GiaToiDa, GiaBan = 0, TrangThai = false
        });
        Assert.False(dao.LastProduct!.TrangThai);
        bus.ThemSanPham(new SanPham { TenSanPham = "Hàng hóa", DanhMuc = "  ", DonViTinh = " " });
        Assert.Null(dao.LastProduct!.DanhMuc);
        Assert.Null(dao.LastProduct.DonViTinh);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Invalid_identifiers_are_rejected(int id)
    {
        var dao = new RecordingDao();
        var bus = new SanPhamBUS(dao);
        Assert.Throws<ArgumentException>(() => bus.GetById(id));
        Assert.Throws<ArgumentException>(() => bus.XoaSanPham(id));
        Assert.Throws<ArgumentException>(() => bus.SuaSanPham(new SanPham { MaSanPham = id, TenSanPham = "Hàng hóa" }));
        Assert.Equal(0, dao.Calls);
    }

    [Fact]
    public void Caller_cannot_supply_a_new_product_identifier()
    {
        var dao = new RecordingDao();
        Assert.Throws<ArgumentException>(() => new SanPhamBUS(dao).ThemSanPham(new SanPham { MaSanPham = 99, TenSanPham = "Hàng hóa" }));
        Assert.Equal(0, dao.Calls);
    }

    [Fact]
    public void Null_input_is_rejected_and_combined_search_is_normalized()
    {
        var dao = new RecordingDao();
        var bus = new SanPhamBUS(dao);
        Assert.Throws<ArgumentNullException>(() => bus.ThemSanPham(null!));
        Assert.Throws<ArgumentNullException>(() => bus.SuaSanPham(null!));
        bus.TimKiemSanPham("  cà phê  ", " Đồ uống ", false);
        Assert.Equal(("cà phê", "Đồ uống", false), dao.LastSearch);
    }

    private sealed class RecordingDao : ISanPhamDAO
    {
        public int Calls { get; private set; }
        public SanPham? LastProduct { get; private set; }
        public (string, string?, bool?) LastSearch { get; private set; }
        public List<SanPham> GetAll() { Calls++; return []; }
        public Task<List<SanPham>> GetActiveAsync() => Task.FromResult(Filter(null, true));
        public SanPham? GetById(int id) { Calls++; return null; }
        public int Insert(SanPham sp) { Calls++; LastProduct = sp; return 42; }
        public void Update(SanPham sp) { Calls++; LastProduct = sp; }
        public void Delete(int id) { Calls++; }
        public List<SanPham> Search(string keyword) => Search(keyword, null, null);
        public List<SanPham> Filter(string? category, bool? state) => Search("", category, state);
        public List<SanPham> Search(string keyword, string? category, bool? state)
        { Calls++; LastSearch = (keyword, category, state); return []; }
    }
}
