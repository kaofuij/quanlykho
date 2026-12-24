using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL;

/// <summary>Truy cập sản phẩm; mỗi thao tác sử dụng context riêng.</summary>
public sealed class SanPhamDAO : ISanPhamDAO
{
    private readonly Func<AppDbContext> createContext;

    // Chỉ đọc cấu hình khi thực hiện thao tác, không mở kết nối từ constructor của Form.
    public SanPhamDAO() => createContext = () => AppDbContextFactory.FromEnvironment().CreateDbContext();

    public SanPhamDAO(AppDbContextFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        createContext = factory.CreateDbContext;
    }

    public List<SanPham> GetAll() => Search(string.Empty, null, null);

    // Chỉ tải sản phẩm còn kinh doanh cho danh sách chọn khi lập phiếu.
    public async Task<List<SanPham>> GetActiveAsync()
    {
        await using var db = createContext();
        return await db.SanPhams.AsNoTracking().Where(sp => sp.TrangThai)
            .OrderBy(sp => sp.TenSanPham).ThenBy(sp => sp.MaSanPham).ToListAsync();
    }

    public SanPham? GetById(int maSP)
    {
        ValidateId(maSP);
        using var context = createContext();
        return context.SanPhams.AsNoTracking().SingleOrDefault(sp => sp.MaSanPham == maSP);
    }

    public int Insert(SanPham sp)
    {
        ArgumentNullException.ThrowIfNull(sp);
        if (sp.MaSanPham != 0)
        {
            throw new ArgumentException("Mã sản phẩm mới do hệ thống tự cấp.", nameof(sp));
        }

        // Không attach graph/chi tiết hoặc nhận tồn kho từ đối tượng phía giao diện.
        var product = new SanPham { SoLuongTon = 0 };
        CopyEditableFields(sp, product);
        using var context = createContext();
        context.SanPhams.Add(product);
        context.SaveChanges();
        return product.MaSanPham;
    }

    public void Update(SanPham sp)
    {
        ArgumentNullException.ThrowIfNull(sp);
        ValidateId(sp.MaSanPham);
        using var context = createContext();
        var current = context.SanPhams.SingleOrDefault(value => value.MaSanPham == sp.MaSanPham)
            ?? throw MissingProduct();
        // EF chỉ ghi các trường thực sự sửa; tuyệt đối không gán SoLuongTon hoặc EntityState.Modified.
        CopyEditableFields(sp, current);
        try
        {
            context.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw MissingProduct();
        }
    }

    public void Delete(int maSP)
    {
        ValidateId(maSP);
        using var context = createContext();
        using var transaction = context.Database.BeginTransaction(IsolationLevel.ReadCommitted);
        // AsEnumerable tránh EF compose SELECT bên ngoài câu FOR UPDATE.
        // FK của chi tiết cũng khóa đối tượng cha nên giao dịch mới không thể lọt giữa kiểm tra và xóa.
        var current = context.SanPhams
            .FromSqlInterpolated($"SELECT * FROM `SanPham` WHERE `MaSanPham` = {maSP} FOR UPDATE")
            .AsEnumerable().SingleOrDefault() ?? throw MissingProduct();
        var hasHistory = context.ChiTietNhaps.Any(value => value.MaSanPham == maSP)
            || context.ChiTietXuats.Any(value => value.MaSanPham == maSP);
        if (hasHistory)
        {
            current.TrangThai = false;
        }
        else
        {
            context.SanPhams.Remove(current);
        }

        context.SaveChanges();
        transaction.Commit();
    }

    public List<SanPham> Search(string keyword) => Search(keyword, null, null);

    public List<SanPham> Filter(string? danhMuc, bool? trangThai) => Search(string.Empty, danhMuc, trangThai);

    public List<SanPham> Search(string keyword, string? danhMuc, bool? trangThai)
    {
        keyword = (keyword ?? string.Empty).Trim();
        danhMuc = string.IsNullOrWhiteSpace(danhMuc) ? null : danhMuc.Trim();
        using var context = createContext();
        var query = context.SanPhams.AsNoTracking();
        if (keyword.Length > 0)
        {
            if (int.TryParse(keyword, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            {
                query = query.Where(sp => sp.MaSanPham == id || sp.TenSanPham.Contains(keyword));
            }
            else
            {
                query = query.Where(sp => sp.TenSanPham.Contains(keyword));
            }
        }

        if (danhMuc is not null) query = query.Where(sp => sp.DanhMuc == danhMuc);
        if (trangThai.HasValue) query = query.Where(sp => sp.TrangThai == trangThai.Value);
        return query.OrderBy(sp => sp.MaSanPham).ToList();
    }

    private static void CopyEditableFields(SanPham source, SanPham target)
    {
        target.TenSanPham = source.TenSanPham;
        target.DanhMuc = source.DanhMuc;
        target.DonViTinh = source.DonViTinh;
        target.GiaNhap = source.GiaNhap;
        target.GiaBan = source.GiaBan;
        target.TrangThai = source.TrangThai;
    }

    private static void ValidateId(int id)
    {
        if (id <= 0) throw new ArgumentException("Mã sản phẩm phải lớn hơn 0.", nameof(id));
    }

    private static InvalidOperationException MissingProduct() => new("Sản phẩm không tồn tại hoặc đã bị xóa. Hãy làm mới danh sách.");
}
