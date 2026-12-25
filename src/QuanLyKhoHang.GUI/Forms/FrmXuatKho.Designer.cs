namespace QuanLyKhoHang.GUI.Forms;

partial class FrmXuatKho
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Color tealPrimary = Color.FromArgb(0, 128, 128);
        Color borderGray = Color.FromArgb(206, 212, 218);
        Color gridBg = Color.FromArgb(245, 245, 245);
        Color readOnlyBg = Color.FromArgb(245, 246, 248);

        tabControlMain = new TabControl();
        tabLapPhieu = new TabPage();
        lblMaXuat = new Label();
        txtMaXuat = new TextBox();
        lblNgayXuat = new Label();
        dtpNgayXuat = new DateTimePicker();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        lblSanPham = new Label();
        cboSanPham = new ComboBox();
        lblTonKho = new Label();
        txtTonKho = new TextBox();
        lblSoLuongXuat = new Label();
        txtSoLuongXuat = new TextBox();
        lblDonGia = new Label();
        txtDonGia = new TextBox();
        btnThemSP = new Button();
        btnXoaSP = new Button();
        btnTaiLaiSP = new Button();
        dgvChiTietXuat = new DataGridView();
        btnLuuPhieu = new Button();
        btnHuy = new Button();
        lblTongTien = new Label();

        tabLichSu = new TabPage();
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        btnLocPhieu = new Button();
        btnXemChiTiet = new Button();
        dgvLichSuXuat = new DataGridView();
        lblChiTietPhieu = new Label();
        dgvChiTietLichSu = new DataGridView();
        lblTongTienLichSu = new Label();

        tabControlMain.SuspendLayout();
        tabLapPhieu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietXuat).BeginInit();
        tabLichSu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuXuat).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietLichSu).BeginInit();
        SuspendLayout();

        // 
        // tabControlMain
        // 
        tabControlMain.Controls.Add(tabLapPhieu);
        tabControlMain.Controls.Add(tabLichSu);
        tabControlMain.Dock = DockStyle.Fill;
        tabControlMain.Font = new Font("Segoe UI", 9.5F);
        tabControlMain.Location = new Point(0, 0);
        tabControlMain.Name = "tabControlMain";
        tabControlMain.SelectedIndex = 0;
        tabControlMain.Size = new Size(920, 560);
        tabControlMain.TabIndex = 0;

        // 
        // tabLapPhieu
        // 
        tabLapPhieu.BackColor = Color.White;
        tabLapPhieu.Controls.Add(lblTongTien);
        tabLapPhieu.Controls.Add(btnHuy);
        tabLapPhieu.Controls.Add(btnLuuPhieu);
        tabLapPhieu.Controls.Add(dgvChiTietXuat);
        tabLapPhieu.Controls.Add(btnTaiLaiSP);
        tabLapPhieu.Controls.Add(btnXoaSP);
        tabLapPhieu.Controls.Add(btnThemSP);
        tabLapPhieu.Controls.Add(txtDonGia);
        tabLapPhieu.Controls.Add(lblDonGia);
        tabLapPhieu.Controls.Add(txtSoLuongXuat);
        tabLapPhieu.Controls.Add(lblSoLuongXuat);
        tabLapPhieu.Controls.Add(txtTonKho);
        tabLapPhieu.Controls.Add(lblTonKho);
        tabLapPhieu.Controls.Add(cboSanPham);
        tabLapPhieu.Controls.Add(lblSanPham);
        tabLapPhieu.Controls.Add(txtGhiChu);
        tabLapPhieu.Controls.Add(lblGhiChu);
        tabLapPhieu.Controls.Add(dtpNgayXuat);
        tabLapPhieu.Controls.Add(lblNgayXuat);
        tabLapPhieu.Controls.Add(txtMaXuat);
        tabLapPhieu.Controls.Add(lblMaXuat);
        tabLapPhieu.Location = new Point(4, 29);
        tabLapPhieu.Name = "tabLapPhieu";
        tabLapPhieu.Padding = new Padding(14, 10, 14, 12);
        tabLapPhieu.Size = new Size(912, 527);
        tabLapPhieu.TabIndex = 0;
        tabLapPhieu.Text = "Lập phiếu";

        // Row 1: Mã phiếu | Ngày xuất | Ghi chú
        lblMaXuat.AutoSize = true;
        lblMaXuat.Location = new Point(14, 12);
        lblMaXuat.Name = "lblMaXuat";
        lblMaXuat.Size = new Size(71, 21);
        lblMaXuat.TabIndex = 0;
        lblMaXuat.Text = "Mã phiếu";

        txtMaXuat.BackColor = readOnlyBg;
        txtMaXuat.Location = new Point(14, 34);
        txtMaXuat.Name = "txtMaXuat";
        txtMaXuat.ReadOnly = true;
        txtMaXuat.Size = new Size(115, 29);
        txtMaXuat.TabIndex = 1;
        txtMaXuat.Text = "Tự tăng";

        lblNgayXuat.AutoSize = true;
        lblNgayXuat.Location = new Point(145, 12);
        lblNgayXuat.Name = "lblNgayXuat";
        lblNgayXuat.Size = new Size(73, 21);
        lblNgayXuat.TabIndex = 2;
        lblNgayXuat.Text = "Ngày xuất";

        dtpNgayXuat.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpNgayXuat.Format = DateTimePickerFormat.Custom;
        dtpNgayXuat.Location = new Point(145, 34);
        dtpNgayXuat.Name = "dtpNgayXuat";
        dtpNgayXuat.Size = new Size(165, 29);
        dtpNgayXuat.TabIndex = 3;

        lblGhiChu.AutoSize = true;
        lblGhiChu.Location = new Point(326, 12);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Size = new Size(57, 21);
        lblGhiChu.TabIndex = 4;
        lblGhiChu.Text = "Ghi chú";

        txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtGhiChu.Location = new Point(326, 34);
        txtGhiChu.MaxLength = 255;
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.Size = new Size(570, 29);
        txtGhiChu.TabIndex = 5;

        // Row 2: Sản phẩm | Tồn kho | Số lượng | Đơn giá | Thêm dòng | Xóa dòng | Tải lại SP
        lblSanPham.AutoSize = true;
        lblSanPham.Location = new Point(14, 74);
        lblSanPham.Name = "lblSanPham";
        lblSanPham.Size = new Size(71, 21);
        lblSanPham.TabIndex = 6;
        lblSanPham.Text = "Sản phẩm";

        cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSanPham.FormattingEnabled = true;
        cboSanPham.Location = new Point(14, 96);
        cboSanPham.Name = "cboSanPham";
        cboSanPham.Size = new Size(236, 29);
        cboSanPham.TabIndex = 7;
        cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;

        lblTonKho.AutoSize = true;
        lblTonKho.Location = new Point(264, 74);
        lblTonKho.Name = "lblTonKho";
        lblTonKho.Size = new Size(60, 21);
        lblTonKho.TabIndex = 8;
        lblTonKho.Text = "Tồn kho";

        txtTonKho.BackColor = readOnlyBg;
        txtTonKho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        txtTonKho.ForeColor = tealPrimary;
        txtTonKho.Location = new Point(264, 96);
        txtTonKho.Name = "txtTonKho";
        txtTonKho.ReadOnly = true;
        txtTonKho.Size = new Size(78, 29);
        txtTonKho.TabIndex = 9;
        txtTonKho.Text = "0";
        txtTonKho.TextAlign = HorizontalAlignment.Right;

        lblSoLuongXuat.AutoSize = true;
        lblSoLuongXuat.Location = new Point(356, 74);
        lblSoLuongXuat.Name = "lblSoLuongXuat";
        lblSoLuongXuat.Size = new Size(65, 21);
        lblSoLuongXuat.TabIndex = 10;
        lblSoLuongXuat.Text = "Số lượng";

        txtSoLuongXuat.Location = new Point(356, 96);
        txtSoLuongXuat.Name = "txtSoLuongXuat";
        txtSoLuongXuat.Size = new Size(88, 29);
        txtSoLuongXuat.TabIndex = 11;
        txtSoLuongXuat.Text = "1";
        txtSoLuongXuat.TextAlign = HorizontalAlignment.Right;

        lblDonGia.AutoSize = true;
        lblDonGia.Location = new Point(458, 74);
        lblDonGia.Name = "lblDonGia";
        lblDonGia.Size = new Size(58, 21);
        lblDonGia.TabIndex = 12;
        lblDonGia.Text = "Đơn giá";

        txtDonGia.Location = new Point(458, 96);
        txtDonGia.Name = "txtDonGia";
        txtDonGia.Size = new Size(122, 29);
        txtDonGia.TabIndex = 13;
        txtDonGia.Text = "0";
        txtDonGia.TextAlign = HorizontalAlignment.Right;

        btnThemSP.BackColor = tealPrimary;
        btnThemSP.Cursor = Cursors.Hand;
        btnThemSP.FlatAppearance.BorderSize = 0;
        btnThemSP.FlatStyle = FlatStyle.Flat;
        btnThemSP.ForeColor = Color.White;
        btnThemSP.Location = new Point(596, 95);
        btnThemSP.Name = "btnThemSP";
        btnThemSP.Size = new Size(96, 31);
        btnThemSP.TabIndex = 14;
        btnThemSP.Text = "Thêm dòng";
        btnThemSP.UseVisualStyleBackColor = false;
        btnThemSP.Click += btnThemSP_Click;

        btnXoaSP.BackColor = Color.White;
        btnXoaSP.Cursor = Cursors.Hand;
        btnXoaSP.FlatAppearance.BorderColor = borderGray;
        btnXoaSP.FlatStyle = FlatStyle.Flat;
        btnXoaSP.ForeColor = Color.FromArgb(33, 37, 41);
        btnXoaSP.Location = new Point(700, 95);
        btnXoaSP.Name = "btnXoaSP";
        btnXoaSP.Size = new Size(94, 31);
        btnXoaSP.TabIndex = 15;
        btnXoaSP.Text = "Xóa dòng";
        btnXoaSP.UseVisualStyleBackColor = false;
        btnXoaSP.Click += btnXoaSP_Click;

        btnTaiLaiSP.BackColor = Color.White;
        btnTaiLaiSP.Cursor = Cursors.Hand;
        btnTaiLaiSP.FlatAppearance.BorderColor = borderGray;
        btnTaiLaiSP.FlatStyle = FlatStyle.Flat;
        btnTaiLaiSP.ForeColor = Color.FromArgb(33, 37, 41);
        btnTaiLaiSP.Location = new Point(802, 95);
        btnTaiLaiSP.Name = "btnTaiLaiSP";
        btnTaiLaiSP.Size = new Size(94, 31);
        btnTaiLaiSP.TabIndex = 16;
        btnTaiLaiSP.Text = "Tải lại SP";
        btnTaiLaiSP.UseVisualStyleBackColor = false;
        btnTaiLaiSP.Click += btnTaiLaiSP_Click;

        // DataGridView chi tiết phiếu xuất
        dgvChiTietXuat.AllowUserToAddRows = false;
        dgvChiTietXuat.AllowUserToDeleteRows = false;
        dgvChiTietXuat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvChiTietXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTietXuat.BackgroundColor = gridBg;
        dgvChiTietXuat.BorderStyle = BorderStyle.FixedSingle;
        dgvChiTietXuat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgvChiTietXuat.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
        dgvChiTietXuat.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
        dgvChiTietXuat.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
        dgvChiTietXuat.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dgvChiTietXuat.ColumnHeadersHeight = 32;
        dgvChiTietXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvChiTietXuat.EnableHeadersVisualStyles = false;
        dgvChiTietXuat.GridColor = Color.FromArgb(226, 230, 234);
        dgvChiTietXuat.Location = new Point(14, 140);
        dgvChiTietXuat.MultiSelect = false;
        dgvChiTietXuat.Name = "dgvChiTietXuat";
        dgvChiTietXuat.ReadOnly = true;
        dgvChiTietXuat.RowHeadersVisible = false;
        dgvChiTietXuat.RowTemplate.Height = 28;
        dgvChiTietXuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTietXuat.Size = new Size(882, 326);
        dgvChiTietXuat.TabIndex = 17;

        // Footer: Lưu phiếu | Hủy xuất | Tổng tiền
        btnLuuPhieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLuuPhieu.BackColor = tealPrimary;
        btnLuuPhieu.Cursor = Cursors.Hand;
        btnLuuPhieu.FlatAppearance.BorderSize = 0;
        btnLuuPhieu.FlatStyle = FlatStyle.Flat;
        btnLuuPhieu.ForeColor = Color.White;
        btnLuuPhieu.Location = new Point(14, 480);
        btnLuuPhieu.Name = "btnLuuPhieu";
        btnLuuPhieu.Size = new Size(102, 33);
        btnLuuPhieu.TabIndex = 18;
        btnLuuPhieu.Text = "Lưu phiếu";
        btnLuuPhieu.UseVisualStyleBackColor = false;
        btnLuuPhieu.Click += btnLuuPhieu_Click;

        btnHuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnHuy.BackColor = Color.White;
        btnHuy.Cursor = Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = borderGray;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.ForeColor = Color.FromArgb(33, 37, 41);
        btnHuy.Location = new Point(126, 480);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(102, 33);
        btnHuy.TabIndex = 19;
        btnHuy.Text = "Hủy xuất";
        btnHuy.UseVisualStyleBackColor = false;
        btnHuy.Click += btnHuy_Click;

        lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblTongTien.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblTongTien.ForeColor = tealPrimary;
        lblTongTien.Location = new Point(580, 484);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.Size = new Size(316, 25);
        lblTongTien.TabIndex = 20;
        lblTongTien.Text = "Tổng tiền  0 đ";
        lblTongTien.TextAlign = ContentAlignment.MiddleRight;

        // 
        // tabLichSu
        // 
        tabLichSu.BackColor = Color.White;
        tabLichSu.Controls.Add(lblTongTienLichSu);
        tabLichSu.Controls.Add(dgvChiTietLichSu);
        tabLichSu.Controls.Add(lblChiTietPhieu);
        tabLichSu.Controls.Add(dgvLichSuXuat);
        tabLichSu.Controls.Add(btnXemChiTiet);
        tabLichSu.Controls.Add(btnLocPhieu);
        tabLichSu.Controls.Add(dtpDenNgay);
        tabLichSu.Controls.Add(lblDenNgay);
        tabLichSu.Controls.Add(dtpTuNgay);
        tabLichSu.Controls.Add(lblTuNgay);
        tabLichSu.Location = new Point(4, 29);
        tabLichSu.Name = "tabLichSu";
        tabLichSu.Padding = new Padding(14, 10, 14, 12);
        tabLichSu.Size = new Size(912, 527);
        tabLichSu.TabIndex = 1;
        tabLichSu.Text = "Lịch sử xuất";

        // Filter row: Từ ngày | Đến ngày | Lọc phiếu | Xem chi tiết
        lblTuNgay.AutoSize = true;
        lblTuNgay.Location = new Point(14, 12);
        lblTuNgay.Name = "lblTuNgay";
        lblTuNgay.Size = new Size(63, 21);
        lblTuNgay.TabIndex = 0;
        lblTuNgay.Text = "Từ ngày";

        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.Location = new Point(14, 34);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(165, 29);
        dtpTuNgay.TabIndex = 1;

        lblDenNgay.AutoSize = true;
        lblDenNgay.Location = new Point(195, 12);
        lblDenNgay.Name = "lblDenNgay";
        lblDenNgay.Size = new Size(71, 21);
        lblDenNgay.TabIndex = 2;
        lblDenNgay.Text = "Đến ngày";

        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.Location = new Point(195, 34);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(165, 29);
        dtpDenNgay.TabIndex = 3;

        btnLocPhieu.BackColor = tealPrimary;
        btnLocPhieu.Cursor = Cursors.Hand;
        btnLocPhieu.FlatAppearance.BorderSize = 0;
        btnLocPhieu.FlatStyle = FlatStyle.Flat;
        btnLocPhieu.ForeColor = Color.White;
        btnLocPhieu.Location = new Point(376, 32);
        btnLocPhieu.Name = "btnLocPhieu";
        btnLocPhieu.Size = new Size(102, 32);
        btnLocPhieu.TabIndex = 4;
        btnLocPhieu.Text = "Lọc phiếu";
        btnLocPhieu.UseVisualStyleBackColor = false;
        btnLocPhieu.Click += btnLocPhieu_Click;

        btnXemChiTiet.BackColor = Color.White;
        btnXemChiTiet.Cursor = Cursors.Hand;
        btnXemChiTiet.FlatAppearance.BorderColor = borderGray;
        btnXemChiTiet.FlatStyle = FlatStyle.Flat;
        btnXemChiTiet.ForeColor = Color.FromArgb(33, 37, 41);
        btnXemChiTiet.Location = new Point(488, 32);
        btnXemChiTiet.Name = "btnXemChiTiet";
        btnXemChiTiet.Size = new Size(110, 32);
        btnXemChiTiet.TabIndex = 5;
        btnXemChiTiet.Text = "Xem chi tiết";
        btnXemChiTiet.UseVisualStyleBackColor = false;
        btnXemChiTiet.Click += btnXemChiTiet_Click;

        // Upper DataGridView: Danh sách phiếu xuất
        dgvLichSuXuat.AllowUserToAddRows = false;
        dgvLichSuXuat.AllowUserToDeleteRows = false;
        dgvLichSuXuat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvLichSuXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLichSuXuat.BackgroundColor = gridBg;
        dgvLichSuXuat.BorderStyle = BorderStyle.FixedSingle;
        dgvLichSuXuat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgvLichSuXuat.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
        dgvLichSuXuat.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
        dgvLichSuXuat.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
        dgvLichSuXuat.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dgvLichSuXuat.ColumnHeadersHeight = 32;
        dgvLichSuXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvLichSuXuat.EnableHeadersVisualStyles = false;
        dgvLichSuXuat.GridColor = Color.FromArgb(226, 230, 234);
        dgvLichSuXuat.Location = new Point(14, 76);
        dgvLichSuXuat.MultiSelect = false;
        dgvLichSuXuat.Name = "dgvLichSuXuat";
        dgvLichSuXuat.ReadOnly = true;
        dgvLichSuXuat.RowHeadersVisible = false;
        dgvLichSuXuat.RowTemplate.Height = 28;
        dgvLichSuXuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuXuat.Size = new Size(882, 180);
        dgvLichSuXuat.TabIndex = 6;
        dgvLichSuXuat.SelectionChanged += dgvLichSuXuat_SelectionChanged;

        lblChiTietPhieu.AutoSize = true;
        lblChiTietPhieu.Location = new Point(14, 268);
        lblChiTietPhieu.Name = "lblChiTietPhieu";
        lblChiTietPhieu.Size = new Size(94, 21);
        lblChiTietPhieu.TabIndex = 7;
        lblChiTietPhieu.Text = "Chi tiết phiếu";

        // Lower DataGridView: Chi tiết phiếu đang chọn
        dgvChiTietLichSu.AllowUserToAddRows = false;
        dgvChiTietLichSu.AllowUserToDeleteRows = false;
        dgvChiTietLichSu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvChiTietLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTietLichSu.BackgroundColor = gridBg;
        dgvChiTietLichSu.BorderStyle = BorderStyle.FixedSingle;
        dgvChiTietLichSu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgvChiTietLichSu.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
        dgvChiTietLichSu.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
        dgvChiTietLichSu.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
        dgvChiTietLichSu.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dgvChiTietLichSu.ColumnHeadersHeight = 32;
        dgvChiTietLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvChiTietLichSu.EnableHeadersVisualStyles = false;
        dgvChiTietLichSu.GridColor = Color.FromArgb(226, 230, 234);
        dgvChiTietLichSu.Location = new Point(14, 294);
        dgvChiTietLichSu.MultiSelect = false;
        dgvChiTietLichSu.Name = "dgvChiTietLichSu";
        dgvChiTietLichSu.ReadOnly = true;
        dgvChiTietLichSu.RowHeadersVisible = false;
        dgvChiTietLichSu.RowTemplate.Height = 28;
        dgvChiTietLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTietLichSu.Size = new Size(882, 180);
        dgvChiTietLichSu.TabIndex = 8;

        lblTongTienLichSu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTongTienLichSu.Font = new Font("Segoe UI", 9.5F);
        lblTongTienLichSu.ForeColor = tealPrimary;
        lblTongTienLichSu.Location = new Point(14, 486);
        lblTongTienLichSu.Name = "lblTongTienLichSu";
        lblTongTienLichSu.Size = new Size(882, 24);
        lblTongTienLichSu.TabIndex = 9;
        lblTongTienLichSu.Text = "Chưa chọn phiếu";
        lblTongTienLichSu.TextAlign = ContentAlignment.MiddleLeft;

        // 
        // FrmXuatKho
        // 
        AutoScaleDimensions = new SizeF(8F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(920, 560);
        Controls.Add(tabControlMain);
        MinimumSize = new Size(880, 520);
        Name = "FrmXuatKho";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý xuất kho";
        Load += FrmXuatKho_Load;

        tabControlMain.ResumeLayout(false);
        tabLapPhieu.ResumeLayout(false);
        tabLapPhieu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietXuat).EndInit();
        tabLichSu.ResumeLayout(false);
        tabLichSu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuXuat).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietLichSu).EndInit();
        ResumeLayout(false);
    }

    private TabControl tabControlMain = null!;
    private TabPage tabLapPhieu = null!;
    private Label lblMaXuat = null!;
    private TextBox txtMaXuat = null!;
    private Label lblNgayXuat = null!;
    private DateTimePicker dtpNgayXuat = null!;
    private Label lblGhiChu = null!;
    private TextBox txtGhiChu = null!;
    private Label lblSanPham = null!;
    private ComboBox cboSanPham = null!;
    private Label lblTonKho = null!;
    private TextBox txtTonKho = null!;
    private Label lblSoLuongXuat = null!;
    private TextBox txtSoLuongXuat = null!;
    private Label lblDonGia = null!;
    private TextBox txtDonGia = null!;
    private Button btnThemSP = null!;
    private Button btnXoaSP = null!;
    private Button btnTaiLaiSP = null!;
    private DataGridView dgvChiTietXuat = null!;
    private Button btnLuuPhieu = null!;
    private Button btnHuy = null!;
    private Label lblTongTien = null!;

    private TabPage tabLichSu = null!;
    private Label lblTuNgay = null!;
    private DateTimePicker dtpTuNgay = null!;
    private Label lblDenNgay = null!;
    private DateTimePicker dtpDenNgay = null!;
    private Button btnLocPhieu = null!;
    private Button btnXemChiTiet = null!;
    private DataGridView dgvLichSuXuat = null!;
    private Label lblChiTietPhieu = null!;
    private DataGridView dgvChiTietLichSu = null!;
    private Label lblTongTienLichSu = null!;
}
