namespace QuanLyKhoHang.GUI.Forms;

partial class FrmNhapKho
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        tabs = new TabControl();
        tabLapPhieu = new TabPage();
        lblMaNhap = new Label();
        txtMaNhap = new TextBox();
        lblNgayNhap = new Label();
        dtpNgayNhap = new DateTimePicker();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        lblSanPham = new Label();
        cboSanPham = new ComboBox();
        lblSoLuong = new Label();
        nudSoLuong = new NumericUpDown();
        lblDonGia = new Label();
        nudDonGia = new NumericUpDown();
        btnThemSP = new Button();
        btnXoaSP = new Button();
        btnTaiLai = new Button();
        dgvChiTietNhap = new DataGridView();
        dgvChiTietNhapMaSanPham = new DataGridViewTextBoxColumn();
        dgvChiTietNhapTenSanPham = new DataGridViewTextBoxColumn();
        dgvChiTietNhapSoLuong = new DataGridViewTextBoxColumn();
        dgvChiTietNhapDonGia = new DataGridViewTextBoxColumn();
        dgvChiTietNhapThanhTien = new DataGridViewTextBoxColumn();
        btnLuuPhieu = new Button();
        btnHuy = new Button();
        lblTongTien = new Label();
        tabLichSu = new TabPage();
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        btnLoc = new Button();
        btnXemChiTiet = new Button();
        dgvPhieu = new DataGridView();
        dgvPhieuMaNhap = new DataGridViewTextBoxColumn();
        dgvPhieuNgayNhap = new DataGridViewTextBoxColumn();
        dgvPhieuGhiChu = new DataGridViewTextBoxColumn();
        lblChiTiet = new Label();
        dgvXem = new DataGridView();
        dgvXemMaSanPham = new DataGridViewTextBoxColumn();
        dgvXemTenSanPham = new DataGridViewTextBoxColumn();
        dgvXemSoLuong = new DataGridViewTextBoxColumn();
        dgvXemDonGia = new DataGridViewTextBoxColumn();
        dgvXemThanhTien = new DataGridViewTextBoxColumn();
        lblLichSu = new Label();
        tabs.SuspendLayout();
        tabLapPhieu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).BeginInit();
        tabLichSu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvXem).BeginInit();
        SuspendLayout();
        // 
        // tabs
        // 
        tabs.Controls.Add(tabLapPhieu);
        tabs.Controls.Add(tabLichSu);
        tabs.Dock = DockStyle.Fill;
        tabs.Location = new Point(0, 0);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(1080, 614);
        tabs.TabIndex = 0;
        tabs.SelectedIndexChanged += tabs_SelectedIndexChanged;
        // 
        // tabLapPhieu
        // 
        tabLapPhieu.BackColor = Color.White;
        tabLapPhieu.Controls.Add(lblMaNhap);
        tabLapPhieu.Controls.Add(txtMaNhap);
        tabLapPhieu.Controls.Add(lblNgayNhap);
        tabLapPhieu.Controls.Add(dtpNgayNhap);
        tabLapPhieu.Controls.Add(lblGhiChu);
        tabLapPhieu.Controls.Add(txtGhiChu);
        tabLapPhieu.Controls.Add(lblSanPham);
        tabLapPhieu.Controls.Add(cboSanPham);
        tabLapPhieu.Controls.Add(lblSoLuong);
        tabLapPhieu.Controls.Add(nudSoLuong);
        tabLapPhieu.Controls.Add(lblDonGia);
        tabLapPhieu.Controls.Add(nudDonGia);
        tabLapPhieu.Controls.Add(btnThemSP);
        tabLapPhieu.Controls.Add(btnXoaSP);
        tabLapPhieu.Controls.Add(btnTaiLai);
        tabLapPhieu.Controls.Add(dgvChiTietNhap);
        tabLapPhieu.Controls.Add(btnLuuPhieu);
        tabLapPhieu.Controls.Add(btnHuy);
        tabLapPhieu.Controls.Add(lblTongTien);
        tabLapPhieu.Location = new Point(4, 32);
        tabLapPhieu.Name = "tabLapPhieu";
        tabLapPhieu.Size = new Size(1072, 578);
        tabLapPhieu.TabIndex = 1;
        tabLapPhieu.Text = "Lập phiếu";
        // 
        // lblMaNhap
        // 
        lblMaNhap.Location = new Point(20, 12);
        lblMaNhap.Name = "lblMaNhap";
        lblMaNhap.Size = new Size(140, 26);
        lblMaNhap.TabIndex = 0;
        lblMaNhap.Text = "Mã phiếu";
        lblMaNhap.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtMaNhap
        // 
        txtMaNhap.Location = new Point(20, 40);
        txtMaNhap.Name = "txtMaNhap";
        txtMaNhap.ReadOnly = true;
        txtMaNhap.Size = new Size(145, 30);
        txtMaNhap.TabIndex = 1;
        txtMaNhap.Text = "Tự tăng";
        // 
        // lblNgayNhap
        // 
        lblNgayNhap.Location = new Point(184, 12);
        lblNgayNhap.Name = "lblNgayNhap";
        lblNgayNhap.Size = new Size(180, 26);
        lblNgayNhap.TabIndex = 2;
        lblNgayNhap.Text = "Ngày nhập";
        lblNgayNhap.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpNgayNhap
        // 
        dtpNgayNhap.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpNgayNhap.Format = DateTimePickerFormat.Custom;
        dtpNgayNhap.Location = new Point(184, 40);
        dtpNgayNhap.Name = "dtpNgayNhap";
        dtpNgayNhap.Size = new Size(222, 30);
        dtpNgayNhap.TabIndex = 3;
        // 
        // lblGhiChu
        // 
        lblGhiChu.Location = new Point(426, 12);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Size = new Size(150, 26);
        lblGhiChu.TabIndex = 4;
        lblGhiChu.Text = "Ghi chú";
        lblGhiChu.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtGhiChu
        // 
        txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtGhiChu.Location = new Point(426, 40);
        txtGhiChu.MaxLength = 255;
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.Size = new Size(626, 30);
        txtGhiChu.TabIndex = 5;
        // 
        // lblSanPham
        // 
        lblSanPham.Location = new Point(20, 84);
        lblSanPham.Name = "lblSanPham";
        lblSanPham.Size = new Size(200, 26);
        lblSanPham.TabIndex = 6;
        lblSanPham.Text = "Sản phẩm";
        lblSanPham.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboSanPham
        // 
        cboSanPham.DisplayMember = "HienThi";
        cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSanPham.Location = new Point(20, 112);
        cboSanPham.Name = "cboSanPham";
        cboSanPham.Size = new Size(277, 31);
        cboSanPham.TabIndex = 7;
        cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
        // 
        // lblSoLuong
        // 
        lblSoLuong.Location = new Point(312, 84);
        lblSoLuong.Name = "lblSoLuong";
        lblSoLuong.Size = new Size(120, 26);
        lblSoLuong.TabIndex = 8;
        lblSoLuong.Text = "Số lượng";
        lblSoLuong.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nudSoLuong
        // 
        nudSoLuong.Location = new Point(312, 112);
        nudSoLuong.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSoLuong.Name = "nudSoLuong";
        nudSoLuong.Size = new Size(135, 30);
        nudSoLuong.TabIndex = 9;
        nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblDonGia
        // 
        lblDonGia.Location = new Point(462, 84);
        lblDonGia.Name = "lblDonGia";
        lblDonGia.Size = new Size(155, 26);
        lblDonGia.TabIndex = 10;
        lblDonGia.Text = "Đơn giá";
        lblDonGia.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nudDonGia
        // 
        nudDonGia.DecimalPlaces = 2;
        nudDonGia.Location = new Point(462, 112);
        nudDonGia.Maximum = new decimal(new int[] { -1530494977, 232830, 0, 131072 });
        nudDonGia.Name = "nudDonGia";
        nudDonGia.Size = new Size(190, 30);
        nudDonGia.TabIndex = 11;
        nudDonGia.ThousandsSeparator = true;
        // 
        // btnThemSP
        // 
        btnThemSP.BackColor = Color.Teal;
        btnThemSP.FlatStyle = FlatStyle.Flat;
        btnThemSP.ForeColor = Color.White;
        btnThemSP.Location = new Point(669, 108);
        btnThemSP.Name = "btnThemSP";
        btnThemSP.Size = new Size(124, 36);
        btnThemSP.TabIndex = 12;
        btnThemSP.Text = "Thêm dòng";
        btnThemSP.UseVisualStyleBackColor = false;
        btnThemSP.Click += btnThemSP_Click;
        // 
        // btnXoaSP
        // 
        btnXoaSP.Location = new Point(804, 108);
        btnXoaSP.Name = "btnXoaSP";
        btnXoaSP.Size = new Size(116, 36);
        btnXoaSP.TabIndex = 13;
        btnXoaSP.Text = "Xóa dòng";
        btnXoaSP.UseVisualStyleBackColor = true;
        btnXoaSP.Click += btnXoaSP_Click;
        // 
        // btnTaiLai
        // 
        btnTaiLai.Location = new Point(931, 108);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Size = new Size(115, 36);
        btnTaiLai.TabIndex = 14;
        btnTaiLai.Text = "Tải lại SP";
        btnTaiLai.UseVisualStyleBackColor = true;
        btnTaiLai.Click += btnTaiLai_Click;
        // 
        // dgvChiTietNhap
        // 
        dgvChiTietNhap.AllowUserToAddRows = false;
        dgvChiTietNhap.AllowUserToDeleteRows = false;
        dgvChiTietNhap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvChiTietNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTietNhap.BackgroundColor = Color.WhiteSmoke;
        dgvChiTietNhap.BorderStyle = BorderStyle.None;
        dgvChiTietNhap.ColumnHeadersHeight = 29;
        dgvChiTietNhap.Columns.AddRange(new DataGridViewColumn[] { dgvChiTietNhapMaSanPham, dgvChiTietNhapTenSanPham, dgvChiTietNhapSoLuong, dgvChiTietNhapDonGia, dgvChiTietNhapThanhTien });
        dgvChiTietNhap.Location = new Point(20, 163);
        dgvChiTietNhap.MultiSelect = false;
        dgvChiTietNhap.Name = "dgvChiTietNhap";
        dgvChiTietNhap.ReadOnly = true;
        dgvChiTietNhap.RowHeadersVisible = false;
        dgvChiTietNhap.RowHeadersWidth = 51;
        dgvChiTietNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTietNhap.Size = new Size(1032, 346);
        dgvChiTietNhap.TabIndex = 15;
        // 
        // dgvChiTietNhapMaSanPham
        // 
        dgvChiTietNhapMaSanPham.DataPropertyName = "MaSanPham";
        dgvChiTietNhapMaSanPham.FillWeight = 60F;
        dgvChiTietNhapMaSanPham.HeaderText = "Mã SP";
        dgvChiTietNhapMaSanPham.MinimumWidth = 6;
        dgvChiTietNhapMaSanPham.Name = "dgvChiTietNhapMaSanPham";
        dgvChiTietNhapMaSanPham.ReadOnly = true;
        dgvChiTietNhapMaSanPham.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvChiTietNhapTenSanPham
        // 
        dgvChiTietNhapTenSanPham.DataPropertyName = "TenSanPham";
        dgvChiTietNhapTenSanPham.FillWeight = 160F;
        dgvChiTietNhapTenSanPham.HeaderText = "Sản phẩm";
        dgvChiTietNhapTenSanPham.MinimumWidth = 6;
        dgvChiTietNhapTenSanPham.Name = "dgvChiTietNhapTenSanPham";
        dgvChiTietNhapTenSanPham.ReadOnly = true;
        dgvChiTietNhapTenSanPham.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvChiTietNhapSoLuong
        // 
        dgvChiTietNhapSoLuong.DataPropertyName = "SoLuong";
        dgvChiTietNhapSoLuong.FillWeight = 75F;
        dgvChiTietNhapSoLuong.HeaderText = "Số lượng";
        dgvChiTietNhapSoLuong.MinimumWidth = 6;
        dgvChiTietNhapSoLuong.Name = "dgvChiTietNhapSoLuong";
        dgvChiTietNhapSoLuong.ReadOnly = true;
        dgvChiTietNhapSoLuong.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvChiTietNhapDonGia
        // 
        dgvChiTietNhapDonGia.DataPropertyName = "DonGia";
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "N2";
        dgvChiTietNhapDonGia.DefaultCellStyle = dataGridViewCellStyle1;
        dgvChiTietNhapDonGia.HeaderText = "Đơn giá";
        dgvChiTietNhapDonGia.MinimumWidth = 6;
        dgvChiTietNhapDonGia.Name = "dgvChiTietNhapDonGia";
        dgvChiTietNhapDonGia.ReadOnly = true;
        dgvChiTietNhapDonGia.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvChiTietNhapThanhTien
        // 
        dgvChiTietNhapThanhTien.DataPropertyName = "ThanhTien";
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.Format = "N2";
        dgvChiTietNhapThanhTien.DefaultCellStyle = dataGridViewCellStyle2;
        dgvChiTietNhapThanhTien.FillWeight = 110F;
        dgvChiTietNhapThanhTien.HeaderText = "Thành tiền";
        dgvChiTietNhapThanhTien.MinimumWidth = 6;
        dgvChiTietNhapThanhTien.Name = "dgvChiTietNhapThanhTien";
        dgvChiTietNhapThanhTien.ReadOnly = true;
        dgvChiTietNhapThanhTien.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // btnLuuPhieu
        // 
        btnLuuPhieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLuuPhieu.BackColor = Color.Teal;
        btnLuuPhieu.FlatStyle = FlatStyle.Flat;
        btnLuuPhieu.ForeColor = Color.White;
        btnLuuPhieu.Location = new Point(20, 526);
        btnLuuPhieu.Name = "btnLuuPhieu";
        btnLuuPhieu.Size = new Size(135, 36);
        btnLuuPhieu.TabIndex = 16;
        btnLuuPhieu.Text = "Lưu phiếu";
        btnLuuPhieu.UseVisualStyleBackColor = false;
        btnLuuPhieu.Click += btnLuuPhieu_Click;
        // 
        // btnHuy
        // 
        btnHuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnHuy.Location = new Point(167, 526);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(120, 36);
        btnHuy.TabIndex = 17;
        btnHuy.Text = "Hủy nháp";
        btnHuy.UseVisualStyleBackColor = true;
        btnHuy.Click += btnHuy_Click;
        // 
        // lblTongTien
        // 
        lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTongTien.ForeColor = Color.Teal;
        lblTongTien.Location = new Point(316, 530);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.Size = new Size(730, 26);
        lblTongTien.TabIndex = 18;
        lblTongTien.Text = "Tổng tiền  0 đ";
        lblTongTien.TextAlign = ContentAlignment.MiddleRight;
        // 
        // tabLichSu
        // 
        tabLichSu.BackColor = Color.White;
        tabLichSu.Controls.Add(lblTuNgay);
        tabLichSu.Controls.Add(dtpTuNgay);
        tabLichSu.Controls.Add(lblDenNgay);
        tabLichSu.Controls.Add(dtpDenNgay);
        tabLichSu.Controls.Add(btnLoc);
        tabLichSu.Controls.Add(btnXemChiTiet);
        tabLichSu.Controls.Add(dgvPhieu);
        tabLichSu.Controls.Add(lblChiTiet);
        tabLichSu.Controls.Add(dgvXem);
        tabLichSu.Controls.Add(lblLichSu);
        tabLichSu.Location = new Point(4, 32);
        tabLichSu.Name = "tabLichSu";
        tabLichSu.Size = new Size(1072, 578);
        tabLichSu.TabIndex = 19;
        tabLichSu.Text = "Lịch sử nhập";
        // 
        // lblTuNgay
        // 
        lblTuNgay.Location = new Point(20, 12);
        lblTuNgay.Name = "lblTuNgay";
        lblTuNgay.Size = new Size(160, 26);
        lblTuNgay.TabIndex = 0;
        lblTuNgay.Text = "Từ ngày";
        lblTuNgay.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.Format = DateTimePickerFormat.Short;
        dtpTuNgay.Location = new Point(20, 40);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(190, 30);
        dtpTuNgay.TabIndex = 1;
        // 
        // lblDenNgay
        // 
        lblDenNgay.Location = new Point(230, 12);
        lblDenNgay.Name = "lblDenNgay";
        lblDenNgay.Size = new Size(160, 26);
        lblDenNgay.TabIndex = 2;
        lblDenNgay.Text = "Đến ngày";
        lblDenNgay.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.Format = DateTimePickerFormat.Short;
        dtpDenNgay.Location = new Point(230, 40);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(190, 30);
        dtpDenNgay.TabIndex = 3;
        // 
        // btnLoc
        // 
        btnLoc.BackColor = Color.Teal;
        btnLoc.FlatStyle = FlatStyle.Flat;
        btnLoc.ForeColor = Color.White;
        btnLoc.Location = new Point(440, 35);
        btnLoc.Name = "btnLoc";
        btnLoc.Size = new Size(130, 36);
        btnLoc.TabIndex = 4;
        btnLoc.Text = "Lọc phiếu";
        btnLoc.UseVisualStyleBackColor = false;
        btnLoc.Click += btnLoc_Click;
        // 
        // btnXemChiTiet
        // 
        btnXemChiTiet.Location = new Point(582, 35);
        btnXemChiTiet.Name = "btnXemChiTiet";
        btnXemChiTiet.Size = new Size(146, 36);
        btnXemChiTiet.TabIndex = 5;
        btnXemChiTiet.Text = "Xem chi tiết";
        btnXemChiTiet.UseVisualStyleBackColor = true;
        btnXemChiTiet.Click += btnXemChiTiet_Click;
        // 
        // dgvPhieu
        // 
        dgvPhieu.AllowUserToAddRows = false;
        dgvPhieu.AllowUserToDeleteRows = false;
        dgvPhieu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhieu.BackgroundColor = Color.WhiteSmoke;
        dgvPhieu.BorderStyle = BorderStyle.None;
        dgvPhieu.ColumnHeadersHeight = 29;
        dgvPhieu.Columns.AddRange(new DataGridViewColumn[] { dgvPhieuMaNhap, dgvPhieuNgayNhap, dgvPhieuGhiChu });
        dgvPhieu.Location = new Point(20, 89);
        dgvPhieu.MultiSelect = false;
        dgvPhieu.Name = "dgvPhieu";
        dgvPhieu.ReadOnly = true;
        dgvPhieu.RowHeadersVisible = false;
        dgvPhieu.RowHeadersWidth = 51;
        dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhieu.Size = new Size(1032, 184);
        dgvPhieu.TabIndex = 6;
        dgvPhieu.SelectionChanged += dgvPhieu_SelectionChanged;
        // 
        // dgvPhieuMaNhap
        // 
        dgvPhieuMaNhap.DataPropertyName = "MaNhap";
        dgvPhieuMaNhap.FillWeight = 60F;
        dgvPhieuMaNhap.HeaderText = "Mã phiếu";
        dgvPhieuMaNhap.MinimumWidth = 6;
        dgvPhieuMaNhap.Name = "dgvPhieuMaNhap";
        dgvPhieuMaNhap.ReadOnly = true;
        dgvPhieuMaNhap.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvPhieuNgayNhap
        // 
        dgvPhieuNgayNhap.DataPropertyName = "NgayNhap";
        dgvPhieuNgayNhap.FillWeight = 110F;
        dgvPhieuNgayNhap.HeaderText = "Ngày nhập";
        dgvPhieuNgayNhap.MinimumWidth = 6;
        dgvPhieuNgayNhap.Name = "dgvPhieuNgayNhap";
        dgvPhieuNgayNhap.ReadOnly = true;
        dgvPhieuNgayNhap.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvPhieuGhiChu
        // 
        dgvPhieuGhiChu.DataPropertyName = "GhiChu";
        dgvPhieuGhiChu.FillWeight = 190F;
        dgvPhieuGhiChu.HeaderText = "Ghi chú";
        dgvPhieuGhiChu.MinimumWidth = 6;
        dgvPhieuGhiChu.Name = "dgvPhieuGhiChu";
        dgvPhieuGhiChu.ReadOnly = true;
        dgvPhieuGhiChu.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblChiTiet
        // 
        lblChiTiet.Location = new Point(20, 284);
        lblChiTiet.Name = "lblChiTiet";
        lblChiTiet.Size = new Size(250, 26);
        lblChiTiet.TabIndex = 7;
        lblChiTiet.Text = "Chi tiết phiếu";
        lblChiTiet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvXem
        // 
        dgvXem.AllowUserToAddRows = false;
        dgvXem.AllowUserToDeleteRows = false;
        dgvXem.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvXem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvXem.BackgroundColor = Color.WhiteSmoke;
        dgvXem.BorderStyle = BorderStyle.None;
        dgvXem.ColumnHeadersHeight = 29;
        dgvXem.Columns.AddRange(new DataGridViewColumn[] { dgvXemMaSanPham, dgvXemTenSanPham, dgvXemSoLuong, dgvXemDonGia, dgvXemThanhTien });
        dgvXem.Location = new Point(20, 318);
        dgvXem.MultiSelect = false;
        dgvXem.Name = "dgvXem";
        dgvXem.ReadOnly = true;
        dgvXem.RowHeadersVisible = false;
        dgvXem.RowHeadersWidth = 51;
        dgvXem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvXem.Size = new Size(1032, 198);
        dgvXem.TabIndex = 8;
        // 
        // dgvXemMaSanPham
        // 
        dgvXemMaSanPham.DataPropertyName = "MaSanPham";
        dgvXemMaSanPham.FillWeight = 60F;
        dgvXemMaSanPham.HeaderText = "Mã SP";
        dgvXemMaSanPham.MinimumWidth = 6;
        dgvXemMaSanPham.Name = "dgvXemMaSanPham";
        dgvXemMaSanPham.ReadOnly = true;
        dgvXemMaSanPham.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvXemTenSanPham
        // 
        dgvXemTenSanPham.DataPropertyName = "TenSanPham";
        dgvXemTenSanPham.FillWeight = 160F;
        dgvXemTenSanPham.HeaderText = "Sản phẩm";
        dgvXemTenSanPham.MinimumWidth = 6;
        dgvXemTenSanPham.Name = "dgvXemTenSanPham";
        dgvXemTenSanPham.ReadOnly = true;
        dgvXemTenSanPham.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvXemSoLuong
        // 
        dgvXemSoLuong.DataPropertyName = "SoLuong";
        dgvXemSoLuong.FillWeight = 75F;
        dgvXemSoLuong.HeaderText = "Số lượng";
        dgvXemSoLuong.MinimumWidth = 6;
        dgvXemSoLuong.Name = "dgvXemSoLuong";
        dgvXemSoLuong.ReadOnly = true;
        dgvXemSoLuong.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvXemDonGia
        // 
        dgvXemDonGia.DataPropertyName = "DonGia";
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle3.Format = "N2";
        dgvXemDonGia.DefaultCellStyle = dataGridViewCellStyle3;
        dgvXemDonGia.HeaderText = "Đơn giá";
        dgvXemDonGia.MinimumWidth = 6;
        dgvXemDonGia.Name = "dgvXemDonGia";
        dgvXemDonGia.ReadOnly = true;
        dgvXemDonGia.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvXemThanhTien
        // 
        dgvXemThanhTien.DataPropertyName = "ThanhTien";
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle4.Format = "N2";
        dgvXemThanhTien.DefaultCellStyle = dataGridViewCellStyle4;
        dgvXemThanhTien.FillWeight = 110F;
        dgvXemThanhTien.HeaderText = "Thành tiền";
        dgvXemThanhTien.MinimumWidth = 6;
        dgvXemThanhTien.Name = "dgvXemThanhTien";
        dgvXemThanhTien.ReadOnly = true;
        dgvXemThanhTien.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblLichSu
        // 
        lblLichSu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblLichSu.ForeColor = Color.Teal;
        lblLichSu.Location = new Point(20, 531);
        lblLichSu.Name = "lblLichSu";
        lblLichSu.Size = new Size(1026, 26);
        lblLichSu.TabIndex = 9;
        lblLichSu.Text = "Chưa chọn phiếu";
        lblLichSu.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // FrmNhapKho
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1080, 614);
        Controls.Add(tabs);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1096, 590);
        Name = "FrmNhapKho";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý nhập kho";
        FormClosing += FrmNhapKho_FormClosing;
        Shown += FrmNhapKho_Shown;
        tabs.ResumeLayout(false);
        tabLapPhieu.ResumeLayout(false);
        tabLapPhieu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).EndInit();
        tabLichSu.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvXem).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TabControl tabs;
    private TabPage tabLapPhieu;
    private Label lblMaNhap;
    private TextBox txtMaNhap;
    private Label lblNgayNhap;
    private DateTimePicker dtpNgayNhap;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private Label lblSanPham;
    private ComboBox cboSanPham;
    private Label lblSoLuong;
    private NumericUpDown nudSoLuong;
    private Label lblDonGia;
    private NumericUpDown nudDonGia;
    private Button btnThemSP;
    private Button btnXoaSP;
    private Button btnTaiLai;
    private DataGridViewTextBoxColumn dgvChiTietNhapMaSanPham;
    private DataGridViewTextBoxColumn dgvChiTietNhapTenSanPham;
    private DataGridViewTextBoxColumn dgvChiTietNhapSoLuong;
    private DataGridViewTextBoxColumn dgvChiTietNhapDonGia;
    private DataGridViewTextBoxColumn dgvChiTietNhapThanhTien;
    private DataGridView dgvChiTietNhap;
    private Button btnLuuPhieu;
    private Button btnHuy;
    private Label lblTongTien;
    private TabPage tabLichSu;
    private Label lblTuNgay;
    private DateTimePicker dtpTuNgay;
    private Label lblDenNgay;
    private DateTimePicker dtpDenNgay;
    private Button btnLoc;
    private Button btnXemChiTiet;
    private DataGridViewTextBoxColumn dgvPhieuMaNhap;
    private DataGridViewTextBoxColumn dgvPhieuNgayNhap;
    private DataGridViewTextBoxColumn dgvPhieuGhiChu;
    private DataGridView dgvPhieu;
    private Label lblChiTiet;
    private DataGridViewTextBoxColumn dgvXemMaSanPham;
    private DataGridViewTextBoxColumn dgvXemTenSanPham;
    private DataGridViewTextBoxColumn dgvXemSoLuong;
    private DataGridViewTextBoxColumn dgvXemDonGia;
    private DataGridViewTextBoxColumn dgvXemThanhTien;
    private DataGridView dgvXem;
    private Label lblLichSu;
}
