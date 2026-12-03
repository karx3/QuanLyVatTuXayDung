using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace QLVLXD.Common;

// Thông tin người đang đăng nhập
public static class Session
{
    public static string TenDangNhap, MaNV, LoaiTK;
    public static bool IsAdmin => LoaiTK == "AD";
}

public static class Security
{
    // SHA-256, lưu dạng chữ thường. Không lưu mật khẩu gốc.
    public static string Hash(string plain) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plain))).ToLowerInvariant();
}

public static class Ui
{
    public static void Loi(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    // Chạy tác vụ có con trỏ chờ (loading) và hiện lỗi nếu có
    public static void Run(Action work)
    {
        Application.UseWaitCursor = true;
        try { work(); }
        catch (Exception ex) { Loi(ex.Message); }
        finally { Application.UseWaitCursor = false; }
    }

    public static void StyleGrid(DataGridView dgv)
    {
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.RowHeadersVisible = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
    }

    public static void XuatExcel(DataTable dt, string ten)
    {
        if (dt == null || dt.Rows.Count == 0) { Loi("Không có dữ liệu để xuất."); return; }
        using var dlg = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = ten + ".xlsx" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        using var wb = new XLWorkbook();
        wb.Worksheets.Add(dt, ten);
        wb.SaveAs(dlg.FileName);
        MessageBox.Show("Đã xuất file Excel.", "Thông báo");
    }
}
