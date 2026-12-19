using Microsoft.EntityFrameworkCore.Design;

namespace QuanLyKhoHang.DAL;

/// <summary>EF CLI dùng cùng cấu hình với các DAO, không cần khởi chạy WinForms.</summary>
public sealed class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        AppDbContextFactory.FromEnvironment().CreateDbContext();
}
