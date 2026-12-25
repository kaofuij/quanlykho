#nullable enable

namespace QuanLyKhoHang.GUI.Forms;

partial class FrmSanPham
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel root = null!;
    private Panel header = null!;
    private Label lblTieuDe = null!;
    private Label lblMoTa = null!;
    private GroupBox grpThongTin = null!;
    private TableLayoutPanel inputTable = null!;
    private FlowLayoutPanel actions = null!;
    private GroupBox grpBoLoc = null!;
    private TableLayoutPanel filterTable = null!;
    private Panel gridPanel = null!;
    private DataGridView dgvSanPham = null!;
    private Label lblTrangThai = null!;
    private ErrorProvider errors = null!;
    private TextBox txtMaSP = null!;
    private TextBox txtTenSP = null!;
    private TextBox txtTonKho = null!;
    private TextBox txtGiaNhap = null!;
    private TextBox txtGiaBan = null!;
    private TextBox txtTimKiem = null!;
    private ComboBox cboDanhMuc = null!;
    private ComboBox cboDonViTinh = null!;
    private ComboBox cboLocDanhMuc = null!;
    private ComboBox cboLocTrangThai = null!;
    private CheckBox chkTrangThai = null!;
    private Label lblMa = null!;
    private Label lblTen = null!;
    private Label lblDanhMuc = null!;
    private Label lblDonVi = null!;
    private Label lblTon = null!;
    private Label lblGiaNhap = null!;
    private Label lblGiaBan = null!;
    private Label lblGoiY = null!;
    private Label lblTimKiem = null!;
    private Label lblLocDanhMuc = null!;
    private Label lblLocTrangThai = null!;
    private Button btnMoi = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLamMoi = null!;
    private Button btnTimKiem = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        root = new TableLayoutPanel();
        header = new Panel();
        lblTieuDe = new Label();
        lblMoTa = new Label();
        grpThongTin = new GroupBox();
        inputTable = new TableLayoutPanel();
        lblMa = new Label();
        lblTen = new Label();
        lblDanhMuc = new Label();
        lblDonVi = new Label();
        lblTon = new Label();
        lblGiaNhap = new Label();
        lblGiaBan = new Label();
        txtMaSP = new TextBox();
        txtTenSP = new TextBox();
        cboDanhMuc = new ComboBox();
        cboDonViTinh = new ComboBox();
        txtTonKho = new TextBox();
        txtGiaNhap = new TextBox();
        txtGiaBan = new TextBox();
        chkTrangThai = new CheckBox();
        lblGoiY = new Label();
        actions = new FlowLayoutPanel();
        btnMoi = new Button();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLamMoi = new Button();
        grpBoLoc = new GroupBox();
        filterTable = new TableLayoutPanel();
        lblTimKiem = new Label();
        txtTimKiem = new TextBox();
        lblLocDanhMuc = new Label();
        cboLocDanhMuc = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        gridPanel = new Panel();
        dgvSanPham = new DataGridView();
        lblTrangThai = new Label();
        errors = new ErrorProvider(components);
        root.SuspendLayout();
        header.SuspendLayout();
        grpThongTin.SuspendLayout();
        inputTable.SuspendLayout();
        actions.SuspendLayout();
        grpBoLoc.SuspendLayout();
        filterTable.SuspendLayout();
        gridPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errors).BeginInit();
        SuspendLayout();
        // 
        // root
        // 
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(header, 0, 0);
        root.Controls.Add(grpThongTin, 0, 1);
        root.Controls.Add(grpBoLoc, 0, 2);
        root.Controls.Add(gridPanel, 0, 3);
        root.Controls.Add(lblTrangThai, 0, 4);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Name = "root";
        root.Padding = new Padding(12);
        root.RowCount = 5;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 264F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        root.Size = new Size(1240, 780);
        root.TabIndex = 0;
        // 
        // header
        // 
        header.BackColor = Color.FromArgb(29, 46, 65);
        header.Controls.Add(lblTieuDe);
        header.Controls.Add(lblMoTa);
        header.Dock = DockStyle.Fill;
        header.Location = new Point(23, 20);
        header.Margin = new Padding(3, 0, 3, 10);
        header.Name = "header";
        header.Padding = new Padding(18, 12, 18, 10);
        header.Size = new Size(1194, 76);
        header.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.Dock = DockStyle.Top;
        lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.White;
        lblTieuDe.Location = new Point(18, 12);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(1158, 32);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "QUẢN LÝ SẢN PHẨM";
        // 
        // lblMoTa
        // 
        lblMoTa.Dock = DockStyle.Bottom;
        lblMoTa.Font = new Font("Segoe UI", 9F);
        lblMoTa.ForeColor = Color.FromArgb(202, 213, 224);
        lblMoTa.Location = new Point(18, 46);
        lblMoTa.Name = "lblMoTa";
        lblMoTa.Size = new Size(1158, 20);
        lblMoTa.TabIndex = 1;
        lblMoTa.Text = "Thông tin hàng hóa, giá và tồn kho hiện tại";
        // 
        // grpThongTin
        // 
        grpThongTin.BackColor = Color.White;
        grpThongTin.Controls.Add(inputTable);
        grpThongTin.Dock = DockStyle.Fill;
        grpThongTin.Location = new Point(23, 106);
        grpThongTin.Margin = new Padding(3, 0, 3, 10);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Padding = new Padding(14, 4, 10, 6);
        grpThongTin.Size = new Size(1194, 228);
        grpThongTin.TabIndex = 1;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông tin sản phẩm · Thêm mới";
        // 
        // inputTable
        // 
        inputTable.ColumnCount = 4;
        inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        inputTable.Controls.Add(lblMa, 0, 0);
        inputTable.Controls.Add(lblTen, 2, 0);
        inputTable.Controls.Add(lblDanhMuc, 0, 1);
        inputTable.Controls.Add(lblDonVi, 2, 1);
        inputTable.Controls.Add(lblTon, 0, 3);
        inputTable.Controls.Add(lblGiaNhap, 0, 2);
        inputTable.Controls.Add(lblGiaBan, 2, 2);
        inputTable.Controls.Add(txtMaSP, 1, 0);
        inputTable.Controls.Add(txtTenSP, 3, 0);
        inputTable.Controls.Add(cboDanhMuc, 1, 1);
        inputTable.Controls.Add(cboDonViTinh, 3, 1);
        inputTable.Controls.Add(txtTonKho, 1, 3);
        inputTable.Controls.Add(txtGiaNhap, 1, 2);
        inputTable.Controls.Add(txtGiaBan, 3, 2);
        inputTable.Controls.Add(chkTrangThai, 2, 3);
        inputTable.Controls.Add(lblGoiY, 0, 4);
        inputTable.Controls.Add(actions, 0, 5);
        inputTable.Dock = DockStyle.Fill;
        inputTable.Location = new Point(14, 28);
        inputTable.Name = "inputTable";
        inputTable.RowCount = 6;
        inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        inputTable.Size = new Size(1170, 190);
        inputTable.TabIndex = 0;
        // 
        // lblMa
        // 
        lblMa.Dock = DockStyle.Fill;
        lblMa.Location = new Point(3, 0);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(100, 36);
        lblMa.TabIndex = 0;
        lblMa.Text = "Mã sản phẩm";
        lblMa.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTen
        // 
        lblTen.Dock = DockStyle.Fill;
        lblTen.Location = new Point(392, 0);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(98, 36);
        lblTen.TabIndex = 1;
        lblTen.Text = "Tên sản phẩm *";
        lblTen.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDanhMuc
        // 
        lblDanhMuc.Dock = DockStyle.Fill;
        lblDanhMuc.Location = new Point(3, 36);
        lblDanhMuc.Name = "lblDanhMuc";
        lblDanhMuc.Size = new Size(100, 36);
        lblDanhMuc.TabIndex = 2;
        lblDanhMuc.Text = "Danh mục";
        lblDanhMuc.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDonVi
        // 
        lblDonVi.Dock = DockStyle.Fill;
        lblDonVi.Location = new Point(392, 36);
        lblDonVi.Name = "lblDonVi";
        lblDonVi.Size = new Size(98, 36);
        lblDonVi.TabIndex = 3;
        lblDonVi.Text = "Đơn vị tính";
        lblDonVi.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTon
        // 
        lblTon.Dock = DockStyle.Fill;
        lblTon.Location = new Point(779, 36);
        lblTon.Name = "lblTon";
        lblTon.Size = new Size(102, 36);
        lblTon.TabIndex = 4;
        lblTon.Text = "Tồn hiện tại";
        lblTon.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblGiaNhap
        // 
        lblGiaNhap.Dock = DockStyle.Fill;
        lblGiaNhap.Location = new Point(3, 72);
        lblGiaNhap.Name = "lblGiaNhap";
        lblGiaNhap.Size = new Size(100, 36);
        lblGiaNhap.TabIndex = 5;
        lblGiaNhap.Text = "Giá nhập (VND)";
        lblGiaNhap.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblGiaBan
        // 
        lblGiaBan.Dock = DockStyle.Fill;
        lblGiaBan.Location = new Point(392, 72);
        lblGiaBan.Name = "lblGiaBan";
        lblGiaBan.Size = new Size(98, 36);
        lblGiaBan.TabIndex = 6;
        lblGiaBan.Text = "Giá bán (VND)";
        lblGiaBan.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtMaSP
        // 
        txtMaSP.BackColor = Color.FromArgb(240, 243, 247);
        txtMaSP.Dock = DockStyle.Fill;
        txtMaSP.Location = new Point(110, 4);
        txtMaSP.Margin = new Padding(4, 4, 14, 4);
        txtMaSP.Name = "txtMaSP";
        txtMaSP.ReadOnly = true;
        txtMaSP.Size = new Size(265, 29);
        txtMaSP.TabIndex = 0;
        txtMaSP.TabStop = false;
        // 
        // txtTenSP
        // 
        txtTenSP.AccessibleName = "Tên sản phẩm";
        txtTenSP.Dock = DockStyle.Fill;
        txtTenSP.Location = new Point(497, 4);
        txtTenSP.Margin = new Padding(4, 4, 14, 4);
        txtTenSP.MaxLength = 150;
        txtTenSP.Name = "txtTenSP";
        txtTenSP.Size = new Size(659, 29);
        txtTenSP.TabIndex = 1;
        // 
        // cboDanhMuc
        // 
        cboDanhMuc.AccessibleName = "Danh mục sản phẩm";
        cboDanhMuc.Dock = DockStyle.Fill;
        cboDanhMuc.Location = new Point(110, 40);
        cboDanhMuc.Margin = new Padding(4, 4, 14, 4);
        cboDanhMuc.MaxLength = 100;
        cboDanhMuc.Name = "cboDanhMuc";
        cboDanhMuc.Size = new Size(265, 29);
        cboDanhMuc.TabIndex = 2;
        // 
        // cboDonViTinh
        // 
        cboDonViTinh.AccessibleName = "Đơn vị tính";
        cboDonViTinh.Dock = DockStyle.Fill;
        cboDonViTinh.Items.AddRange(new object[] { "cái", "hộp", "kg", "chai", "gói", "thùng" });
        cboDonViTinh.Location = new Point(497, 40);
        cboDonViTinh.Margin = new Padding(4, 4, 14, 4);
        cboDonViTinh.MaxLength = 30;
        cboDonViTinh.Name = "cboDonViTinh";
        cboDonViTinh.Size = new Size(265, 29);
        cboDonViTinh.TabIndex = 3;
        // 
        // txtTonKho
        // 
        txtTonKho.AccessibleName = "Tồn kho, chỉ đọc";
        txtTonKho.BackColor = Color.FromArgb(240, 243, 247);
        txtTonKho.Dock = DockStyle.Fill;
        txtTonKho.Location = new Point(888, 40);
        txtTonKho.Margin = new Padding(4, 4, 14, 4);
        txtTonKho.Name = "txtTonKho";
        txtTonKho.ReadOnly = true;
        txtTonKho.Size = new Size(268, 29);
        txtTonKho.TabIndex = 4;
        txtTonKho.TabStop = false;
        // 
        // txtGiaNhap
        // 
        txtGiaNhap.AccessibleName = "Giá nhập theo định dạng Việt Nam";
        txtGiaNhap.Dock = DockStyle.Fill;
        txtGiaNhap.Location = new Point(110, 76);
        txtGiaNhap.Margin = new Padding(4, 4, 14, 4);
        txtGiaNhap.MaxLength = 24;
        txtGiaNhap.Name = "txtGiaNhap";
        txtGiaNhap.Size = new Size(265, 29);
        txtGiaNhap.TabIndex = 5;
        // 
        // txtGiaBan
        // 
        txtGiaBan.AccessibleName = "Giá bán theo định dạng Việt Nam";
        txtGiaBan.Dock = DockStyle.Fill;
        txtGiaBan.Location = new Point(497, 76);
        txtGiaBan.Margin = new Padding(4, 4, 14, 4);
        txtGiaBan.MaxLength = 24;
        txtGiaBan.Name = "txtGiaBan";
        txtGiaBan.Size = new Size(265, 29);
        txtGiaBan.TabIndex = 6;
        // 
        // chkTrangThai
        // 
        chkTrangThai.Checked = true;
        chkTrangThai.CheckState = CheckState.Checked;
        inputTable.SetColumnSpan(chkTrangThai, 2);
        chkTrangThai.Dock = DockStyle.Fill;
        chkTrangThai.Location = new Point(780, 76);
        chkTrangThai.Margin = new Padding(4, 4, 14, 4);
        chkTrangThai.Name = "chkTrangThai";
        chkTrangThai.Size = new Size(376, 28);
        chkTrangThai.TabIndex = 7;
        chkTrangThai.Text = "Đang kinh doanh";
        // 
        // lblGoiY
        // 
        inputTable.SetColumnSpan(lblGoiY, 4);
        lblGoiY.Dock = DockStyle.Fill;
        lblGoiY.Font = new Font("Segoe UI", 8.5F);
        lblGoiY.ForeColor = Color.FromArgb(102, 115, 131);
        lblGoiY.Location = new Point(3, 108);
        lblGoiY.Name = "lblGoiY";
        lblGoiY.Size = new Size(1164, 24);
        lblGoiY.TabIndex = 8;
        lblGoiY.Text = "Giá dùng dấu phẩy cho phần lẻ, ví dụ 125.000,50. Tồn kho chỉ thay đổi qua nhập/xuất.";
        lblGoiY.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // actions
        // 
        inputTable.SetColumnSpan(actions, 4);
        actions.Controls.Add(btnMoi);
        actions.Controls.Add(btnThem);
        actions.Controls.Add(btnSua);
        actions.Controls.Add(btnXoa);
        actions.Controls.Add(btnLamMoi);
        actions.Dock = DockStyle.Fill;
        actions.Location = new Point(0, 136);
        actions.Margin = new Padding(0, 4, 0, 0);
        actions.Name = "actions";
        actions.Size = new Size(1170, 54);
        actions.TabIndex = 9;
        actions.WrapContents = false;
        // 
        // btnMoi
        // 
        btnMoi.BackColor = Color.White;
        btnMoi.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.ForeColor = Color.FromArgb(38, 55, 73);
        btnMoi.Location = new Point(0, 0);
        btnMoi.Margin = new Padding(0, 0, 8, 0);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(106, 34);
        btnMoi.TabIndex = 8;
        btnMoi.Text = "Nhập mới";
        btnMoi.UseVisualStyleBackColor = false;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.FromArgb(224, 145, 44);
        btnThem.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.ForeColor = Color.FromArgb(35, 39, 44);
        btnThem.Location = new Point(114, 0);
        btnThem.Margin = new Padding(0, 0, 8, 0);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(130, 34);
        btnThem.TabIndex = 9;
        btnThem.Text = "Thêm sản phẩm";
        btnThem.UseVisualStyleBackColor = false;
        // 
        // btnSua
        // 
        btnSua.BackColor = Color.FromArgb(29, 46, 65);
        btnSua.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.ForeColor = Color.White;
        btnSua.Location = new Point(258, 0);
        btnSua.Margin = new Padding(0, 0, 8, 0);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(126, 34);
        btnSua.TabIndex = 10;
        btnSua.Text = "Lưu thay đổi";
        btnSua.UseVisualStyleBackColor = false;
        // 
        // btnXoa
        // 
        btnXoa.BackColor = Color.FromArgb(251, 236, 234);
        btnXoa.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.ForeColor = Color.FromArgb(158, 53, 48);
        btnXoa.Location = new Point(392, 0);
        btnXoa.Margin = new Padding(0, 0, 8, 0);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(178, 34);
        btnXoa.TabIndex = 11;
        btnXoa.Text = "Xóa / ngừng kinh doanh";
        btnXoa.UseVisualStyleBackColor = false;
        // 
        // btnLamMoi
        // 
        btnLamMoi.BackColor = Color.White;
        btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.ForeColor = Color.FromArgb(38, 55, 73);
        btnLamMoi.Location = new Point(592, 0);
        btnLamMoi.Margin = new Padding(0, 0, 8, 0);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(106, 34);
        btnLamMoi.TabIndex = 12;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        // 
        // grpBoLoc
        // 
        grpBoLoc.BackColor = Color.White;
        grpBoLoc.Controls.Add(filterTable);
        grpBoLoc.Dock = DockStyle.Fill;
        grpBoLoc.Location = new Point(23, 344);
        grpBoLoc.Margin = new Padding(3, 0, 3, 10);
        grpBoLoc.Name = "grpBoLoc";
        grpBoLoc.Padding = new Padding(14, 4, 10, 6);
        grpBoLoc.Size = new Size(1194, 84);
        grpBoLoc.TabIndex = 2;
        grpBoLoc.TabStop = false;
        grpBoLoc.Text = "Tìm kiếm và lọc";
        // 
        // filterTable
        // 
        filterTable.ColumnCount = 4;
        filterTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        filterTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filterTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        filterTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
        filterTable.Controls.Add(lblTimKiem, 0, 0);
        filterTable.Controls.Add(txtTimKiem, 0, 1);
        filterTable.Controls.Add(lblLocDanhMuc, 1, 0);
        filterTable.Controls.Add(cboLocDanhMuc, 1, 1);
        filterTable.Controls.Add(lblLocTrangThai, 2, 0);
        filterTable.Controls.Add(cboLocTrangThai, 2, 1);
        filterTable.Controls.Add(btnTimKiem, 3, 1);
        filterTable.Dock = DockStyle.Fill;
        filterTable.Location = new Point(14, 28);
        filterTable.Name = "filterTable";
        filterTable.RowCount = 2;
        filterTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        filterTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterTable.Size = new Size(1170, 46);
        filterTable.TabIndex = 0;
        // 
        // lblTimKiem
        // 
        lblTimKiem.Dock = DockStyle.Fill;
        lblTimKiem.Font = new Font("Segoe UI", 8.5F);
        lblTimKiem.ForeColor = Color.FromArgb(102, 115, 131);
        lblTimKiem.Location = new Point(3, 0);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.Size = new Size(485, 20);
        lblTimKiem.TabIndex = 0;
        lblTimKiem.Text = "Mã hoặc tên sản phẩm";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Dock = DockStyle.Fill;
        txtTimKiem.Location = new Point(4, 24);
        txtTimKiem.Margin = new Padding(4, 4, 14, 4);
        txtTimKiem.MaxLength = 150;
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Nhập mã hoặc tên sản phẩm…";
        txtTimKiem.Size = new Size(473, 29);
        txtTimKiem.TabIndex = 13;
        // 
        // lblLocDanhMuc
        // 
        lblLocDanhMuc.Dock = DockStyle.Fill;
        lblLocDanhMuc.Font = new Font("Segoe UI", 8.5F);
        lblLocDanhMuc.ForeColor = Color.FromArgb(102, 115, 131);
        lblLocDanhMuc.Location = new Point(494, 0);
        lblLocDanhMuc.Name = "lblLocDanhMuc";
        lblLocDanhMuc.Size = new Size(286, 20);
        lblLocDanhMuc.TabIndex = 14;
        lblLocDanhMuc.Text = "Danh mục";
        // 
        // cboLocDanhMuc
        // 
        cboLocDanhMuc.Dock = DockStyle.Fill;
        cboLocDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocDanhMuc.Items.AddRange(new object[] { "Tất cả danh mục" });
        cboLocDanhMuc.Location = new Point(495, 24);
        cboLocDanhMuc.Margin = new Padding(4, 4, 14, 4);
        cboLocDanhMuc.Name = "cboLocDanhMuc";
        cboLocDanhMuc.Size = new Size(274, 29);
        cboLocDanhMuc.TabIndex = 14;
        // 
        // lblLocTrangThai
        // 
        lblLocTrangThai.Dock = DockStyle.Fill;
        lblLocTrangThai.Font = new Font("Segoe UI", 8.5F);
        lblLocTrangThai.ForeColor = Color.FromArgb(102, 115, 131);
        lblLocTrangThai.Location = new Point(786, 0);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(239, 20);
        lblLocTrangThai.TabIndex = 15;
        lblLocTrangThai.Text = "Trạng thái";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.Dock = DockStyle.Fill;
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang kinh doanh", "Ngừng kinh doanh" });
        cboLocTrangThai.Location = new Point(787, 24);
        cboLocTrangThai.Margin = new Padding(4, 4, 14, 4);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(227, 29);
        cboLocTrangThai.TabIndex = 15;
        // 
        // btnTimKiem
        // 
        btnTimKiem.BackColor = Color.FromArgb(29, 46, 65);
        btnTimKiem.Dock = DockStyle.Fill;
        btnTimKiem.FlatStyle = FlatStyle.Flat;
        btnTimKiem.ForeColor = Color.White;
        btnTimKiem.Location = new Point(1032, 23);
        btnTimKiem.Margin = new Padding(4, 3, 4, 3);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(134, 28);
        btnTimKiem.TabIndex = 16;
        btnTimKiem.Text = "Tìm / lọc";
        btnTimKiem.UseVisualStyleBackColor = false;
        // 
        // gridPanel
        // 
        gridPanel.BackColor = Color.White;
        gridPanel.Controls.Add(dgvSanPham);
        gridPanel.Dock = DockStyle.Fill;
        gridPanel.Location = new Point(23, 438);
        gridPanel.Margin = new Padding(3, 0, 3, 6);
        gridPanel.Name = "gridPanel";
        gridPanel.Size = new Size(1194, 288);
        gridPanel.TabIndex = 3;
        // 
        // dgvSanPham
        // 
        dgvSanPham.AllowUserToAddRows = false;
        dgvSanPham.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
        dgvSanPham.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvSanPham.AutoGenerateColumns = false;
        dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSanPham.BackgroundColor = Color.White;
        dgvSanPham.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(231, 237, 243);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(29, 46, 65);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvSanPham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvSanPham.ColumnHeadersHeight = 40;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(38, 55, 73);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(49, 75, 98);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvSanPham.DefaultCellStyle = dataGridViewCellStyle3;
        dgvSanPham.Dock = DockStyle.Fill;
        dgvSanPham.EnableHeadersVisualStyles = false;
        dgvSanPham.GridColor = Color.FromArgb(232, 237, 242);
        dgvSanPham.Location = new Point(0, 0);
        dgvSanPham.MultiSelect = false;
        dgvSanPham.Name = "dgvSanPham";
        dgvSanPham.ReadOnly = true;
        dgvSanPham.RowHeadersVisible = false;
        dgvSanPham.RowHeadersWidth = 51;
        dgvSanPham.RowTemplate.Height = 36;
        dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSanPham.Size = new Size(1194, 288);
        dgvSanPham.TabIndex = 17;
        var colMa = new DataGridViewTextBoxColumn();
        colMa.Name = "colMa";
        colMa.DataPropertyName = "MaSanPham";
        colMa.HeaderText = "Mã";
        colMa.FillWeight = 55F;
        colMa.MinimumWidth = 55;
        colMa.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colMa);
        var colTen = new DataGridViewTextBoxColumn();
        colTen.Name = "colTen";
        colTen.DataPropertyName = "TenSanPham";
        colTen.HeaderText = "Tên sản phẩm";
        colTen.FillWeight = 185F;
        colTen.MinimumWidth = 55;
        colTen.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colTen);
        var colDanhMuc = new DataGridViewTextBoxColumn();
        colDanhMuc.Name = "colDanhMuc";
        colDanhMuc.DataPropertyName = "DanhMuc";
        colDanhMuc.HeaderText = "Danh mục";
        colDanhMuc.FillWeight = 105F;
        colDanhMuc.MinimumWidth = 55;
        colDanhMuc.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colDanhMuc);
        var colDonVi = new DataGridViewTextBoxColumn();
        colDonVi.Name = "colDonVi";
        colDonVi.DataPropertyName = "DonViTinh";
        colDonVi.HeaderText = "Đơn vị";
        colDonVi.FillWeight = 70F;
        colDonVi.MinimumWidth = 55;
        colDonVi.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colDonVi);
        var colTon = new DataGridViewTextBoxColumn();
        colTon.Name = "colTon";
        colTon.DataPropertyName = "SoLuongTon";
        colTon.HeaderText = "Tồn kho";
        colTon.FillWeight = 70F;
        colTon.MinimumWidth = 55;
        colTon.DefaultCellStyle.Format = "N0";
        colTon.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        colTon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colTon.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colTon);
        var colGiaNhap = new DataGridViewTextBoxColumn();
        colGiaNhap.Name = "colGiaNhap";
        colGiaNhap.DataPropertyName = "GiaNhap";
        colGiaNhap.HeaderText = "Giá nhập";
        colGiaNhap.FillWeight = 105F;
        colGiaNhap.MinimumWidth = 55;
        colGiaNhap.DefaultCellStyle.Format = "N2";
        colGiaNhap.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        colGiaNhap.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colGiaNhap.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colGiaNhap);
        var colGiaBan = new DataGridViewTextBoxColumn();
        colGiaBan.Name = "colGiaBan";
        colGiaBan.DataPropertyName = "GiaBan";
        colGiaBan.HeaderText = "Giá bán";
        colGiaBan.FillWeight = 105F;
        colGiaBan.MinimumWidth = 55;
        colGiaBan.DefaultCellStyle.Format = "N2";
        colGiaBan.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        colGiaBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colGiaBan.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colGiaBan);
        var colTrangThai = new DataGridViewTextBoxColumn();
        colTrangThai.Name = "colTrangThai";
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.FillWeight = 135F;
        colTrangThai.MinimumWidth = 120;
        colTrangThai.SortMode = DataGridViewColumnSortMode.NotSortable;
        dgvSanPham.Columns.Add(colTrangThai);
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoEllipsis = true;
        lblTrangThai.Dock = DockStyle.Fill;
        lblTrangThai.ForeColor = Color.FromArgb(87, 104, 123);
        lblTrangThai.Location = new Point(23, 732);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(1194, 28);
        lblTrangThai.TabIndex = 4;
        lblTrangThai.Text = "Sẵn sàng";
        lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // FrmSanPham
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(242, 245, 248);
        ClientSize = new Size(1240, 780);
        Controls.Add(root);
        Font = new Font("Segoe UI", 9.5F);
        ForeColor = Color.FromArgb(38, 55, 73);
        MinimumSize = new Size(820, 700);
        Name = "FrmSanPham";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý kho · Sản phẩm";
        root.ResumeLayout(false);
        header.ResumeLayout(false);
        grpThongTin.ResumeLayout(false);
        inputTable.ResumeLayout(false);
        inputTable.PerformLayout();
        actions.ResumeLayout(false);
        grpBoLoc.ResumeLayout(false);
        filterTable.ResumeLayout(false);
        filterTable.PerformLayout();
        gridPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
    }
}
