namespace Covid19
{
    partial class frmBenhNhan
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuBieuDo;
        private ToolStripMenuItem mnuThoat;
        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaBN;
        private TextBox txtMaBN;
        private Label lblTenBN;
        private TextBox txtTenBN;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblLayNhiemTu;
        private ComboBox cboLayNhiemTu;
        private Button btnCapNhat;
        private Button btnThoat;
        private DataGridView dgvBenhNhan;
        private DataGridViewTextBoxColumn colMaBN;
        private DataGridViewTextBoxColumn colTenBN;
        private DataGridViewTextBoxColumn colTinhTrang;
        private DataGridViewTextBoxColumn colF;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBenhNhan));
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuBieuDo = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaBN = new Label();
            txtMaBN = new TextBox();
            lblTenBN = new Label();
            txtTenBN = new TextBox();
            lblTinhTrang = new Label();
            cboTinhTrang = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            lblLayNhiemTu = new Label();
            cboLayNhiemTu = new ComboBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();
            colMaBN = new DataGridViewTextBoxColumn();
            colTenBN = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            colF = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1086, 30);
            menuStrip1.TabIndex = 0;
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuBieuDo, mnuThoat });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(93, 24);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;
            mnuThongKe.Size = new Size(255, 26);
            mnuThongKe.Text = "Thống Kê";
            // 
            // mnuBieuDo
            // 
            mnuBieuDo.Name = "mnuBieuDo";
            mnuBieuDo.ShortcutKeys = Keys.Control | Keys.T;
            mnuBieuDo.Size = new Size(255, 26);
            mnuBieuDo.Text = "Biểu đồ thống kê";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(255, 26);
            mnuThoat.Text = "Thoát";
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 16F);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(0, 30);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1086, 64);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thông Tin Ca Bệnh  COVID-19 tại Việt Nam";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaBN);
            grpThongTin.Controls.Add(txtMaBN);
            grpThongTin.Controls.Add(lblTenBN);
            grpThongTin.Controls.Add(txtTenBN);
            grpThongTin.Controls.Add(lblTinhTrang);
            grpThongTin.Controls.Add(cboTinhTrang);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(txtGhiChu);
            grpThongTin.Controls.Add(lblLayNhiemTu);
            grpThongTin.Controls.Add(cboLayNhiemTu);
            grpThongTin.Controls.Add(btnCapNhat);
            grpThongTin.Controls.Add(btnThoat);
            grpThongTin.Location = new Point(14, 109);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(389, 580);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin bệnh nhân";
            // 
            // lblMaBN
            // 
            lblMaBN.AutoSize = true;
            lblMaBN.Location = new Point(16, 45);
            lblMaBN.Name = "lblMaBN";
            lblMaBN.Size = new Size(54, 20);
            lblMaBN.TabIndex = 0;
            lblMaBN.Text = "Mã BN";
            // 
            // txtMaBN
            // 
            txtMaBN.Location = new Point(117, 41);
            txtMaBN.Margin = new Padding(3, 4, 3, 4);
            txtMaBN.MaxLength = 6;
            txtMaBN.Name = "txtMaBN";
            txtMaBN.Size = new Size(119, 27);
            txtMaBN.TabIndex = 0;
            // 
            // lblTenBN
            // 
            lblTenBN.AutoSize = true;
            lblTenBN.Location = new Point(16, 97);
            lblTenBN.Name = "lblTenBN";
            lblTenBN.Size = new Size(56, 20);
            lblTenBN.TabIndex = 1;
            lblTenBN.Text = "Tên BN";
            // 
            // txtTenBN
            // 
            txtTenBN.Location = new Point(117, 93);
            txtTenBN.Margin = new Padding(3, 4, 3, 4);
            txtTenBN.MaxLength = 150;
            txtTenBN.Name = "txtTenBN";
            txtTenBN.Size = new Size(249, 27);
            txtTenBN.TabIndex = 1;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(16, 149);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(78, 20);
            lblTinhTrang.TabIndex = 2;
            lblTinhTrang.Text = "Tình Trạng";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(117, 145);
            cboTinhTrang.Margin = new Padding(3, 4, 3, 4);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(249, 28);
            cboTinhTrang.TabIndex = 2;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(16, 201);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(60, 20);
            lblGhiChu.TabIndex = 3;
            lblGhiChu.Text = "Ghi Chú";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(117, 197);
            txtGhiChu.Margin = new Padding(3, 4, 3, 4);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(249, 245);
            txtGhiChu.TabIndex = 3;
            // 
            // lblLayNhiemTu
            // 
            lblLayNhiemTu.AutoSize = true;
            lblLayNhiemTu.Location = new Point(16, 471);
            lblLayNhiemTu.Name = "lblLayNhiemTu";
            lblLayNhiemTu.Size = new Size(100, 20);
            lblLayNhiemTu.TabIndex = 4;
            lblLayNhiemTu.Text = "Lây Nhiễm Từ";
            // 
            // cboLayNhiemTu
            // 
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiemTu.FormattingEnabled = true;
            cboLayNhiemTu.Location = new Point(117, 467);
            cboLayNhiemTu.Margin = new Padding(3, 4, 3, 4);
            cboLayNhiemTu.Name = "cboLayNhiemTu";
            cboLayNhiemTu.Size = new Size(249, 28);
            cboLayNhiemTu.TabIndex = 4;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(117, 523);
            btnCapNhat.Margin = new Padding(3, 4, 3, 4);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 40);
            btnCapNhat.TabIndex = 5;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(219, 523);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(87, 40);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // dgvBenhNhan
            // 
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AllowUserToDeleteRows = false;
            dgvBenhNhan.AllowUserToResizeRows = false;
            dgvBenhNhan.BackgroundColor = SystemColors.AppWorkspace;
            dgvBenhNhan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvBenhNhan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvBenhNhan.ColumnHeadersHeight = 26;
            dgvBenhNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBenhNhan.Columns.AddRange(new DataGridViewColumn[] { colMaBN, colTenBN, colTinhTrang, colF });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvBenhNhan.DefaultCellStyle = dataGridViewCellStyle4;
            dgvBenhNhan.EnableHeadersVisualStyles = false;
            dgvBenhNhan.GridColor = Color.Silver;
            dgvBenhNhan.Location = new Point(414, 109);
            dgvBenhNhan.Margin = new Padding(3, 4, 3, 4);
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.RowHeadersWidth = 35;
            dgvBenhNhan.RowTemplate.Height = 24;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.Size = new Size(660, 580);
            dgvBenhNhan.TabIndex = 3;
            // 
            // colMaBN
            // 
            colMaBN.HeaderText = "Mã BN";
            colMaBN.MinimumWidth = 6;
            colMaBN.Name = "colMaBN";
            colMaBN.ReadOnly = true;
            colMaBN.Width = 95;
            // 
            // colTenBN
            // 
            colTenBN.HeaderText = "Tên BN";
            colTenBN.MinimumWidth = 6;
            colTenBN.Name = "colTenBN";
            colTenBN.ReadOnly = true;
            colTenBN.Width = 175;
            // 
            // colTinhTrang
            // 
            colTinhTrang.HeaderText = "Tình Trạng";
            colTinhTrang.MinimumWidth = 6;
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            colTinhTrang.Width = 155;
            // 
            // colF
            // 
            colF.HeaderText = "F";
            colF.MinimumWidth = 6;
            colF.Name = "colF";
            colF.ReadOnly = true;
            colF.Width = 110;
            // 
            // frmBenhNhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 707);
            Controls.Add(dgvBenhNhan);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmBenhNhan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thông tin bệnh nhân";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}