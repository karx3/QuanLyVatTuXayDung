using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmNhapHang
{
    private System.ComponentModel.IContainer components = null;

    private Label lblNCC;
    private ComboBox cmbNCC;
    private Label lblHH;
    private ComboBox cmbHH;
    private Label lblSL;
    private NumericUpDown numSL;
    private Label lblGia;
    private NumericUpDown numGia;
    private Button btnThem;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colMaHH;
    private DataGridViewTextBoxColumn colTenHH;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colThanhTien;
    private Button btnXoa;
    private Button btnExcel;
    private Label lblTong;
    private Button btnLuu;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblNCC = new Label();
        cmbNCC = new ComboBox();
        lblHH = new Label();
        cmbHH = new ComboBox();
        lblSL = new Label();
        numSL = new NumericUpDown();
        lblGia = new Label();
        numGia = new NumericUpDown();
        btnThem = new Button();
        dgv = new DataGridView();
        colMaHH = new DataGridViewTextBoxColumn();
        colTenHH = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        btnXoa = new Button();
        btnExcel = new Button();
        lblTong = new Label();
        btnLuu = new Button();
        SuspendLayout();

        lblNCC.AutoSize = true;
        lblNCC.Location = new Point(15, 18);
        lblNCC.Text = "Nhà cung cấp:";

        cmbNCC.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbNCC.Location = new Point(110, 15);
        cmbNCC.Size = new Size(260, 23);

        lblHH.AutoSize = true;
        lblHH.Location = new Point(15, 53);
        lblHH.Text = "Hàng hóa:";

        cmbHH.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHH.Location = new Point(110, 50);
        cmbHH.Size = new Size(260, 23);

        lblSL.AutoSize = true;
        lblSL.Location = new Point(400, 53);
        lblSL.Text = "Số lượng:";

        numSL.Location = new Point(470, 50);
        numSL.Maximum = 100000;
        numSL.Minimum = 1;
        numSL.Size = new Size(80, 23);
        numSL.Value = 1;

        lblGia.AutoSize = true;
        lblGia.Location = new Point(580, 53);
        lblGia.Text = "Giá nhập:";

        numGia.Increment = 1000;
        numGia.Location = new Point(650, 50);
        numGia.Maximum = 1000000000000M;
        numGia.Size = new Size(120, 23);
        numGia.ThousandsSeparator = true;

        btnThem.Location = new Point(780, 48);
        btnThem.Size = new Size(130, 28);
        btnThem.Text = "Thêm vào phiếu";
        btnThem.UseVisualStyleBackColor = true;

        colMaHH.DataPropertyName = "MaHH";
        colMaHH.HeaderText = "Mã hàng";
        colMaHH.Name = "colMaHH";
        colMaHH.ReadOnly = true;

        colTenHH.DataPropertyName = "TenHH";
        colTenHH.HeaderText = "Tên hàng";
        colTenHH.Name = "colTenHH";
        colTenHH.ReadOnly = true;

        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.Name = "colSoLuong";
        colSoLuong.ReadOnly = true;
        colSoLuong.DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight };

        colDonGia.DataPropertyName = "DonGia";
        colDonGia.HeaderText = "Giá nhập";
        colDonGia.Name = "colDonGia";
        colDonGia.ReadOnly = true;
        colDonGia.DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight };

        colThanhTien.DataPropertyName = "ThanhTien";
        colThanhTien.HeaderText = "Thành tiền";
        colThanhTien.Name = "colThanhTien";
        colThanhTien.ReadOnly = true;
        colThanhTien.DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight };

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaHH, colTenHH, colSoLuong, colDonGia, colThanhTien });
        dgv.Location = new Point(15, 90);
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(900, 320);

        btnXoa.Location = new Point(15, 425);
        btnXoa.Size = new Size(100, 30);
        btnXoa.Text = "Xóa dòng";
        btnXoa.UseVisualStyleBackColor = true;

        btnExcel.Location = new Point(125, 425);
        btnExcel.Size = new Size(100, 30);
        btnExcel.Text = "Xuất Excel";
        btnExcel.UseVisualStyleBackColor = true;

        lblTong.AutoSize = true;
        lblTong.Location = new Point(480, 432);
        lblTong.Text = "Tổng tiền nhập: 0 đ";

        btnLuu.BackColor = Color.FromArgb(219, 234, 254);
        btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnLuu.Location = new Point(730, 422);
        btnLuu.Size = new Size(180, 32);
        btnLuu.Text = "Lưu phiếu nhập";
        btnLuu.UseVisualStyleBackColor = false;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(930, 470);
        Controls.AddRange(new Control[] {
            lblNCC, cmbNCC, lblHH, cmbHH, lblSL, numSL, lblGia, numGia, btnThem,
            dgv, btnXoa, btnExcel, lblTong, btnLuu });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmNhapHang";
        Text = "Nhập hàng";
        ResumeLayout(false);
        PerformLayout();
    }
}
