using System.ComponentModel;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.Forms;

public partial class FrmSanPham : Form
{
    private readonly ISanPhamBUS bus;
    private readonly IProductDialogs dialogs;
    private bool isBusy;
    private bool isBinding;
    private int? selectedId;

    internal bool IsBusy => isBusy;

    public FrmSanPham() : this(new SanPhamBUS()) { }

    public FrmSanPham(ISanPhamBUS bus, IProductDialogs? dialogs = null)
    {
        ArgumentNullException.ThrowIfNull(bus);
        this.bus = bus;
        this.dialogs = dialogs ?? new ProductDialogs();
        InitializeComponent();
        ClearEditor();
        Load += async (_, _) =>
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && !DesignMode)
                await RunOperationAsync(() => RefreshDataAsync(resetFilters: true));
        };
        btnMoi.Click += (_, _) => { ClearEditor(); txtTenSP.Focus(); };
        btnLamMoi.Click += async (_, _) => await RunOperationAsync(() => RefreshDataAsync(resetFilters: true));
        btnTimKiem.Click += async (_, _) => await RunOperationAsync(SearchAsync);
        txtTimKiem.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await RunOperationAsync(SearchAsync);
        };
        btnThem.Click += async (_, _) => await SaveAsync(isNew: true);
        btnSua.Click += async (_, _) => await SaveAsync(isNew: false);
        btnXoa.Click += async (_, _) => await DeleteAsync();
        dgvSanPham.SelectionChanged += (_, _) => LoadSelection();
        dgvSanPham.CellFormatting += FormatCell;
        FormClosing += (_, e) =>
        {
            if (!isBusy) return;
            e.Cancel = true;
            this.dialogs.ShowError(this, "Đang xử lý dữ liệu. Vui lòng chờ thao tác hoàn tất trước khi đóng.");
        };
    }

    internal void PrepareForNavigationHost()
    {
        header.Visible = false;
        root.RowStyles[0].Height = 0;
        MinimumSize = new Size(780, 540);
    }

    private async Task RefreshDataAsync(int? selectId = null, bool resetFilters = false)
    {
        var products = await Task.Run(bus.GetAll);
        var categories = products.Select(sp => sp.DanhMuc).Where(value => !string.IsNullOrWhiteSpace(value))
            .Cast<string>().Distinct(StringComparer.CurrentCultureIgnoreCase).OrderBy(value => value).ToArray();
        cboDanhMuc.Items.Clear();
        cboDanhMuc.Items.AddRange(categories);
        cboLocDanhMuc.Items.Clear();
        cboLocDanhMuc.Items.Add("Tất cả danh mục");
        cboLocDanhMuc.Items.AddRange(categories);
        cboLocDanhMuc.SelectedIndex = 0;
        if (resetFilters)
        {
            txtTimKiem.Clear();
            cboLocTrangThai.SelectedIndex = 0;
        }

        BindRows(products, selectId);
        lblTrangThai.Text = products.Count == 0 ? "Chưa có sản phẩm. Nhập thông tin để thêm sản phẩm đầu tiên."
            : $"{products.Count:N0} sản phẩm · Chọn một dòng để xem và cập nhật.";
    }

    private async Task SearchAsync()
    {
        var keyword = txtTimKiem.Text;
        var category = cboLocDanhMuc.SelectedIndex > 0 ? cboLocDanhMuc.SelectedItem?.ToString() : null;
        bool? status = cboLocTrangThai.SelectedIndex switch { 1 => true, 2 => false, _ => null };
        var products = await Task.Run(() => bus.TimKiemSanPham(keyword, category, status));
        BindRows(products);
        lblTrangThai.Text = products.Count == 0 ? "Không tìm thấy sản phẩm phù hợp. Thử đổi từ khóa hoặc bộ lọc."
            : $"Tìm thấy {products.Count:N0} sản phẩm phù hợp.";
    }

    private void BindRows(List<SanPham> products, int? selectId = null)
    {
        isBinding = true;
        dgvSanPham.DataSource = new BindingList<SanPham>(products);
        dgvSanPham.ClearSelection();
        dgvSanPham.CurrentCell = null;
        if (selectId.HasValue)
        {
            foreach (DataGridViewRow row in dgvSanPham.Rows)
            {
                if (row.DataBoundItem is not SanPham product || product.MaSanPham != selectId) continue;
                dgvSanPham.CurrentCell = row.Cells[0];
                row.Selected = true;
                break;
            }
        }

        isBinding = false;
        if (dgvSanPham.SelectedRows.Count > 0) LoadSelection();
        else ClearEditor(clearSelection: false);
    }

    private void LoadSelection()
    {
        if (isBinding || dgvSanPham.SelectedRows.Count == 0) return;
        if (dgvSanPham.SelectedRows[0].DataBoundItem is not SanPham product) return;
        errors.Clear();
        selectedId = product.MaSanPham;
        txtMaSP.Text = product.MaSanPham.ToString();
        txtTenSP.Text = product.TenSanPham;
        cboDanhMuc.Text = product.DanhMuc ?? string.Empty;
        cboDonViTinh.Text = product.DonViTinh ?? string.Empty;
        txtTonKho.Text = product.SoLuongTon.ToString("N0", ProductMoney.Culture);
        txtGiaNhap.Text = product.GiaNhap.ToString("N2", ProductMoney.Culture);
        txtGiaBan.Text = product.GiaBan.ToString("N2", ProductMoney.Culture);
        chkTrangThai.Checked = product.TrangThai;
        grpThongTin.Text = $"Thông tin sản phẩm · #{product.MaSanPham}";
        UpdateActions();
    }

    private void ClearEditor(bool clearSelection = true)
    {
        selectedId = null;
        errors.Clear();
        if (clearSelection)
        {
            isBinding = true;
            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;
            isBinding = false;
        }

        txtMaSP.Text = "Tự động";
        txtTenSP.Clear();
        cboDanhMuc.Text = string.Empty;
        cboDonViTinh.Text = string.Empty;
        txtTonKho.Text = "0";
        txtGiaNhap.Text = "0,00";
        txtGiaBan.Text = "0,00";
        chkTrangThai.Checked = true;
        grpThongTin.Text = "Thông tin sản phẩm · Thêm mới";
        UpdateActions();
    }

    private bool TryReadProduct(bool isNew, out SanPham product)
    {
        product = new SanPham();
        errors.Clear();
        var valid = true;
        if (string.IsNullOrWhiteSpace(txtTenSP.Text))
        {
            errors.SetError(txtTenSP, "Nhập tên sản phẩm.");
            valid = false;
        }

        if (!ProductMoney.TryParse(txtGiaNhap.Text, out var importPrice))
        {
            errors.SetError(txtGiaNhap, "Giá không hợp lệ. Ví dụ: 125.000,50; tối đa 2 chữ số sau dấu phẩy.");
            valid = false;
        }

        if (!ProductMoney.TryParse(txtGiaBan.Text, out var salePrice))
        {
            errors.SetError(txtGiaBan, "Giá không hợp lệ. Ví dụ: 150.000,75; tối đa 2 chữ số sau dấu phẩy.");
            valid = false;
        }

        if (!valid)
        {
            lblTrangThai.Text = "Kiểm tra các trường đang báo lỗi trước khi lưu.";
            return false;
        }

        product = new SanPham
        {
            MaSanPham = isNew ? 0 : selectedId ?? 0,
            TenSanPham = txtTenSP.Text,
            DanhMuc = cboDanhMuc.Text,
            DonViTinh = cboDonViTinh.Text,
            GiaNhap = importPrice,
            GiaBan = salePrice,
            TrangThai = chkTrangThai.Checked
        };
        return true;
    }

    private async Task SaveAsync(bool isNew)
    {
        if (isBusy || (!isNew && !selectedId.HasValue)) return;
        if (!TryReadProduct(isNew, out var product)) return;
        await RunOperationAsync(async () =>
        {
            var id = await Task.Run(() =>
            {
                if (isNew) return bus.ThemSanPham(product);
                bus.SuaSanPham(product);
                return product.MaSanPham;
            });
            // Sau khi server xác nhận lưu, giữ mã mới kể cả khi bước tải lại gặp lỗi.
            // Không để người dùng bấm Thêm lại và tạo bản ghi trùng vì lỗi làm mới.
            selectedId = id;
            txtMaSP.Text = id.ToString();
            grpThongTin.Text = $"Thông tin sản phẩm · #{id}";
            try
            {
                await RefreshDataAsync(id, resetFilters: true);
            }
            catch (Exception)
            {
                lblTrangThai.Text = $"Đã lưu sản phẩm #{id}, nhưng chưa tải lại được danh sách.";
                dialogs.ShowError(this, $"Sản phẩm #{id} đã được lưu. Không thêm lại; hãy bấm Làm mới sau khi kiểm tra kết nối MySQL.");
                return;
            }
            lblTrangThai.Text = isNew ? $"Đã thêm sản phẩm #{id}. Tồn kho ban đầu bằng 0."
                : $"Đã cập nhật sản phẩm #{id}.";
        });
    }

    private async Task DeleteAsync()
    {
        if (isBusy || !selectedId.HasValue) return;
        var id = selectedId.Value;
        if (!dialogs.ConfirmDelete(this,
                $"Xử lý sản phẩm #{id}?\n\nChưa có giao dịch: xóa sản phẩm.\nĐã có lịch sử nhập/xuất: chuyển ngừng kinh doanh, giữ nguyên lịch sử.")) return;
        await RunOperationAsync(async () =>
        {
            var remains = await Task.Run(() =>
            {
                bus.XoaSanPham(id);
                return bus.GetById(id) is not null;
            });
            await RefreshDataAsync(resetFilters: true);
            lblTrangThai.Text = remains ? $"Sản phẩm #{id} đã ngừng kinh doanh. Lịch sử được giữ nguyên."
                : $"Đã xóa sản phẩm #{id}.";
        });
    }

    private async Task RunOperationAsync(Func<Task> operation)
    {
        if (isBusy) return;
        isBusy = true;
        grpThongTin.Enabled = false;
        grpBoLoc.Enabled = false;
        dgvSanPham.Enabled = false;
        UseWaitCursor = true;
        lblTrangThai.Text = "Đang xử lý dữ liệu…";
        try
        {
            await operation();
        }
        catch (ArgumentException error)
        {
            ReportError(error.Message.Split(Environment.NewLine)[0]);
        }
        catch (InvalidOperationException error) when (
            error.Message.StartsWith("Sản phẩm không tồn tại", StringComparison.Ordinal)
            || error.Message.StartsWith("Chưa cấu hình biến môi trường", StringComparison.Ordinal))
        {
            ReportError(error.Message);
        }
        catch (Exception)
        {
            ReportError("Không thể tải hoặc lưu dữ liệu. Kiểm tra kết nối MySQL và thử lại. Nếu lỗi còn tiếp diễn, liên hệ người quản lý dữ liệu.");
        }
        finally
        {
            isBusy = false;
            if (!IsDisposed)
            {
                grpThongTin.Enabled = true;
                grpBoLoc.Enabled = true;
                dgvSanPham.Enabled = true;
                UseWaitCursor = false;
                UpdateActions();
            }
        }
    }

    private void ReportError(string message)
    {
        lblTrangThai.Text = "Thao tác chưa hoàn tất. Dữ liệu chưa được xác nhận thành công.";
        dialogs.ShowError(this, message);
    }

    private void UpdateActions()
    {
        btnThem.Enabled = !isBusy && !selectedId.HasValue;
        btnSua.Enabled = !isBusy && selectedId.HasValue;
        btnXoa.Enabled = !isBusy && selectedId.HasValue;
        btnSua.BackColor = btnSua.Enabled ? Color.FromArgb(29, 46, 65) : Color.FromArgb(231, 237, 243);
    }

    private void FormatCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvSanPham.Columns[e.ColumnIndex].Name != "colTrangThai" || e.Value is not bool active) return;
        e.Value = active ? "Đang kinh doanh" : "Ngừng kinh doanh";
        e.FormattingApplied = true;
        e.CellStyle!.ForeColor = active ? Color.FromArgb(27, 112, 83) : Color.FromArgb(112, 121, 136);
    }
}
