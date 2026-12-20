using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.DAL.Configuration;

namespace QuanLyKhoHang.DAL.Tests;

[Trait("Category", "Unit")]
public sealed class DatabaseSettingsTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Server=localhost;User ID=demo;")]
    [InlineData("Server=localhost;Database=QuanLyKhoHang;")]
    public void Missing_required_settings_are_rejected(string value)
    {
        Assert.Throws<ArgumentException>(() => DatabaseSettings.Validate(value));
    }

    [Fact]
    public void Malformed_settings_do_not_expose_credentials()
    {
        const string secret = "test-only-private-value";
        var error = Assert.Throws<ArgumentException>(() =>
            DatabaseSettings.Validate($"Server=localhost;Password={secret};UnsupportedOption={secret}"));

        Assert.DoesNotContain(secret, error.ToString());
        Assert.Null(error.InnerException);
    }

    [Fact]
    public void Factory_creates_independent_contexts_without_opening_a_connection()
    {
        var factory = new AppDbContextFactory(
            "Server=localhost;Database=QuanLyKhoHang_Test;User ID=demo;Password=test-only;");

        using var first = factory.CreateDbContext();
        using var second = factory.CreateDbContext();

        Assert.NotSame(first, second);
        Assert.Equal("MySql.EntityFrameworkCore", first.Database.ProviderName);
        Assert.Equal(System.Data.ConnectionState.Closed, first.Database.GetDbConnection().State);
    }
}
