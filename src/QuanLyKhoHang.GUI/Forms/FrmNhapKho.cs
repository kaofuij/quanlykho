using System.ComponentModel;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.Forms;

public partial class FrmNhapKho : Form
{
    private readonly INhapKhoBUS bus = null!;
    private readonly ISanPhamBUS sanPhamBUS = null!;
    private readonly BindingList<DongNhap> nhap = new();

    // Designer chỉ cần tạo các điều khiển, không kết nối database.
    public FrmNhapKho()
    {
        InitializeComponent();
    }

    // Khi chạy, DI chọn constructor có BUS đã đăng ký trong Program.cs.
    public FrmNhapKho(INhapKhoBUS bus, ISanPhamBUS sanPhamBUS) : this()
    {
        this.bus = bus;
        this.sanPhamBUS = sanPhamBUS;
        // Các cột đã được định nghĩa trong Designer, không sinh thêm cột trùng.
        dgvChiTietNhap.AutoGenerateColumns = false;
        dgvPhieu.AutoGenerateColumns = false;
        dgvXem.AutoGenerateColumns = false;
        dgvChiTietNhap.DataSource = nhap;
        nhap.ListChanged += nhap_ListChanged;
        dtpTuNgay.Value = DateTime.Today.AddDays(-30);
    }

    private async void FrmNhapKho_Shown(object? sender, EventArgs e)
    {
        await ThucHienAsync(TaiSanPhamAsync);
    }

