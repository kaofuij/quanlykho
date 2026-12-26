using System.ComponentModel;
using System.Globalization;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.Forms;

public partial class FrmXuatKho : Form
{
    private readonly IXuatKhoBUS _xuatKhoBUS;
    private readonly ISanPhamBUS? _sanPhamBUS;
    private readonly BindingList<ChiTietXuatDisplayRow> _chiTietTam = new();
    private List<SanPham> _danhSachSanPham = new();
    private bool _dangTaiLichSu;
    private bool _dangLuuPhieu;

    public FrmXuatKho() : this(new XuatKhoBUS(), null)
    {
    }

    public FrmXuatKho(IXuatKhoBUS xuatKhoBUS) : this(xuatKhoBUS, null)
    {
    }

    public FrmXuatKho(IXuatKhoBUS xuatKhoBUS, ISanPhamBUS? sanPhamBUS)
    {
        _xuatKhoBUS = xuatKhoBUS ?? throw new ArgumentNullException(nameof(xuatKhoBUS));
        _sanPhamBUS = sanPhamBUS;
        InitializeComponent();
        ConfigureDataGridViews();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_dangLuuPhieu || _dangTaiLichSu)
            e.Cancel = true;
        else if (_chiTietTam.Count > 0)
            e.Cancel = MessageBox.Show(this, "Bỏ phiếu xuất đang lập?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes;
        base.OnFormClosing(e);
    }

    private void FrmXuatKho_Load(object? sender, EventArgs e)
    {
        dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        dtpDenNgay.Value = DateTime.Today;
        ResetForm();
        LoadSanPham();
        LoadLichSuXuat();
    }

