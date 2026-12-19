namespace QuanLyKhoHang.Entity;

/// <summary>Một dòng hàng của phiếu nhập, lưu đơn giá tại thời điểm giao dịch.</summary>
public class ChiTietNhap
{
    public int MaChiTietNhap { get; set; }
    public int MaNhap { get; set; }
    public int MaSanPham { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }

    public NhapKho NhapKho { get; set; } = null!;
    public SanPham SanPham { get; set; } = null!;
}
