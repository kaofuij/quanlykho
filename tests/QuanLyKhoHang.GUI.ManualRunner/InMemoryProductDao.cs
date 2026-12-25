using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;
using QuanLyKhoHang.GUI.Forms;

namespace QuanLyKhoHang.GUI.ManualRunner;

/// <summary>Dữ liệu minh họa chỉ dùng cho smoke test; chế độ chạy bình thường dùng MySQL thật.</summary>
internal sealed class InMemoryProductDao : ISanPhamDAO
{
    private readonly object gate = new();
    private readonly List<SanPham> products =
    [
        new() { MaSanPham = 1, TenSanPham = "Gạo ST25 – túi 5 kg", DanhMuc = "Thực phẩm", DonViTinh = "túi", SoLuongTon = 70, GiaNhap = 125000m, GiaBan = 155000m },
        new() { MaSanPham = 2, TenSanPham = "Cà phê nguyên hạt", DanhMuc = "Đồ uống", DonViTinh = "gói", SoLuongTon = 24, GiaNhap = 85000m, GiaBan = 110000m },
        new() { MaSanPham = 3, TenSanPham = "Bình giữ nhiệt 500 ml", DanhMuc = "Gia dụng", DonViTinh = "cái", SoLuongTon = 8, GiaNhap = 95000m, GiaBan = 139000m, TrangThai = false }
    ];
    private int nextId = 4;
    public bool ThrowOnRead { get; set; }
    public bool FailRefreshAfterNextWrite { get; set; }
    public int WriteCount { get; private set; }
    public List<SanPham> GetAll() => Search("", null, null);
    public Task<List<SanPham>> GetActiveAsync() => Task.FromResult(Filter(null, true));
    public SanPham? GetById(int id) { lock (gate) return products.Where(p => p.MaSanPham == id).Select(Copy).SingleOrDefault(); }
    public int Insert(SanPham sp)
    {
        lock (gate)
        {
            var copy = Copy(sp); copy.MaSanPham = nextId++; copy.SoLuongTon = 0;
            products.Add(copy); WriteCount++;
            if (FailRefreshAfterNextWrite) { FailRefreshAfterNextWrite = false; ThrowOnRead = true; }
            return copy.MaSanPham;
        }
    }
    public void Update(SanPham sp)
    {
        lock (gate)
        {
            var index = products.FindIndex(p => p.MaSanPham == sp.MaSanPham);
            if (index < 0) throw new InvalidOperationException("Sản phẩm không tồn tại.");
            var copy = Copy(sp); copy.SoLuongTon = products[index].SoLuongTon;
            products[index] = copy; WriteCount++;
        }
    }
    public void Delete(int id)
    {
        lock (gate)
        {
            var current = products.Single(p => p.MaSanPham == id);
            if (id <= 3) current.TrangThai = false; else products.Remove(current);
            WriteCount++;
        }
    }
    public List<SanPham> Search(string keyword) => Search(keyword, null, null);
    public List<SanPham> Filter(string? category, bool? state) => Search("", category, state);
    public List<SanPham> Search(string keyword, string? category, bool? state)
    {
        if (ThrowOnRead) throw new IOException("Test database error: Password=private-test-value");
        lock (gate)
        {
            return products.Where(p => (keyword.Length == 0 || p.TenSanPham.Contains(keyword, StringComparison.OrdinalIgnoreCase) || p.MaSanPham.ToString() == keyword)
                && (category is null || p.DanhMuc == category) && (!state.HasValue || p.TrangThai == state))
                .Select(Copy).ToList();
        }
    }
    private static SanPham Copy(SanPham sp) => new()
    {
        MaSanPham = sp.MaSanPham, TenSanPham = sp.TenSanPham, DanhMuc = sp.DanhMuc, DonViTinh = sp.DonViTinh,
        SoLuongTon = sp.SoLuongTon, GiaNhap = sp.GiaNhap, GiaBan = sp.GiaBan, TrangThai = sp.TrangThai
    };
}

internal sealed class RecordingDialogs : IProductDialogs
{
    public bool ConfirmResult { get; set; } = true;
    public List<string> Errors { get; } = [];
    public bool ConfirmDelete(IWin32Window owner, string message) => ConfirmResult;
    public void ShowError(IWin32Window owner, string message) => Errors.Add(message);
}
