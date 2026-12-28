using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

/// <summary>
/// Truy cập dữ liệu thống kê và báo cáo qua EF Core.
/// Mỗi thao tác tạo một AppDbContext riêng và giải phóng ngay sau khi truy vấn xong.
/// </summary>
public class ThongKeDAO : IThongKeDAO
{
    private readonly Func<AppDbContext> createContext;

    public ThongKeDAO()
    {
        createContext = () => AppDbContextFactory.FromEnvironment().CreateDbContext();
    }

    public ThongKeDAO(AppDbContextFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        createContext = factory.CreateDbContext;
    }

    public async Task<int> LayTongSanPhamAsync()
    {
        await using var context = createContext();
        return await context.SanPhams
            .AsNoTracking()
            .CountAsync();
    }

    public async Task<int> LayTongTonKhoAsync()
    {
        await using var context = createContext();
        return await context.SanPhams
            .AsNoTracking()
            .SumAsync(sp => (int?)sp.SoLuongTon) ?? 0;
    }

    public async Task<int> LayTongPhieuNhapAsync()
    {
        await using var context = createContext();
        return await context.NhapKhos
            .AsNoTracking()
            .CountAsync();
    }

    public async Task<int> LayTongPhieuXuatAsync()
    {
        await using var context = createContext();
        return await context.XuatKhos
            .AsNoTracking()
            .CountAsync();
    }

    public async Task<List<BaoCao>> LayThongKeNhapAsync(DateTime tuNgay, DateTime denNgay)
    {
        var start = tuNgay.Date;
        var endExclusive = denNgay.Date.AddDays(1);

        await using var context = createContext();
        return await context.NhapKhos
            .AsNoTracking()
            .Where(nk => nk.NgayNhap >= start && nk.NgayNhap < endExclusive)
            .Join(
                context.ChiTietNhaps.AsNoTracking(),
                nk => nk.MaNhap,
                ct => ct.MaNhap,
                (nk, ct) => new
                {
                    nk.MaNhap,
                    nk.NgayNhap,
                    nk.GhiChu,
                    ct.SoLuong,
                    ThanhTien = ct.SoLuong * ct.DonGia
                })
            .GroupBy(x => new { x.MaNhap, x.NgayNhap, x.GhiChu })
            .Select(g => new BaoCao
            {
                MaPhieu = g.Key.MaNhap.ToString(),
                Ngay = g.Key.NgayNhap,
                GhiChu = g.Key.GhiChu,
                TongSoLuong = g.Sum(x => x.SoLuong),
                TongTien = g.Sum(x => x.ThanhTien),
                LoaiPhieu = "Nhập"
            })
            .OrderByDescending(bc => bc.Ngay)
            .ToListAsync();
    }

    public async Task<List<BaoCao>> LayThongKeXuatAsync(DateTime tuNgay, DateTime denNgay)
    {
        var start = tuNgay.Date;
        var endExclusive = denNgay.Date.AddDays(1);

        await using var context = createContext();
        return await context.XuatKhos
            .AsNoTracking()
            .Where(xk => xk.NgayXuat >= start && xk.NgayXuat < endExclusive)
            .Join(
                context.ChiTietXuats.AsNoTracking(),
                xk => xk.MaXuat,
                ct => ct.MaXuat,
                (xk, ct) => new
                {
                    xk.MaXuat,
                    xk.NgayXuat,
                    xk.GhiChu,
                    ct.SoLuong,
                    ThanhTien = ct.SoLuong * ct.DonGia
                })
            .GroupBy(x => new { x.MaXuat, x.NgayXuat, x.GhiChu })
            .Select(g => new BaoCao
            {
                MaPhieu = g.Key.MaXuat.ToString(),
                Ngay = g.Key.NgayXuat,
                GhiChu = g.Key.GhiChu,
                TongSoLuong = g.Sum(x => x.SoLuong),
                TongTien = g.Sum(x => x.ThanhTien),
                LoaiPhieu = "Xuất"
            })
            .OrderByDescending(bc => bc.Ngay)
            .ToListAsync();
    }

    public async Task<List<SanPham>> LayDanhSachTonKhoAsync()
    {
        await using var context = createContext();
        return await context.SanPhams
            .AsNoTracking()
            .OrderBy(sp => sp.SoLuongTon)
            .ThenBy(sp => sp.TenSanPham)
            .ToListAsync();
    }
}
