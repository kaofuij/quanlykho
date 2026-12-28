using System.ComponentModel;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.Forms;

// TV4 triển khai giao diện và sự kiện tại đây. Form chỉ gọi BUS.
public partial class FrmThongKe : Form
{
    private readonly ThongKeBUS bus;
    private bool isLoading;
    private List<TonKhoCanhBao> danhSachTonKho = [];

    public FrmThongKe() : this(new ThongKeBUS())
    {
    }

    public FrmThongKe(ThongKeBUS bus)
    {
        ArgumentNullException.ThrowIfNull(bus);
        this.bus = bus;

        InitializeComponent();
        KhoiTaoMacDinh();
        CauHinhBang();
        DangKySuKien();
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

        cboLocTonKho.Items.Clear();
        cboLocTonKho.Items.AddRange(
        [
            "Tất cả",
            "Tất cả cảnh báo (Hết / Sắp hết / Thừa)",
            "Hết hàng (= 0)",
            "Sắp hết hàng (1–10)",
            "Thừa hàng",
            "Bình thường"
        ]);
        cboLocTonKho.SelectedIndex = 0;

        nudNguongThuaHang.Value = ThongKeBUS.NguongThuaHangMacDinh;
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

        CauHinhBangTonKho();
    }

    private void CauHinhBangTonKho()
    {
        dgvTonKhoCanhBao.AutoGenerateColumns = false;

        colSTTTonKho.FillWeight = 35F;
        colSTTTonKho.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colMaSanPham.DataPropertyName = nameof(TonKhoCanhBao.MaSanPham);
        colMaSanPham.FillWeight = 55F;
        colMaSanPham.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colTenSanPham.DataPropertyName = nameof(TonKhoCanhBao.TenSanPham);
        colTenSanPham.FillWeight = 150F;

        colDanhMuc.DataPropertyName = nameof(TonKhoCanhBao.DanhMuc);
        colDanhMuc.FillWeight = 85F;

        colDonViTinh.DataPropertyName = nameof(TonKhoCanhBao.DonViTinh);
        colDonViTinh.FillWeight = 60F;
        colDonViTinh.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colSoLuongTon.DataPropertyName = nameof(TonKhoCanhBao.SoLuongTon);
        colSoLuongTon.FillWeight = 70F;
        colSoLuongTon.DefaultCellStyle.Format = "N0";
        colSoLuongTon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        colTrangThaiKD.DataPropertyName = nameof(TonKhoCanhBao.TrangThaiKinhDoanh);
        colTrangThaiKD.FillWeight = 100F;
        colTrangThaiKD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colTinhTrangTon.DataPropertyName = nameof(TonKhoCanhBao.TinhTrangTon);
        colTinhTrangTon.FillWeight = 90F;
        colTinhTrangTon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colCanhBao.DataPropertyName = nameof(TonKhoCanhBao.CanhBao);
        colCanhBao.FillWeight = 175F;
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
        Shown += async (_, _) =>
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && !DesignMode)
            {
                await TaiDuLieuThongKeAsync();
            }
        };

        btnThongKe.Click += async (_, _) => await TaiDuLieuThongKeAsync();
        btnCapNhatTonKho.Click += async (_, _) => await CapNhatTinhTrangTonKhoAsync();
        cboLocTonKho.SelectedIndexChanged += (_, _) => ApDungLocTonKho();
        nudNguongThuaHang.ValueChanged += async (_, _) =>
        {
            if (!isLoading)
            {
                await CapNhatTinhTrangTonKhoAsync();
            }
        };
        dgvTonKhoCanhBao.CellFormatting += DgvTonKhoCanhBao_CellFormatting;
    }

    private async Task TaiDuLieuThongKeAsync()
    {
        if (isLoading)
        {
            return;
        }

        isLoading = true;
        btnThongKe.Enabled = false;
        btnCapNhatTonKho.Enabled = false;

        try
        {
            var tuNgay = dtpTuNgay.Value;
            var denNgay = dtpDenNgay.Value;
            var nguongThuaHang = (int)nudNguongThuaHang.Value;

            var tongQuan = await bus.LayThongKeTongQuanAsync();
            var dsNhap = await bus.LayThongKeNhapAsync(tuNgay, denNgay);
            var dsXuat = await bus.LayThongKeXuatAsync(tuNgay, denNgay);
            danhSachTonKho = await bus.LayTinhTrangTonKhoAsync(nguongThuaHang);

            HienThiTongQuan(tongQuan);
            GanDuLieuBang(dgvThongKeNhap, colSTTNhap, dsNhap);
            GanDuLieuBang(dgvThongKeXuat, colSTTXuat, dsXuat);
            HienThiThongKeTonKho();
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
            btnCapNhatTonKho.Enabled = true;
            isLoading = false;
        }
    }

    private async Task CapNhatTinhTrangTonKhoAsync()
    {
        if (isLoading)
        {
            return;
        }

        isLoading = true;
        btnThongKe.Enabled = false;
        btnCapNhatTonKho.Enabled = false;

        try
        {
            var nguongThuaHang = (int)nudNguongThuaHang.Value;
            var tongQuan = await bus.LayThongKeTongQuanAsync();
            danhSachTonKho = await bus.LayTinhTrangTonKhoAsync(nguongThuaHang);

            HienThiTongQuan(tongQuan);
            HienThiThongKeTonKho();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ngưỡng tồn kho không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể cập nhật tình trạng tồn kho.\nChi tiết: {ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnThongKe.Enabled = true;
            btnCapNhatTonKho.Enabled = true;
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

    private void HienThiThongKeTonKho()
    {
        int hetHang = danhSachTonKho.Count(x => x.MucCanhBao == MucCanhBaoTonKho.HetHang);
        int sapHet = danhSachTonKho.Count(x => x.MucCanhBao == MucCanhBaoTonKho.SapHetHang);
        int binhThuong = danhSachTonKho.Count(x => x.MucCanhBao == MucCanhBaoTonKho.BinhThuong);
        int thuaHang = danhSachTonKho.Count(x => x.MucCanhBao == MucCanhBaoTonKho.ThuaHang);

        lblSoHetHang.Text = $"Hết hàng: {hetHang:N0}";
        lblSoSapHet.Text = $"Sắp hết: {sapHet:N0}";
        lblSoBinhThuong.Text = $"Bình thường: {binhThuong:N0}";
        lblSoThuaHang.Text = $"Thừa hàng: {thuaHang:N0}";

        if (hetHang == 0 && sapHet == 0 && thuaHang == 0)
        {
            pnlCanhBaoBanner.BackColor = Color.FromArgb(232, 245, 233);
            lblThongBaoCanhBao.ForeColor = Color.FromArgb(27, 94, 32);
            lblThongBaoCanhBao.Text = "Tình trạng tồn kho ổn định, không có sản phẩm hết hàng hoặc thừa hàng.";
        }
        else
        {
            pnlCanhBaoBanner.BackColor = Color.FromArgb(255, 248, 225);
            lblThongBaoCanhBao.ForeColor = Color.FromArgb(140, 68, 0);
            lblThongBaoCanhBao.Text =
                $"Cảnh báo tồn kho: {hetHang:N0} hết hàng, {sapHet:N0} sắp hết hàng, {thuaHang:N0} thừa hàng (ngưỡng > {(int)nudNguongThuaHang.Value:N0}).";
        }

        ApDungLocTonKho();
    }

    private void ApDungLocTonKho()
    {
        List<TonKhoCanhBao> duLieuLoc = cboLocTonKho.SelectedIndex switch
        {
            1 => danhSachTonKho.Where(x => x.MucCanhBao != MucCanhBaoTonKho.BinhThuong).ToList(),
            2 => danhSachTonKho.Where(x => x.MucCanhBao == MucCanhBaoTonKho.HetHang).ToList(),
            3 => danhSachTonKho.Where(x => x.MucCanhBao == MucCanhBaoTonKho.SapHetHang).ToList(),
            4 => danhSachTonKho.Where(x => x.MucCanhBao == MucCanhBaoTonKho.ThuaHang).ToList(),
            5 => danhSachTonKho.Where(x => x.MucCanhBao == MucCanhBaoTonKho.BinhThuong).ToList(),
            _ => danhSachTonKho
        };

        dgvTonKhoCanhBao.DataSource = null;
        dgvTonKhoCanhBao.DataSource = duLieuLoc;

        for (var i = 0; i < dgvTonKhoCanhBao.Rows.Count; i++)
        {
            dgvTonKhoCanhBao.Rows[i].Cells[colSTTTonKho.Index].Value = i + 1;
        }
    }

    private void DgvTonKhoCanhBao_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvTonKhoCanhBao.Rows.Count)
        {
            return;
        }

        if (dgvTonKhoCanhBao.Rows[e.RowIndex].DataBoundItem is not TonKhoCanhBao item)
        {
            return;
        }

        var style = dgvTonKhoCanhBao.Rows[e.RowIndex].DefaultCellStyle;
        switch (item.MucCanhBao)
        {
            case MucCanhBaoTonKho.HetHang:
                style.BackColor = Color.FromArgb(255, 235, 238);
                style.ForeColor = Color.FromArgb(183, 28, 28);
                break;
            case MucCanhBaoTonKho.SapHetHang:
                style.BackColor = Color.FromArgb(255, 248, 225);
                style.ForeColor = Color.FromArgb(230, 81, 0);
                break;
            case MucCanhBaoTonKho.ThuaHang:
                style.BackColor = Color.FromArgb(227, 242, 253);
                style.ForeColor = Color.FromArgb(13, 71, 161);
                break;
            default:
                style.BackColor = Color.White;
                style.ForeColor = Color.FromArgb(38, 55, 73);
                break;
        }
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
