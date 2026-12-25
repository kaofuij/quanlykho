#nullable enable

namespace QuanLyKhoHang.GUI.Forms;

partial class FrmMain
{
    private System.ComponentModel.IContainer? components = null;
    private Button btnSanPham = null!;
    private Button btnNhapKho = null!;
    private Button btnXuatKho = null!;
    private Button btnThongKe = null!;
    private Panel contentHost = null!;
    private Label lblSection = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var header = new Panel();
        var title = new Label();
        var sidebar = new FlowLayoutPanel();
        var menuLabel = new Label();
        var pageHeader = new Panel();
        lblSection = new Label();
        contentHost = new Panel();
        btnSanPham = new Button();
        btnNhapKho = new Button();
        btnXuatKho = new Button();
        btnThongKe = new Button();
        SuspendLayout();

        header.Dock = DockStyle.Top;
        header.Height = 60;
        header.BackColor = Color.FromArgb(24, 45, 61);
        title.Dock = DockStyle.Fill;
        title.Padding = new Padding(22, 0, 0, 0);
        title.Text = "QUẢN LÝ KHO HÀNG";
        title.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        title.ForeColor = Color.White;
        title.TextAlign = ContentAlignment.MiddleLeft;
        header.Controls.Add(title);

        sidebar.Dock = DockStyle.Left;
        sidebar.Width = 206;
        sidebar.Padding = new Padding(12, 18, 12, 12);
        sidebar.FlowDirection = FlowDirection.TopDown;
        sidebar.WrapContents = false;
        sidebar.BackColor = Color.FromArgb(24, 45, 61);
        menuLabel.Text = "CHỨC NĂNG";
        menuLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        menuLabel.ForeColor = Color.FromArgb(157, 184, 195);
        menuLabel.Size = new Size(180, 31);
        menuLabel.TextAlign = ContentAlignment.MiddleLeft;
        sidebar.Controls.Add(menuLabel);

        ConfigureButton(btnSanPham, "btnSanPham", "Sản phẩm", 0);
        ConfigureButton(btnNhapKho, "btnNhapKho", "Nhập kho", 1);
        ConfigureButton(btnXuatKho, "btnXuatKho", "Xuất kho", 2);
        ConfigureButton(btnThongKe, "btnThongKe", "Thống kê", 3);
        sidebar.Controls.AddRange([btnSanPham, btnNhapKho, btnXuatKho, btnThongKe]);

        pageHeader.Dock = DockStyle.Top;
        pageHeader.Height = 42;
        pageHeader.BackColor = Color.White;
        lblSection.Dock = DockStyle.Fill;
        lblSection.Padding = new Padding(18, 0, 0, 0);
        lblSection.Text = "Sản phẩm";
        lblSection.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblSection.ForeColor = Color.FromArgb(24, 45, 61);
        lblSection.TextAlign = ContentAlignment.MiddleLeft;
        pageHeader.Controls.Add(lblSection);

        contentHost.Name = "contentHost";
        contentHost.Dock = DockStyle.Fill;
        contentHost.AutoScroll = true;
        contentHost.BackColor = Color.FromArgb(242, 245, 248);
        contentHost.Resize += (_, _) => ResizePage();
        var body = new Panel { Dock = DockStyle.Fill };
        body.Controls.Add(contentHost);
        body.Controls.Add(pageHeader);
        Controls.Add(body);
        Controls.Add(sidebar);
        Controls.Add(header);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1420, 850);
        MinimumSize = new Size(1080, 680);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        Text = "Quản lý kho hàng";
        ResumeLayout(false);
    }

    private void ConfigureButton(Button button, string name, string text, int index)
    {
        button.Name = name;
        button.Text = text;
        button.Size = new Size(180, 46);
        button.Margin = new Padding(0, 0, 0, 6);
        button.Padding = new Padding(12, 0, 0, 0);
        button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 91, 105);
        button.BackColor = Color.FromArgb(24, 45, 61);
        button.ForeColor = Color.White;
        button.Click += (_, _) => OpenPage(index);
    }
}
