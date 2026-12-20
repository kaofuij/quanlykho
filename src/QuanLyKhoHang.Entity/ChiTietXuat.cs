namespace QuanLyKhoHang.Entity;

/// <summary>Một dòng hàng của phiếu xuất, lưu đơn giá tại thời điểm giao dịch.</summary>
public class ChiTietXuat
{
    public int MaChiTietXuat { get; set; }
    public int MaXuat { get; set; }
    public int MaSanPham { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }

    public XuatKho XuatKho { get; set; } = null!;
    public SanPham SanPham { get; set; } = null!;
}
