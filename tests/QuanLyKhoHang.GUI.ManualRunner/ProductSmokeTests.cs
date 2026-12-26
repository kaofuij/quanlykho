using System.Drawing.Imaging;
using QuanLyKhoHang.GUI.Forms;

namespace QuanLyKhoHang.GUI.ManualRunner;

internal static class ProductSmokeTests
{
    public static async Task Run(FrmSanPham form, InMemoryProductDao dao, RecordingDialogs dialogs,
        string directory, List<string> steps)
    {
        await Task.Yield();
        await Idle(form);
        var grid = Get<DataGridView>(form, "dgvSanPham");
        Check(grid.Rows.Count == 3 && grid.Columns.Count == 8 && grid.Columns.Contains("colTrangThai"), "Initial rows and eight business columns");
        Check(Get<TextBox>(form, "txtMaSP").ReadOnly && Get<TextBox>(form, "txtTonKho").ReadOnly, "Read-only ID and stock");
        Screenshot(form, Path.Combine(directory, "san-pham-list.png"));
        var originalSize = form.Size;
        form.Size = new Size(1100, 700);
        await Task.Delay(50);
        Check(Get<Button>(form, "btnLamMoi").Right <= Get<FlowLayoutPanel>(form, "actions").ClientSize.Width, "Actions fit minimum window");
        Check(Get<TextBox>(form, "txtTimKiem").Bottom <= Get<TableLayoutPanel>(form, "filterTable").ClientSize.Height,
            "Search input is not clipped at minimum size");
        Check(Get<Button>(form, "btnTimKiem").Bottom <= Get<TableLayoutPanel>(form, "filterTable").ClientSize.Height,
            "Search button is not clipped at minimum size");
        Screenshot(form, Path.Combine(directory, "san-pham-small.png"));
        form.Size = originalSize;
        steps.Add("Initial list, read-only fields and empty editor");

        Check(ProductMoney.TryParse("125.000,50", out var amount) && amount == 125000.50m, "Vietnamese currency parsing");
        Check(!ProductMoney.TryParse("12.34", out _) && !ProductMoney.TryParse("1,234", out _), "Reject malformed grouping/precision");
        steps.Add("Vietnamese money format and invalid input");

        var writes = dao.WriteCount;
        Get<Button>(form, "btnThem").PerformClick();
        await Idle(form);
        Check(dao.WriteCount == writes, "Blank name must not save");
        Set(form, "txtTenSP", "Cà phê Arabica");
        Set(form, "cboDanhMuc", "Đồ uống");
        Set(form, "cboDonViTinh", "gói");
        Set(form, "txtGiaNhap", "125.000,50");
        Set(form, "txtGiaBan", "150.000,75");
        Get<Button>(form, "btnThem").PerformClick();
        Get<Button>(form, "btnThem").PerformClick();
        await Idle(form);
        var created = dao.GetAll().Single(p => p.TenSanPham == "Cà phê Arabica");
        Check(created.SoLuongTon == 0 && created.GiaNhap == 125000.50m && created.GiaBan == 150000.75m, "Insert values");
        Check(dao.WriteCount == writes + 1, "Repeated click must not duplicate");
        steps.Add("Create with zero stock and prevent repeated save");

        Select(form, created.MaSanPham);
        Set(form, "txtTenSP", "Cà phê Arabica rang mộc");
        Get<CheckBox>(form, "chkTrangThai").Checked = false;
        Get<Button>(form, "btnSua").PerformClick();
        await Idle(form);
        Check(dao.GetById(created.MaSanPham) is { TrangThai: false, TenSanPham: "Cà phê Arabica rang mộc" }, "Edit values");
        Screenshot(form, Path.Combine(directory, "san-pham-edit.png"));
        steps.Add("Update selected product and inactive status");

        Set(form, "txtTimKiem", "Arabica");
        Get<ComboBox>(form, "cboLocDanhMuc").SelectedItem = "Đồ uống";
        Get<ComboBox>(form, "cboLocTrangThai").SelectedIndex = 2;
        Get<Button>(form, "btnTimKiem").PerformClick();
        await Idle(form);
        Check(grid.Rows.Count == 1, "Combined search/filter");
        Set(form, "txtTimKiem", "không có dữ liệu");
        Get<Button>(form, "btnTimKiem").PerformClick();
        await Idle(form);
        Check(grid.Rows.Count == 0 && !Get<Button>(form, "btnSua").Enabled, "Empty search state");
        steps.Add("Combined filters, search and empty results");

        Get<Button>(form, "btnLamMoi").PerformClick();
        await Idle(form);
        Select(form, created.MaSanPham);
        dialogs.ConfirmResult = false;
        Get<Button>(form, "btnXoa").PerformClick();
        await Idle(form);
        Check(dao.GetById(created.MaSanPham) is not null, "Cancel delete");
        dialogs.ConfirmResult = true;
        Get<Button>(form, "btnXoa").PerformClick();
        await Idle(form);
        Check(dao.GetById(created.MaSanPham) is null, "Delete unused product");
        Select(form, 1);
        Get<Button>(form, "btnXoa").PerformClick();
        await Idle(form);
        Check(dao.GetById(1) is { TrangThai: false, SoLuongTon: 70 }, "Deactivate product with history");
        steps.Add("Confirm/cancel delete, hard delete and deactivation");

        Get<Button>(form, "btnMoi").PerformClick();
        Set(form, "txtTenSP", "Đã lưu nhưng lỗi làm mới");
        dao.FailRefreshAfterNextWrite = true;
        writes = dao.WriteCount;
        Get<Button>(form, "btnThem").PerformClick();
        await Idle(form);
        Check(dao.WriteCount == writes + 1 && !Get<Button>(form, "btnThem").Enabled, "Acknowledged save cannot be duplicated after refresh failure");
        Check(dialogs.Errors.Count == 1 && dialogs.Errors[0].Contains("đã được lưu"), "Refresh failure explains acknowledged save");
        dao.ThrowOnRead = false;
        dialogs.Errors.Clear();
        Get<Button>(form, "btnLamMoi").PerformClick();
        await Idle(form);
        Check(dao.GetAll().Count(p => p.TenSanPham == "Đã lưu nhưng lỗi làm mới") == 1, "Only one acknowledged product");
        steps.Add("Saved record is not duplicated when refresh fails");

        dao.ThrowOnRead = true;
        Get<Button>(form, "btnLamMoi").PerformClick();
        await Idle(form);
        Check(dialogs.Errors.Count == 1 && !dialogs.Errors[0].Contains("private-test-value"), "Sanitized database error");
        Check(Get<Button>(form, "btnLamMoi").Enabled, "Controls recovered after error");
        steps.Add("Database error is sanitized and controls recover");
    }

    private static T Get<T>(Control form, string name) where T : Control =>
        form.Controls.Find(name, true).OfType<T>().Single();
    private static void Set(Control form, string name, string value) => Get<Control>(form, name).Text = value;
    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException("Smoke test failed: " + message);
    }
    private static async Task Idle(FrmSanPham form)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        await Task.Delay(30);
        while (form.IsBusy)
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("Form operation did not complete.");
            await Task.Delay(20);
        }
    }
    private static void Select(Control form, int id)
    {
        var grid = Get<DataGridView>(form, "dgvSanPham");
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.DataBoundItem is not QuanLyKhoHang.Entity.SanPham sp || sp.MaSanPham != id) continue;
            grid.ClearSelection(); grid.CurrentCell = row.Cells[0]; row.Selected = true; return;
        }
        throw new InvalidOperationException($"Product {id} not displayed.");
    }
    private static void Screenshot(Form form, string path)
    {
        form.Refresh();
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
        bitmap.Save(path, ImageFormat.Png);
    }
}
