using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

public interface ISanPhamDAO
{
    List<SanPham> GetAll();
    Task<List<SanPham>> GetActiveAsync();
    SanPham? GetById(int maSP);
    int Insert(SanPham sp);
    void Update(SanPham sp);
    void Delete(int maSP);
    List<SanPham> Search(string keyword);
    List<SanPham> Search(string keyword, string? danhMuc, bool? trangThai);
    List<SanPham> Filter(string? danhMuc, bool? trangThai);
}
