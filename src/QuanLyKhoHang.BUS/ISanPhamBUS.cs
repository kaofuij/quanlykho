using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public interface ISanPhamBUS
{
    List<SanPham> GetAll();
    Task<List<SanPham>> LayDangKinhDoanhAsync();
    SanPham? GetById(int maSP);
    int ThemSanPham(SanPham sp);
    void SuaSanPham(SanPham sp);
    void XoaSanPham(int maSP);
    List<SanPham> TimKiemSanPham(string keyword);
    List<SanPham> TimKiemSanPham(string keyword, string? danhMuc, bool? trangThai);
    List<SanPham> LocSanPham(string? danhMuc, bool? trangThai);
}
