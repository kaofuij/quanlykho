using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public interface IThongKeBUS
{
    Task<BaoCao> LayThongKeTongQuanAsync();
    Task<List<BaoCao>> LayThongKeNhapAsync(DateTime tuNgay, DateTime denNgay);
    Task<List<BaoCao>> LayThongKeXuatAsync(DateTime tuNgay, DateTime denNgay);
}
