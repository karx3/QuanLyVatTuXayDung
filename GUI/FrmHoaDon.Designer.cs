using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmHoaDon
{
    private System.ComponentModel.IContainer components = null;

    private TabControl tabs;
    private TabPage tabHD;
    private TabPage tabNo;
    private Label lblTu;
    private DateTimePicker dtpTu;
    private Label lblDen;
    private DateTimePicker dtpDen;
    private Label lblTT;
    private ComboBox cmbTrangThai;
    private Button btnLoc;
    private Button btnThu;
    private Button btnExcel;
    private DataGridView dgvHD;
    private Label lblCT;
    private DataGridView dgvCT;
    private DataGridView dgvNo;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tabs = new TabControl();
        tabHD = new TabPage();
        tabNo = new TabPage();
        lblTu = new Label();
        dtpTu = new DateTimePicker();
        lblDen = new Label();
        dtpDen = new DateTimePicker();
        lblTT = new Label();
        cmbTrangThai = new ComboBox();
        btnLoc = new Button();
        btnThu = new Button();
        btnExcel = new Button();
        dgvHD = new DataGridView();
        lblCT = new Label();
        dgvCT = new DataGridView();
        dgvNo = new DataGridView();
        SuspendLayout();

        // Tab Hóa đơn: bộ lọc
        lblTu.AutoSize = true;
        lblTu.Location = new Point(10, 16);
        lblTu.Text = "Từ ngày:";

        dtpTu.Location = new Point(60, 12);
        dtpTu.Size = new Size(120, 23);

        lblDen.AutoSize = true;
        lblDen.Location = new Point(190, 16);
        lblDen.Text = "Đến ngày:";

        dtpDen.Location = new Point(250, 12);
        dtpDen.Size = new Size(120, 23);

        lblTT.AutoSize = true;
        lblTT.Location = new Point(390, 16);
        lblTT.Text = "Trạng thái:";

        cmbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrangThai.Location = new Point(450, 12);
        cmbTrangThai.Size = new Size(180, 23);

        btnLoc.Location = new Point(650, 10);
        btnLoc.Size = new Size(70, 28);
        btnLoc.Text = "Lọc";
        btnLoc.UseVisualStyleBackColor = true;

        btnThu.BackColor = Color.FromArgb(219, 234, 254);
        btnThu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnThu.Location = new Point(730, 10);
        btnThu.Size = new Size(80, 28);
        btnThu.Text = "Thu tiền";
        btnThu.UseVisualStyleBackColor = false;

        btnExcel.Location = new Point(820, 10);
        btnExcel.Size = new Size(80, 28);
        btnExcel.Text = "Xuất Excel";
        btnExcel.UseVisualStyleBackColor = true;

        // Bảng hóa đơn
        dgvHD.AllowUserToAddRows = false;
        dgvHD.AllowUserToDeleteRows = false;
        dgvHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHD.BackgroundColor = Color.White;
        dgvHD.Location = new Point(10, 45);
        dgvHD.MultiSelect = false;
        dgvHD.ReadOnly = true;
        dgvHD.RowHeadersVisible = false;
        dgvHD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHD.Size = new Size(880, 220);

        lblCT.AutoSize = true;
        lblCT.Location = new Point(10, 270);
        lblCT.Text = "Chi tiết hóa đơn đang chọn:";

        // Bảng chi tiết hóa đơn
        dgvCT.AllowUserToAddRows = false;
        dgvCT.AllowUserToDeleteRows = false;
        dgvCT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCT.BackgroundColor = Color.White;
        dgvCT.Location = new Point(10, 290);
        dgvCT.MultiSelect = false;
        dgvCT.ReadOnly = true;
        dgvCT.RowHeadersVisible = false;
        dgvCT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCT.Size = new Size(880, 180);

        // Tab Công nợ
        dgvNo.AllowUserToAddRows = false;
        dgvNo.AllowUserToDeleteRows = false;
        dgvNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvNo.BackgroundColor = Color.White;
        dgvNo.Location = new Point(10, 10);
        dgvNo.MultiSelect = false;
        dgvNo.ReadOnly = true;
        dgvNo.RowHeadersVisible = false;
        dgvNo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvNo.Size = new Size(880, 470);

        tabHD.Controls.AddRange(new Control[] {
            lblTu, dtpTu, lblDen, dtpDen, lblTT, cmbTrangThai, btnLoc, btnThu, btnExcel,
            dgvHD, lblCT, dgvCT });
        tabHD.Text = "Hóa đơn";
        tabHD.UseVisualStyleBackColor = true;

        tabNo.Controls.Add(dgvNo);
        tabNo.Text = "Công nợ";
        tabNo.UseVisualStyleBackColor = true;

        tabs.Location = new Point(10, 10);
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(915, 530);
        tabs.TabPages.AddRange(new TabPage[] { tabHD, tabNo });

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 560);
        Controls.Add(tabs);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmHoaDon";
        Text = "Hóa đơn và công nợ";
        ResumeLayout(false);
        PerformLayout();
    }
}
