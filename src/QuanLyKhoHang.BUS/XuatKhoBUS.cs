using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public sealed class XuatKhoBUS : IXuatKhoBUS
{
    private readonly IXuatKhoDAO _xuatKhoDAO;

    public XuatKhoBUS() : this(new XuatKhoDAO())
    {
    }

    public XuatKhoBUS(IXuatKhoDAO xuatKhoDAO)
    {
        _xuatKhoDAO = xuatKhoDAO ?? throw new ArgumentNullException(nameof(xuatKhoDAO));
    }

    public List<XuatKho> GetAll() => _xuatKhoDAO.GetAll();

    public List<XuatKho> GetByDateRange(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
        {
            throw new InvalidOperationException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }

        return _xuatKhoDAO.GetByDateRange(tuNgay, denNgay);
    }

    public XuatKho? GetById(int maXuat)
    {
        if (maXuat <= 0)
        {
            return null;
        }

        return _xuatKhoDAO.GetById(maXuat);
    }

    public List<ChiTietXuat> GetChiTietXuat(int maXuat)
    {
        if (maXuat <= 0)
        {
            return new List<ChiTietXuat>();
        }

        return _xuatKhoDAO.GetDetails(maXuat);
    }

    public List<SanPham> GetDanhSachSanPham() => _xuatKhoDAO.GetActiveProducts();

    public SanPham? GetSanPhamById(int maSP)
    {
        if (maSP <= 0)
        {
            return null;
        }

        return _xuatKhoDAO.GetProductById(maSP);
    }

    public bool KiemTraTonKho(int maSP, int soLuong)
    {
        if (maSP <= 0 || soLuong <= 0)
        {
            return false;
        }

        var sanPham = _xuatKhoDAO.GetProductById(maSP);
        return sanPham != null && sanPham.TrangThai && sanPham.SoLuongTon >= soLuong;
    }

    public decimal TinhTongTien(XuatKho? xuat)
    {
        if (xuat?.ChiTietXuats == null || xuat.ChiTietXuats.Count == 0)
        {
            return 0m;
        }

        return xuat.ChiTietXuats.Sum(ct => ct.SoLuong * ct.DonGia);
    }

    public int TaoPhieuXuat(XuatKho xuat)
    {
        if (xuat == null)
        {
            throw new ArgumentNullException(nameof(xuat), "Thông tin phiếu xuất không được để trống.");
        }

        if (xuat.MaXuat != 0)
        {
            throw new InvalidOperationException("Mã phiếu xuất mới do hệ thống tự cấp.");
        }

        if (xuat.GhiChu?.Trim().Length > 255)
        {
            throw new InvalidOperationException("Ghi chú tối đa 255 ký tự.");
        }

        if (xuat.ChiTietXuats == null || xuat.ChiTietXuats.Count == 0)
        {
            throw new InvalidOperationException("Phiếu xuất phải có ít nhất một sản phẩm.");
        }

        var tongSoLuongTheoSanPham = new Dictionary<int, long>();

        foreach (var ct in xuat.ChiTietXuats)
        {
            if (ct.MaSanPham <= 0)
            {
                throw new InvalidOperationException("Vui lòng chọn sản phẩm hợp lệ cho từng dòng chi tiết.");
            }

            if (ct.SoLuong <= 0)
            {
                throw new InvalidOperationException("Số lượng xuất của mỗi sản phẩm phải lớn hơn 0.");
            }

            if (ct.DonGia < 0 || ct.DonGia > SanPhamBUS.GiaToiDa || decimal.Round(ct.DonGia, 2) != ct.DonGia)
            {
                throw new InvalidOperationException("Đơn giá xuất phải không âm và hợp lệ (tối đa 2 chữ số thập phân).");
            }

            tongSoLuongTheoSanPham[ct.MaSanPham] =
                tongSoLuongTheoSanPham.GetValueOrDefault(ct.MaSanPham) + ct.SoLuong;
        }

        foreach (var item in tongSoLuongTheoSanPham)
        {
            if (item.Value > int.MaxValue)
            {
                throw new InvalidOperationException($"Tổng số lượng xuất của sản phẩm #{item.Key} vượt quá giới hạn.");
            }

            var sanPham = _xuatKhoDAO.GetProductById(item.Key);
            if (sanPham == null)
            {
                throw new InvalidOperationException($"Không tìm thấy sản phẩm có mã {item.Key}.");
            }

            if (!sanPham.TrangThai)
            {
                throw new InvalidOperationException(
                    $"Sản phẩm '{sanPham.TenSanPham}' đã ngừng kinh doanh, không thể xuất kho.");
            }

            if (sanPham.SoLuongTon < item.Value)
            {
                throw new InvalidOperationException(
                    $"Sản phẩm '{sanPham.TenSanPham}' không đủ tồn kho (tồn hiện tại: {sanPham.SoLuongTon}, tổng số lượng xuất: {item.Value}).");
            }
        }

        return _xuatKhoDAO.InsertReceipt(xuat);
    }
}
