using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmLogin
{
    private System.ComponentModel.IContainer components = null;

    private Label lblTaiKhoan;
    private TextBox txtUser;
    private Label lblMatKhau;
    private TextBox txtPass;
    private Button btnDangNhap;
    private Button btnThoat;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTaiKhoan = new Label();
        txtUser = new TextBox();
        lblMatKhau = new Label();
        txtPass = new TextBox();
        btnDangNhap = new Button();
        btnThoat = new Button();
        SuspendLayout();

        lblTaiKhoan.AutoSize = true;
        lblTaiKhoan.Location = new Point(30, 31);
        lblTaiKhoan.Text = "Tài khoản:";

        txtUser.Location = new Point(130, 28);
        txtUser.Size = new Size(200, 23);

        lblMatKhau.AutoSize = true;
        lblMatKhau.Location = new Point(30, 65);
        lblMatKhau.Text = "Mật khẩu:";

        txtPass.Location = new Point(130, 62);
        txtPass.Size = new Size(200, 23);
        txtPass.UseSystemPasswordChar = true;

        btnDangNhap.BackColor = Color.FromArgb(219, 234, 254);
        btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnDangNhap.Location = new Point(130, 105);
        btnDangNhap.Size = new Size(95, 30);
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.UseVisualStyleBackColor = false;

        btnThoat.Location = new Point(235, 105);
        btnThoat.Size = new Size(95, 30);
        btnThoat.Text = "Thoát";
        btnThoat.UseVisualStyleBackColor = true;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnDangNhap;
        CancelButton = btnThoat;
        ClientSize = new Size(360, 160);
        Controls.AddRange(new Control[] { lblTaiKhoan, txtUser, lblMatKhau, txtPass, btnDangNhap, btnThoat });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập";
        ResumeLayout(false);
        PerformLayout();
    }
}
