using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

public interface INhapKhoDAO
{
    Task<List<NhapKho>> GetAllAsync();
    Task<List<NhapKho>> GetByDateAsync(DateTime tuNgay, DateTime truocNgay);
    Task<NhapKho?> GetByIdAsync(int maNhap);
    Task<List<ChiTietNhap>> GetDetailsAsync(int maNhap);
    Task<int> InsertReceiptAsync(NhapKho nhap);
}