    private void ConfigureDataGridViews()
    {
        dgvChiTietXuat.AutoGenerateColumns = false;
        dgvChiTietXuat.Columns.Clear();
        dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.MaSanPham),
            HeaderText = "Mã SP",
            FillWeight = 12
        });
        dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.TenSanPham),
            HeaderText = "Sản phẩm",
            FillWeight = 36
        });
        dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.SoLuong),
            HeaderText = "Số lượng",
            FillWeight = 14,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
        dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.DonGia),
            HeaderText = "Đơn giá",
            FillWeight = 19,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
        dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.ThanhTien),
            HeaderText = "Thành tiền",
            FillWeight = 19,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
        dgvChiTietXuat.DataSource = _chiTietTam;

        dgvLichSuXuat.AutoGenerateColumns = false;
        dgvLichSuXuat.Columns.Clear();
        dgvLichSuXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PhieuXuatSummaryRow.MaXuat),
            HeaderText = "Mã phiếu",
            FillWeight = 16
        });
        dgvLichSuXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PhieuXuatSummaryRow.NgayXuat),
            HeaderText = "Ngày xuất",
            FillWeight = 24,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
        });
        dgvLichSuXuat.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PhieuXuatSummaryRow.GhiChu),
            HeaderText = "Ghi chú",
            FillWeight = 60
        });

        dgvChiTietLichSu.AutoGenerateColumns = false;
        dgvChiTietLichSu.Columns.Clear();
        dgvChiTietLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.MaSanPham),
            HeaderText = "Mã SP",
            FillWeight = 12
        });
        dgvChiTietLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.TenSanPham),
            HeaderText = "Sản phẩm",
            FillWeight = 36
        });
        dgvChiTietLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.SoLuong),
            HeaderText = "Số lượng",
            FillWeight = 14,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
        dgvChiTietLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.DonGia),
            HeaderText = "Đơn giá",
            FillWeight = 19,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
        dgvChiTietLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietXuatDisplayRow.ThanhTien),
            HeaderText = "Thành tiền",
            FillWeight = 19,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
    }

    private void LoadSanPham()
    {
        try
        {
            _danhSachSanPham = _sanPhamBUS != null
                ? _sanPhamBUS.LocSanPham(null, true)
                    .OrderBy(sp => sp.TenSanPham)
                    .ThenBy(sp => sp.MaSanPham)
                    .ToList()
                : _xuatKhoBUS.GetDanhSachSanPham();

            cboSanPham.DataSource = null;
            cboSanPham.DisplayMember = nameof(SanPham.TenSanPham);
            cboSanPham.ValueMember = nameof(SanPham.MaSanPham);
            cboSanPham.DataSource = _danhSachSanPham;

            if (_danhSachSanPham.Count > 0)
            {
                cboSanPham.SelectedIndex = 0;
                CapNhatThongTinSanPhamDangChon();
            }
            else
            {
                txtTonKho.Text = "0";
                txtDonGia.Text = "0";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tải danh sách sản phẩm từ cơ sở dữ liệu.\nChi tiết: {ex.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void LoadLichSuXuat(bool locTheoNgay = false)
    {
        try
        {
            _dangTaiLichSu = true;
            var dsPhieu = locTheoNgay
                ? _xuatKhoBUS.GetByDateRange(dtpTuNgay.Value, dtpDenNgay.Value)
                : _xuatKhoBUS.GetAll();

            var rows = dsPhieu.Select(p => new PhieuXuatSummaryRow
            {
                MaXuat = p.MaXuat,
                NgayXuat = p.NgayXuat,
                GhiChu = p.GhiChu ?? string.Empty
            }).ToList();

            dgvLichSuXuat.DataSource = rows;
            _dangTaiLichSu = false;

            if (rows.Count > 0)
            {
                dgvLichSuXuat.Rows[0].Selected = true;
                HienThiChiTietLichSu(rows[0]);
            }
            else
            {
                dgvChiTietLichSu.DataSource = new List<ChiTietXuatDisplayRow>();
                lblTongTienLichSu.Text = "Chưa chọn phiếu";
            }
        }
        catch (Exception ex)
        {
            _dangTaiLichSu = false;
            MessageBox.Show(
                $"Không thể tải lịch sử phiếu xuất.\nChi tiết: {ex.Message}",
                "Lỗi tải dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void HienThiChiTietLichSu(PhieuXuatSummaryRow phieu)
    {
        var details = _xuatKhoBUS.GetChiTietXuat(phieu.MaXuat);
        var rows = details.Select(ct => new ChiTietXuatDisplayRow
        {
            MaSanPham = ct.MaSanPham,
            TenSanPham = ct.SanPham?.TenSanPham ?? $"SP #{ct.MaSanPham}",
            SoLuong = ct.SoLuong,
            DonGia = ct.DonGia
        }).ToList();

        dgvChiTietLichSu.DataSource = rows;
        decimal tongTien = rows.Sum(r => r.ThanhTien);
        lblTongTienLichSu.Text =
            $"Phiếu #{phieu.MaXuat}  |  Ngày xuất: {phieu.NgayXuat:dd/MM/yyyy HH:mm}  |  Tổng tiền: {tongTien:N0} đ";
    }

    private void CapNhatThongTinSanPhamDangChon()
    {
        if (cboSanPham.SelectedItem is not SanPham sp)
        {
            txtTonKho.Text = "0";
            txtDonGia.Text = "0";
            return;
        }

        txtTonKho.Text = sp.SoLuongTon.ToString("N0");
        txtDonGia.Text = sp.GiaBan.ToString("0.##");
    }

    private void CapNhatTongTien()
    {
        var phieuTam = BuildPhieuXuatTuGiaoDien();
        decimal tongTien = _xuatKhoBUS.TinhTongTien(phieuTam);
        lblTongTien.Text = $"Tổng tiền  {tongTien:N0} đ";
    }

    private XuatKho BuildPhieuXuatTuGiaoDien()
    {
        return new XuatKho
        {
            NgayXuat = dtpNgayXuat.Value,
            GhiChu = txtGhiChu.Text.Trim(),
            ChiTietXuats = _chiTietTam
                .Select(row => new ChiTietXuat
                {
                    MaSanPham = row.MaSanPham,
                    SoLuong = row.SoLuong,
                    DonGia = row.DonGia
                })
                .ToList()
        };
    }

    private void ResetForm()
    {
        txtMaXuat.Text = "Tự tăng";
        dtpNgayXuat.Value = DateTime.Now;
        txtGhiChu.Clear();
        txtSoLuongXuat.Text = "1";
        _chiTietTam.Clear();
        CapNhatTongTien();
        CapNhatThongTinSanPhamDangChon();
    }

    private void cboSanPham_SelectedIndexChanged(object? sender, EventArgs e)
    {
        CapNhatThongTinSanPhamDangChon();
    }

    private void btnThemSP_Click(object? sender, EventArgs e)
    {
        if (cboSanPham.SelectedItem is not SanPham sanPhamChon)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtSoLuongXuat.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int soLuong) || soLuong <= 0)
        {
            MessageBox.Show("Số lượng xuất phải là số nguyên lớn hơn 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSoLuongXuat.Focus();
            return;
        }

        if (!TryParseDecimal(txtDonGia.Text.Trim(), out decimal donGia) || donGia < 0 || decimal.Round(donGia, 2) != donGia)
        {
            MessageBox.Show("Đơn giá xuất phải là số hợp lệ, không âm và tối đa 2 chữ số thập phân.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDonGia.Focus();
            return;
        }

        int soLuongDaCoTrongPhieu = _chiTietTam
            .Where(x => x.MaSanPham == sanPhamChon.MaSanPham)
            .Sum(x => x.SoLuong);
        int tongSoLuongCanXuat = soLuongDaCoTrongPhieu + soLuong;

        try
        {
            if (!_xuatKhoBUS.KiemTraTonKho(sanPhamChon.MaSanPham, tongSoLuongCanXuat))
            {
                var spMoiNhat = _xuatKhoBUS.GetSanPhamById(sanPhamChon.MaSanPham);
                int tonHienTai = spMoiNhat?.SoLuongTon ?? sanPhamChon.SoLuongTon;
                txtTonKho.Text = tonHienTai.ToString("N0");

                MessageBox.Show(
                    $"Không đủ tồn kho cho sản phẩm '{sanPhamChon.TenSanPham}'.\n" +
                    $"Tồn hiện tại: {tonHienTai:N0}\n" +
                    $"Đã thêm trong phiếu: {soLuongDaCoTrongPhieu:N0}\n" +
                    $"Tổng yêu cầu xuất: {tongSoLuongCanXuat:N0}",
                    "Vượt quá tồn kho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi kiểm tra tồn kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _chiTietTam.Add(new ChiTietXuatDisplayRow
        {
            MaSanPham = sanPhamChon.MaSanPham,
            TenSanPham = sanPhamChon.TenSanPham,
            SoLuong = soLuong,
            DonGia = donGia
        });

        txtSoLuongXuat.Text = "1";
        txtSoLuongXuat.Focus();
        CapNhatTongTien();
    }

    private void btnXoaSP_Click(object? sender, EventArgs e)
    {
        if (dgvChiTietXuat.CurrentRow?.DataBoundItem is not ChiTietXuatDisplayRow selectedRow)
        {
            MessageBox.Show("Vui lòng chọn dòng chi tiết cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _chiTietTam.Remove(selectedRow);
        CapNhatTongTien();
    }

    private void btnTaiLaiSP_Click(object? sender, EventArgs e)
    {
        LoadSanPham();
    }

    private void btnLuuPhieu_Click(object? sender, EventArgs e)
    {
        if (_dangLuuPhieu)
        {
            return;
        }

        if (_chiTietTam.Count == 0)
        {
            MessageBox.Show("Vui lòng thêm ít nhất một sản phẩm vào phiếu xuất.", "Thiếu chi tiết", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _dangLuuPhieu = true;
        btnLuuPhieu.Enabled = false;
        btnHuy.Enabled = false;

        try
        {
            var phieu = BuildPhieuXuatTuGiaoDien();
            int maXuat = _xuatKhoBUS.TaoPhieuXuat(phieu);

            MessageBox.Show(
                $"Lưu phiếu xuất #{maXuat} thành công!",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ResetForm();
            LoadSanPham();
            LoadLichSuXuat();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể lưu phiếu xuất.\nChi tiết: {ex.Message}",
                "Lỗi lưu phiếu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            LoadSanPham();
        }
        finally
        {
            _dangLuuPhieu = false;
            btnLuuPhieu.Enabled = true;
            btnHuy.Enabled = true;
        }
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        if (_chiTietTam.Count > 0)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn hủy các dòng chi tiết đang lập trên phiếu này?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }
        }

        ResetForm();
    }

    private void btnLocPhieu_Click(object? sender, EventArgs e)
    {
        LoadLichSuXuat(locTheoNgay: true);
    }

    private void btnXemChiTiet_Click(object? sender, EventArgs e)
    {
        if (dgvLichSuXuat.CurrentRow?.DataBoundItem is not PhieuXuatSummaryRow row)
        {
            MessageBox.Show("Vui lòng chọn một phiếu xuất để xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        HienThiChiTietLichSu(row);
    }

    private void dgvLichSuXuat_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dangTaiLichSu)
        {
            return;
        }

        if (dgvLichSuXuat.CurrentRow?.DataBoundItem is PhieuXuatSummaryRow row)
        {
            HienThiChiTietLichSu(row);
        }
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }

    private sealed class ChiTietXuatDisplayRow
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    private sealed class PhieuXuatSummaryRow
    {
        public int MaXuat { get; set; }
        public DateTime NgayXuat { get; set; }
        public string GhiChu { get; set; } = string.Empty;
    }
}
