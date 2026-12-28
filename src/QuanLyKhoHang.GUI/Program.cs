using Microsoft.Extensions.DependencyInjection;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.GUI.Forms;

namespace QuanLyKhoHang.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var services = new ServiceCollection();
        services.AddQuanLyKho();
        using var provider = services.BuildServiceProvider();

        // Mỗi lần mở tạo một Form mới. DI tự truyền BUS vào constructor của Form.
        Application.Run(new FrmMain(
            () => ActivatorUtilities.CreateInstance<FrmSanPham>(provider),
            () => ActivatorUtilities.CreateInstance<FrmNhapKho>(provider),
            () => ActivatorUtilities.CreateInstance<FrmXuatKho>(provider),
            () => ActivatorUtilities.CreateInstance<FrmThongKe>(provider)));
    }
}
