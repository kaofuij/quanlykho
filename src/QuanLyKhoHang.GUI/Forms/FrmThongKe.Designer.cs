#nullable enable

namespace QuanLyKhoHang.GUI.Forms;

partial class FrmThongKe
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        Name = "FrmThongKe";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Thống kê và báo cáo";
        ResumeLayout(false);
    }
}
