#nullable enable

namespace QuanLyKhoHang.GUI.Forms;

partial class FrmNhapKho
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
        Name = "FrmNhapKho";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý nhập kho";
        ResumeLayout(false);
    }
}
