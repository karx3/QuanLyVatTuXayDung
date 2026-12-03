using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmLogin : Form
{
    public FrmLogin()
    {
        InitializeComponent();
        btnDangNhap.Click += (s, e) => DangNhap();
        btnThoat.Click += (s, e) => Close();
    }

    private void DangNhap()
    {
        try
        {
            var loi = AuthBLL.Login(txtUser.Text.Trim(), txtPass.Text);
            if (loi == null) { DialogResult = DialogResult.OK; return; }
            Ui.Loi(loi);
        }
        catch (Exception ex)
        {
            Ui.Loi("Không kết nối được cơ sở dữ liệu:\n" + ex.Message);
        }
        txtPass.Clear();
        txtPass.Focus();
    }
}
