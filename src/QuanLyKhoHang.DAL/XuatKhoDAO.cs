using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

public sealed class XuatKhoDAO : IXuatKhoDAO
{
    private readonly Func<AppDbContext> createContext;

    public XuatKhoDAO() : this(() => AppDbContextFactory.FromEnvironment().CreateDbContext())
    {
    }

    public XuatKhoDAO(AppDbContextFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        createContext = factory.CreateDbContext;
    }

    public XuatKhoDAO(Func<AppDbContext> contextFactory)
    {
        createContext = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }

    public List<XuatKho> GetAll()
    {
        using var context = createContext();
        return context.XuatKhos
            .AsNoTracking()
            .OrderByDescending(x => x.NgayXuat)
            .ThenByDescending(x => x.MaXuat)
            .ToList();
    }

    public List<XuatKho> GetByDateRange(DateTime tuNgay, DateTime denNgay)
    {
        DateTime start = tuNgay.Date;
        DateTime endExclusive = denNgay.Date.AddDays(1);

        using var context = createContext();
        return context.XuatKhos
            .AsNoTracking()
            .Where(x => x.NgayXuat >= start && x.NgayXuat < endExclusive)
            .OrderByDescending(x => x.NgayXuat)
            .ThenByDescending(x => x.MaXuat)
            .ToList();
    }

    public XuatKho? GetById(int maXuat)
    {
        if (maXuat <= 0)
        {
            return null;
        }

        using var context = createContext();
        return context.XuatKhos
            .AsNoTracking()
            .Include(x => x.ChiTietXuats)
                .ThenInclude(ct => ct.SanPham)
            .SingleOrDefault(x => x.MaXuat == maXuat);
    }

    public List<ChiTietXuat> GetDetails(int maXuat)
    {
        if (maXuat <= 0)
        {
            return new List<ChiTietXuat>();
        }

        using var context = createContext();
        return context.ChiTietXuats
            .AsNoTracking()
            .Include(ct => ct.SanPham)
            .Where(ct => ct.MaXuat == maXuat)
            .OrderBy(ct => ct.MaChiTietXuat)
            .ToList();
    }

    public List<SanPham> GetActiveProducts()
    {
        using var context = createContext();
        return context.SanPhams
            .AsNoTracking()
            .Where(sp => sp.TrangThai)
            .OrderBy(sp => sp.TenSanPham)
            .ThenBy(sp => sp.MaSanPham)
            .ToList();
    }

    public SanPham? GetProductById(int maSanPham)
    {
        if (maSanPham <= 0)
        {
            return null;
        }

        using var context = createContext();
        return context.SanPhams
            .AsNoTracking()
            .SingleOrDefault(sp => sp.MaSanPham == maSanPham);
    }

    /// <summary>
    /// Lưu phiếu xuất, chi tiết xuất và giảm tồn kho nguyên tử trong cùng một transaction.
    /// Xử lý theo mã sản phẩm tăng dần và trừ tồn trực tiếp bằng SQL có điều kiện để tránh âm tồn hoặc mất cập nhật khi đồng thời.
    /// </summary>
    public int InsertReceipt(XuatKho xuat)
    {
        ArgumentNullException.ThrowIfNull(xuat);

        if (xuat.ChiTietXuats == null || xuat.ChiTietXuats.Count == 0)
        {
            throw new InvalidOperationException("Phiếu xuất phải có ít nhất một dòng chi tiết.");
        }

        var tongSoLuongTheoSanPham = new Dictionary<int, long>();
        foreach (var chiTiet in xuat.ChiTietXuats)
        {
            if (chiTiet.MaSanPham <= 0)
            {
                throw new InvalidOperationException("Mã sản phẩm trong chi tiết xuất không hợp lệ.");
            }

            if (chiTiet.SoLuong <= 0)
            {
                throw new InvalidOperationException("Số lượng xuất phải lớn hơn 0.");
            }

            if (chiTiet.DonGia < 0)
            {
                throw new InvalidOperationException("Đơn giá xuất không được âm.");
            }

            tongSoLuongTheoSanPham[chiTiet.MaSanPham] =
                tongSoLuongTheoSanPham.GetValueOrDefault(chiTiet.MaSanPham) + chiTiet.SoLuong;
        }

        using var context = createContext();
        using var transaction = context.Database.BeginTransaction();

        try
        {
            foreach (var item in tongSoLuongTheoSanPham.OrderBy(entry => entry.Key))
            {
                int maSP = item.Key;
                if (item.Value > int.MaxValue)
                {
                    throw new InvalidOperationException($"Tổng số lượng xuất của sản phẩm #{maSP} vượt quá giới hạn.");
                }

                int tongCanXuat = (int)item.Value;

                // Trừ tồn nguyên tử trực tiếp ở database để bảo đảm an toàn đồng thời giữa nhiều phiên xuất.
                int soDong = context.Database.ExecuteSqlInterpolated($@"
                    UPDATE `SanPham` SET `SoLuongTon` = `SoLuongTon` - {tongCanXuat}
                    WHERE `MaSanPham` = {maSP} AND `TrangThai` = 1 AND `SoLuongTon` >= {tongCanXuat}");

                if (soDong != 1)
                {
                    var sanPham = context.SanPhams.AsNoTracking().SingleOrDefault(sp => sp.MaSanPham == maSP);
                    if (sanPham == null)
                    {
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm có mã {maSP}.");
                    }

                    if (!sanPham.TrangThai)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{sanPham.TenSanPham}' đã ngừng kinh doanh, không thể xuất kho.");
                    }

                    throw new InvalidOperationException(
                        $"Sản phẩm '{sanPham.TenSanPham}' không đủ tồn kho (tồn hiện tại: {sanPham.SoLuongTon}, tổng yêu cầu xuất: {tongCanXuat}).");
                }
            }

            var phieuMoi = new XuatKho
            {
                NgayXuat = xuat.NgayXuat == default ? DateTime.Now : xuat.NgayXuat,
                GhiChu = string.IsNullOrWhiteSpace(xuat.GhiChu) ? null : xuat.GhiChu.Trim(),
                ChiTietXuats = xuat.ChiTietXuats
                    .Select(ct => new ChiTietXuat
                    {
                        MaSanPham = ct.MaSanPham,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia
                    })
                    .ToList()
            };

            context.XuatKhos.Add(phieuMoi);
            context.SaveChanges();
            transaction.Commit();

            return phieuMoi.MaXuat;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
