using System.Drawing;
using System.Windows.Forms;

namespace Covid19
{
    partial class frmThongKe
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpFilter;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Button btnTimKiem;
        private DataGridView dgvThongKe;
        private DataGridViewTextBoxColumn colMaBN;
        private DataGridViewTextBoxColumn colTenBN;
        private DataGridViewTextBoxColumn colGhiChu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpFilter = new GroupBox();
            lblTinhTrang = new Label();
            cboTinhTrang = new ComboBox();
            btnTimKiem = new Button();
            dgvThongKe = new DataGridView();
            colMaBN = new DataGridViewTextBoxColumn();
            colTenBN = new DataGridViewTextBoxColumn();
            colGhiChu = new DataGridViewTextBoxColumn();

            grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();

            // grpFilter
            grpFilter.Controls.Add(lblTinhTrang);
            grpFilter.Controls.Add(cboTinhTrang);
            grpFilter.Controls.Add(btnTimKiem);
            grpFilter.Location = new Point(195, 10);
            grpFilter.Name = "grpFilter";
            grpFilter.Size = new Size(390, 92);
            grpFilter.TabIndex = 0;
            grpFilter.TabStop = false;
            grpFilter.Text = "Thống kê theo tình trạng";

            // lblTinhTrang
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(45, 30);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(64, 15);
            lblTinhTrang.Text = "Tình Trạng";

            // cboTinhTrang
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(125, 27);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(215, 23);
            cboTinhTrang.TabIndex = 0;

            // btnTimKiem
            btnTimKiem.Location = new Point(155, 58);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(85, 26);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;

            // dgvThongKe
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            dgvThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThongKe.Columns.AddRange(colMaBN, colTenBN, colGhiChu);
            dgvThongKe.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvThongKe.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvThongKe.Location = new Point(12, 112);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.Size = new Size(760, 437);
            dgvThongKe.TabIndex = 1;

            // colMaBN
            colMaBN.FillWeight = 20F;
            colMaBN.HeaderText = "Mã BN";
            colMaBN.Name = "colMaBN";
            colMaBN.ReadOnly = true;

            // colTenBN
            colTenBN.FillWeight = 30F;
            colTenBN.HeaderText = "Tên BN";
            colTenBN.Name = "colTenBN";
            colTenBN.ReadOnly = true;

            // colGhiChu
            colGhiChu.FillWeight = 50F;
            colGhiChu.HeaderText = "Ghi Chú";
            colGhiChu.Name = "colGhiChu";
            colGhiChu.ReadOnly = true;

            // frmThongKe
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(dgvThongKe);
            Controls.Add(grpFilter);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";

            grpFilter.ResumeLayout(false);
            grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }
    }
}