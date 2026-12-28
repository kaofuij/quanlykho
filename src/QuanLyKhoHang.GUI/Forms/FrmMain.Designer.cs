#nullable enable

namespace QuanLyKhoHang.GUI.Forms;

partial class FrmMain
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private Button btnSanPham = null!;
    private Button btnNhapKho = null!;
    private Button btnXuatKho = null!;
    private Button btnThongKe = null!;

    private void InitializeComponent()
    {
        btnSanPham = new Button();
        btnNhapKho = new Button();
        btnXuatKho = new Button();
        btnThongKe = new Button();
        SuspendLayout();
        btnSanPham.Location = new Point(24, 24);
        btnSanPham.Name = "btnSanPham";
        btnSanPham.Size = new Size(180, 48);
        btnSanPham.TabIndex = 0;
        btnSanPham.Text = "Sản phẩm";
        btnSanPham.Click += btnSanPham_Click;
        btnNhapKho.Location = new Point(220, 24);
        btnNhapKho.Name = "btnNhapKho";
        btnNhapKho.Size = new Size(180, 48);
        btnNhapKho.TabIndex = 1;
        btnNhapKho.Text = "Nhập kho";
        btnNhapKho.Click += btnNhapKho_Click;
        btnXuatKho.Location = new Point(416, 24);
        btnXuatKho.Name = "btnXuatKho";
        btnXuatKho.Size = new Size(180, 48);
        btnXuatKho.TabIndex = 2;
        btnXuatKho.Text = "Xuất kho";
        btnXuatKho.Click += btnXuatKho_Click;
        btnThongKe.Location = new Point(612, 24);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Size = new Size(180, 48);
        btnThongKe.TabIndex = 3;
        btnThongKe.Text = "Thống kê";
        btnThongKe.Click += btnThongKe_Click;
        Controls.Add(btnSanPham);
        Controls.Add(btnNhapKho);
        Controls.Add(btnXuatKho);
        Controls.Add(btnThongKe);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý kho hàng";
        ResumeLayout(false);
    }
}
