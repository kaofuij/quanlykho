namespace QuanLyKhoHang.GUI.Forms;

public partial class FrmMain : Form
{
    private readonly Func<FrmSanPham> taoFormSanPham = null!;
    private readonly Func<FrmNhapKho> taoFormNhapKho = null!;
    private readonly Func<FrmXuatKho>? taoFormXuatKho;
    private readonly Func<FrmThongKe>? taoFormThongKe;

    public FrmMain()
    {
        InitializeComponent();
    }

    public FrmMain(Func<FrmSanPham> taoFormSanPham, Func<FrmNhapKho> taoFormNhapKho) : this()
    {
        this.taoFormSanPham = taoFormSanPham;
        this.taoFormNhapKho = taoFormNhapKho;
    }

    public FrmMain(Func<FrmSanPham> taoFormSanPham, Func<FrmNhapKho> taoFormNhapKho, Func<FrmXuatKho> taoFormXuatKho)
        : this(taoFormSanPham, taoFormNhapKho)
    {
        this.taoFormXuatKho = taoFormXuatKho;
    }

    public FrmMain(
        Func<FrmSanPham> taoFormSanPham,
        Func<FrmNhapKho> taoFormNhapKho,
        Func<FrmXuatKho> taoFormXuatKho,
        Func<FrmThongKe> taoFormThongKe)
        : this(taoFormSanPham, taoFormNhapKho, taoFormXuatKho)
    {
        this.taoFormThongKe = taoFormThongKe;
    }

    private void btnSanPham_Click(object? sender, EventArgs e)
    {
        MoForm(taoFormSanPham);
    }

    private void btnNhapKho_Click(object? sender, EventArgs e)
    {
        MoForm(taoFormNhapKho);
    }

    private void btnXuatKho_Click(object? sender, EventArgs e)
    {
        if (taoFormXuatKho != null)
        {
            MoForm(taoFormXuatKho);
        }
    }

    private void btnThongKe_Click(object? sender, EventArgs e)
    {
        MoForm(taoFormThongKe ?? (() => new FrmThongKe()));
    }

    private void MoForm(Func<Form> taoForm)
    {
        try
        {
            using var form = taoForm();
            form.ShowDialog(this);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            MessageBox.Show(this, ex.Message, "Không thể mở chức năng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
