using System.Text.Json;
using QuanLyKhoHang.BUS;
using QuanLyKhoHang.GUI.Forms;

namespace QuanLyKhoHang.GUI.ManualRunner;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if (!args.Contains("--smoke-test"))
        {
            Application.Run(new FrmSanPham());
            return 0;
        }

        var directoryIndex = Array.IndexOf(args, "--output-directory");
        var directory = directoryIndex >= 0 && directoryIndex + 1 < args.Length
            ? args[directoryIndex + 1] : "artifacts/ui-preview";
        Directory.CreateDirectory(directory);
        var dao = new InMemoryProductDao();
        var dialogs = new RecordingDialogs();
        using var form = new FrmSanPham(new SanPhamBUS(dao), dialogs);
        var exitCode = 1;
        form.Shown += async (_, _) =>
        {
            var steps = new List<string>();
            try
            {
                await ProductSmokeTests.Run(form, dao, dialogs, directory, steps);
                await NavigationSmokeTests.Run(directory, steps);
                File.WriteAllText(Path.Combine(directory, "smoke-result.json"),
                    JsonSerializer.Serialize(new { status = "passed", steps }, new JsonSerializerOptions { WriteIndented = true }));
                exitCode = 0;
            }
            catch (Exception error)
            {
                File.WriteAllText(Path.Combine(directory, "smoke-result.json"),
                    JsonSerializer.Serialize(new { status = "failed", steps, error = error.ToString() }, new JsonSerializerOptions { WriteIndented = true }));
            }
            finally
            {
                form.FormClosing += (_, e) => e.Cancel = false;
                form.Close();
            }
        };
        Application.Run(form);
        return exitCode;
    }
}
