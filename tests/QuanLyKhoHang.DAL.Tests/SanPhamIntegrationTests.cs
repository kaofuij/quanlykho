using System.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Integration")]
public sealed class SanPhamIntegrationTests : IClassFixture<MySqlDatabaseFixture>
{
    private readonly MySqlDatabaseFixture database;
    private SanPhamBUS CreateBus() => new(database.CreateProductDao());
    public SanPhamIntegrationTests(MySqlDatabaseFixture database) => this.database = database;

    [Fact]
    public void Create_reads_back_normalized_information_and_zero_stock()
    {
        var bus = CreateBus();
        var id = bus.ThemSanPham(new SanPham
        {
            TenSanPham = "  Đường trắng 🍚  ", DanhMuc = "  Thực phẩm  ", DonViTinh = " kg ",
            GiaNhap = 12345.67m, GiaBan = 23456.78m, SoLuongTon = 123
        });
        var saved = bus.GetById(id)!;
        Assert.True(id > 0);
        Assert.Equal("Đường trắng 🍚", saved.TenSanPham);
        Assert.Equal("Thực phẩm", saved.DanhMuc);
        Assert.Equal("kg", saved.DonViTinh);
        Assert.Equal(0, saved.SoLuongTon);
        Assert.Equal(12345.67m, saved.GiaNhap);
        Assert.True(saved.TrangThai);
    }

    [Fact]
    public async Task Updating_stale_form_values_preserves_latest_stock_and_only_changes_editable_fields()
    {
        var bus = CreateBus();
        var id = bus.ThemSanPham(Product("Ban đầu"));
        var stale = bus.GetById(id)!;
        await using (var stockUpdate = database.CreateContext())
        {
            await stockUpdate.SanPhams.Where(sp => sp.MaSanPham == id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(sp => sp.SoLuongTon, 15));
        }

        stale.TenSanPham = "  Đã cập nhật  ";
        stale.GiaBan = 500m;
        stale.TrangThai = false;
        bus.SuaSanPham(stale);
        var saved = bus.GetById(id)!;
        Assert.Equal(15, saved.SoLuongTon);
        Assert.Equal("Đã cập nhật", saved.TenSanPham);
        Assert.Equal(500m, saved.GiaBan);
        Assert.False(saved.TrangThai);
        bus.SuaSanPham(saved); // lưu không thay đổi cũng phải thành công
        Assert.Equal(15, bus.GetById(id)!.SoLuongTon);
    }

