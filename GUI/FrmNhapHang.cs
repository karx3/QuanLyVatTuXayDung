using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLVLXD.BLL;
using QLVLXD.Common;
using QLVLXD.DAL;

namespace QLVLXD.GUI;

public partial class FrmNhapHang : Form
{
    private readonly DataTable phieu = new();

    public FrmNhapHang()
    {
        InitializeComponent();

        cmbNCC.DisplayMember = "TenNCC";
        cmbNCC.ValueMember = "MaNCC";
        cmbHH.DisplayMember = "TenHH";
        cmbHH.ValueMember = "MaHH";

        phieu.Columns.Add("MaHH", typeof(string));
        phieu.Columns.Add("TenHH", typeof(string));
        phieu.Columns.Add("SoLuong", typeof(int));
        phieu.Columns.Add("DonGia", typeof(decimal));
        phieu.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");
        dgv.DataSource = phieu;

        cmbHH.SelectedIndexChanged += (s, e) => CapNhatGia();
        btnThem.Click += (s, e) => ThemVaoPhieu();
        btnXoa.Click += (s, e) => XoaDong();
        btnExcel.Click += (s, e) => Ui.XuatExcel(dgv.DataSource as DataTable, "NhapHang");
        btnLuu.Click += (s, e) => LuuPhieu();
        Load += (s, e) => TaiDanhMuc();
    }

    private void TaiDanhMuc()
    {
        Ui.Run(() => cmbNCC.DataSource = Queries.NhaCungCap());
        TaiHangHoa();
    }

    private void TaiHangHoa() => Ui.Run(() => cmbHH.DataSource = Queries.HangHoa());

    // Điền sẵn giá vốn gợi ý bằng giá bán hiện tại, người dùng có thể sửa
    private void CapNhatGia()
    {
        if (cmbHH.SelectedItem is DataRowView row)
            numGia.Value = Math.Min(Convert.ToDecimal(row["GiaBan"]), numGia.Maximum);
    }

    private void ThemVaoPhieu()
    {
        if (cmbHH.SelectedItem is not DataRowView row) return;
        string ma = (string)row["MaHH"];
        int sl = (int)numSL.Value;
        decimal gia = numGia.Value;

        DataRow dong = null;
        foreach (DataRow r in phieu.Rows)
            if ((string)r["MaHH"] == ma) dong = r;

        if (dong != null)
        {
            dong["SoLuong"] = (int)dong["SoLuong"] + sl;
            dong["DonGia"] = gia;
        }
        else phieu.Rows.Add(ma, row["TenHH"], sl, gia);

        numSL.Value = 1;
        CapNhatTong();
    }

    private void XoaDong()
    {
        if (dgv.CurrentRow?.DataBoundItem is not DataRowView v) return;
        phieu.Rows.Remove(v.Row);
        CapNhatTong();
    }

    private void CapNhatTong()
    {
        decimal tong = 0;
        foreach (DataRow r in phieu.Rows) tong += (decimal)r["ThanhTien"];
        lblTong.Text = $"Tổng tiền nhập: {tong:N0} đ   ({phieu.Rows.Count} mặt hàng)";
    }

    private void LuuPhieu()
    {
        if (cmbNCC.SelectedValue == null) { Ui.Loi("Vui lòng chọn nhà cung cấp."); return; }
        if (phieu.Rows.Count == 0) { Ui.Loi("Phiếu nhập chưa có hàng."); return; }

        var items = new List<StockBLL.Item>();
        foreach (DataRow r in phieu.Rows)
            items.Add(new StockBLL.Item((string)r["MaHH"], (int)r["SoLuong"], (decimal)r["DonGia"]));

        Ui.Run(() =>
        {
            int maPN = StockBLL.NhapHang((string)cmbNCC.SelectedValue, Session.MaNV, items);
            MessageBox.Show($"Đã lưu phiếu nhập số {maPN}. Tồn kho đã được cập nhật.", "Thành công");
            phieu.Clear();
            CapNhatTong();
            TaiHangHoa();
        });
    }
}