    private void FrmNhapKho_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!tabs.Enabled)
            e.Cancel = true;
        else if (nhap.Count > 0)
            e.Cancel = !DongY("Bỏ phiếu đang lập?");
    }

    // Tab lập phiếu
    private void cboSanPham_SelectedIndexChanged(object? sender, EventArgs e)
    {
        DienGiaThamKhao();
    }

    private async void btnTaiLai_Click(object? sender, EventArgs e)
    {
        await ThucHienAsync(TaiSanPhamAsync);
    }

    private void btnThemSP_Click(object? sender, EventArgs e)
    {
        if (cboSanPham.SelectedItem is not LuaChon sp)
        {
            MessageBox.Show(this, "Chưa chọn sản phẩm.", Text);
            return;
        }

        var dong = new DongNhap(sp.Ma, sp.Ten, (int)nudSoLuong.Value, nudDonGia.Value);
        try
        {
            bus.KiemTraDong(dong.ChiTiet);
            nhap.Add(dong); // Chỉ thêm vào nháp, chưa tăng tồn kho.
            nudSoLuong.Value = 1;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, Text);
        }
    }

    private void btnXoaSP_Click(object? sender, EventArgs e)
    {
        if (dgvChiTietNhap.CurrentRow != null)
            nhap.RemoveAt(dgvChiTietNhap.CurrentRow.Index);
    }

    // Thêm, xóa và xóa hết nháp đều tự kích hoạt ListChanged.
    private void nhap_ListChanged(object? sender, ListChangedEventArgs e)
    {
        lblTongTien.Text = $"Tổng tiền  {bus.TinhTongTien(TaoPhieuTuNhap()):N2} đ";
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        if (nhap.Count == 0 || DongY("Bỏ toàn bộ phiếu nháp?"))
            LamMoi();
    }

    private async void btnLuuPhieu_Click(object? sender, EventArgs e)
    {
        await ThucHienAsync(LuuAsync);
    }

    // Tab lịch sử
    private async void tabs_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabs.SelectedTab == tabLichSu)
            await ThucHienAsync(LocAsync);
    }

    private async void btnLoc_Click(object? sender, EventArgs e)
    {
        await ThucHienAsync(LocAsync);
    }

    private void dgvPhieu_SelectionChanged(object? sender, EventArgs e)
    {
        // Tránh hiển thị chi tiết của phiếu cũ sau khi đổi dòng.
        dgvXem.DataSource = null;
        lblLichSu.Text = "";
    }

    private async void btnXemChiTiet_Click(object? sender, EventArgs e)
    {
        await ThucHienAsync(XemAsync);
    }

    // Các hàm dùng chung
    private async Task TaiSanPhamAsync()
    {
        // Đọc qua BUS sản phẩm của TV1. Chỉ lấy mã, tên, giá gợi ý và tồn để hiển thị.
        var sanPhams = await sanPhamBUS.LayDangKinhDoanhAsync();
        cboSanPham.DataSource = sanPhams.Select(sp =>
            new LuaChon(sp.MaSanPham, sp.TenSanPham, sp.GiaNhap, sp.SoLuongTon)).ToList();
        DienGiaThamKhao();
    }

    private void DienGiaThamKhao()
    {
        var sp = cboSanPham.SelectedItem as LuaChon;
        nudDonGia.Value = Math.Clamp(sp?.Gia ?? 0, 0, nudDonGia.Maximum);
    }

    private void LamMoi()
    {
        nhap.Clear();
        txtGhiChu.Clear();
        dtpNgayNhap.Value = DateTime.Now;
        nudSoLuong.Value = 1;
        DienGiaThamKhao();
    }

    // Tách dữ liệu cần lưu khỏi các cột hiển thị như tên sản phẩm và thành tiền.
    private NhapKho TaoPhieuTuNhap()
    {
        return new NhapKho
        {
            NgayNhap = dtpNgayNhap.Value,
            GhiChu = txtGhiChu.Text,
            ChiTietNhaps = nhap.Select(d => d.ChiTiet).ToList()
        };
    }

    private async Task LuuAsync()
    {
        if (nhap.Count > 0 && !DongY($"Xác nhận nhập {nhap.Count} dòng hàng?")) return;
        // Chỉ xóa nháp sau khi BUS trả về mã phiếu đã lưu.
        int ma = await bus.TaoPhieuNhapAsync(TaoPhieuTuNhap());
        LamMoi();
        MessageBox.Show(this, $"Đã lưu phiếu #{ma}.", Text);
        try { await TaiSanPhamAsync(); }
        catch { MessageBox.Show(this, "Phiếu đã lưu. Bấm Tải lại SP để cập nhật tồn."); }
    }

    private async Task LocAsync()
    {
        dgvPhieu.DataSource = null;
        dgvXem.DataSource = null;
        lblLichSu.Text = "";
        dgvPhieu.DataSource = await bus.LocTheoNgayAsync(dtpTuNgay.Value, dtpDenNgay.Value);
        if (dgvPhieu.Rows.Count == 0) lblLichSu.Text = "Không có phiếu trong khoảng ngày này.";
        else await XemAsync();
    }

    private async Task XemAsync()
    {
        if (dgvPhieu.CurrentRow?.DataBoundItem is not NhapKho p) return;
        // Lấy đơn giá tại lúc nhập, kể cả khi giá tham khảo trên sản phẩm đã đổi.
        var ds = await bus.GetChiTietNhapAsync(p.MaNhap);
        dgvXem.DataSource = ds.Select(d =>
            new DongNhap(d.MaSanPham, d.SanPham.TenSanPham, d.SoLuong, d.DonGia)).ToList();
        var phieu = new NhapKho { ChiTietNhaps = ds };
        lblLichSu.Text = $"Phiếu #{p.MaNhap}     •     Tổng tiền  {bus.TinhTongTien(phieu):N2} đ";
    }

    private bool DongY(string cauHoi) =>
        MessageBox.Show(this, cauHoi, Text, MessageBoxButtons.YesNo) == DialogResult.Yes;

    // Khóa thao tác trong lúc chờ, luôn mở lại trong finally.
    private async Task ThucHienAsync(Func<Task> viec)
    {
        if (!tabs.Enabled) return;
        tabs.Enabled = false;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        { MessageBox.Show(this, ex.Message, Text); }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name);
            MessageBox.Show(this, "Có lỗi. Kiểm tra kết nối và lịch sử trước khi lưu lại.", Text);
        }
        finally { tabs.Enabled = true; }
    }
}
