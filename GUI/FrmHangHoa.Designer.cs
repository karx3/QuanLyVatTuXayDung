using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmHangHoa
{
    private System.ComponentModel.IContainer components = null;
    private Label lbl0;
    private TextBox txtMa;
    private Label lbl1;
    private TextBox txtTen;
    private Label lbl2;
    private TextBox txtMaLoai;
    private Label lbl3;
    private TextBox txtDonViTinh;
    private Label lbl4;
    private TextBox txtGiaBan;
    private Label lbl5;
    private TextBox txtMucCanhBao;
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
        txtMaLoai = new TextBox();
        lbl3 = new Label();
        txtDonViTinh = new TextBox();
        lbl4 = new Label();
        txtGiaBan = new TextBox();
        lbl5 = new Label();
        txtMucCanhBao = new TextBox();
        dgv = new DataGridView();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnMoi = new Button();
        btnExcel = new Button();
        SuspendLayout();

        lbl0.AutoSize = true;
        lbl0.Location = new Point(15, 20);
        lbl0.Text = "Mã hàng:";
        txtMa.Location = new Point(130, 17);
        txtMa.Size = new Size(220, 23);
        lbl1.AutoSize = true;
        lbl1.Location = new Point(15, 55);
        lbl1.Text = "Tên hàng:";
        txtTen.Location = new Point(130, 52);
        txtTen.Size = new Size(220, 23);
        lbl2.AutoSize = true;
        lbl2.Location = new Point(15, 90);
        lbl2.Text = "Mã loại:";
        txtMaLoai.Location = new Point(130, 87);
        txtMaLoai.Size = new Size(220, 23);
        lbl3.AutoSize = true;
        lbl3.Location = new Point(15, 125);
        lbl3.Text = "Đơn vị:";
        txtDonViTinh.Location = new Point(130, 122);
        txtDonViTinh.Size = new Size(220, 23);
        lbl4.AutoSize = true;
        lbl4.Location = new Point(15, 160);
        lbl4.Text = "Giá bán:";
        txtGiaBan.Location = new Point(130, 157);
        txtGiaBan.Size = new Size(220, 23);
        lbl5.AutoSize = true;
        lbl5.Location = new Point(15, 195);
        lbl5.Text = "Mức cảnh báo:";
        txtMucCanhBao.Location = new Point(130, 192);
        txtMucCanhBao.Size = new Size(220, 23);

        btnThem.Location = new Point(15, 240);
        btnThem.Size = new Size(80, 28);
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = true;
        btnSua.Location = new Point(100, 240);
        btnSua.Size = new Size(80, 28);
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = true;
        btnXoa.Location = new Point(185, 240);
        btnXoa.Size = new Size(80, 28);
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnMoi.Location = new Point(270, 240);
        btnMoi.Size = new Size(80, 28);
        btnMoi.Text = "Mới";
        btnMoi.UseVisualStyleBackColor = true;
        btnExcel.Location = new Point(15, 280);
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
        Controls.AddRange(new Control[] { lbl0, txtMa, lbl1, txtTen, lbl2, txtMaLoai, lbl3, txtDonViTinh, lbl4, txtGiaBan, lbl5, txtMucCanhBao, dgv, btnThem, btnSua, btnXoa, btnMoi, btnExcel });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmHangHoa";
        Text = "Hàng hóa";
        ResumeLayout(false);
        PerformLayout();
    }
}
