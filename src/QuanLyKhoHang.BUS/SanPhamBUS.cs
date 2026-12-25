using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public sealed class SanPhamBUS : ISanPhamBUS
{
    public const decimal GiaToiDa = 9999999999999.99m;
    private readonly ISanPhamDAO dao;

    public SanPhamBUS() : this(new SanPhamDAO()) { }

    public SanPhamBUS(ISanPhamDAO dao)
    {
        ArgumentNullException.ThrowIfNull(dao);
        this.dao = dao;
    }

    public List<SanPham> GetAll() => dao.GetAll();
    public Task<List<SanPham>> LayDangKinhDoanhAsync() => dao.GetActiveAsync();

    public SanPham? GetById(int maSP)
    {
        ValidateId(maSP);
        return dao.GetById(maSP);
    }

    public int ThemSanPham(SanPham sp)
    {
        ArgumentNullException.ThrowIfNull(sp);
        if (sp.MaSanPham != 0) throw new ArgumentException("Mã sản phẩm mới do hệ thống tự cấp.", nameof(sp));
        return dao.Insert(ValidatedCopy(sp, isNew: true));
    }

    public void SuaSanPham(SanPham sp)
    {
        ArgumentNullException.ThrowIfNull(sp);
        ValidateId(sp.MaSanPham);
        dao.Update(ValidatedCopy(sp, isNew: false));
    }

    public void XoaSanPham(int maSP)
    {
        ValidateId(maSP);
        dao.Delete(maSP);
    }

    public List<SanPham> TimKiemSanPham(string keyword) => dao.Search((keyword ?? string.Empty).Trim());

    public List<SanPham> TimKiemSanPham(string keyword, string? danhMuc, bool? trangThai) =>
        dao.Search((keyword ?? string.Empty).Trim(), OptionalText(danhMuc, 100, "Danh mục"), trangThai);

    public List<SanPham> LocSanPham(string? danhMuc, bool? trangThai) =>
        dao.Filter(OptionalText(danhMuc, 100, "Danh mục"), trangThai);

    private static SanPham ValidatedCopy(SanPham sp, bool isNew)
    {
        var name = (sp.TenSanPham ?? string.Empty).Trim();
        if (name.Length == 0) throw new ArgumentException("Tên sản phẩm không được để trống.", nameof(sp));
        if (name.Length > 150) throw new ArgumentException("Tên sản phẩm tối đa 150 ký tự.", nameof(sp));
        ValidatePrice(sp.GiaNhap, "Giá nhập");
        ValidatePrice(sp.GiaBan, "Giá bán");
        return new SanPham
        {
            MaSanPham = isNew ? 0 : sp.MaSanPham,
            TenSanPham = name,
            DanhMuc = OptionalText(sp.DanhMuc, 100, "Danh mục"),
            DonViTinh = OptionalText(sp.DonViTinh, 30, "Đơn vị tính"),
            GiaNhap = sp.GiaNhap,
            GiaBan = sp.GiaBan,
            TrangThai = sp.TrangThai,
            SoLuongTon = 0 // Tồn không phải trường được API sản phẩm phép ghi.
        };
    }

    private static string? OptionalText(string? value, int maxLength, string label)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (value.Length > maxLength) throw new ArgumentException($"{label} tối đa {maxLength} ký tự.");
        return value;
    }

    private static void ValidatePrice(decimal value, string label)
    {
        if (value < 0 || value > GiaToiDa) throw new ArgumentException($"{label} phải từ 0 đến 9.999.999.999.999,99.");
        if (decimal.Round(value, 2) != value) throw new ArgumentException($"{label} chỉ được có tối đa 2 chữ số thập phân.");
    }

    private static void ValidateId(int id)
    {
        if (id <= 0) throw new ArgumentException("Mã sản phẩm phải lớn hơn 0.", nameof(id));
    }
}
