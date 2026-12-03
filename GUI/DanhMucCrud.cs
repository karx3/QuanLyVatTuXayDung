using System.Data;
using System.Windows.Forms;
using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.GUI;

// Thêm, sửa, xóa dùng chung cho các form danh mục. Cột đầu tiên là khóa chính.
public class DanhMucCrud
{
    private readonly DataGridView dgv;
    private readonly string bang;
    private readonly string[] cot;
    private readonly string[] kieu;
    private readonly string[] tieuDe;
    private readonly TextBox[] o;
    private string pk;

    public DanhMucCrud(DataGridView dgv, string bang, string[] cot, string[] kieu, string[] tieuDe, TextBox[] o)
    {
        this.dgv = dgv;
        this.bang = bang;
        this.cot = cot;
        this.kieu = kieu;
        this.tieuDe = tieuDe;
        this.o = o;
    }

    public void Tai()
    {
        var cols = string.Join(", ", cot.Select((c, i) => $"{c} AS \"{tieuDe[i]}\""));
        Ui.Run(() => dgv.DataSource = Db.Query($"SELECT {cols} FROM {bang} ORDER BY 1"));
    }

    public void ChonDong()
    {
        if (dgv.SelectedRows.Count == 0) return;
        var dong = dgv.SelectedRows[0];
        for (int i = 0; i < o.Length; i++) o[i].Text = dong.Cells[i].Value?.ToString() ?? "";
        pk = o[0].Text;
    }

    public void Them()
    {
        var cols = string.Join(", ", cot);
        var vals = string.Join(", ", cot.Select((c, i) => $"CAST(@p{i} AS {kieu[i]})"));
        var ps = ThamSo();
        Ui.Run(() =>
        {
            Db.Execute($"INSERT INTO {bang} ({cols}) VALUES ({vals})", ps);
            Tai();
            Moi();
        });
    }

    public void Sua()
    {
        if (pk == null) { Ui.Loi("Hãy chọn một dòng trong bảng trước."); return; }
        var set = string.Join(", ", cot.Select((c, i) => $"{c} = CAST(@p{i} AS {kieu[i]})"));
        var ps = ThamSo().Append(new NpgsqlParameter("@pk", pk)).ToArray();
        Ui.Run(() =>
        {
            Db.Execute($"UPDATE {bang} SET {set} WHERE {cot[0]} = @pk", ps);
            Tai();
            Moi();
        });
    }

    public void Xoa()
    {
        if (pk == null) { Ui.Loi("Hãy chọn một dòng trong bảng trước."); return; }
        if (MessageBox.Show("Xóa dòng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        Ui.Run(() =>
        {
            try
            {
                Db.Execute($"DELETE FROM {bang} WHERE {cot[0]} = @pk", new NpgsqlParameter("@pk", pk));
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Ui.Loi("Không xóa được vì dữ liệu này đang được dùng ở chỗ khác (hóa đơn, phiếu nhập...).");
                return;
            }
            Tai();
            Moi();
        });
    }

    public void Moi()
    {
        foreach (var t in o) t.Clear();
        pk = null;
        dgv.ClearSelection();
    }

    private NpgsqlParameter[] ThamSo() =>
        Enumerable.Range(0, o.Length)
            .Select(i => new NpgsqlParameter($"@p{i}",
                string.IsNullOrWhiteSpace(o[i].Text) ? (object)DBNull.Value : o[i].Text.Trim()))
            .ToArray();
}
