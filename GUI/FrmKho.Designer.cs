using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmKho
{
    private System.ComponentModel.IContainer components = null;

    private CheckBox chkSapHet;
    private Button btnExcel;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colMaHH;
    private DataGridViewTextBoxColumn colTenHH;
    private DataGridViewTextBoxColumn colTenLoai;
    private DataGridViewTextBoxColumn colDonViTinh;
    private DataGridViewTextBoxColumn colGiaBan;
    private DataGridViewTextBoxColumn colSoLuongTon;
    private DataGridViewTextBoxColumn colMucCanhBao;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        chkSapHet = new CheckBox();
        btnExcel = new Button();
        dgv = new DataGridView();
        colMaHH = new DataGridViewTextBoxColumn();
        colTenHH = new DataGridViewTextBoxColumn();
        colTenLoai = new DataGridViewTextBoxColumn();
        colDonViTinh = new DataGridViewTextBoxColumn();
        colGiaBan = new DataGridViewTextBoxColumn();
        colSoLuongTon = new DataGridViewTextBoxColumn();
        colMucCanhBao = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        SuspendLayout();

        // Thanh công cụ
        chkSapHet.AutoSize = true;
        chkSapHet.Location = new Point(15, 15);
        chkSapHet.Text = "Chỉ hiện hàng sắp hết";
        chkSapHet.UseVisualStyleBackColor = true;

        btnExcel.Location = new Point(220, 10);
        btnExcel.Size = new Size(90, 28);
        btnExcel.Text = "Xuất Excel";
        btnExcel.UseVisualStyleBackColor = true;

        // Các cột của bảng tồn kho (Name trùng tên trường để code tra cột theo tên)
        colMaHH.DataPropertyName = "MaHH";
        colMaHH.HeaderText = "Mã hàng";
        colMaHH.Name = "MaHH";
        colMaHH.ReadOnly = true;

        colTenHH.DataPropertyName = "TenHH";
        colTenHH.HeaderText = "Tên hàng";
        colTenHH.Name = "TenHH";
        colTenHH.ReadOnly = true;

        colTenLoai.DataPropertyName = "TenLoai";
        colTenLoai.HeaderText = "Loại";
        colTenLoai.Name = "TenLoai";
        colTenLoai.ReadOnly = true;

        colDonViTinh.DataPropertyName = "DonViTinh";
        colDonViTinh.HeaderText = "Đơn vị";
        colDonViTinh.Name = "DonViTinh";
        colDonViTinh.ReadOnly = true;

        colGiaBan.DataPropertyName = "GiaBan";
        colGiaBan.HeaderText = "Giá bán";
        colGiaBan.Name = "GiaBan";
        colGiaBan.ReadOnly = true;
        colGiaBan.DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight };

        colSoLuongTon.DataPropertyName = "SoLuongTon";
        colSoLuongTon.HeaderText = "Tồn kho";
        colSoLuongTon.Name = "SoLuongTon";
        colSoLuongTon.ReadOnly = true;
        colSoLuongTon.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };

        colMucCanhBao.DataPropertyName = "MucCanhBao";
        colMucCanhBao.HeaderText = "Mức cảnh báo";
        colMucCanhBao.Name = "MucCanhBao";
        colMucCanhBao.ReadOnly = true;
        colMucCanhBao.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaHH, colTenHH, colTenLoai, colDonViTinh, colGiaBan, colSoLuongTon, colMucCanhBao });
        dgv.Location = new Point(10, 45);
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(880, 470);

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 530);
        Controls.AddRange(new Control[] { chkSapHet, btnExcel, dgv });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmKho";
        Text = "Kho";

        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
