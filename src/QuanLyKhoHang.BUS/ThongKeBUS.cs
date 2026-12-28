using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

/// <summary>
/// Tầng nghiệp vụ cho module Thống kê &amp; Báo cáo.
/// Kiểm tra điều kiện đầu vào và điều phối dữ liệu từ ThongKeDAO lên FrmThongKe.
/// </summary>
public class ThongKeBUS
{
    public const int NguongSapHetMacDinh = 10;
    public const int NguongThuaHangMacDinh = 100;

    private readonly IThongKeDAO dao;

    public ThongKeBUS() : this(new ThongKeDAO())
    {
    }

    public ThongKeBUS(ThongKeDAO dao) : this((IThongKeDAO)dao)
    {
    }

    public ThongKeBUS(IThongKeDAO dao)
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

    /// <summary>
    /// Lấy danh sách toàn bộ sản phẩm kèm phân loại tình trạng tồn kho và cảnh báo hết hàng / thừa hàng.
    /// </summary>
    public async Task<List<TonKhoCanhBao>> LayTinhTrangTonKhoAsync(int nguongThuaHang = NguongThuaHangMacDinh)
    {
        KiemTraNguongThuaHang(nguongThuaHang);
        var sanPhams = await dao.LayDanhSachTonKhoAsync();

        return sanPhams
            .Select(sp => TaoMucTonKhoCanhBao(sp, nguongThuaHang))
            .OrderBy(item => LayThuTuUuTienCanhBao(item.MucCanhBao))
            .ThenBy(item => item.SoLuongTon)
            .ThenBy(item => item.TenSanPham)
            .ToList();
    }

    /// <summary>
    /// Lấy các sản phẩm đang ở trạng thái cảnh báo (hết hàng, sắp hết hàng hoặc thừa hàng).
    /// </summary>
    public async Task<List<TonKhoCanhBao>> LayCanhBaoTonKhoAsync(int nguongThuaHang = NguongThuaHangMacDinh)
    {
        var danhSach = await LayTinhTrangTonKhoAsync(nguongThuaHang);
        return danhSach
            .Where(item => item.MucCanhBao != MucCanhBaoTonKho.BinhThuong)
            .ToList();
    }

    /// <summary>
    /// Phân loại tình trạng tồn kho theo ngưỡng: 0 = Hết hàng; 1..10 = Sắp hết hàng;
    /// &gt; ngưỡng thừa hàng = Thừa hàng; còn lại = Bình thường.
    /// </summary>
    public static (MucCanhBaoTonKho MucCanhBao, string TinhTrangTon, string CanhBao) PhanLoaiTonKho(
        int soLuongTon,
        int nguongThuaHang = NguongThuaHangMacDinh)
    {
        KiemTraNguongThuaHang(nguongThuaHang);

        if (soLuongTon <= 0)
        {
            return (
                MucCanhBaoTonKho.HetHang,
                "Hết hàng",
                "Cảnh báo: Đã hết hàng, cần nhập bổ sung");
        }

        if (soLuongTon <= NguongSapHetMacDinh)
        {
            return (
                MucCanhBaoTonKho.SapHetHang,
                "Sắp hết hàng",
                $"Cảnh báo: Tồn kho thấp (1–{NguongSapHetMacDinh})");
        }

        if (soLuongTon > nguongThuaHang)
        {
            return (
                MucCanhBaoTonKho.ThuaHang,
                "Thừa hàng",
                $"Cảnh báo: Tồn kho vượt ngưỡng ({nguongThuaHang:N0})");
        }

        return (
            MucCanhBaoTonKho.BinhThuong,
            "Bình thường",
            "Ổn định");
    }

    private static TonKhoCanhBao TaoMucTonKhoCanhBao(SanPham sp, int nguongThuaHang)
    {
        var (mucCanhBao, tinhTrangTon, canhBao) = PhanLoaiTonKho(sp.SoLuongTon, nguongThuaHang);
        return new TonKhoCanhBao
        {
            MaSanPham = sp.MaSanPham,
            TenSanPham = sp.TenSanPham,
            DanhMuc = sp.DanhMuc,
            DonViTinh = sp.DonViTinh,
            SoLuongTon = sp.SoLuongTon,
            TrangThai = sp.TrangThai,
            MucCanhBao = mucCanhBao,
            TinhTrangTon = tinhTrangTon,
            CanhBao = canhBao
        };
    }

    private static int LayThuTuUuTienCanhBao(MucCanhBaoTonKho muc) => muc switch
    {
        MucCanhBaoTonKho.HetHang => 0,
        MucCanhBaoTonKho.SapHetHang => 1,
        MucCanhBaoTonKho.ThuaHang => 2,
        _ => 3
    };

    private static void KiemTraNguongThuaHang(int nguongThuaHang)
    {
        if (nguongThuaHang <= NguongSapHetMacDinh)
        {
            throw new ArgumentException(
                $"Ngưỡng thừa hàng phải lớn hơn {NguongSapHetMacDinh}.",
                nameof(nguongThuaHang));
        }
    }

    private static void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
        {
            throw new ArgumentException("Từ ngày không được lớn hơn đến ngày.", nameof(tuNgay));
        }
    }
}
