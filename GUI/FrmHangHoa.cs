using System.Data;
using System.Windows.Forms;
using QLVLXD.Common;

namespace QLVLXD.GUI;

public partial class FrmHangHoa : Form
{
    private readonly DanhMucCrud crud;

    public FrmHangHoa()
    {
        InitializeComponent();
        crud = new DanhMucCrud(dgv, "hanghoa",
            new[] { "mahh", "tenhh", "maloai", "donvitinh", "giaban", "muccanhbao" },
            new[] { "VARCHAR", "VARCHAR", "VARCHAR", "VARCHAR", "NUMERIC", "INT" },
            new[] { "Mã hàng", "Tên hàng", "Mã loại", "Đơn vị", "Giá bán", "Mức cảnh báo" },
            new TextBox[] { txtMa, txtTen, txtMaLoai, txtDonViTinh, txtGiaBan, txtMucCanhBao });

        dgv.SelectionChanged += (s, e) => crud.ChonDong();
        btnThem.Click += (s, e) => crud.Them();
        btnSua.Click += (s, e) => crud.Sua();
        btnXoa.Click += (s, e) => crud.Xoa();
        btnMoi.Click += (s, e) => crud.Moi();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "HangHoa");
        Load += (s, e) => crud.Tai();
    }
}
