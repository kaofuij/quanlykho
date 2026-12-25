using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.Forms;

// DisplayMember của ComboBox được đặt là HienThi trong Designer.
internal sealed record LuaChon(int Ma, string Ten, decimal Gia, int Ton)
{
    public string HienThi => $"{Ma} - {Ten} (tồn {Ton})";
}

// Các thuộc tính tương ứng DataPropertyName của các cột trên cả hai bảng chi tiết.
internal sealed record DongNhap(int MaSanPham, string TenSanPham, int SoLuong, decimal DonGia)
{
    public decimal ThanhTien => SoLuong * DonGia;

    public ChiTietNhap ChiTiet => new ChiTietNhap
    {
        MaSanPham = MaSanPham,
        SoLuong = SoLuong,
        DonGia = DonGia
    };
}
