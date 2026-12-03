using System.Data;
using System.Windows.Forms;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmNhanVien : Form
{
    private readonly DanhMucCrud crud;

    public FrmNhanVien()
    {
        InitializeComponent();
        crud = new DanhMucCrud(dgv, "nhanvien",
            new[] { "manv", "tennv", "machucvu", "sdt", "diachi" },
            new[] { "VARCHAR", "VARCHAR", "VARCHAR", "VARCHAR", "VARCHAR" },
            new[] { "Mã NV", "Tên NV", "Mã chức vụ", "SĐT", "Địa chỉ" },
            new TextBox[] { txtMa, txtTen, txtMaChucVu, txtSDT, txtDiaChi });

        dgv.SelectionChanged += (s, e) => crud.ChonDong();
        btnThem.Click += (s, e) => crud.Them();
        btnSua.Click += (s, e) => crud.Sua();
        btnXoa.Click += (s, e) => crud.Xoa();
        btnMoi.Click += (s, e) => crud.Moi();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "NhanVien");
        Load += (s, e) => crud.Tai();
    }
}
