using System.Drawing;
using System.Windows.Forms;

namespace QLVLXD.GUI;

partial class FrmChamCong
{
    private System.ComponentModel.IContainer components = null;

    private Label lblNV;
    private ComboBox cmbNV;
    private Button btnChamCong;
    private Button btnExcel;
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
        btnChamCong = new Button();
        btnExcel = new Button();
        dgv = new DataGridView();
        SuspendLayout();

        lblNV.AutoSize = true;
        lblNV.Location = new Point(15, 18);
        lblNV.Text = "Nhân viên:";

        cmbNV.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbNV.Location = new Point(110, 15);
        cmbNV.Size = new Size(260, 23);

        btnChamCong.BackColor = Color.FromArgb(219, 234, 254);
        btnChamCong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnChamCong.Location = new Point(390, 12);
        btnChamCong.Size = new Size(120, 30);
        btnChamCong.Text = "Chấm công";
        btnChamCong.UseVisualStyleBackColor = false;

        btnExcel.Location = new Point(530, 13);
        btnExcel.Size = new Size(100, 28);
        btnExcel.Text = "Xuất Excel";
        btnExcel.UseVisualStyleBackColor = true;

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.Location = new Point(15, 55);
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(900, 430);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(930, 500);
        Controls.AddRange(new Control[] { lblNV, cmbNV, btnChamCong, btnExcel, dgv });
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "FrmChamCong";
        Text = "Chấm công";
        ResumeLayout(false);
        PerformLayout();
    }
}
