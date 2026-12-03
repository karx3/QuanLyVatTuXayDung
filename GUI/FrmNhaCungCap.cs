using System.Data;
using System.Windows.Forms;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmNhaCungCap : Form
{
    private readonly DanhMucCrud crud;

    public FrmNhaCungCap()
    {
        InitializeComponent();
        crud = new DanhMucCrud(dgv, "nhacungcap",
            new[] { "mancc", "tenncc", "sdt", "diachi" },
            new[] { "VARCHAR", "VARCHAR", "VARCHAR", "VARCHAR" },
            new[] { "Mã NCC", "Tên NCC", "SĐT", "Địa chỉ" },
            new TextBox[] { txtMa, txtTen, txtSDT, txtDiaChi });

        dgv.SelectionChanged += (s, e) => crud.ChonDong();
        btnThem.Click += (s, e) => crud.Them();
        btnSua.Click += (s, e) => crud.Sua();
        btnXoa.Click += (s, e) => crud.Xoa();
        btnMoi.Click += (s, e) => crud.Moi();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "NhaCungCap");
        Load += (s, e) => crud.Tai();
    }
}
