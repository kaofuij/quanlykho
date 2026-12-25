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
}
