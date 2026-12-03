using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmTaiKhoan
{
    private System.ComponentModel.IContainer components = null;

    private Label lblNV;
    private ComboBox cmbNV;
    private CheckBox chkQuanTri;
    private Button btnTao;
    private Button btnKhoa;
    private Button btnReset;
    private DataGridView dgv;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblNV = new Label();
        cmbNV = new ComboBox();
        chkQuanTri = new CheckBox();
        btnTao = new Button();
        btnKhoa = new Button();
        btnReset = new Button();
        dgv = new DataGridView();
        SuspendLayout();

        lblNV.AutoSize = true;
        lblNV.Location = new Point(15, 18);
        lblNV.Text = "Nhân viên chưa có TK:";

        cmbNV.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbNV.Location = new Point(150, 15);
        cmbNV.Size = new Size(200, 23);

        chkQuanTri.AutoSize = true;
        chkQuanTri.Location = new Point(370, 17);
        chkQuanTri.Text = "Quyền quản trị";
        chkQuanTri.UseVisualStyleBackColor = true;

        btnTao.BackColor = Color.FromArgb(219, 234, 254);
        btnTao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnTao.Location = new Point(500, 12);
        btnTao.Size = new Size(120, 30);
        btnTao.Text = "Tạo tài khoản";
        btnTao.UseVisualStyleBackColor = false;

        btnKhoa.Location = new Point(15, 55);
        btnKhoa.Size = new Size(160, 28);
        btnKhoa.Text = "Khóa tài khoản";
        btnKhoa.UseVisualStyleBackColor = true;

        btnReset.Location = new Point(185, 55);
        btnReset.Size = new Size(160, 28);
        btnReset.Text = "Đặt lại mật khẩu";
        btnReset.UseVisualStyleBackColor = true;

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.Location = new Point(15, 95);
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(900, 390);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(930, 500);
        Controls.AddRange(new Control[] { lblNV, cmbNV, chkQuanTri, btnTao, btnKhoa, btnReset, dgv });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmTaiKhoan";
        Text = "Quản lý tài khoản";
        ResumeLayout(false);
        PerformLayout();
    }
}
