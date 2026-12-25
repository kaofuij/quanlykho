using QuanLyKhoHang.DAL;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.BUS;

public sealed class NhapKhoBUS : INhapKhoBUS
{
    private readonly INhapKhoDAO dao;

    public NhapKhoBUS(INhapKhoDAO dao)
    {
        this.dao = dao;
    }

    public Task<List<NhapKho>> GetAllAsync() => dao.GetAllAsync();
    public Task<NhapKho?> GetByIdAsync(int maNhap) => dao.GetByIdAsync(maNhap);
    public Task<List<ChiTietNhap>> GetChiTietNhapAsync(int maNhap) => dao.GetDetailsAsync(maNhap);

    public Task<List<NhapKho>> LocTheoNgayAsync(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
            throw new ArgumentException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");

        // Lấy đến trước 0 giờ ngày kế tiếp để không bỏ sót phiếu cuối ngày.
        return dao.GetByDateAsync(tuNgay.Date, denNgay.Date.AddDays(1));
    }

    public void KiemTraDong(ChiTietNhap dong)
    {
        ArgumentNullException.ThrowIfNull(dong);
        if (dong.MaSanPham <= 0)
            throw new ArgumentException("Hãy chọn sản phẩm.");
        if (dong.SoLuong <= 0)
            throw new ArgumentException("Số lượng phải lớn hơn 0.");
        if (dong.DonGia < 0 || dong.DonGia > SanPhamBUS.GiaToiDa || decimal.Round(dong.DonGia, 2) != dong.DonGia)
            throw new ArgumentException("Đơn giá phải không âm và vừa kiểu decimal(15,2).");
    }

    // Phép tính trên bộ nhớ, không cần chờ MySQL.
    public decimal TinhTongTien(NhapKho nhap)
    {
        return nhap.ChiTietNhaps.Sum(d => d.SoLuong * d.DonGia);
    }

    public async Task<int> TaoPhieuNhapAsync(NhapKho nhap)
    {
        ArgumentNullException.ThrowIfNull(nhap);
        if (nhap.MaNhap != 0)
            throw new ArgumentException("Mã phiếu mới do hệ thống tự cấp.");
        if (nhap.ChiTietNhaps == null || nhap.ChiTietNhaps.Count == 0)
            throw new ArgumentException("Phiếu phải có ít nhất một sản phẩm.");
        if (nhap.GhiChu?.Length > 255)
            throw new ArgumentException("Ghi chú tối đa 255 ký tự.");

        // Kiểm tra cả khi lưu để các nơi gọi BUS đều tuân theo cùng quy tắc.
        foreach (var dong in nhap.ChiTietNhaps)
            KiemTraDong(dong);

        foreach (var nhom in nhap.ChiTietNhaps.GroupBy(d => d.MaSanPham))
        {
            if (nhom.Sum(d => (long)d.SoLuong) > int.MaxValue)
                throw new ArgumentException($"Tổng lượng nhập của mã {nhom.Key} quá lớn.");
        }

        return await dao.InsertReceiptAsync(nhap);
    }
}
