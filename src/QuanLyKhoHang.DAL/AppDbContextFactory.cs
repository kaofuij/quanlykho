using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.DAL.Configuration;

namespace QuanLyKhoHang.DAL;

/// <summary>Tạo context mới cho mỗi đơn vị công việc; bên gọi chịu trách nhiệm dispose.</summary>
public sealed class AppDbContextFactory
{
    private readonly DbContextOptions<AppDbContext> options;

    public AppDbContextFactory(string connectionString)
    {
        var validated = DatabaseSettings.Validate(connectionString);
        options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL(validated)
            .Options;
    }

    public static AppDbContextFactory FromEnvironment() => new(DatabaseSettings.FromEnvironment());

    public AppDbContext CreateDbContext() => new(options);
}
