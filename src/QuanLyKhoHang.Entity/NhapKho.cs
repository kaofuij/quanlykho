namespace QuanLyKhoHang.Entity;

/// <summary>Dữ liệu phiếu nhập dùng chung; nghiệp vụ nhập kho do TV2 phụ trách.</summary>
public class NhapKho
{
    public int MaNhap { get; set; }
    public DateTime NgayNhap { get; set; }
    public string? GhiChu { get; set; }

    public ICollection<ChiTietNhap> ChiTietNhaps { get; set; } = new List<ChiTietNhap>();
}
