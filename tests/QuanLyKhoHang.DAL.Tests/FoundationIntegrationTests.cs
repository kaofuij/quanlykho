using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using QuanLyKhoHang.Entity;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Integration")]
public sealed class FoundationIntegrationTests : IClassFixture<MySqlDatabaseFixture>
{
    private readonly MySqlDatabaseFixture database;

    public FoundationIntegrationTests(MySqlDatabaseFixture database) => this.database = database;

    [Fact]
    public async Task Migration_creates_exactly_five_business_tables_and_can_be_applied_twice()
    {
        await using var context = database.CreateContext();
        var before = (await context.Database.GetAppliedMigrationsAsync()).ToArray();
        Assert.Single(before);
        await context.Database.MigrateAsync();
        Assert.Equal(before, (await context.Database.GetAppliedMigrationsAsync()).ToArray());
        Assert.Empty(await context.Database.GetPendingMigrationsAsync());

        await context.Database.OpenConnectionAsync();
        await using var command = context.Database.GetDbConnection().CreateCommand();
        // MySQL trên Windows có thể lưu tên bảng bằng chữ thường, kể cả tên viết hoa trong migration.
        command.CommandText = "SELECT @@lower_case_table_names";
        bool luuChuThuong = Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
        command.CommandText = """
            SELECT TABLE_NAME FROM information_schema.TABLES
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_TYPE = 'BASE TABLE'
              AND TABLE_NAME <> '__EFMigrationsHistory'
            ORDER BY TABLE_NAME
            """;
        var names = new List<string>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(0));
        }

        string[] expected = ["ChiTietNhap", "ChiTietXuat", "NhapKho", "SanPham", "XuatKho"];
        if (luuChuThuong)
            expected = expected.Select(name => name.ToLowerInvariant()).ToArray();
        Assert.Equal(expected, names);
    }

    [Fact]
    public async Task Migration_enforces_utf8mb4_on_a_precreated_latin1_database()
    {
        await using var configured = database.CreateContext();
        var builder = new MySqlConnectionStringBuilder(configured.Database.GetConnectionString())
        {
            Database = $"QuanLyKhoHang_Test_{Guid.NewGuid():N}"
        };
        var factory = new AppDbContextFactory(builder.ConnectionString);
        var name = builder.Database;
        builder.Database = string.Empty;
        await using var admin = new MySqlConnection(builder.ConnectionString);
        await admin.OpenAsync();
        await using var command = admin.CreateCommand();
        // Identifier chỉ được sinh từ Guid ở trên, không lấy từ đầu vào người dùng.
        command.CommandText = $"CREATE DATABASE `{name}` CHARACTER SET latin1 COLLATE latin1_swedish_ci";
        await command.ExecuteNonQueryAsync();
        try
        {
            await using var context = factory.CreateDbContext();
            await context.Database.MigrateAsync();
            var product = NewProduct();
            product.TenSanPham = $"Dữ liệu tiếng Việt 🍚 {Guid.NewGuid():N}";
            context.SanPhams.Add(product);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();
            Assert.Equal(product.TenSanPham,
                (await context.SanPhams.SingleAsync(value => value.MaSanPham == product.MaSanPham)).TenSanPham);
            command.CommandText = "SELECT DEFAULT_COLLATION_NAME FROM information_schema.SCHEMATA WHERE SCHEMA_NAME = @name";
            command.Parameters.AddWithValue("@name", name);
            Assert.Equal("utf8mb4_0900_ai_ci", await command.ExecuteScalarAsync());
        }
        finally
        {
            await using var cleanup = factory.CreateDbContext();
            await cleanup.Database.EnsureDeletedAsync();
        }
    }

    [Fact]
    public async Task Database_defaults_apply_when_stock_and_status_are_omitted()
    {
        await using var context = database.CreateContext();
        var name = $"Sản phẩm mặc định {Guid.NewGuid():N}";
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO `SanPham` (`TenSanPham`, `GiaNhap`, `GiaBan`) VALUES ({name}, {12.34m}, {23.45m})");

        var saved = await context.SanPhams.AsNoTracking().SingleAsync(product => product.TenSanPham == name);
        Assert.True(saved.MaSanPham > 0);
        Assert.Equal(0, saved.SoLuongTon);
        Assert.True(saved.TrangThai);
    }

    [Fact]
    public async Task Unicode_decimal_and_explicit_inactive_status_round_trip()
    {
        var product = NewProduct();
        product.TenSanPham = $"Đường trắng 🍚 {Guid.NewGuid():N}";
        product.DanhMuc = "Hàng tiêu dùng";
        product.GiaNhap = 12345.67m;
        product.GiaBan = 23456.78m;
        product.TrangThai = false;
        await using (var context = database.CreateContext())
        {
            context.SanPhams.Add(product);
            await context.SaveChangesAsync();
        }

        await using var read = database.CreateContext();
        var saved = await read.SanPhams.AsNoTracking().SingleAsync(value => value.MaSanPham == product.MaSanPham);
        Assert.Equal(product.TenSanPham, saved.TenSanPham);
        Assert.Equal(product.DanhMuc, saved.DanhMuc);
        Assert.Equal(12345.67m, saved.GiaNhap);
        Assert.Equal(23456.78m, saved.GiaBan);
        Assert.False(saved.TrangThai);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Foreign_keys_reject_details_for_a_missing_product(bool isImport)
    {
        await using var context = database.CreateContext();
        if (isImport)
        {
            context.NhapKhos.Add(new NhapKho
            {
                NgayNhap = DateTime.Today,
                ChiTietNhaps = [new ChiTietNhap { MaSanPham = int.MaxValue, SoLuong = 1, DonGia = 1m }]
            });
        }
        else
        {
            context.XuatKhos.Add(new XuatKho
            {
                NgayXuat = DateTime.Today,
                ChiTietXuats = [new ChiTietXuat { MaSanPham = int.MaxValue, SoLuong = 1, DonGia = 1m }]
            });
        }

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task Deletion_cannot_cascade_into_existing_history(bool isImport, bool deleteProduct)
    {
        var (productId, receiptId) = await SeedHistory(isImport);
        await using (var deleting = database.CreateContext())
        {
            if (deleteProduct)
            {
                deleting.SanPhams.Remove(await deleting.SanPhams.SingleAsync(value => value.MaSanPham == productId));
            }
            else if (isImport)
            {
                deleting.NhapKhos.Remove(await deleting.NhapKhos.SingleAsync(value => value.MaNhap == receiptId));
            }
            else
            {
                deleting.XuatKhos.Remove(await deleting.XuatKhos.SingleAsync(value => value.MaXuat == receiptId));
            }

            await Assert.ThrowsAsync<DbUpdateException>(() => deleting.SaveChangesAsync());
        }

        await using var reading = database.CreateContext();
        Assert.True(await reading.SanPhams.AnyAsync(value => value.MaSanPham == productId));
        Assert.True(isImport
            ? await reading.ChiTietNhaps.AnyAsync(value => value.MaNhap == receiptId && value.MaSanPham == productId)
            : await reading.ChiTietXuats.AnyAsync(value => value.MaXuat == receiptId && value.MaSanPham == productId));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, -1)]
    public async Task Database_rejects_negative_stock_or_reference_prices(int stock, int importPrice, int salePrice)
    {
        await using var context = database.CreateContext();
        var product = NewProduct();
        product.SoLuongTon = stock;
        product.GiaNhap = importPrice;
        product.GiaBan = salePrice;
        context.SanPhams.Add(product);
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Theory]
    [InlineData(true, 0, 0)]
    [InlineData(true, -1, 0)]
    [InlineData(true, 1, -1)]
    [InlineData(false, 0, 0)]
    [InlineData(false, -1, 0)]
    [InlineData(false, 1, -1)]
    public async Task Database_rejects_invalid_detail_quantity_or_price(bool isImport, int quantity, int price)
    {
        await using var context = database.CreateContext();
        var product = NewProduct();
        context.SanPhams.Add(product);
        await context.SaveChangesAsync();
        if (isImport)
        {
            context.NhapKhos.Add(new NhapKho
            {
                NgayNhap = DateTime.Today,
                ChiTietNhaps = [new ChiTietNhap { MaSanPham = product.MaSanPham, SoLuong = quantity, DonGia = price }]
            });
        }
        else
        {
            context.XuatKhos.Add(new XuatKho
            {
                NgayXuat = DateTime.Today,
                ChiTietXuats = [new ChiTietXuat { MaSanPham = product.MaSanPham, SoLuong = quantity, DonGia = price }]
            });
        }

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Transaction_rollback_restores_stock_and_removes_receipt_and_details()
    {
        var product = NewProduct();
        int receiptId;
        await using (var context = database.CreateContext())
        {
            context.SanPhams.Add(product);
            await context.SaveChangesAsync();
            await using var transaction = await context.Database.BeginTransactionAsync();
            var receipt = new NhapKho
            {
                NgayNhap = DateTime.Today,
                ChiTietNhaps = [new ChiTietNhap { SanPham = product, SoLuong = 5, DonGia = 100m }]
            };
            context.NhapKhos.Add(receipt);
            product.SoLuongTon += 5;
            await context.SaveChangesAsync();
            receiptId = receipt.MaNhap;
            Assert.True(receiptId > 0);
            await transaction.RollbackAsync();
        }

        await using var reading = database.CreateContext();
        Assert.Equal(0, (await reading.SanPhams.SingleAsync(value => value.MaSanPham == product.MaSanPham)).SoLuongTon);
        Assert.False(await reading.NhapKhos.AnyAsync(value => value.MaNhap == receiptId));
        Assert.False(await reading.ChiTietNhaps.AnyAsync(value => value.MaNhap == receiptId));
    }

    private async Task<(int ProductId, int ReceiptId)> SeedHistory(bool isImport)
    {
        await using var context = database.CreateContext();
        var product = NewProduct();
        if (isImport)
        {
            var receipt = new NhapKho
            {
                NgayNhap = DateTime.Today,
                ChiTietNhaps = [new ChiTietNhap { SanPham = product, SoLuong = 2, DonGia = 10m }]
            };
            context.NhapKhos.Add(receipt);
            await context.SaveChangesAsync();
            return (product.MaSanPham, receipt.MaNhap);
        }

        var export = new XuatKho
        {
            NgayXuat = DateTime.Today,
            ChiTietXuats = [new ChiTietXuat { SanPham = product, SoLuong = 2, DonGia = 15m }]
        };
        context.XuatKhos.Add(export);
        await context.SaveChangesAsync();
        return (product.MaSanPham, export.MaXuat);
    }

    private static SanPham NewProduct() => new() { TenSanPham = $"Sản phẩm {Guid.NewGuid():N}" };
}
