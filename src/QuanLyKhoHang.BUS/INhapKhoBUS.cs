using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public interface INhapKhoBUS
{
    Task<List<NhapKho>> GetAllAsync();
    Task<List<NhapKho>> LocTheoNgayAsync(DateTime tuNgay, DateTime denNgay);
    Task<NhapKho?> GetByIdAsync(int maNhap);
    Task<List<ChiTietNhap>> GetChiTietNhapAsync(int maNhap);
    Task<int> TaoPhieuNhapAsync(NhapKho nhap);
    void KiemTraDong(ChiTietNhap dong);
    decimal TinhTongTien(NhapKho nhap);
}
