using MySql.Data.MySqlClient;

namespace QuanLyKhoHang.DAL.Configuration;

/// <summary>Nguồn cấu hình dùng chung cho runtime và công cụ migration.</summary>
public static class DatabaseSettings
{
    public const string ConnectionStringVariable = "QUANLYKHO_CONNECTION_STRING";

    public static string FromEnvironment()
    {
        var value = Environment.GetEnvironmentVariable(ConnectionStringVariable);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Chưa cấu hình biến môi trường {ConnectionStringVariable}.");
        }

        return Validate(value);
    }

    public static string Validate(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Chuỗi kết nối MySQL không được để trống.", nameof(connectionString));
        }

        MySqlConnectionStringBuilder builder;
        try
        {
            builder = new MySqlConnectionStringBuilder(connectionString);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException or OverflowException)
        {
            // Không đính kèm exception gốc: nội dung parser có thể chứa thông tin kết nối.
            throw new ArgumentException("Chuỗi kết nối MySQL không hợp lệ.", nameof(connectionString));
        }

        if (string.IsNullOrWhiteSpace(builder.Server)
            || string.IsNullOrWhiteSpace(builder.Database)
            || string.IsNullOrWhiteSpace(builder.UserID))
        {
            throw new ArgumentException(
                "Chuỗi kết nối phải có Server, Database và User ID.", nameof(connectionString));
        }

        return builder.ConnectionString;
    }
}
