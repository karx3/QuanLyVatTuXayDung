using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;
using QLVLXD.DAL;

namespace QLVLXD.GUI;

public partial class FrmHoaDon : Form
{
    public FrmHoaDon()
    {
        InitializeComponent();

        dtpTu.Value = DateTime.Today.AddDays(-30);
        cmbTrangThai.Items.AddRange(new object[] { "Tất cả", "Chưa thanh toán", "Thanh toán một phần", "Đã thanh toán" });
        cmbTrangThai.SelectedIndex = 0;

        btnLoc.Click += (s, e) => LoadHoaDon();
        btnThu.Click += (s, e) => ThuTien();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgvHD.DataSource as DataTable, "HoaDon");
        dgvHD.SelectionChanged += (s, e) => LoadChiTiet();
        tabs.SelectedIndexChanged += (s, e) => { if (tabs.SelectedTab == tabNo) LoadCongNo(); };
        Load += (s, e) => LoadHoaDon();
    }

    private void LoadHoaDon()
    {
        string tt = cmbTrangThai.SelectedIndex <= 0 ? "" : cmbTrangThai.Text;
        Ui.Run(() => dgvHD.DataSource = Queries.HoaDon(dtpTu.Value, dtpDen.Value, tt));
    }

    private void LoadChiTiet()
    {
        if (dgvHD.CurrentRow?.DataBoundItem is not DataRowView v) { dgvCT.DataSource = null; return; }
        int ma = (int)v.Row["MaHD"];
        Ui.Run(() => dgvCT.DataSource = Queries.ChiTietHoaDon(ma));
    }

    private void LoadCongNo() => Ui.Run(() => dgvNo.DataSource = Queries.CongNo());

    private void ThuTien()
    {
        if (dgvHD.CurrentRow?.DataBoundItem is not DataRowView v) return;
        decimal conNo = (decimal)v.Row["ConLai"];
        if (conNo <= 0) { Ui.Loi("Hóa đơn này đã thanh toán đủ."); return; }

        decimal tien = HoiSoTien(conNo);
        if (tien <= 0) return;
        int ma = (int)v.Row["MaHD"];

        Ui.Run(() =>
        {
            SalesBLL.ThanhToan(ma, tien);
            LoadHoaDon();
        });
    }

    private static decimal HoiSoTien(decimal toiDa)
    {
        using var f = new Form
        {
            Text = "Thu tiền",
            ClientSize = new Size(300, 120),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false
        };
        var num = new NumericUpDown { Left = 20, Top = 40, Width = 260, Maximum = toiDa, Value = toiDa, ThousandsSeparator = true };
        var ok = new Button { Text = "Xác nhận", Left = 110, Top = 80, DialogResult = DialogResult.OK };
        f.Controls.AddRange(new Control[] {
            new Label { Text = $"Số tiền thu (còn nợ {toiDa:N0} đ):", Left = 20, Top = 15, AutoSize = true },
            num, ok });
        f.AcceptButton = ok;
        return f.ShowDialog() == DialogResult.OK ? num.Value : 0;
    }
}
