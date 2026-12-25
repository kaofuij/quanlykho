using System.Drawing.Imaging;
using QuanLyKhoHang.GUI.Forms;
using QuanLyKhoHang.BUS;

namespace QuanLyKhoHang.GUI.ManualRunner;

internal static class NavigationSmokeTests
{
    public static async Task Run(string directory, List<string> steps)
    {
        var dao = new InMemoryProductDao();
        var dialogs = new RecordingDialogs();
        var names = new[] { "Sản phẩm", "Nhập kho", "Xuất kho", "Thống kê" };
        var buttons = new[] { "btnSanPham", "btnNhapKho", "btnXuatKho", "btnThongKe" };
        var pages = new List<Form>();
        Form Create(int index)
        {
            Form page = index == 0 ? new FrmSanPham(new SanPhamBUS(dao), dialogs) : new Form { Text = names[index] };
            page.Name = "Page" + index;
            pages.Add(page);
            return page;
        }
        using var main = new FrmMain([() => Create(0), () => Create(1), () => Create(2), () => Create(3)]);
        main.Show();
        var host = (Panel)main.Controls.Find("contentHost", true).Single();
        var first = (FrmSanPham)host.Controls.OfType<Form>().Single();
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (first.IsBusy) { if (DateTime.UtcNow > deadline) throw new TimeoutException("Product loading"); await Task.Delay(20); }
        Check(first.Visible && !first.TopLevel && first.Parent == host, "Default product embedded");
        var grid = (DataGridView)first.Controls.Find("dgvSanPham", true).Single();
        Check(grid.Rows.Count == 3, "Embedded product loads data");
        main.WindowState = FormWindowState.Normal;
        main.Size = new Size(1250, 760);
        await Task.Delay(50);
        using (var bitmap = new Bitmap(main.Width, main.Height))
        {
            main.DrawToBitmap(bitmap, new Rectangle(Point.Empty, main.Size));
            bitmap.Save(Path.Combine(directory, "main-navigation.png"), ImageFormat.Png);
        }
        for (var index = 1; index < 4; index++)
        {
            var previous = host.Controls.OfType<Form>().Single();
            ((Button)main.Controls.Find(buttons[index], true).Single()).PerformClick();
            await Task.Delay(20);
            Check(previous.IsDisposed, "Previous page disposed");
            var current = host.Controls.OfType<Form>().Single();
            Check(current.Name == "Page" + index && current.Visible && !current.TopLevel, "Navigate " + names[index]);
        }
        var active = host.Controls.OfType<Form>().Single();
        FormClosingEventHandler cancel = (_, e) => e.Cancel = true;
        active.FormClosing += cancel;
        ((Button)main.Controls.Find(buttons[0], true).Single()).PerformClick();
        Check(ReferenceEquals(host.Controls.OfType<Form>().Single(), active) && !active.IsDisposed, "Canceled navigation preserves current page");
        active.FormClosing -= cancel;
        ((Button)main.Controls.Find(buttons[0], true).Single()).PerformClick();
        var reopened = (FrmSanPham)host.Controls.OfType<Form>().Single();
        while (reopened.IsBusy) { if (DateTime.UtcNow > deadline.AddSeconds(10)) throw new TimeoutException("Product reload"); await Task.Delay(20); }
        Check(!ReferenceEquals(first, reopened) && active.IsDisposed, "Revisit creates a fresh product page");
        main.Close();
        Check(reopened.IsDisposed, "Main closes child");
        steps.Add("Four-page sidebar, default product data, switching, canceled navigation, reload and disposal");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("Navigation smoke failed: " + name);
    }
}
