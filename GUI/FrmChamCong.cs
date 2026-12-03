using System.Data;
using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;
using QLVLXD.DAL;

namespace QLVLXD.GUI;

public partial class FrmChamCong : Form
{
    public FrmChamCong()
    {
        InitializeComponent();
        cmbNV.DisplayMember = "TenNV";
        cmbNV.ValueMember = "MaNV";

        btnChamCong.Click += (s, e) => ChamCong();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "ChamCong");
        Load += (s, e) => Tai();
    }

    private void Tai()
    {
        Ui.Run(() =>
        {
            cmbNV.DataSource = Queries.NhanVien();
            cmbNV.SelectedValue = Session.MaNV;
            cmbNV.Enabled = Session.IsAdmin;   // nhân viên chỉ chấm công cho chính mình
            dgv.DataSource = Queries.ChamCong();
        });
    }

    private void ChamCong()
    {
        if (cmbNV.SelectedValue == null) return;
        string ma = (string)cmbNV.SelectedValue;
        Ui.Run(() =>
        {
            NhanSuBLL.ChamCong(ma);
            dgv.DataSource = Queries.ChamCong();
        });
    }
}
