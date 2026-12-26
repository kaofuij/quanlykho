using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

/// <summary>
/// Tầng nghiệp vụ cho module Thống kê &amp; Báo cáo.
/// Kiểm tra điều kiện đầu vào và điều phối dữ liệu từ ThongKeDAO lên FrmThongKe.
/// </summary>
public class ThongKeBUS : IThongKeBUS
{
    private readonly ThongKeDAO dao;

    public ThongKeBUS() : this(new ThongKeDAO())
    {
    }

    public ThongKeBUS(ThongKeDAO dao)
    {
        ArgumentNullException.ThrowIfNull(dao);
        this.dao = dao;
    }

    public Task<int> LayTongSanPhamAsync() => dao.LayTongSanPhamAsync();

    public Task<int> LayTongTonKhoAsync() => dao.LayTongTonKhoAsync();

    public Task<int> LayTongPhieuNhapAsync() => dao.LayTongPhieuNhapAsync();

    public Task<int> LayTongPhieuXuatAsync() => dao.LayTongPhieuXuatAsync();

    public async Task<BaoCao> LayThongKeTongQuanAsync()
    {
        var tongSanPham = await dao.LayTongSanPhamAsync();
        var tongTonKho = await dao.LayTongTonKhoAsync();
        var tongPhieuNhap = await dao.LayTongPhieuNhapAsync();
        var tongPhieuXuat = await dao.LayTongPhieuXuatAsync();

        return new BaoCao
        {
            TongSanPham = tongSanPham,
            TongTonKho = tongTonKho,
            TongPhieuNhap = tongPhieuNhap,
            TongPhieuXuat = tongPhieuXuat
        };
    }

    public Task<List<BaoCao>> LayThongKeNhapAsync(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return dao.LayThongKeNhapAsync(tuNgay, denNgay);
    }

    public Task<List<BaoCao>> LayThongKeXuatAsync(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return dao.LayThongKeXuatAsync(tuNgay, denNgay);
    }

    private static void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
        {
            throw new ArgumentException("Từ ngày không được lớn hơn đến ngày.", nameof(tuNgay));
        }
    }
}
