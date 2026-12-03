using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.GUI;

// Form danh mục dùng chung: thêm, sửa, xóa. Cột đầu tiên là khóa chính.
public class FrmDanhMuc : Form
{
    // Ten: tên cột trong CSDL; TieuDe: nhãn hiển thị; KieuPg: kiểu PostgreSQL để ép kiểu tham số
    public record Cot(string Ten, string TieuDe, string KieuPg);

    private readonly string bang;
    private readonly Cot[] cots;
    private readonly TextBox[] o;
    private readonly DataGridView dgv = new() { Left = 370, Top = 15, Width = 535, Height = 480 };
    private string pkDangChon;

    public FrmDanhMuc(string tieuDe, string bang, params Cot[] cots)
    {
        this.bang = bang;
        this.cots = cots;
        o = new TextBox[cots.Length];
        Text = tieuDe;
        ClientSize = new Size(920, 510);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        for (int i = 0; i < cots.Length; i++)
        {
            Controls.Add(new Label { Text = cots[i].TieuDe + ":", Left = 15, Top = 20 + i * 35, Width = 110 });
            o[i] = new TextBox { Left = 130, Top = 17 + i * 35, Width = 220 };
            Controls.Add(o[i]);
        }

        int y = 30 + cots.Length * 35;
        Controls.Add(Nut("Thêm", 15, y, Them));
        Controls.Add(Nut("Sửa", 100, y, Sua));
        Controls.Add(Nut("Xóa", 185, y, Xoa));
        Controls.Add(Nut("Mới", 270, y, Moi));
        Controls.Add(Nut("Xuất Excel", 15, y + 40, () => Ui.XuatExcel(dgv.DataSource as DataTable, bang)));
        Controls.Add(dgv);
        Ui.StyleGrid(dgv);

        dgv.SelectionChanged += (s, e) => ChonDong();
        Load += (s, e) => Tai();
    }

    // Các danh mục cấu hình sẵn
    public static FrmDanhMuc KhachHang() => new FrmDanhMuc("Khách hàng", "khachhang",
        new Cot("makh", "Mã KH", "VARCHAR"), new Cot("tenkh", "Tên KH", "VARCHAR"),
        new Cot("sdt", "SĐT", "VARCHAR"), new Cot("diachi", "Địa chỉ", "VARCHAR"));

    public static FrmDanhMuc NhaCungCap() => new FrmDanhMuc("Nhà cung cấp", "nhacungcap",
        new Cot("mancc", "Mã NCC", "VARCHAR"), new Cot("tenncc", "Tên NCC", "VARCHAR"),
        new Cot("sdt", "SĐT", "VARCHAR"), new Cot("diachi", "Địa chỉ", "VARCHAR"));

    public static FrmDanhMuc LoaiHang() => new FrmDanhMuc("Loại hàng", "loaihang",
        new Cot("maloai", "Mã loại", "VARCHAR"), new Cot("tenloai", "Tên loại", "VARCHAR"));

    public static FrmDanhMuc HangHoa() => new FrmDanhMuc("Hàng hóa", "hanghoa",
        new Cot("mahh", "Mã hàng", "VARCHAR"), new Cot("tenhh", "Tên hàng", "VARCHAR"),
        new Cot("maloai", "Mã loại", "VARCHAR"), new Cot("donvitinh", "Đơn vị", "VARCHAR"),
        new Cot("giaban", "Giá bán", "NUMERIC"), new Cot("muccanhbao", "Mức cảnh báo", "INT"));

    public static FrmDanhMuc NhanVien() => new FrmDanhMuc("Nhân viên", "nhanvien",
        new Cot("manv", "Mã NV", "VARCHAR"), new Cot("tennv", "Tên NV", "VARCHAR"),
        new Cot("machucvu", "Mã chức vụ", "VARCHAR"), new Cot("sdt", "SĐT", "VARCHAR"),
        new Cot("diachi", "Địa chỉ", "VARCHAR"));

    private void Tai()
    {
        var cols = string.Join(", ", cots.Select(c => $"{c.Ten} AS \"{c.TieuDe}\""));
        Ui.Run(() => dgv.DataSource = Db.Query($"SELECT {cols} FROM {bang} ORDER BY 1"));
    }

    private void ChonDong()
    {
        if (dgv.SelectedRows.Count == 0) return;
        var dong = dgv.SelectedRows[0];
        for (int i = 0; i < cots.Length; i++)
            o[i].Text = dong.Cells[i].Value?.ToString() ?? "";
        pkDangChon = o[0].Text;
    }

    // Giá trị ô nhập; ô trống thành NULL
    private NpgsqlParameter[] ThamSo() =>
        Enumerable.Range(0, cots.Length)
            .Select(i => new NpgsqlParameter($"@p{i}",
                string.IsNullOrWhiteSpace(o[i].Text) ? (object)DBNull.Value : o[i].Text.Trim()))
            .ToArray();

    private void Them()
    {
        var cols = string.Join(", ", cots.Select(c => c.Ten));
        var vals = string.Join(", ", cots.Select((c, i) => $"CAST(@p{i} AS {c.KieuPg})"));
        var ps = ThamSo();
        Ui.Run(() =>
        {
            Db.Execute($"INSERT INTO {bang} ({cols}) VALUES ({vals})", ps);
            Tai();
            Moi();
        });
    }

    private void Sua()
    {
        if (pkDangChon == null) { Ui.Loi("Hãy chọn một dòng trong bảng trước."); return; }
        var set = string.Join(", ", cots.Select((c, i) => $"{c.Ten} = CAST(@p{i} AS {c.KieuPg})"));
        var ps = ThamSo().Append(new NpgsqlParameter("@pk", pkDangChon)).ToArray();
        Ui.Run(() =>
        {
            Db.Execute($"UPDATE {bang} SET {set} WHERE {cots[0].Ten} = @pk", ps);
            Tai();
            Moi();
        });
    }

    private void Xoa()
    {
        if (pkDangChon == null) { Ui.Loi("Hãy chọn một dòng trong bảng trước."); return; }
        if (MessageBox.Show("Xóa dòng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        Ui.Run(() =>
        {
            try
            {
                Db.Execute($"DELETE FROM {bang} WHERE {cots[0].Ten} = @pk", new NpgsqlParameter("@pk", pkDangChon));
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")   // vi phạm khóa ngoại
            {
                Ui.Loi("Không xóa được vì dữ liệu này đang được dùng ở chỗ khác (hóa đơn, phiếu nhập...).");
                return;
            }
            Tai();
            Moi();
        });
    }

    private void Moi()
    {
        foreach (var t in o) t.Clear();
        pkDangChon = null;
        dgv.ClearSelection();
    }

    private static Button Nut(string text, int left, int top, Action click)
    {
        var b = new Button { Text = text, Left = left, Top = top, Width = 80 };
        b.Click += (s, e) => click();
        return b;
    }
}
