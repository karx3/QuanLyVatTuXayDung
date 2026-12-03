using System.Linq;
using System.Windows.Forms;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmMain : Form
{
    public FrmMain()
    {
        InitializeComponent();

        // Phân quyền: chỉ quản trị thấy các mục này
        mnuHoaDon.Visible = Session.IsAdmin;
        mnuNhanVien.Visible = Session.IsAdmin;
        mnuQuanLyTK.Visible = Session.IsAdmin;

        lblUser.Text = $"Đăng nhập: {Session.TenDangNhap} - {(Session.IsAdmin ? "Quản trị" : "Nhân viên")}";
        lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        timer.Tick += (s, e) => lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        timer.Start();
        FormClosed += (s, e) => timer.Stop();

        mnuBan.Click += (s, e) => Mo<FrmBanHang>();
        mnuNhapHang.Click += (s, e) => Mo<FrmNhapHang>();
        mnuHoaDon.Click += (s, e) => Mo<FrmHoaDon>();
        mnuKho.Click += (s, e) => Mo<FrmKho>();
        mnuChamCong.Click += (s, e) => Mo<FrmChamCong>();

        mnuKhachHang.Click += (s, e) => MoForm(new FrmKhachHang());
        mnuNhaCungCap.Click += (s, e) => MoForm(new FrmNhaCungCap());
        mnuLoaiHang.Click += (s, e) => MoForm(new FrmLoaiHang());
        mnuHangHoa.Click += (s, e) => MoForm(new FrmHangHoa());
        mnuNhanVien.Click += (s, e) => MoForm(new FrmNhanVien());

        mnuDoiMK.Click += (s, e) => MoDialog(new FrmDoiMatKhau());
        mnuQuanLyTK.Click += (s, e) => Mo<FrmTaiKhoan>();
        mnuDangXuat.Click += (s, e) => Application.Restart();
        mnuThoat.Click += (s, e) => Close();

        mnuHuongDan.Click += (s, e) => HuongDan();
    }

    private void MoForm(Form f)
    {
        f.MdiParent = this;
        f.Show();
        f.Activate();
    }

    // Mỗi màn hình chức năng chỉ mở một cửa sổ
    private void Mo<T>() where T : Form, new()
    {
        var f = MdiChildren.OfType<T>().FirstOrDefault();
        if (f == null) MoForm(new T());
        else f.Activate();
    }

    private void MoDialog(Form f)
    {
        using (f) f.ShowDialog(this);
    }

    private void HuongDan() => MessageBox.Show(
        "1. Đăng nhập bằng tài khoản được cấp.\n" +
        "2. Bán hàng: chọn khách hàng, chọn hàng và số lượng, bấm Thêm vào hóa đơn. " +
        "Nhập số tiền khách trả (mặc định là trả đủ) rồi bấm Thanh toán và lập HĐ.\n" +
        "3. Hóa đơn và công nợ (quản trị): lọc theo ngày và trạng thái, chọn hóa đơn rồi bấm Thu tiền để trả thêm.\n" +
        "4. Nhập hàng: chọn nhà cung cấp, chọn hàng, nhập số lượng và giá nhập, bấm Lưu phiếu nhập để cộng tồn kho.\n" +
        "5. Kho: xem tồn kho, tick \"Chỉ hiện hàng sắp hết\" để lọc hàng cần nhập thêm.\n" +
        "6. Danh mục: chọn một dòng trong bảng để sửa hoặc xóa; bấm Mới để nhập dòng mới.\n" +
        "7. Chấm công: bấm Chấm công để ghi nhận thời gian hiện tại.\n" +
        "8. Đổi mật khẩu: menu Tài khoản. Sai mật khẩu 5 lần sẽ khóa tài khoản, quản trị mở khóa trong menu Tài khoản > Quản lý tài khoản.",
        "Hướng dẫn sử dụng");
}
