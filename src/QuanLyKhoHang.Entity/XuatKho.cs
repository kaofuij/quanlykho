namespace QuanLyKhoHang.Entity;

/// <summary>Dữ liệu phiếu xuất dùng chung; nghiệp vụ xuất kho do TV3 phụ trách.</summary>
public class XuatKho
{
    public int MaXuat { get; set; }
    public DateTime NgayXuat { get; set; }
    public string? GhiChu { get; set; }

    public ICollection<ChiTietXuat> ChiTietXuats { get; set; } = new List<ChiTietXuat>();
}
