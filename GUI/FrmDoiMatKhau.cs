using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmDoiMatKhau : Form
{
    public FrmDoiMatKhau()
    {
        InitializeComponent();
        btnLuu.Click += (s, e) => DoiMK();
    }

    private void DoiMK()
    {
        if (txtMoi.Text != txtNhapLai.Text) { Ui.Loi("Mật khẩu nhập lại không khớp."); return; }

        string loi = null;
        bool ok = false;
        Ui.Run(() =>
        {
            loi = AuthBLL.DoiMatKhau(Session.TenDangNhap, txtCu.Text, txtMoi.Text);
            ok = loi == null;
        });

        if (ok)
        {
            MessageBox.Show("Đã đổi mật khẩu.", "Thành công");
            DialogResult = DialogResult.OK;
        }
        else if (loi != null) Ui.Loi(loi);
    }
}
