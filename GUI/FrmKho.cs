using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLVLXD.Common;
using QLVLXD.DAL;

namespace QLVLXD.GUI;

public partial class FrmKho : Form
{
    public FrmKho()
    {
        InitializeComponent();

        chkSapHet.CheckedChanged += (s, e) => LoadKho();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "TonKho");
        Load += (s, e) => LoadKho();
    }

    // Hàng có tồn kho <= mức cảnh báo được tô đỏ nhạt
    private void LoadKho()
    {
        Ui.Run(() =>
        {
            dgv.DataSource = Queries.TonKho(chkSapHet.Checked);
            foreach (DataGridViewRow row in dgv.Rows)
                if (Convert.ToInt32(row.Cells["SoLuongTon"].Value) <= Convert.ToInt32(row.Cells["MucCanhBao"].Value))
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
        });
    }
}
