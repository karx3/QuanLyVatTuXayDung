using System.Data;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;
using QLVLXD.DAL;

namespace QLVLXD.GUI;

public partial class FrmBanHang : Form
{
    private readonly DataTable gio = new();

    public FrmBanHang()
    {
        InitializeComponent();

        cmbKH.DisplayMember = "TenKH";
        cmbKH.ValueMember = "MaKH";
        cmbHH.DisplayMember = "TenHH";
        cmbHH.ValueMember = "MaHH";

        gio.Columns.Add("MaHH", typeof(string));
        gio.Columns.Add("TenHH", typeof(string));
        gio.Columns.Add("SoLuong", typeof(int));
        gio.Columns.Add("DonGia", typeof(decimal));
        gio.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");
        dgv.DataSource = gio;

        cmbHH.SelectedIndexChanged += (s, e) => CapNhatThongTinHang();
        btnThem.Click += (s, e) => ThemVaoGio();
        btnXoa.Click += (s, e) => XoaDong();
        btnLap.Click += (s, e) => LapHoaDon();
        Load += (s, e) => TaiDanhMuc();
    }

    private void TaiDanhMuc()
    {
        Ui.Run(() => cmbKH.DataSource = Queries.KhachHang());
        TaiHangHoa();
    }

    private void TaiHangHoa() => Ui.Run(() => cmbHH.DataSource = Queries.HangHoa());

    private void CapNhatThongTinHang()
    {
        if (cmbHH.SelectedItem is not DataRowView row) { lblThongTin.Text = ""; return; }
        lblThongTin.Text = $"Đơn vị: {row["DonViTinh"]}     Giá bán: {row["GiaBan"]:N0} đ     Tồn kho: {row["SoLuongTon"]}";
    }

    private void ThemVaoGio()
    {
        if (cmbHH.SelectedItem is not DataRowView row) return;
        string ma = (string)row["MaHH"];
        int ton = (int)row["SoLuongTon"];
        int sl = (int)numSL.Value;

        DataRow dong = null;
        int daCo = 0;
        foreach (DataRow r in gio.Rows)
            if ((string)r["MaHH"] == ma) { dong = r; daCo = (int)r["SoLuong"]; }

        if (daCo + sl > ton)
        {
            Ui.Loi($"Tồn kho chỉ còn {ton}, trong hóa đơn đã có {daCo}.");
            return;
        }

        if (dong != null) dong["SoLuong"] = daCo + sl;
        else gio.Rows.Add(ma, row["TenHH"], sl, row["GiaBan"]);

        numSL.Value = 1;
        CapNhatTong();
    }

    private void XoaDong()
    {
        if (dgv.CurrentRow?.DataBoundItem is not DataRowView v) return;
        gio.Rows.Remove(v.Row);
        CapNhatTong();
    }

    private void CapNhatTong()
    {
        decimal tong = 0;
        foreach (DataRow r in gio.Rows) tong += (decimal)r["ThanhTien"];
        lblTong.Text = $"Tổng tiền: {tong:N0} đ   ({gio.Rows.Count} mặt hàng)";
        numTra.Value = Math.Min(tong, numTra.Maximum);   // mặc định trả đủ, có thể sửa lại
    }

    private void LapHoaDon()
    {
        if (cmbKH.SelectedValue == null) { Ui.Loi("Vui lòng chọn khách hàng."); return; }
        if (gio.Rows.Count == 0) { Ui.Loi("Hóa đơn chưa có hàng."); return; }

        var items = new List<SalesBLL.Item>();
        foreach (DataRow r in gio.Rows)
            items.Add(new SalesBLL.Item((string)r["MaHH"], (int)r["SoLuong"], (decimal)r["DonGia"]));

        Ui.Run(() =>
        {
            int maHD = SalesBLL.LapHoaDon((string)cmbKH.SelectedValue, Session.MaNV, items, numTra.Value);
            MessageBox.Show($"Đã lập hóa đơn số {maHD}.", "Thành công");
            gio.Clear();
            CapNhatTong();
            TaiHangHoa();
        });
    }
}
