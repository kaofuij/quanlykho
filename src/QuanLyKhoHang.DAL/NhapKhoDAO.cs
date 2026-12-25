using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

public sealed class NhapKhoDAO : INhapKhoDAO
{
    private readonly AppDbContextFactory factory;

    public NhapKhoDAO(AppDbContextFactory factory)
    {
        this.factory = factory;
    }

    public async Task<List<NhapKho>> GetAllAsync()
    {
        await using var db = factory.CreateDbContext();
        return await db.NhapKhos.AsNoTracking()
            .OrderByDescending(p => p.NgayNhap).ThenByDescending(p => p.MaNhap)
            .ToListAsync();
    }

    public async Task<List<NhapKho>> GetByDateAsync(DateTime tuNgay, DateTime truocNgay)
    {
        await using var db = factory.CreateDbContext();
        return await db.NhapKhos.AsNoTracking()
            .Where(p => p.NgayNhap >= tuNgay && p.NgayNhap < truocNgay)
            .OrderByDescending(p => p.NgayNhap).ThenByDescending(p => p.MaNhap)
            .ToListAsync();
    }

    public async Task<NhapKho?> GetByIdAsync(int maNhap)
    {
        await using var db = factory.CreateDbContext();
        return await db.NhapKhos.AsNoTracking()
            .Include(p => p.ChiTietNhaps).ThenInclude(d => d.SanPham)
            .SingleOrDefaultAsync(p => p.MaNhap == maNhap);
    }

    public async Task<List<ChiTietNhap>> GetDetailsAsync(int maNhap)
    {
        await using var db = factory.CreateDbContext();
        // Vẫn lấy tên sản phẩm đã ngừng kinh doanh. Đơn giá nằm trên dòng nhập.
        return await db.ChiTietNhaps.AsNoTracking().Include(d => d.SanPham)
            .Where(d => d.MaNhap == maNhap).OrderBy(d => d.MaChiTietNhap)
            .ToListAsync();
    }

    public async Task<int> InsertReceiptAsync(NhapKho nhap)
    {
        // Chỉ chép dữ liệu cần lưu. EF không được thêm lại sản phẩm từ Form.
        var phieu = new NhapKho
        {
            NgayNhap = nhap.NgayNhap,
            GhiChu = nhap.GhiChu?.Trim(),
            ChiTietNhaps = nhap.ChiTietNhaps.Select(d => new ChiTietNhap
            {
                MaSanPham = d.MaSanPham, SoLuong = d.SoLuong, DonGia = d.DonGia
            }).ToList()
        };

        await using var db = factory.CreateDbContext();
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            // Cộng tồn trước khi ghi chi tiết để lấy khóa ghi ngay trên từng sản phẩm.
            // Luôn xử lý theo mã tăng dần để hai phiếu không khóa theo thứ tự ngược nhau.
            var nhomHang = phieu.ChiTietNhaps.GroupBy(d => d.MaSanPham).OrderBy(g => g.Key);
            foreach (var nhom in nhomHang)
            {
                int soLuong = nhom.Sum(d => d.SoLuong);
                int tonToiDa = int.MaxValue - soLuong;

                // EF truyền tham số riêng. MySQL cộng vào tồn mới nhất, không dùng tồn trên màn hình.
                int soDong = await db.Database.ExecuteSqlInterpolatedAsync($@"
                    UPDATE `SanPham` SET `SoLuongTon` = `SoLuongTon` + {soLuong}
                    WHERE `MaSanPham` = {nhom.Key} AND `TrangThai` = 1 AND `SoLuongTon` <= {tonToiDa}");
                if (soDong != 1)
                    throw new InvalidOperationException(
                        $"Sản phẩm #{nhom.Key} không tồn tại, đã ngừng kinh doanh hoặc vượt giới hạn tồn.");
            }

            // EF sinh MaNhap và gắn vào từng chi tiết. Hai dòng khác giá vẫn lưu riêng.
            db.NhapKhos.Add(phieu);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return phieu.MaNhap;
        }
        catch
        {
            // Một dòng lỗi thì hoàn tác cả các lần tăng tồn trước đó.
            await transaction.RollbackAsync();
            throw;
        }
    }
}
