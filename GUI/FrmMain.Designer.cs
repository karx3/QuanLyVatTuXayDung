using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmMain
{
    private System.ComponentModel.IContainer components = null;

    private MenuStrip menu;
    private StatusStrip status;
    private ToolStripStatusLabel lblUser;
    private ToolStripStatusLabel lblTime;
    private System.Windows.Forms.Timer timer;
    private ToolStripMenuItem mnuBan;
    private ToolStripMenuItem mnuNhapHang;
    private ToolStripMenuItem mnuHoaDon;
    private ToolStripMenuItem mnuKho;
    private ToolStripMenuItem mnuChamCong;
    private ToolStripMenuItem mnuDanhMuc;
    private ToolStripMenuItem mnuKhachHang;
    private ToolStripMenuItem mnuNhaCungCap;
    private ToolStripMenuItem mnuLoaiHang;
    private ToolStripMenuItem mnuHangHoa;
    private ToolStripMenuItem mnuNhanVien;
    private ToolStripMenuItem mnuTaiKhoan;
    private ToolStripMenuItem mnuDoiMK;
    private ToolStripMenuItem mnuQuanLyTK;
    private ToolStripMenuItem mnuDangXuat;
    private ToolStripMenuItem mnuThoat;
    private ToolStripMenuItem mnuTroGiup;
    private ToolStripMenuItem mnuHuongDan;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menu = new MenuStrip();
        status = new StatusStrip();
        lblUser = new ToolStripStatusLabel();
        lblTime = new ToolStripStatusLabel();
        timer = new System.Windows.Forms.Timer(components);
        mnuBan = new ToolStripMenuItem();
        mnuNhapHang = new ToolStripMenuItem();
        mnuHoaDon = new ToolStripMenuItem();
        mnuKho = new ToolStripMenuItem();
        mnuChamCong = new ToolStripMenuItem();
        mnuDanhMuc = new ToolStripMenuItem();
        mnuKhachHang = new ToolStripMenuItem();
        mnuNhaCungCap = new ToolStripMenuItem();
        mnuLoaiHang = new ToolStripMenuItem();
        mnuHangHoa = new ToolStripMenuItem();
        mnuNhanVien = new ToolStripMenuItem();
        mnuTaiKhoan = new ToolStripMenuItem();
        mnuDoiMK = new ToolStripMenuItem();
        mnuQuanLyTK = new ToolStripMenuItem();
        mnuDangXuat = new ToolStripMenuItem();
        mnuThoat = new ToolStripMenuItem();
        mnuTroGiup = new ToolStripMenuItem();
        mnuHuongDan = new ToolStripMenuItem();
        SuspendLayout();

        // Menu chính
        mnuBan.Text = "Bán hàng";
        mnuNhapHang.Text = "Nhập hàng";
        mnuHoaDon.Text = "Hóa đơn và công nợ";
        mnuKho.Text = "Kho";
        mnuChamCong.Text = "Chấm công";

        mnuDanhMuc.Text = "Danh mục";
        mnuKhachHang.Text = "Khách hàng";
        mnuNhaCungCap.Text = "Nhà cung cấp";
        mnuLoaiHang.Text = "Loại hàng";
        mnuHangHoa.Text = "Hàng hóa";
        mnuNhanVien.Text = "Nhân viên";
        mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuKhachHang, mnuNhaCungCap, mnuLoaiHang, mnuHangHoa, mnuNhanVien });

        mnuTaiKhoan.Text = "Tài khoản";
        mnuDoiMK.Text = "Đổi mật khẩu";
        mnuQuanLyTK.Text = "Quản lý tài khoản";
        mnuDangXuat.Text = "Đăng xuất";
        mnuThoat.Text = "Thoát";
        mnuTaiKhoan.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMK, mnuQuanLyTK, mnuDangXuat, mnuThoat });

        mnuTroGiup.Text = "Trợ giúp";
        mnuHuongDan.Text = "Hướng dẫn sử dụng";
        mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDan });

        menu.Items.AddRange(new ToolStripItem[] { mnuBan, mnuNhapHang, mnuHoaDon, mnuKho, mnuChamCong, mnuDanhMuc, mnuTaiKhoan, mnuTroGiup });
        menu.Name = "menu";

        // Thanh trạng thái: người dùng bên trái, đồng hồ bên phải
        lblUser.Name = "lblUser";
        lblTime.Alignment = ToolStripItemAlignment.Right;
        lblTime.Name = "lblTime";
        status.Items.AddRange(new ToolStripItem[] { lblUser, lblTime });
        status.Name = "status";

        timer.Interval = 1000;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 700);
        Controls.Add(status);
        Controls.Add(menu);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        IsMdiContainer = true;
        MainMenuStrip = menu;
        Name = "FrmMain";
        Text = "Phần mềm quản lý vật liệu xây dựng";
        WindowState = FormWindowState.Maximized;
        ResumeLayout(false);
        PerformLayout();
    }
}
