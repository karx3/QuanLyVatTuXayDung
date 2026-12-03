using System.Data;
using System.Windows.Forms;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmLoaiHang : Form
{
    private readonly DanhMucCrud crud;

    public FrmLoaiHang()
    {
        InitializeComponent();
        crud = new DanhMucCrud(dgv, "loaihang",
            new[] { "maloai", "tenloai" },
            new[] { "VARCHAR", "VARCHAR" },
            new[] { "Mã loại", "Tên loại" },
            new TextBox[] { txtMa, txtTen });

        dgv.SelectionChanged += (s, e) => crud.ChonDong();
        btnThem.Click += (s, e) => crud.Them();
        btnSua.Click += (s, e) => crud.Sua();
        btnXoa.Click += (s, e) => crud.Xoa();
        btnMoi.Click += (s, e) => crud.Moi();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "LoaiHang");
        Load += (s, e) => crud.Tai();
    }
}
