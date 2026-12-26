using System.Drawing.Imaging;
using QuanLyKhoHang.GUI.Forms;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.GUI.ManualRunner;

internal static class NavigationSmokeTests
{
    public static async Task Run(string directory, List<string> steps)
    {
        var dao = new InMemoryProductDao();
        var dialogs = new RecordingDialogs();
        var names = new[] { "Sản phẩm", "Nhập kho", "Xuất kho", "Thống kê" };
        var buttons = new[] { "btnSanPham", "btnNhapKho", "btnXuatKho", "btnThongKe" };
        Form Create(int index)
        {
            var productBus = new SanPhamBUS(dao);
            Form page = index switch
            {
                0 => new FrmSanPham(productBus, dialogs),
                1 => new FrmNhapKho(new EmptyImportBus(), productBus),
                2 => new FrmXuatKho(new EmptyExportBus(), productBus),
                _ => new FrmThongKe(new SampleReportBus())
            };
            page.Name = "Page" + index;
            return page;
        }
        using var main = new FrmMain(() => (FrmSanPham)Create(0), () => (FrmNhapKho)Create(1),
            () => (FrmXuatKho)Create(2), () => (FrmThongKe)Create(3));
        main.Show();
        var host = (Panel)main.Controls.Find("contentHost", true).Single();
        var deadline = DateTime.UtcNow.AddSeconds(10);
        // Form.Shown được WinForms đưa vào message queue sau Show().
        while (host.Controls.OfType<Form>().Any() == false)
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("Default navigation page did not open");
            await Task.Delay(20);
        }
        var first = (FrmSanPham)host.Controls.OfType<Form>().Single();
        while (first.IsBusy) { if (DateTime.UtcNow > deadline) throw new TimeoutException("Product loading"); await Task.Delay(20); }
        Check(first.Visible && !first.TopLevel && first.Parent == host, "Default product embedded");
        var grid = (DataGridView)first.Controls.Find("dgvSanPham", true).Single();
        Check(grid.Rows.Count == 3 && grid.Columns.Count == 8 && grid.Columns.Contains("colTrangThai"), "Embedded product loads formatted business columns");
        main.WindowState = FormWindowState.Normal;
        main.Size = new Size(1250, 760);
        await Task.Delay(50);
        Check(!host.HorizontalScroll.Visible, "Product fits navigation content without horizontal scrolling");
        Screenshot(main, Path.Combine(directory, "main-navigation.png"));
        for (var index = 1; index < 4; index++)
        {
            var previous = host.Controls.OfType<Form>().Single();
            ((Button)main.Controls.Find(buttons[index], true).Single()).PerformClick();
            await Task.Delay(20);
            Check(previous.IsDisposed, "Previous page disposed");
            var current = host.Controls.OfType<Form>().Single();
            Check(current.Name == "Page" + index && current.Visible && !current.TopLevel, "Navigate " + names[index]);
            if (index < 3)
                Check(((ComboBox)current.Controls.Find("cboSanPham", true).Single()).Items.Count == 2,
                    "Active product choices loaded in " + names[index]);
            else
            {
                Check(((DataGridView)current.Controls.Find("dgvThongKeNhap", true).Single()).Rows.Count == 1,
                    "Import report loaded");
                Check(((DataGridView)current.Controls.Find("dgvThongKeXuat", true).Single()).Rows.Count == 1,
                    "Export report loaded");
            }
            Screenshot(main, Path.Combine(directory, $"main-navigation-{index}.png"));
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

    private static void Screenshot(Form form, string path)
    {
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
        bitmap.Save(path, ImageFormat.Png);
    }

    private sealed class EmptyImportBus : INhapKhoBUS
    {
        public Task<List<NhapKho>> GetAllAsync() => Task.FromResult(new List<NhapKho>());
        public Task<List<NhapKho>> LocTheoNgayAsync(DateTime from, DateTime to) => GetAllAsync();
        public Task<NhapKho?> GetByIdAsync(int id) => Task.FromResult<NhapKho?>(null);
        public Task<List<ChiTietNhap>> GetChiTietNhapAsync(int id) => Task.FromResult(new List<ChiTietNhap>());
        public Task<int> TaoPhieuNhapAsync(NhapKho value) => throw new NotSupportedException();
        public void KiemTraDong(ChiTietNhap value) { }
        public decimal TinhTongTien(NhapKho value) => value.ChiTietNhaps.Sum(x => x.SoLuong * x.DonGia);
    }

    private sealed class EmptyExportBus : IXuatKhoBUS
    {
        public List<XuatKho> GetAll() => [];
        public List<XuatKho> GetByDateRange(DateTime from, DateTime to) => [];
        public XuatKho? GetById(int id) => null;
        public List<ChiTietXuat> GetChiTietXuat(int id) => [];
        public List<SanPham> GetDanhSachSanPham() => [];
        public SanPham? GetSanPhamById(int id) => null;
        public bool KiemTraTonKho(int id, int quantity) => false;
        public decimal TinhTongTien(XuatKho? value) => 0;
        public int TaoPhieuXuat(XuatKho value) => throw new NotSupportedException();
    }

    private sealed class SampleReportBus : IThongKeBUS
    {
        public Task<BaoCao> LayThongKeTongQuanAsync() => Task.FromResult(new BaoCao
        { TongSanPham = 3, TongTonKho = 102, TongPhieuNhap = 1, TongPhieuXuat = 1 });
        public Task<List<BaoCao>> LayThongKeNhapAsync(DateTime from, DateTime to) => Task.FromResult(new List<BaoCao>
        { new() { MaPhieu = "1", Ngay = DateTime.Today, TongSoLuong = 100, TongTien = 1000, LoaiPhieu = "Nhập" } });
        public Task<List<BaoCao>> LayThongKeXuatAsync(DateTime from, DateTime to) => Task.FromResult(new List<BaoCao>
        { new() { MaPhieu = "2", Ngay = DateTime.Today, TongSoLuong = 30, TongTien = 600, LoaiPhieu = "Xuất" } });
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("Navigation smoke failed: " + name);
    }
}
