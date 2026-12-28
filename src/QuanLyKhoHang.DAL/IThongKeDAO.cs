using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

/// <summary>Hợp đồng truy cập dữ liệu cho module Thống kê &amp; Báo cáo.</summary>
public interface IThongKeDAO
{
    Task<int> LayTongSanPhamAsync();
    Task<int> LayTongTonKhoAsync();
    Task<int> LayTongPhieuNhapAsync();
    Task<int> LayTongPhieuXuatAsync();
    Task<List<BaoCao>> LayThongKeNhapAsync(DateTime tuNgay, DateTime denNgay);
    Task<List<BaoCao>> LayThongKeXuatAsync(DateTime tuNgay, DateTime denNgay);
    Task<List<SanPham>> LayDanhSachTonKhoAsync();
}
