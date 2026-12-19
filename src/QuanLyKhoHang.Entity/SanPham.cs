namespace QuanLyKhoHang.Entity;

/// <summary>Thông tin sản phẩm. Tồn kho chỉ thay đổi qua nghiệp vụ nhập/xuất.</summary>
public class SanPham
{
    public int MaSanPham { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public string? DanhMuc { get; set; }
    public string? DonViTinh { get; set; }
    public int SoLuongTon { get; set; }
    public decimal GiaNhap { get; set; }
    public decimal GiaBan { get; set; }
    public bool TrangThai { get; set; } = true;

    public ICollection<ChiTietNhap> ChiTietNhaps { get; set; } = new List<ChiTietNhap>();
    public ICollection<ChiTietXuat> ChiTietXuats { get; set; } = new List<ChiTietXuat>();
}
