using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmDoiMatKhau
{
    private System.ComponentModel.IContainer components = null;

    private Label lblCu;
    private TextBox txtCu;
    private Label lblMoi;
    private TextBox txtMoi;
    private Label lblNhapLai;
    private TextBox txtNhapLai;
    private Button btnLuu;
    private Button btnHuy;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblCu = new Label();
        txtCu = new TextBox();
        lblMoi = new Label();
        txtMoi = new TextBox();
        lblNhapLai = new Label();
        txtNhapLai = new TextBox();
        btnLuu = new Button();
        btnHuy = new Button();
        SuspendLayout();

        lblCu.AutoSize = true;
        lblCu.Location = new Point(20, 23);
        lblCu.Text = "Mật khẩu hiện tại:";

        txtCu.Location = new Point(170, 20);
        txtCu.Size = new Size(200, 23);
        txtCu.UseSystemPasswordChar = true;

        lblMoi.AutoSize = true;
        lblMoi.Location = new Point(20, 58);
        lblMoi.Text = "Mật khẩu mới:";

        txtMoi.Location = new Point(170, 55);
        txtMoi.Size = new Size(200, 23);
        txtMoi.UseSystemPasswordChar = true;

        lblNhapLai.AutoSize = true;
        lblNhapLai.Location = new Point(20, 93);
        lblNhapLai.Text = "Nhập lại mật khẩu mới:";

        txtNhapLai.Location = new Point(170, 90);
        txtNhapLai.Size = new Size(200, 23);
        txtNhapLai.UseSystemPasswordChar = true;

        btnLuu.BackColor = Color.FromArgb(219, 234, 254);
        btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnLuu.Location = new Point(170, 128);
        btnLuu.Size = new Size(120, 30);
        btnLuu.Text = "Đổi mật khẩu";
        btnLuu.UseVisualStyleBackColor = false;

        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.Location = new Point(300, 128);
        btnHuy.Size = new Size(70, 30);
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = true;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnLuu;
        CancelButton = btnHuy;
        ClientSize = new Size(390, 175);
        Controls.AddRange(new Control[] { lblCu, txtCu, lblMoi, txtMoi, lblNhapLai, txtNhapLai, btnLuu, btnHuy });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmDoiMatKhau";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đổi mật khẩu";
        ResumeLayout(false);
        PerformLayout();
    }
}
