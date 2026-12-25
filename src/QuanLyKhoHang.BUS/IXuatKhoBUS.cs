using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public interface IXuatKhoBUS
{
    List<XuatKho> GetAll();
    List<XuatKho> GetByDateRange(DateTime tuNgay, DateTime denNgay);
    XuatKho? GetById(int maXuat);
    List<ChiTietXuat> GetChiTietXuat(int maXuat);
    List<SanPham> GetDanhSachSanPham();
    SanPham? GetSanPhamById(int maSP);
    bool KiemTraTonKho(int maSP, int soLuong);
    decimal TinhTongTien(XuatKho? xuat);
    int TaoPhieuXuat(XuatKho xuat);
}
