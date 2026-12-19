using QuanLyKhoHang.GUI.Forms;

namespace QuanLyKhoHang.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmMain());
    }
}
