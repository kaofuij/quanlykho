using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using QuanLyKhoHang.DAL.Configuration;

namespace QuanLyKhoHang.DAL.Tests;

/// <summary>Mỗi lượt chạy tạo một database ngẫu nhiên, chỉ dọn database do fixture tạo.</summary>
public sealed class MySqlDatabaseFixture : IAsyncLifetime
{
    private readonly AppDbContextFactory factory;

    public MySqlDatabaseFixture()
    {
        var configured = Environment.GetEnvironmentVariable("QUANLYKHO_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(configured))
        {
            throw new InvalidOperationException(
                "Cần QUANLYKHO_TEST_CONNECTION_STRING để chạy integration test. "
                + "Dùng --filter Category=Unit nếu chỉ chạy test không cần MySQL.");
        }

        var builder = new MySqlConnectionStringBuilder(DatabaseSettings.Validate(configured))
        {
            Database = $"QuanLyKhoHang_Test_{Guid.NewGuid():N}"
        };
        factory = new AppDbContextFactory(builder.ConnectionString);
    }

    public AppDbContext CreateContext() => factory.CreateDbContext();
    public SanPhamDAO CreateProductDao() => new(factory);
    public NhapKhoDAO CreateReceiptDao() => new(factory);
    public XuatKhoDAO CreateExportDao() => new(factory);

    public async Task InitializeAsync()
    {
        await using var context = CreateContext();
        // Kiểm thử đúng Migration, không dùng EnsureCreated làm đường tắt.
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var context = CreateContext();
        await context.Database.EnsureDeletedAsync();
    }
}
