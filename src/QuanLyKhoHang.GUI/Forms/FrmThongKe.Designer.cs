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
        pnlTongSanPham.SuspendLayout();
        panel3.SuspendLayout();
        panel4.SuspendLayout();
        panel5.SuspendLayout();
        groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvThongKeNhap).BeginInit();
        groupBox2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvThongKeXuat).BeginInit();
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
        label2.Text = "Tổng quan tình hình nhập, xuất đơn hàng";
        label2.Click += label2_Click;
        // 
        // lblTuNgay
        // 
        lblTuNgay.AutoSize = true;
        lblTuNgay.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTuNgay.Location = new Point(26, 199);
        lblTuNgay.Name = "lblTuNgay";
        lblTuNgay.Size = new Size(94, 28);
        lblTuNgay.TabIndex = 8;
        lblTuNgay.Text = "Từ ngày:";
        // 
        // lblDenNgay
        // 
        lblDenNgay.AutoSize = true;
        lblDenNgay.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblDenNgay.Location = new Point(450, 200);
        lblDenNgay.Name = "lblDenNgay";
        lblDenNgay.Size = new Size(107, 28);
        lblDenNgay.TabIndex = 9;
        lblDenNgay.Text = "Đến ngày:";
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.Location = new Point(154, 201);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(250, 27);
        dtpTuNgay.TabIndex = 10;
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.Location = new Point(601, 201);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(250, 27);
        dtpDenNgay.TabIndex = 11;
        // 
        // btnThongKe
        // 
        btnThongKe.BackColor = Color.FromArgb(224, 145, 44);
        btnThongKe.FlatAppearance.BorderColor = Color.FromArgb(211, 219, 228);
        btnThongKe.FlatStyle = FlatStyle.Flat;
        btnThongKe.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnThongKe.ForeColor = Color.FromArgb(35, 39, 44);
        btnThongKe.Location = new Point(877, 194);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Size = new Size(179, 44);
        btnThongKe.TabIndex = 12;
        btnThongKe.Text = "Thống kê";
        btnThongKe.UseVisualStyleBackColor = false;
        // 
        // groupBox1
        // 
        groupBox1.BackColor = Color.White;
        groupBox1.Controls.Add(dgvThongKeNhap);
        groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        groupBox1.ForeColor = Color.FromArgb(38, 55, 73);
        groupBox1.Location = new Point(13, 242);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(632, 381);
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
        dgvThongKeNhap.Size = new Size(626, 352);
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
        groupBox2.BackColor = Color.White;
        groupBox2.Controls.Add(dgvThongKeXuat);
        groupBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
        groupBox2.ForeColor = Color.FromArgb(38, 55, 73);
        groupBox2.Location = new Point(651, 242);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(585, 381);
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
        dgvThongKeXuat.Size = new Size(579, 352);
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
        // FrmThongKe
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(242, 245, 248);
        ClientSize = new Size(1248, 635);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        Controls.Add(btnThongKe);
        Controls.Add(dtpDenNgay);
        Controls.Add(dtpTuNgay);
        Controls.Add(lblDenNgay);
        Controls.Add(lblTuNgay);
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
}
