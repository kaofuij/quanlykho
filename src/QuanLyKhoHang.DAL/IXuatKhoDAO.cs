using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

public interface IXuatKhoDAO
{
    List<XuatKho> GetAll();
    List<XuatKho> GetByDateRange(DateTime tuNgay, DateTime denNgay);
    XuatKho? GetById(int maXuat);
    List<ChiTietXuat> GetDetails(int maXuat);
    List<SanPham> GetActiveProducts();
    SanPham? GetProductById(int maSanPham);
    int InsertReceipt(XuatKho xuat);
}
