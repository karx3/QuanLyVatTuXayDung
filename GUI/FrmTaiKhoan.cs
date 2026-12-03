using System.Drawing;
using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;
using QLVLXD.DAL;

namespace QLVLXD.GUI;

public partial class FrmTaiKhoan : Form
{
    private string userDangChon;
    private bool dangKhoa;

    public FrmTaiKhoan()
    {
        InitializeComponent();
        cmbNV.DisplayMember = "TenNV";
        cmbNV.ValueMember = "MaNV";

        dgv.SelectionChanged += (s, e) => ChonDong();
        btnTao.Click += (s, e) => Tao();
        btnKhoa.Click += (s, e) => KhoaMo();
        btnReset.Click += (s, e) => DatLai();
        Load += (s, e) => Tai();
    }

    private void Tai()
    {
        Ui.Run(() =>
        {
            cmbNV.DataSource = Queries.NhanVienChuaCoTaiKhoan();
            dgv.DataSource = Queries.TaiKhoan();
        });
    }

    private void ChonDong()
    {
        if (dgv.SelectedRows.Count == 0) { userDangChon = null; return; }
        var dong = dgv.SelectedRows[0];
        userDangChon = dong.Cells["Tài khoản"].Value?.ToString();
        dangKhoa = dong.Cells["Trạng thái"].Value?.ToString() == "Bị khóa";
        btnKhoa.Text = dangKhoa ? "Mở khóa tài khoản" : "Khóa tài khoản";
    }

    private void Tao()
    {
        if (cmbNV.SelectedValue == null) { Ui.Loi("Không còn nhân viên nào chưa có tài khoản."); return; }
        string ma = (string)cmbNV.SelectedValue;
        bool quanTri = chkQuanTri.Checked;
        Ui.Run(() =>
        {
            TaiKhoanBLL.Tao(ma, quanTri);
            MessageBox.Show($"Đã tạo tài khoản {ma}. Mật khẩu mặc định: {TaiKhoanBLL.MatKhauMacDinh}", "Thành công");
            Tai();
        });
    }

    private void KhoaMo()
    {
        if (userDangChon == null) { Ui.Loi("Hãy chọn một tài khoản trong bảng."); return; }
        if (userDangChon == Session.TenDangNhap) { Ui.Loi("Không thể khóa tài khoản đang đăng nhập."); return; }
        string user = userDangChon;
        bool mo = dangKhoa;
        Ui.Run(() =>
        {
            TaiKhoanBLL.KhoaMo(user, mo);
            Tai();
        });
    }

    private void DatLai()
    {
        if (userDangChon == null) { Ui.Loi("Hãy chọn một tài khoản trong bảng."); return; }
        string user = userDangChon;
        Ui.Run(() =>
        {
            TaiKhoanBLL.DatLai(user);
            MessageBox.Show($"Đã đặt lại mật khẩu của {user} về {TaiKhoanBLL.MatKhauMacDinh}.", "Thành công");
            Tai();
        });
    }
}
