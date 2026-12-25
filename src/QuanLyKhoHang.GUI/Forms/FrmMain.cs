using System.ComponentModel;

namespace QuanLyKhoHang.GUI.Forms;

public partial class FrmMain : Form
{
    private Func<Form>?[] factories = new Func<Form>?[4];
    private Form? activeForm;
    private int activeIndex = -1;
    private Size activeMinimum;

    public FrmMain()
    {
        InitializeComponent();
    }

    public FrmMain(Func<FrmSanPham> sanPham, Func<FrmNhapKho> nhapKho) : this()
    {
        factories[0] = sanPham;
        factories[1] = nhapKho;
    }

    public FrmMain(Func<FrmSanPham> sanPham, Func<FrmNhapKho> nhapKho, Func<FrmXuatKho> xuatKho)
        : this(sanPham, nhapKho)
    {
        factories[2] = xuatKho;
    }

    public FrmMain(Func<FrmSanPham> sanPham, Func<FrmNhapKho> nhapKho, Func<FrmXuatKho> xuatKho,
        Func<FrmThongKe> thongKe) : this(sanPham, nhapKho, xuatKho)
    {
        factories[3] = thongKe;
    }

    // Cho phép runner kiểm thử điều hướng độc lập với nguồn dữ liệu.
    internal FrmMain(Func<Form>[] pages) : this()
    {
        if (pages.Length != 4) throw new ArgumentException("Cần bốn chức năng.", nameof(pages));
        factories = pages;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && factories[0] != null) OpenPage(0);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!CloseActivePage()) e.Cancel = true;
        base.OnFormClosing(e);
    }

    private bool CloseActivePage()
    {
        if (activeForm is null) return true;
        var closing = activeForm;
        // Close gọi FormClosing của từng chức năng (nháp phiếu, thao tác đang lưu).
        closing.Close();
        if (!closing.IsDisposed) return false;
        activeForm = null;
        activeIndex = -1;
        return true;
    }

    private void OpenPage(int index)
    {
        if (activeIndex == index || factories[index] is not { } create) return;
        Form? next = null;
        try
        {
            next = create();
            if (!CloseActivePage()) { next.Dispose(); return; }
            activeMinimum = new Size(Math.Max(next.MinimumSize.Width, index == 3 ? next.ClientSize.Width : 880),
                Math.Max(next.MinimumSize.Height, index == 3 ? next.ClientSize.Height : 540));
            next.TopLevel = false;
            next.FormBorderStyle = FormBorderStyle.None;
            next.MinimumSize = Size.Empty;
            next.Location = Point.Empty;
            contentHost.Controls.Add(next);
            activeForm = next;
            activeIndex = index;
            ResizePage();
            next.Show();
            UpdateSelection(index);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            if (next != null && !next.IsDisposed) next.Dispose();
            if (ReferenceEquals(activeForm, next)) { activeForm = null; activeIndex = -1; }
            MessageBox.Show(this, "Không thể mở chức năng. Kiểm tra cấu hình và thử lại.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ResizePage()
    {
        if (activeForm is null || activeForm.IsDisposed) return;
        var available = contentHost.ClientSize;
        activeForm.Size = new Size(Math.Max(activeMinimum.Width, available.Width),
            Math.Max(activeMinimum.Height, available.Height));
    }

    private void UpdateSelection(int index)
    {
        Button[] buttons = [btnSanPham, btnNhapKho, btnXuatKho, btnThongKe];
        for (var i = 0; i < buttons.Length; i++)
            buttons[i].BackColor = i == index ? Color.FromArgb(43, 91, 105) : Color.FromArgb(24, 45, 61);
        lblSection.Text = buttons[index].Text;
    }
}
