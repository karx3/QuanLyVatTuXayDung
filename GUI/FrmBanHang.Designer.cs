using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmBanHang
{
    private System.ComponentModel.IContainer components = null;

    private Label lblKhachHang;
    private ComboBox cmbKH;
    private Label lblSoLuong;
    private NumericUpDown numSL;
    private Button btnThem;
    private Label lblHangHoa;
    private ComboBox cmbHH;
    private Label lblThongTin;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colMaHH;
    private DataGridViewTextBoxColumn colTenHH;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colThanhTien;
    private Button btnXoa;
    private Label lblTong;
    private Label lblTra;
    private NumericUpDown numTra;
    private Button btnLap;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblKhachHang = new Label();
        cmbKH = new ComboBox();
        lblSoLuong = new Label();
        numSL = new NumericUpDown();
        btnThem = new Button();
        lblHangHoa = new Label();
        cmbHH = new ComboBox();
        lblThongTin = new Label();
        dgv = new DataGridView();
        colMaHH = new DataGridViewTextBoxColumn();
        colTenHH = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        btnXoa = new Button();
        lblTong = new Label();
        lblTra = new Label();
        numTra = new NumericUpDown();
        btnLap = new Button();
        ((System.ComponentModel.ISupportInitialize)numSL).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTra).BeginInit();
        SuspendLayout();

        // Hàng 1: khách hàng, số lượng, nút thêm
        lblKhachHang.AutoSize = true;
        lblKhachHang.Location = new Point(15, 18);
        lblKhachHang.Text = "Khách hàng:";

        cmbKH.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKH.Location = new Point(110, 15);
        cmbKH.Size = new Size(260, 23);

        lblSoLuong.AutoSize = true;
        lblSoLuong.Location = new Point(400, 18);
        lblSoLuong.Text = "Số lượng:";

        numSL.Location = new Point(470, 15);
        numSL.Maximum = 100000;
        numSL.Minimum = 1;
        numSL.Size = new Size(80, 23);
        numSL.Value = 1;

        btnThem.Location = new Point(570, 13);
        btnThem.Size = new Size(150, 28);
        btnThem.Text = "Thêm vào hóa đơn";
        btnThem.UseVisualStyleBackColor = true;

        // Hàng 2: hàng hóa và thông tin đơn giá, tồn kho
        lblHangHoa.AutoSize = true;
        lblHangHoa.Location = new Point(15, 53);
        lblHangHoa.Text = "Hàng hóa:";

        cmbHH.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHH.Location = new Point(110, 50);
        cmbHH.Size = new Size(260, 23);

        lblThongTin.AutoSize = true;
        lblThongTin.ForeColor = Color.DimGray;
        lblThongTin.Location = new Point(400, 53);

        // Bảng giỏ hàng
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
        colDonGia.HeaderText = "Đơn giá";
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
        dgv.Size = new Size(930, 320);

        // Dưới bảng: xóa dòng, tổng tiền, khách trả, lập hóa đơn
        btnXoa.Location = new Point(15, 425);
        btnXoa.Size = new Size(100, 30);
        btnXoa.Text = "Xóa dòng";
        btnXoa.UseVisualStyleBackColor = true;

        lblTong.AutoSize = true;
        lblTong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblTong.Location = new Point(150, 432);
        lblTong.Text = "Tổng tiền: 0 đ";

        lblTra.AutoSize = true;
        lblTra.Location = new Point(470, 433);
        lblTra.Text = "Khách trả:";

        numTra.Increment = 1000;
        numTra.Location = new Point(550, 429);
        numTra.Maximum = 1000000000000M;
        numTra.Size = new Size(130, 23);
        numTra.ThousandsSeparator = true;

        btnLap.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        btnLap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        btnLap.Location = new Point(700, 422);
        btnLap.Size = new Size(245, 40);
        btnLap.Text = "Thanh toán và lập HĐ";
        btnLap.UseVisualStyleBackColor = false;

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(960, 480);
        Controls.AddRange(new Control[] {
            lblKhachHang, cmbKH, lblSoLuong, numSL, btnThem,
            lblHangHoa, cmbHH, lblThongTin, dgv,
            btnXoa, lblTong, lblTra, numTra, btnLap });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmBanHang";
        Text = "Bán hàng";

        ((System.ComponentModel.ISupportInitialize)numSL).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTra).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
