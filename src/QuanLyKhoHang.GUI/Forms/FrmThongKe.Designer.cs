#nullable enable

namespace QuanLyKhoHang.GUI.Forms;

partial class FrmThongKe
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlTongSanPham = new Panel();
        lblTongSanPham = new Label();
        lblTitleTongSanPham = new Label();
        panel3 = new Panel();
        lblTongPhieuNhap = new Label();
        lblTitleTongPhieuNhap = new Label();
        panel4 = new Panel();
        lblTongPhieuXuat = new Label();
        lblTitleTongPhieuXuat = new Label();
        panel5 = new Panel();
        lblTongTonKho = new Label();
        lblTitleTongTonKho = new Label();
        label1 = new Label();
        label2 = new Label();
        lblTuNgay = new Label();
        lblDenNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        dtpDenNgay = new DateTimePicker();
        btnThongKe = new Button();
        groupBox1 = new GroupBox();
        dgvThongKeNhap = new DataGridView();
        colSTTNhap = new DataGridViewTextBoxColumn();
        colMaPhieuNhap = new DataGridViewTextBoxColumn();
        colNgayNhap = new DataGridViewTextBoxColumn();
        colSoLuongNhap = new DataGridViewTextBoxColumn();
        colTongTienNhap = new DataGridViewTextBoxColumn();
        groupBox2 = new GroupBox();
        dgvThongKeXuat = new DataGridView();
        colSTTXuat = new DataGridViewTextBoxColumn();
        colMaPhieuXuat = new DataGridViewTextBoxColumn();
        colNgayXuat = new DataGridViewTextBoxColumn();
        colSoLuongXuat = new DataGridViewTextBoxColumn();
        colTongTienXuat = new DataGridViewTextBoxColumn();
        tabControlThongKe = new TabControl();
        tabNhapXuat = new TabPage();
        tabTonKhoCanhBao = new TabPage();
        pnlTonKhoToolbar = new Panel();
        lblSoHetHang = new Label();
        lblSoSapHet = new Label();
        lblSoBinhThuong = new Label();
        lblSoThuaHang = new Label();
        lblLocTonKho = new Label();
        cboLocTonKho = new ComboBox();
        lblNguongThua = new Label();
        nudNguongThuaHang = new NumericUpDown();
        btnCapNhatTonKho = new Button();
        pnlCanhBaoBanner = new Panel();
        lblThongBaoCanhBao = new Label();
        dgvTonKhoCanhBao = new DataGridView();
        colSTTTonKho = new DataGridViewTextBoxColumn();
        colMaSanPham = new DataGridViewTextBoxColumn();
        colTenSanPham = new DataGridViewTextBoxColumn();
        colDanhMuc = new DataGridViewTextBoxColumn();
        colDonViTinh = new DataGridViewTextBoxColumn();
        colSoLuongTon = new DataGridViewTextBoxColumn();
        colTrangThaiKD = new DataGridViewTextBoxColumn();
        colTinhTrangTon = new DataGridViewTextBoxColumn();
        colCanhBao = new DataGridViewTextBoxColumn();

        pnlTongSanPham.SuspendLayout();
        panel3.SuspendLayout();
        panel4.SuspendLayout();
        panel5.SuspendLayout();
        groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvThongKeNhap).BeginInit();
        groupBox2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvThongKeXuat).BeginInit();
        tabControlThongKe.SuspendLayout();
        tabNhapXuat.SuspendLayout();
        tabTonKhoCanhBao.SuspendLayout();
        pnlTonKhoToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudNguongThuaHang).BeginInit();
        pnlCanhBaoBanner.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTonKhoCanhBao).BeginInit();
        SuspendLayout();
        // 
        // pnlTongSanPham
        // 
        pnlTongSanPham.BackColor = Color.White;
        pnlTongSanPham.Controls.Add(lblTongSanPham);
        pnlTongSanPham.Controls.Add(lblTitleTongSanPham);
        pnlTongSanPham.Location = new Point(13, 91);
        pnlTongSanPham.Name = "pnlTongSanPham";
        pnlTongSanPham.Size = new Size(265, 95);
        pnlTongSanPham.TabIndex = 1;
        // 
        // lblTongSanPham
        // 
        lblTongSanPham.AutoSize = true;
        lblTongSanPham.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTongSanPham.ForeColor = Color.FromArgb(29, 46, 65);
        lblTongSanPham.Location = new Point(115, 44);
        lblTongSanPham.Name = "lblTongSanPham";
        lblTongSanPham.Size = new Size(20, 23);
        lblTongSanPham.TabIndex = 1;
        lblTongSanPham.Text = "0";
        // 
        // lblTitleTongSanPham
        // 
        lblTitleTongSanPham.AutoSize = true;
        lblTitleTongSanPham.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitleTongSanPham.ForeColor = Color.FromArgb(224, 145, 44);
        lblTitleTongSanPham.Location = new Point(53, 1);
        lblTitleTongSanPham.Name = "lblTitleTongSanPham";
        lblTitleTongSanPham.Size = new Size(157, 28);
        lblTitleTongSanPham.TabIndex = 0;
        lblTitleTongSanPham.Text = "Tổng sản phẩm";
        // 
        // panel3
        // 
        panel3.BackColor = Color.White;
        panel3.Controls.Add(lblTongPhieuNhap);
        panel3.Controls.Add(lblTitleTongPhieuNhap);
        panel3.Location = new Point(601, 91);
        panel3.Name = "panel3";
        panel3.Size = new Size(294, 95);
        panel3.TabIndex = 2;
        // 
        // lblTongPhieuNhap
        // 
        lblTongPhieuNhap.AutoSize = true;
        lblTongPhieuNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTongPhieuNhap.ForeColor = Color.FromArgb(29, 46, 65);
        lblTongPhieuNhap.Location = new Point(137, 46);
        lblTongPhieuNhap.Name = "lblTongPhieuNhap";
        lblTongPhieuNhap.Size = new Size(20, 23);
        lblTongPhieuNhap.TabIndex = 1;
        lblTongPhieuNhap.Text = "0";
        // 
        // lblTitleTongPhieuNhap
        // 
        lblTitleTongPhieuNhap.AutoSize = true;
        lblTitleTongPhieuNhap.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitleTongPhieuNhap.ForeColor = Color.FromArgb(224, 145, 44);
        lblTitleTongPhieuNhap.Location = new Point(60, 1);
        lblTitleTongPhieuNhap.Name = "lblTitleTongPhieuNhap";
        lblTitleTongPhieuNhap.Size = new Size(172, 28);
        lblTitleTongPhieuNhap.TabIndex = 0;
        lblTitleTongPhieuNhap.Text = "Tổng phiếu nhập";
        // 
        // panel4
        // 
        panel4.BackColor = Color.White;
        panel4.Controls.Add(lblTongPhieuXuat);
        panel4.Controls.Add(lblTitleTongPhieuXuat);
        panel4.Location = new Point(960, 92);
        panel4.Name = "panel4";
        panel4.Size = new Size(262, 94);
        panel4.TabIndex = 3;
        // 
        // lblTongPhieuXuat
        // 
        lblTongPhieuXuat.AutoSize = true;
        lblTongPhieuXuat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTongPhieuXuat.ForeColor = Color.FromArgb(29, 46, 65);
        lblTongPhieuXuat.Location = new Point(114, 45);
        lblTongPhieuXuat.Name = "lblTongPhieuXuat";
        lblTongPhieuXuat.Size = new Size(20, 23);
        lblTongPhieuXuat.TabIndex = 1;
        lblTongPhieuXuat.Text = "0";
        // 
        // lblTitleTongPhieuXuat
        // 
        lblTitleTongPhieuXuat.AutoSize = true;
        lblTitleTongPhieuXuat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitleTongPhieuXuat.ForeColor = Color.FromArgb(224, 145, 44);
        lblTitleTongPhieuXuat.Location = new Point(40, 2);
        lblTitleTongPhieuXuat.Name = "lblTitleTongPhieuXuat";
        lblTitleTongPhieuXuat.Size = new Size(167, 28);
        lblTitleTongPhieuXuat.TabIndex = 0;
        lblTitleTongPhieuXuat.Text = "Tổng phiếu xuất";
        // 
        // panel5
        // 
        panel5.BackColor = Color.White;
        panel5.Controls.Add(lblTongTonKho);
        panel5.Controls.Add(lblTitleTongTonKho);
        panel5.Location = new Point(300, 91);
        panel5.Name = "panel5";
        panel5.Size = new Size(279, 95);
        panel5.TabIndex = 4;
        // 
        // lblTongTonKho
        // 
        lblTongTonKho.AutoSize = true;
        lblTongTonKho.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTongTonKho.ForeColor = Color.FromArgb(29, 46, 65);
        lblTongTonKho.Location = new Point(119, 46);
        lblTongTonKho.Name = "lblTongTonKho";
        lblTongTonKho.Size = new Size(20, 23);
        lblTongTonKho.TabIndex = 1;
        lblTongTonKho.Text = "0";
        // 
        // lblTitleTongTonKho
        // 
        lblTitleTongTonKho.AutoSize = true;
        lblTitleTongTonKho.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitleTongTonKho.ForeColor = Color.FromArgb(224, 145, 44);
        lblTitleTongTonKho.Location = new Point(68, 1);
        lblTitleTongTonKho.Name = "lblTitleTongTonKho";
        lblTitleTongTonKho.Size = new Size(139, 28);
        lblTitleTongTonKho.TabIndex = 0;
        lblTitleTongTonKho.Text = "Tổng tồn kho";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.FromArgb(224, 145, 44);
        label1.Location = new Point(13, 2);
        label1.Name = "label1";
        label1.Size = new Size(525, 60);
        label1.TabIndex = 5;
        label1.Text = "THỐNG KÊ VÀ BÁO CÁO";
        label1.Click += label1_Click;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.ForeColor = Color.FromArgb(102, 115, 131);
        label2.Location = new Point(26, 59);
        label2.Name = "label2";
        label2.Size = new Size(368, 25);
        label2.TabIndex = 6;
        label2.Text = "Tổng quan tình hình nhập, xuất và tồn kho";
        label2.Click += label2_Click;
        // 
        // lblTuNgay
        // 
        lblTuNgay.AutoSize = true;
        lblTuNgay.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTuNgay.Location = new Point(14, 18);
        lblTuNgay.Name = "lblTuNgay";
        lblTuNgay.Size = new Size(88, 25);
        lblTuNgay.TabIndex = 8;
        lblTuNgay.Text = "Từ ngày:";
        // 
        // lblDenNgay
        // 
        lblDenNgay.AutoSize = true;
        lblDenNgay.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDenNgay.Location = new Point(390, 18);
        lblDenNgay.Name = "lblDenNgay";
        lblDenNgay.Size = new Size(100, 25);
        lblDenNgay.TabIndex = 9;
        lblDenNgay.Text = "Đến ngày:";
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.Location = new Point(114, 17);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(240, 27);
        dtpTuNgay.TabIndex = 10;
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.Location = new Point(502, 17);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(240, 27);
        dtpDenNgay.TabIndex = 11;
        // 
        // btnThongKe
        // 
        btnThongKe.BackColor = Color.FromArgb(224, 145, 44);
        btnThongKe.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnThongKe.FlatStyle = FlatStyle.Flat;
        btnThongKe.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnThongKe.ForeColor = Color.FromArgb(35, 39, 44);
        btnThongKe.Location = new Point(772, 11);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Size = new Size(179, 40);
        btnThongKe.TabIndex = 12;
        btnThongKe.Text = "Thống kê";
        btnThongKe.UseVisualStyleBackColor = false;
        // 
        // groupBox1
        // 
        groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        groupBox1.BackColor = Color.White;
        groupBox1.Controls.Add(dgvThongKeNhap);
        groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        groupBox1.ForeColor = Color.FromArgb(38, 55, 73);
        groupBox1.Location = new Point(8, 60);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(600, 366);
        groupBox1.TabIndex = 13;
        groupBox1.TabStop = false;
        groupBox1.Text = "Nhập kho";
        // 
        // dgvThongKeNhap
        // 
        dgvThongKeNhap.AllowUserToAddRows = false;
        dgvThongKeNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvThongKeNhap.BackgroundColor = Color.White;
        dgvThongKeNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvThongKeNhap.Columns.AddRange(new DataGridViewColumn[] { colSTTNhap, colMaPhieuNhap, colNgayNhap, colSoLuongNhap, colTongTienNhap });
        dgvThongKeNhap.Dock = DockStyle.Fill;
        dgvThongKeNhap.GridColor = Color.FromArgb(232, 237, 242);
        dgvThongKeNhap.Location = new Point(3, 26);
        dgvThongKeNhap.MultiSelect = false;
        dgvThongKeNhap.Name = "dgvThongKeNhap";
        dgvThongKeNhap.ReadOnly = true;
        dgvThongKeNhap.RowHeadersVisible = false;
        dgvThongKeNhap.RowHeadersWidth = 51;
        dgvThongKeNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvThongKeNhap.Size = new Size(594, 337);
        dgvThongKeNhap.TabIndex = 0;
        // 
        // colSTTNhap
        // 
        colSTTNhap.HeaderText = "STT";
        colSTTNhap.MinimumWidth = 6;
        colSTTNhap.Name = "colSTTNhap";
        colSTTNhap.ReadOnly = true;
        // 
        // colMaPhieuNhap
        // 
        colMaPhieuNhap.HeaderText = "Mã phiếu nhập";
        colMaPhieuNhap.MinimumWidth = 6;
        colMaPhieuNhap.Name = "colMaPhieuNhap";
        colMaPhieuNhap.ReadOnly = true;
        // 
        // colNgayNhap
        // 
        colNgayNhap.HeaderText = "Ngày nhập";
        colNgayNhap.MinimumWidth = 6;
        colNgayNhap.Name = "colNgayNhap";
        colNgayNhap.ReadOnly = true;
        // 
        // colSoLuongNhap
        // 
        colSoLuongNhap.HeaderText = "Số lượng nhập";
        colSoLuongNhap.MinimumWidth = 6;
        colSoLuongNhap.Name = "colSoLuongNhap";
        colSoLuongNhap.ReadOnly = true;
        // 
        // colTongTienNhap
        // 
        colTongTienNhap.HeaderText = "Tổng giá trị";
        colTongTienNhap.MinimumWidth = 6;
        colTongTienNhap.Name = "colTongTienNhap";
        colTongTienNhap.ReadOnly = true;
        // 
        // groupBox2
        // 
        groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        groupBox2.BackColor = Color.White;
        groupBox2.Controls.Add(dgvThongKeXuat);
        groupBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
        groupBox2.ForeColor = Color.FromArgb(38, 55, 73);
        groupBox2.Location = new Point(614, 60);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(592, 366);
        groupBox2.TabIndex = 14;
        groupBox2.TabStop = false;
        groupBox2.Text = "Xuất kho";
        // 
        // dgvThongKeXuat
        // 
        dgvThongKeXuat.AllowUserToAddRows = false;
        dgvThongKeXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvThongKeXuat.BackgroundColor = Color.White;
        dgvThongKeXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvThongKeXuat.Columns.AddRange(new DataGridViewColumn[] { colSTTXuat, colMaPhieuXuat, colNgayXuat, colSoLuongXuat, colTongTienXuat });
        dgvThongKeXuat.Dock = DockStyle.Fill;
        dgvThongKeXuat.GridColor = Color.FromArgb(232, 237, 242);
        dgvThongKeXuat.Location = new Point(3, 26);
        dgvThongKeXuat.MultiSelect = false;
        dgvThongKeXuat.Name = "dgvThongKeXuat";
        dgvThongKeXuat.ReadOnly = true;
        dgvThongKeXuat.RowHeadersVisible = false;
        dgvThongKeXuat.RowHeadersWidth = 51;
        dgvThongKeXuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvThongKeXuat.Size = new Size(586, 337);
        dgvThongKeXuat.TabIndex = 1;
        // 
        // colSTTXuat
        // 
        colSTTXuat.HeaderText = "STT";
        colSTTXuat.MinimumWidth = 6;
        colSTTXuat.Name = "colSTTXuat";
        colSTTXuat.ReadOnly = true;
        // 
        // colMaPhieuXuat
        // 
        colMaPhieuXuat.HeaderText = "Mã phiếu xuất";
        colMaPhieuXuat.MinimumWidth = 6;
        colMaPhieuXuat.Name = "colMaPhieuXuat";
        colMaPhieuXuat.ReadOnly = true;
        // 
        // colNgayXuat
        // 
        colNgayXuat.HeaderText = "Ngày xuất";
        colNgayXuat.MinimumWidth = 6;
        colNgayXuat.Name = "colNgayXuat";
        colNgayXuat.ReadOnly = true;
        // 
        // colSoLuongXuat
        // 
        colSoLuongXuat.HeaderText = "Số lượng xuất";
        colSoLuongXuat.MinimumWidth = 6;
        colSoLuongXuat.Name = "colSoLuongXuat";
        colSoLuongXuat.ReadOnly = true;
        // 
        // colTongTienXuat
        // 
        colTongTienXuat.HeaderText = "Tổng giá trị";
        colTongTienXuat.MinimumWidth = 6;
        colTongTienXuat.Name = "colTongTienXuat";
        colTongTienXuat.ReadOnly = true;
        // 
        // tabControlThongKe
        // 
        tabControlThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabControlThongKe.Controls.Add(tabNhapXuat);
        tabControlThongKe.Controls.Add(tabTonKhoCanhBao);
        tabControlThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        tabControlThongKe.Location = new Point(13, 198);
        tabControlThongKe.Name = "tabControlThongKe";
        tabControlThongKe.SelectedIndex = 0;
        tabControlThongKe.Size = new Size(1222, 470);
        tabControlThongKe.TabIndex = 15;
        // 
        // tabNhapXuat
        // 
        tabNhapXuat.BackColor = Color.FromArgb(242, 245, 248);
        tabNhapXuat.Controls.Add(groupBox2);
        tabNhapXuat.Controls.Add(groupBox1);
        tabNhapXuat.Controls.Add(btnThongKe);
        tabNhapXuat.Controls.Add(dtpDenNgay);
        tabNhapXuat.Controls.Add(dtpTuNgay);
        tabNhapXuat.Controls.Add(lblDenNgay);
        tabNhapXuat.Controls.Add(lblTuNgay);
        tabNhapXuat.Location = new Point(4, 32);
        tabNhapXuat.Name = "tabNhapXuat";
        tabNhapXuat.Padding = new Padding(3);
        tabNhapXuat.Size = new Size(1214, 434);
        tabNhapXuat.TabIndex = 0;
        tabNhapXuat.Text = "Thống kê nhập / xuất";
        // 
        // tabTonKhoCanhBao
        // 
        tabTonKhoCanhBao.BackColor = Color.FromArgb(242, 245, 248);
        tabTonKhoCanhBao.Controls.Add(dgvTonKhoCanhBao);
        tabTonKhoCanhBao.Controls.Add(pnlCanhBaoBanner);
        tabTonKhoCanhBao.Controls.Add(pnlTonKhoToolbar);
        tabTonKhoCanhBao.Location = new Point(4, 32);
        tabTonKhoCanhBao.Name = "tabTonKhoCanhBao";
        tabTonKhoCanhBao.Padding = new Padding(6);
        tabTonKhoCanhBao.Size = new Size(1214, 434);
        tabTonKhoCanhBao.TabIndex = 1;
        tabTonKhoCanhBao.Text = "Tình trạng tồn kho & Cảnh báo";
        // 
        // pnlTonKhoToolbar
        // 
        pnlTonKhoToolbar.BackColor = Color.White;
        pnlTonKhoToolbar.Controls.Add(btnCapNhatTonKho);
        pnlTonKhoToolbar.Controls.Add(nudNguongThuaHang);
        pnlTonKhoToolbar.Controls.Add(lblNguongThua);
        pnlTonKhoToolbar.Controls.Add(cboLocTonKho);
        pnlTonKhoToolbar.Controls.Add(lblLocTonKho);
        pnlTonKhoToolbar.Controls.Add(lblSoThuaHang);
        pnlTonKhoToolbar.Controls.Add(lblSoBinhThuong);
        pnlTonKhoToolbar.Controls.Add(lblSoSapHet);
        pnlTonKhoToolbar.Controls.Add(lblSoHetHang);
        pnlTonKhoToolbar.Dock = DockStyle.Top;
        pnlTonKhoToolbar.Location = new Point(6, 6);
        pnlTonKhoToolbar.Name = "pnlTonKhoToolbar";
        pnlTonKhoToolbar.Size = new Size(1202, 86);
        pnlTonKhoToolbar.TabIndex = 0;
        // 
        // lblSoHetHang
        // 
        lblSoHetHang.AutoSize = true;
        lblSoHetHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSoHetHang.ForeColor = Color.FromArgb(183, 28, 28);
        lblSoHetHang.Location = new Point(14, 10);
        lblSoHetHang.Name = "lblSoHetHang";
        lblSoHetHang.Size = new Size(92, 23);
        lblSoHetHang.TabIndex = 0;
        lblSoHetHang.Text = "Hết hàng: 0";
        // 
        // lblSoSapHet
        // 
        lblSoSapHet.AutoSize = true;
        lblSoSapHet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSoSapHet.ForeColor = Color.FromArgb(230, 81, 0);
        lblSoSapHet.Location = new Point(170, 10);
        lblSoSapHet.Name = "lblSoSapHet";
        lblSoSapHet.Size = new Size(85, 23);
        lblSoSapHet.TabIndex = 1;
        lblSoSapHet.Text = "Sắp hết: 0";
        // 
        // lblSoBinhThuong
        // 
        lblSoBinhThuong.AutoSize = true;
        lblSoBinhThuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSoBinhThuong.ForeColor = Color.FromArgb(46, 125, 50);
        lblSoBinhThuong.Location = new Point(320, 10);
        lblSoBinhThuong.Name = "lblSoBinhThuong";
        lblSoBinhThuong.Size = new Size(118, 23);
        lblSoBinhThuong.TabIndex = 2;
        lblSoBinhThuong.Text = "Bình thường: 0";
        // 
        // lblSoThuaHang
        // 
        lblSoThuaHang.AutoSize = true;
        lblSoThuaHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSoThuaHang.ForeColor = Color.FromArgb(13, 71, 161);
        lblSoThuaHang.Location = new Point(496, 10);
        lblSoThuaHang.Name = "lblSoThuaHang";
        lblSoThuaHang.Size = new Size(106, 23);
        lblSoThuaHang.TabIndex = 3;
        lblSoThuaHang.Text = "Thừa hàng: 0";
        // 
        // lblLocTonKho
        // 
        lblLocTonKho.AutoSize = true;
        lblLocTonKho.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLocTonKho.Location = new Point(14, 46);
        lblLocTonKho.Name = "lblLocTonKho";
        lblLocTonKho.Size = new Size(125, 23);
        lblLocTonKho.TabIndex = 4;
        lblLocTonKho.Text = "Lọc tình trạng:";
        // 
        // cboLocTonKho
        // 
        cboLocTonKho.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTonKho.Font = new Font("Segoe UI", 9.5F);
        cboLocTonKho.FormattingEnabled = true;
        cboLocTonKho.Location = new Point(148, 43);
        cboLocTonKho.Name = "cboLocTonKho";
        cboLocTonKho.Size = new Size(300, 29);
        cboLocTonKho.TabIndex = 5;
        // 
        // lblNguongThua
        // 
        lblNguongThua.AutoSize = true;
        lblNguongThua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNguongThua.Location = new Point(474, 46);
        lblNguongThua.Name = "lblNguongThua";
        lblNguongThua.Size = new Size(161, 23);
        lblNguongThua.TabIndex = 6;
        lblNguongThua.Text = "Ngưỡng thừa hàng:";
        // 
        // nudNguongThuaHang
        // 
        nudNguongThuaHang.Font = new Font("Segoe UI", 10F);
        nudNguongThuaHang.Location = new Point(645, 43);
        nudNguongThuaHang.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudNguongThuaHang.Minimum = new decimal(new int[] { 11, 0, 0, 0 });
        nudNguongThuaHang.Name = "nudNguongThuaHang";
        nudNguongThuaHang.Size = new Size(120, 30);
        nudNguongThuaHang.TabIndex = 7;
        nudNguongThuaHang.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // btnCapNhatTonKho
        // 
        btnCapNhatTonKho.BackColor = Color.FromArgb(224, 145, 44);
        btnCapNhatTonKho.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnCapNhatTonKho.FlatStyle = FlatStyle.Flat;
        btnCapNhatTonKho.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCapNhatTonKho.ForeColor = Color.FromArgb(35, 39, 44);
        btnCapNhatTonKho.Location = new Point(794, 38);
        btnCapNhatTonKho.Name = "btnCapNhatTonKho";
        btnCapNhatTonKho.Size = new Size(210, 38);
        btnCapNhatTonKho.TabIndex = 8;
        btnCapNhatTonKho.Text = "Cập nhật tồn kho";
        btnCapNhatTonKho.UseVisualStyleBackColor = false;
        // 
        // pnlCanhBaoBanner
        // 
        pnlCanhBaoBanner.BackColor = Color.FromArgb(255, 248, 225);
        pnlCanhBaoBanner.Controls.Add(lblThongBaoCanhBao);
        pnlCanhBaoBanner.Dock = DockStyle.Top;
        pnlCanhBaoBanner.Location = new Point(6, 92);
        pnlCanhBaoBanner.Name = "pnlCanhBaoBanner";
        pnlCanhBaoBanner.Size = new Size(1202, 36);
        pnlCanhBaoBanner.TabIndex = 1;
        // 
        // lblThongBaoCanhBao
        // 
        lblThongBaoCanhBao.AutoSize = true;
        lblThongBaoCanhBao.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
        lblThongBaoCanhBao.ForeColor = Color.FromArgb(140, 68, 0);
        lblThongBaoCanhBao.Location = new Point(14, 7);
        lblThongBaoCanhBao.Name = "lblThongBaoCanhBao";
        lblThongBaoCanhBao.Size = new Size(235, 23);
        lblThongBaoCanhBao.TabIndex = 0;
        lblThongBaoCanhBao.Text = "Chưa có dữ liệu cảnh báo tồn kho.";
        // 
        // dgvTonKhoCanhBao
        // 
        dgvTonKhoCanhBao.AllowUserToAddRows = false;
        dgvTonKhoCanhBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTonKhoCanhBao.BackgroundColor = Color.White;
        dgvTonKhoCanhBao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTonKhoCanhBao.Columns.AddRange(new DataGridViewColumn[] { colSTTTonKho, colMaSanPham, colTenSanPham, colDanhMuc, colDonViTinh, colSoLuongTon, colTrangThaiKD, colTinhTrangTon, colCanhBao });
        dgvTonKhoCanhBao.Dock = DockStyle.Fill;
        dgvTonKhoCanhBao.GridColor = Color.FromArgb(232, 237, 242);
        dgvTonKhoCanhBao.Location = new Point(6, 128);
        dgvTonKhoCanhBao.MultiSelect = false;
        dgvTonKhoCanhBao.Name = "dgvTonKhoCanhBao";
        dgvTonKhoCanhBao.ReadOnly = true;
        dgvTonKhoCanhBao.RowHeadersVisible = false;
        dgvTonKhoCanhBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTonKhoCanhBao.Size = new Size(1202, 300);
        dgvTonKhoCanhBao.TabIndex = 2;
        // 
        // colSTTTonKho
        // 
        colSTTTonKho.HeaderText = "STT";
        colSTTTonKho.MinimumWidth = 6;
        colSTTTonKho.Name = "colSTTTonKho";
        colSTTTonKho.ReadOnly = true;
        // 
        // colMaSanPham
        // 
        colMaSanPham.HeaderText = "Mã SP";
        colMaSanPham.MinimumWidth = 6;
        colMaSanPham.Name = "colMaSanPham";
        colMaSanPham.ReadOnly = true;
        // 
        // colTenSanPham
        // 
        colTenSanPham.HeaderText = "Tên sản phẩm";
        colTenSanPham.MinimumWidth = 6;
        colTenSanPham.Name = "colTenSanPham";
        colTenSanPham.ReadOnly = true;
        // 
        // colDanhMuc
        // 
        colDanhMuc.HeaderText = "Danh mục";
        colDanhMuc.MinimumWidth = 6;
        colDanhMuc.Name = "colDanhMuc";
        colDanhMuc.ReadOnly = true;
        // 
        // colDonViTinh
        // 
        colDonViTinh.HeaderText = "Đơn vị";
        colDonViTinh.MinimumWidth = 6;
        colDonViTinh.Name = "colDonViTinh";
        colDonViTinh.ReadOnly = true;
        // 
        // colSoLuongTon
        // 
        colSoLuongTon.HeaderText = "Tồn kho";
        colSoLuongTon.MinimumWidth = 6;
        colSoLuongTon.Name = "colSoLuongTon";
        colSoLuongTon.ReadOnly = true;
        // 
        // colTrangThaiKD
        // 
        colTrangThaiKD.HeaderText = "Trạng thái KD";
        colTrangThaiKD.MinimumWidth = 6;
        colTrangThaiKD.Name = "colTrangThaiKD";
        colTrangThaiKD.ReadOnly = true;
        // 
        // colTinhTrangTon
        // 
        colTinhTrangTon.HeaderText = "Tình trạng";
        colTinhTrangTon.MinimumWidth = 6;
        colTinhTrangTon.Name = "colTinhTrangTon";
        colTinhTrangTon.ReadOnly = true;
        // 
        // colCanhBao
        // 
        colCanhBao.HeaderText = "Cảnh báo";
        colCanhBao.MinimumWidth = 6;
        colCanhBao.Name = "colCanhBao";
        colCanhBao.ReadOnly = true;
        // 
        // FrmThongKe
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(242, 245, 248);
        ClientSize = new Size(1248, 680);
        Controls.Add(tabControlThongKe);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(panel5);
        Controls.Add(panel4);
        Controls.Add(panel3);
        Controls.Add(pnlTongSanPham);
        ForeColor = Color.FromArgb(38, 55, 73);
        Name = "FrmThongKe";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Thống kê và báo cáo";
        pnlTongSanPham.ResumeLayout(false);
        pnlTongSanPham.PerformLayout();
        panel3.ResumeLayout(false);
        panel3.PerformLayout();
        panel4.ResumeLayout(false);
        panel4.PerformLayout();
        panel5.ResumeLayout(false);
        panel5.PerformLayout();
        groupBox1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvThongKeNhap).EndInit();
        groupBox2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvThongKeXuat).EndInit();
        tabControlThongKe.ResumeLayout(false);
        tabNhapXuat.ResumeLayout(false);
        tabNhapXuat.PerformLayout();
        tabTonKhoCanhBao.ResumeLayout(false);
        pnlTonKhoToolbar.ResumeLayout(false);
        pnlTonKhoToolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudNguongThuaHang).EndInit();
        pnlCanhBaoBanner.ResumeLayout(false);
        pnlCanhBaoBanner.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTonKhoCanhBao).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
    private Panel pnlTongSanPham = null!;
    private Panel panel3 = null!;
    private Panel panel4 = null!;
    private Panel panel5 = null!;
    private Label label1 = null!;
    private Label label2 = null!;
    private Label lblTitleTongSanPham = null!;
    private Label lblTitleTongPhieuNhap = null!;
    private Label lblTitleTongPhieuXuat = null!;
    private Label lblTitleTongTonKho = null!;
    private Label lblTuNgay = null!;
    private Label lblDenNgay = null!;
    private DateTimePicker dtpTuNgay = null!;
    private DateTimePicker dtpDenNgay = null!;
    private Button btnThongKe = null!;
    private GroupBox groupBox1 = null!;
    private DataGridView dgvThongKeNhap = null!;
    private GroupBox groupBox2 = null!;
    private DataGridView dgvThongKeXuat = null!;
    private DataGridViewTextBoxColumn colSTTNhap = null!;
    private DataGridViewTextBoxColumn colMaPhieuNhap = null!;
    private DataGridViewTextBoxColumn colNgayNhap = null!;
    private DataGridViewTextBoxColumn colSoLuongNhap = null!;
    private DataGridViewTextBoxColumn colTongTienNhap = null!;
    private DataGridViewTextBoxColumn colSTTXuat = null!;
    private DataGridViewTextBoxColumn colMaPhieuXuat = null!;
    private DataGridViewTextBoxColumn colNgayXuat = null!;
    private DataGridViewTextBoxColumn colSoLuongXuat = null!;
    private DataGridViewTextBoxColumn colTongTienXuat = null!;
    private Label lblTongSanPham = null!;
    private Label lblTongPhieuNhap = null!;
    private Label lblTongPhieuXuat = null!;
    private Label lblTongTonKho = null!;
    private TabControl tabControlThongKe = null!;
    private TabPage tabNhapXuat = null!;
    private TabPage tabTonKhoCanhBao = null!;
    private Panel pnlTonKhoToolbar = null!;
    private Label lblSoHetHang = null!;
    private Label lblSoSapHet = null!;
    private Label lblSoBinhThuong = null!;
    private Label lblSoThuaHang = null!;
    private Label lblLocTonKho = null!;
    private ComboBox cboLocTonKho = null!;
    private Label lblNguongThua = null!;
    private NumericUpDown nudNguongThuaHang = null!;
    private Button btnCapNhatTonKho = null!;
    private Panel pnlCanhBaoBanner = null!;
    private Label lblThongBaoCanhBao = null!;
    private DataGridView dgvTonKhoCanhBao = null!;
    private DataGridViewTextBoxColumn colSTTTonKho = null!;
    private DataGridViewTextBoxColumn colMaSanPham = null!;
    private DataGridViewTextBoxColumn colTenSanPham = null!;
    private DataGridViewTextBoxColumn colDanhMuc = null!;
    private DataGridViewTextBoxColumn colDonViTinh = null!;
    private DataGridViewTextBoxColumn colSoLuongTon = null!;
    private DataGridViewTextBoxColumn colTrangThaiKD = null!;
    private DataGridViewTextBoxColumn colTinhTrangTon = null!;
    private DataGridViewTextBoxColumn colCanhBao = null!;
}
