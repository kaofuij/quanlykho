using Microsoft.EntityFrameworkCore;
using QuanLyKhoHang.DAL.Configuration;

namespace QuanLyKhoHang.DAL.Tests;

// Các test thay biến môi trường không chạy đồng thời với collection khác.
[CollectionDefinition("Environment configuration", DisableParallelization = true)]
public sealed class EnvironmentConfigurationCollection
{
}

[Collection("Environment configuration")]
[Trait("Category", "Unit")]
public sealed class EnvironmentConfigurationTests
{
    [Fact]
    public void Missing_environment_variable_has_an_actionable_error()
    {
        var previous = Environment.GetEnvironmentVariable(DatabaseSettings.ConnectionStringVariable);
        try
        {
            Environment.SetEnvironmentVariable(DatabaseSettings.ConnectionStringVariable, null);
            var error = Assert.Throws<InvalidOperationException>(DatabaseSettings.FromEnvironment);
            Assert.Contains(DatabaseSettings.ConnectionStringVariable, error.Message);
        }
        finally
        {
            Environment.SetEnvironmentVariable(DatabaseSettings.ConnectionStringVariable, previous);
        }
    }

    [Fact]
    public void Runtime_and_design_time_use_the_same_settings()
    {
        var previous = Environment.GetEnvironmentVariable(DatabaseSettings.ConnectionStringVariable);
        try
        {
            Environment.SetEnvironmentVariable(DatabaseSettings.ConnectionStringVariable,
                "Server=localhost;Port=33079;Database=QuanLyKhoHang_Test;User ID=demo;Password=test-only;");

            using var runtime = AppDbContextFactory.FromEnvironment().CreateDbContext();
            using var designTime = new AppDbContextDesignTimeFactory().CreateDbContext([]);
            Assert.Equal(runtime.Database.ProviderName, designTime.Database.ProviderName);
            Assert.Equal(runtime.Database.GetConnectionString(), designTime.Database.GetConnectionString());
        }
        finally
        {
            Environment.SetEnvironmentVariable(DatabaseSettings.ConnectionStringVariable, previous);
        }
    }
}