    [Fact]
    public void Unused_product_can_be_deleted_and_missing_identifiers_are_reported()
    {
        var bus = CreateBus();
        var id = bus.ThemSanPham(Product("Chưa giao dịch"));
        bus.XoaSanPham(id);
        Assert.Null(bus.GetById(id));
        Assert.Throws<InvalidOperationException>(() => bus.XoaSanPham(id));
        Assert.Throws<InvalidOperationException>(() => bus.SuaSanPham(new SanPham { MaSanPham = id, TenSanPham = "Đã xóa" }));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Product_with_import_or_export_history_is_deactivated_without_losing_history(bool isImport)
    {
        var bus = CreateBus();
        var id = bus.ThemSanPham(Product("Có lịch sử"));
        await using (var context = database.CreateContext())
        {
            if (isImport)
                context.NhapKhos.Add(new NhapKho { NgayNhap = DateTime.Today,
                    ChiTietNhaps = [new ChiTietNhap { MaSanPham = id, SoLuong = 3, DonGia = 20m }] });
            else
                context.XuatKhos.Add(new XuatKho { NgayXuat = DateTime.Today,
                    ChiTietXuats = [new ChiTietXuat { MaSanPham = id, SoLuong = 1, DonGia = 30m }] });
            await context.SaveChangesAsync();
        }

        bus.XoaSanPham(id);
        bus.XoaSanPham(id); // ngừng kinh doanh lặp vẫn không làm mất dữ liệu
        Assert.False(bus.GetById(id)!.TrangThai);
        await using var reading = database.CreateContext();
        Assert.True(isImport ? await reading.ChiTietNhaps.AnyAsync(ct => ct.MaSanPham == id)
            : await reading.ChiTietXuats.AnyAsync(ct => ct.MaSanPham == id));
    }

    [Fact]
    public void Search_and_category_status_filters_work_together_and_treat_special_characters_literally()
    {
        var bus = CreateBus();
        var token = Guid.NewGuid().ToString("N");
        var first = Product($"O'Brien %_ {token}"); first.DanhMuc = "A " + token;
        var second = Product($"O'Brien %_ {token} ngừng"); second.DanhMuc = first.DanhMuc; second.TrangThai = false;
        var third = Product($"O'Brien %_ {token} B"); third.DanhMuc = "B " + token;
        var firstId = bus.ThemSanPham(first);
        var secondId = bus.ThemSanPham(second);
        var thirdId = bus.ThemSanPham(third);
        Assert.Equal(3, bus.TimKiemSanPham(token).Count);
        Assert.Contains(bus.TimKiemSanPham(firstId.ToString()), sp => sp.MaSanPham == firstId);
        Assert.Equal(secondId, Assert.Single(bus.TimKiemSanPham($"O'Brien %_ {token}", first.DanhMuc, false)).MaSanPham);
        Assert.Equal(thirdId, Assert.Single(bus.LocSanPham(third.DanhMuc, true)).MaSanPham);
        Assert.Empty(bus.TimKiemSanPham("không tồn tại " + Guid.NewGuid()));
        Assert.Contains(bus.TimKiemSanPham(" "), sp => sp.MaSanPham == secondId);
    }

    [Fact]
    public void Invalid_update_does_not_modify_existing_data_and_manual_new_ids_are_rejected()
    {
        var bus = CreateBus();
        var id = bus.ThemSanPham(Product("Giữ nguyên"));
        var invalid = bus.GetById(id)!;
        invalid.TenSanPham = "Không được lưu";
        invalid.GiaBan = -1;
        Assert.Throws<ArgumentException>(() => bus.SuaSanPham(invalid));
        Assert.Equal("Giữ nguyên", bus.GetById(id)!.TenSanPham);
        Assert.Throws<ArgumentException>(() => bus.ThemSanPham(new SanPham { MaSanPham = id, TenSanPham = "Mã trùng" }));
    }

    [Fact]
    public async Task Dao_insert_ignores_stock_and_navigation_graph_even_when_called_directly()
    {
        var dao = database.CreateProductDao();
        var id = dao.Insert(new SanPham { TenSanPham = "Nhập trực tiếp", SoLuongTon = 100,
            ChiTietNhaps = [new ChiTietNhap { SoLuong = 10, NhapKho = new NhapKho { NgayNhap = DateTime.Today } }] });
        Assert.Equal(0, dao.GetById(id)!.SoLuongTon);
        await using var context = database.CreateContext();
        Assert.False(await context.ChiTietNhaps.AnyAsync(ct => ct.MaSanPham == id));
    }

    [Fact]
    public async Task Delete_waits_for_concurrent_receipt_then_deactivates_using_committed_history()
    {
        var bus = CreateBus();
        var id = bus.ThemSanPham(Product("Đồng thời"));
        await using var importing = database.CreateContext();
        await using var transaction = await importing.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        var locked = importing.SanPhams.FromSqlInterpolated(
            $"SELECT * FROM `SanPham` WHERE `MaSanPham` = {id} FOR UPDATE").AsEnumerable().Single();
        importing.NhapKhos.Add(new NhapKho { NgayNhap = DateTime.Today,
            ChiTietNhaps = [new ChiTietNhap { SanPham = locked, SoLuong = 5, DonGia = 10 }] });
        locked.SoLuongTon += 5;
        await importing.SaveChangesAsync();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var deletion = Task.Run(() => { started.SetResult(); bus.XoaSanPham(id); });
        await started.Task;
        await Task.Delay(200);
        Assert.False(deletion.IsCompleted);
        await transaction.CommitAsync();
        await deletion.WaitAsync(TimeSpan.FromSeconds(10));
        var saved = bus.GetById(id)!;
        Assert.Equal(5, saved.SoLuongTon);
        Assert.False(saved.TrangThai);
        await using var reading = database.CreateContext();
        Assert.True(await reading.ChiTietNhaps.AnyAsync(ct => ct.MaSanPham == id));
    }

    private static SanPham Product(string name) => new() { TenSanPham = name, GiaNhap = 10m, GiaBan = 20m };
}
