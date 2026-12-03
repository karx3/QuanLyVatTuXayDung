using System.Data;
using System.Windows.Forms;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmKhachHang : Form
{
    private readonly DanhMucCrud crud;

    public FrmKhachHang()
    {
        InitializeComponent();
        crud = new DanhMucCrud(dgv, "khachhang",
            new[] { "makh", "tenkh", "sdt", "diachi" },
            new[] { "VARCHAR", "VARCHAR", "VARCHAR", "VARCHAR" },
            new[] { "Mã KH", "Tên KH", "SĐT", "Địa chỉ" },
            new TextBox[] { txtMa, txtTen, txtSDT, txtDiaChi });

        dgv.SelectionChanged += (s, e) => crud.ChonDong();
        btnThem.Click += (s, e) => crud.Them();
        btnSua.Click += (s, e) => crud.Sua();
        btnXoa.Click += (s, e) => crud.Xoa();
        btnMoi.Click += (s, e) => crud.Moi();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "KhachHang");
        Load += (s, e) => crud.Tai();
    }
}
