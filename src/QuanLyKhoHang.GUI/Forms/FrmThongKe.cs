using System.ComponentModel;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.Forms;

// TV4 triển khai giao diện và sự kiện tại đây. Form chỉ gọi BUS.
public partial class FrmThongKe : Form
{
    private readonly IThongKeBUS bus;
    private bool isLoading;

    public FrmThongKe() : this(new ThongKeBUS())
    {
    }

    public FrmThongKe(IThongKeBUS bus)
    {
        ArgumentNullException.ThrowIfNull(bus);
        this.bus = bus;

        InitializeComponent();
        KhoiTaoMacDinh();
        CauHinhBang();
        DangKySuKien();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (isLoading) e.Cancel = true;
        base.OnFormClosing(e);
    }

    private void KhoiTaoMacDinh()
    {
        var homNay = DateTime.Today;
        dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1);
        dtpDenNgay.Value = homNay;

        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
    }

    private void CauHinhBang()
    {
        CauHinhCotChung(
            dgvThongKeNhap,
            colSTTNhap,
            colMaPhieuNhap,
            colNgayNhap,
            colSoLuongNhap,
            colTongTienNhap);

        CauHinhCotChung(
            dgvThongKeXuat,
            colSTTXuat,
            colMaPhieuXuat,
            colNgayXuat,
            colSoLuongXuat,
            colTongTienXuat);
    }

    private static void CauHinhCotChung(
        DataGridView grid,
        DataGridViewColumn colStt,
        DataGridViewColumn colMaPhieu,
        DataGridViewColumn colNgay,
        DataGridViewColumn colSoLuong,
        DataGridViewColumn colTongTien)
    {
        grid.AutoGenerateColumns = false;

        colStt.FillWeight = 45F;
        colStt.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colMaPhieu.DataPropertyName = nameof(BaoCao.MaPhieu);
        colMaPhieu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colNgay.DataPropertyName = nameof(BaoCao.Ngay);
        colNgay.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        colNgay.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colSoLuong.DataPropertyName = nameof(BaoCao.TongSoLuong);
        colSoLuong.DefaultCellStyle.Format = "N0";
        colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        colTongTien.DataPropertyName = nameof(BaoCao.TongTien);
        colTongTien.DefaultCellStyle.Format = "N0";
        colTongTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void DangKySuKien()
    {
        Load += async (_, _) =>
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && !DesignMode)
            {
                await TaiDuLieuThongKeAsync();
            }
        };

        btnThongKe.Click += async (_, _) => await TaiDuLieuThongKeAsync();
    }

    private async Task TaiDuLieuThongKeAsync()
    {
        if (isLoading)
        {
            return;
        }

        isLoading = true;
        btnThongKe.Enabled = false;

        try
        {
            var tuNgay = dtpTuNgay.Value;
            var denNgay = dtpDenNgay.Value;

            var tongQuan = await bus.LayThongKeTongQuanAsync();
            var dsNhap = await bus.LayThongKeNhapAsync(tuNgay, denNgay);
            var dsXuat = await bus.LayThongKeXuatAsync(tuNgay, denNgay);

            HienThiTongQuan(tongQuan);
            GanDuLieuBang(dgvThongKeNhap, colSTTNhap, dsNhap);
            GanDuLieuBang(dgvThongKeXuat, colSTTXuat, dsXuat);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Dữ liệu lọc không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tải dữ liệu thống kê.\nChi tiết: {ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnThongKe.Enabled = true;
            isLoading = false;
        }
    }

    private void HienThiTongQuan(BaoCao tongQuan)
    {
        lblTongSanPham.Text = tongQuan.TongSanPham.ToString("N0");
        lblTongTonKho.Text = tongQuan.TongTonKho.ToString("N0");
        lblTongPhieuNhap.Text = tongQuan.TongPhieuNhap.ToString("N0");
        lblTongPhieuXuat.Text = tongQuan.TongPhieuXuat.ToString("N0");
    }

    private static void GanDuLieuBang(DataGridView grid, DataGridViewColumn colStt, List<BaoCao> data)
    {
        grid.DataSource = null;
        grid.DataSource = data;

        for (var i = 0; i < grid.Rows.Count; i++)
        {
            grid.Rows[i].Cells[colStt.Index].Value = i + 1;
        }
    }

    private void label1_Click(object? sender, EventArgs e)
    {
    }

    private void label2_Click(object? sender, EventArgs e)
    {
    }
}
