namespace QuanLyKhoHang.Entity
{
    public class BaoCao
    {
        // ==========================
        // THỐNG KÊ TỔNG QUAN
        // ==========================
        public int TongSanPham { get; set; }

        public int TongTonKho { get; set; }

        public int TongPhieuNhap { get; set; }

        public int TongPhieuXuat { get; set; }

        // ==========================
        // THỐNG KÊ CHI TIẾT
        // ==========================
        public string MaPhieu { get; set; } = string.Empty;

        public DateTime Ngay { get; set; }

        public int TongSoLuong { get; set; }

        public decimal TongTien { get; set; }

        public string? GhiChu { get; set; }

        // Phân biệt phiếu Nhập / Xuất
        public string LoaiPhieu { get; set; } = string.Empty;
    }

    /// <summary>Mức phân loại cảnh báo tồn kho cho từng sản phẩm.</summary>
    public enum MucCanhBaoTonKho
    {
        HetHang = 0,
        SapHetHang = 1,
        BinhThuong = 2,
        ThuaHang = 3
    }

    /// <summary>DTO hiển thị tình trạng tồn kho và cảnh báo hết hàng / thừa hàng.</summary>
    public class TonKhoCanhBao
    {
        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = string.Empty;

        public string? DanhMuc { get; set; }

        public string? DonViTinh { get; set; }

        public int SoLuongTon { get; set; }

        public bool TrangThai { get; set; }

        public string TrangThaiKinhDoanh => TrangThai ? "Đang kinh doanh" : "Ngừng kinh doanh";

        public MucCanhBaoTonKho MucCanhBao { get; set; }

        public string TinhTrangTon { get; set; } = string.Empty;

        public string CanhBao { get; set; } = string.Empty;
    }
}
