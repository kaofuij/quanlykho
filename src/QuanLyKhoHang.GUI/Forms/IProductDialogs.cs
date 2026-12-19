namespace QuanLyKhoHang.GUI.Forms;

public interface IProductDialogs
{
    bool ConfirmDelete(IWin32Window owner, string message);
    void ShowError(IWin32Window owner, string message);
}

internal sealed class ProductDialogs : IProductDialogs
{
    public bool ConfirmDelete(IWin32Window owner, string message) =>
        MessageBox.Show(owner, message, "Xác nhận sản phẩm", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public void ShowError(IWin32Window owner, string message) =>
        MessageBox.Show(owner, message, "Quản lý sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
