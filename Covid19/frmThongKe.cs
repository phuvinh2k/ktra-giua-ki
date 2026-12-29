using System;
using System.Linq;
using System.Windows.Forms;
using Covid19.DAL;
using Microsoft.EntityFrameworkCore;

namespace Covid19
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
            Load += FrmThongKe_Load;
            btnTimKiem.Click += BtnTimKiem_Click;
        }

        private void FrmThongKe_Load(object? sender, EventArgs e)
        {
            using var db = new Covid19Context();
            var dsTinhTrang = db.TinhTrangs
                .AsNoTracking()
                .OrderBy(t => t.MaTT)
                .ToList();

            cboTinhTrang.DataSource = dsTinhTrang;
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";

            if (cboTinhTrang.Items.Count > 0)
            {
                cboTinhTrang.SelectedIndex = 0;
                LoadThongKe();
            }
        }

        private void BtnTimKiem_Click(object? sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            if (cboTinhTrang.SelectedValue == null ||
                !int.TryParse(cboTinhTrang.SelectedValue.ToString(), out int maTT))
                return;

            using var db = new Covid19Context();
            var data = db.BenhNhans
                .AsNoTracking()
                .Where(b => b.MaTT == maTT)
                .OrderBy(b => b.MaBN)
                .Select(b => new
                {
                    b.MaBN,
                    b.TenBN,
                    GhiChu = (b.GhiChu ?? string.Empty).Replace("\n", Environment.NewLine)
                })
                .ToList();

            dgvThongKe.Rows.Clear();
            foreach (var item in data)
            {
                dgvThongKe.Rows.Add(item.MaBN, item.TenBN, item.GhiChu);
            }

            Text = $"Thống kê - Tình trạng: {cboTinhTrang.Text} ({data.Count} ca)";
        }
    }
}