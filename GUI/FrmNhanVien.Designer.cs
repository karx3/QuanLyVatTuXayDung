using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmNhanVien
{
    private System.ComponentModel.IContainer components = null;
    private Label lbl0;
    private TextBox txtMa;
    private Label lbl1;
    private TextBox txtTen;
    private Label lbl2;
    private TextBox txtMaChucVu;
    private Label lbl3;
    private TextBox txtSDT;
    private Label lbl4;
    private TextBox txtDiaChi;
    private DataGridView dgv;
    private Button btnThem;
    private Button btnSua;
    private Button btnXoa;
    private Button btnMoi;
    private Button btnExcel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lbl0 = new Label();
        txtMa = new TextBox();
        lbl1 = new Label();
        txtTen = new TextBox();
        lbl2 = new Label();
        txtMaChucVu = new TextBox();
        lbl3 = new Label();
        txtSDT = new TextBox();
        lbl4 = new Label();
        txtDiaChi = new TextBox();
        dgv = new DataGridView();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnMoi = new Button();
        btnExcel = new Button();
        SuspendLayout();

        lbl0.AutoSize = true;
        lbl0.Location = new Point(15, 20);
        lbl0.Text = "Mã NV:";
        txtMa.Location = new Point(130, 17);
        txtMa.Size = new Size(220, 23);
        lbl1.AutoSize = true;
        lbl1.Location = new Point(15, 55);
        lbl1.Text = "Tên NV:";
        txtTen.Location = new Point(130, 52);
        txtTen.Size = new Size(220, 23);
        lbl2.AutoSize = true;
        lbl2.Location = new Point(15, 90);
        lbl2.Text = "Mã chức vụ:";
        txtMaChucVu.Location = new Point(130, 87);
        txtMaChucVu.Size = new Size(220, 23);
        lbl3.AutoSize = true;
        lbl3.Location = new Point(15, 125);
        lbl3.Text = "SĐT:";
        txtSDT.Location = new Point(130, 122);
        txtSDT.Size = new Size(220, 23);
        lbl4.AutoSize = true;
        lbl4.Location = new Point(15, 160);
        lbl4.Text = "Địa chỉ:";
        txtDiaChi.Location = new Point(130, 157);
        txtDiaChi.Size = new Size(220, 23);

        btnThem.Location = new Point(15, 205);
        btnThem.Size = new Size(80, 28);
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = true;
        btnSua.Location = new Point(100, 205);
        btnSua.Size = new Size(80, 28);
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = true;
        btnXoa.Location = new Point(185, 205);
        btnXoa.Size = new Size(80, 28);
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnMoi.Location = new Point(270, 205);
        btnMoi.Size = new Size(80, 28);
        btnMoi.Text = "Mới";
        btnMoi.UseVisualStyleBackColor = true;
        btnExcel.Location = new Point(15, 245);
        btnExcel.Size = new Size(120, 28);
        btnExcel.Text = "Xuất Excel";
        btnExcel.UseVisualStyleBackColor = true;

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.Location = new Point(370, 15);
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(535, 480);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(920, 510);
        Controls.AddRange(new Control[] { lbl0, txtMa, lbl1, txtTen, lbl2, txtMaChucVu, lbl3, txtSDT, lbl4, txtDiaChi, dgv, btnThem, btnSua, btnXoa, btnMoi, btnExcel });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmNhanVien";
        Text = "Nhân viên";
        ResumeLayout(false);
        PerformLayout();
    }
}
