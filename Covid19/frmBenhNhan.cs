using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Covid19.DAL;
using Covid19.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19
{
    public partial class frmBenhNhan : Form
    {
        private List<BenhNhan> _dsBenhNhan = new();
        private bool _isLoading;

        public frmBenhNhan()
        {
            InitializeComponent();
            Load += FrmBenhNhan_Load;
            dgvBenhNhan.SelectionChanged += DgvBenhNhan_SelectionChanged;
            btnCapNhat.Click += BtnCapNhat_Click;
            btnThoat.Click += BtnThoat_Click;
            mnuThoat.Click += BtnThoat_Click;
            mnuThongKe.Click += MnuThongKe_Click;
            mnuBieuDo.Click += MnuBieuDo_Click;
        }

        private void FrmBenhNhan_Load(object? sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadGrid();
        }

        private void LoadComboBoxes(string? selectedMaBN = null)
        {
            _isLoading = true;
            try
            {
                using var db = new Covid19Context();

                var tinhTrangs = db.TinhTrangs
                    .AsNoTracking()
                    .OrderBy(t => t.MaTT)
                    .ToList();
                cboTinhTrang.DataSource = tinhTrangs;
                cboTinhTrang.DisplayMember = nameof(TinhTrang.TenTT);
                cboTinhTrang.ValueMember = nameof(TinhTrang.MaTT);

                var nguonLay = db.BenhNhans
                    .AsNoTracking()
                    .OrderBy(b => b.MaBN)
                    .Select(b => new NguonLayItem
                    {
                        MaBN = b.MaBN,
                        Display = b.MaBN + " - " + b.TenBN
                    })
                    .ToList();
                nguonLay.Insert(0, new NguonLayItem { MaBN = "", Display = "" });

                cboLayNhiemTu.DataSource = nguonLay;
                cboLayNhiemTu.DisplayMember = nameof(NguonLayItem.Display);
                cboLayNhiemTu.ValueMember = nameof(NguonLayItem.MaBN);

                if (selectedMaBN != null)
                {
                    cboLayNhiemTu.SelectedValue = selectedMaBN;
                }
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void LoadGrid(string? maBNCanChon = null)
        {
            using var db = new Covid19Context();
            _dsBenhNhan = db.BenhNhans
                .AsNoTracking()
                .Include(b => b.TinhTrang)
                .OrderBy(b => b.MaBN)
                .ToList();

            var map = BuildParentMap(_dsBenhNhan);

            dgvBenhNhan.Rows.Clear();
            int rowIndexToSelect = 0;

            for (int i = 0; i < _dsBenhNhan.Count; i++)
            {
                var bn = _dsBenhNhan[i];
                string fLevel = TinhCapF(bn.MaBN, map);
                dgvBenhNhan.Rows.Add(
                    bn.MaBN,
                    bn.TenBN,
                    bn.TinhTrang?.TenTT ?? "",
                    fLevel
                );

                if (!string.IsNullOrEmpty(maBNCanChon) &&
                    string.Equals(bn.MaBN, maBNCanChon, StringComparison.OrdinalIgnoreCase))
                {
                    rowIndexToSelect = i;
                }
            }

            if (dgvBenhNhan.Rows.Count > 0)
            {
                dgvBenhNhan.ClearSelection();
                dgvBenhNhan.Rows[rowIndexToSelect].Selected = true;
                dgvBenhNhan.CurrentCell = dgvBenhNhan.Rows[rowIndexToSelect].Cells[0];
                HienThiChiTiet(_dsBenhNhan[rowIndexToSelect]);
            }
        }

        private static Dictionary<string, string?> BuildParentMap(IEnumerable<BenhNhan> ds)
        {
            var map = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var b in ds)
            {
                map[b.MaBN] = b.BNTXG;
            }
            return map;
        }

        private static string TinhCapF(string maBN, Dictionary<string, string?> map)
        {
            int cap = 0;
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string? cur = maBN;

            while (!string.IsNullOrEmpty(cur) && visited.Add(cur))
            {
                if (!map.TryGetValue(cur, out string? parent) || string.IsNullOrWhiteSpace(parent))
                    break;
                cap++;
                cur = parent;
            }

            return "F" + cap;
        }

        private void DgvBenhNhan_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvBenhNhan.CurrentRow == null) return;
            int idx = dgvBenhNhan.CurrentRow.Index;
            if (idx >= 0 && idx < _dsBenhNhan.Count)
            {
                HienThiChiTiet(_dsBenhNhan[idx]);
            }
        }

        private void HienThiChiTiet(BenhNhan bn)
        {
            _isLoading = true;
            try
            {
                txtMaBN.Text = bn.MaBN;
                txtTenBN.Text = bn.TenBN;
                cboTinhTrang.SelectedValue = bn.MaTT;
                txtGhiChu.Text = (bn.GhiChu ?? "").Replace("\n", Environment.NewLine);
                cboLayNhiemTu.SelectedValue = bn.BNTXG ?? "";
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void BtnCapNhat_Click(object? sender, EventArgs e)
        {
            string maBN = txtMaBN.Text.Trim().ToUpper();
            string tenBN = txtTenBN.Text.Trim();
            string ghiChu = txtGhiChu.Text.Replace(Environment.NewLine, "\n");
            string? bntxg = cboLayNhiemTu.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(bntxg))
                bntxg = null;

            if (string.IsNullOrEmpty(maBN))
            {
                MessageBox.Show("Vui lòng nhập Mã BN.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaBN.Focus();
                return;
            }

            if (maBN.Length != 6)
            {
                MessageBox.Show("Mã BN phải gồm đúng 6 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaBN.Focus();
                return;
            }

            if (string.IsNullOrEmpty(tenBN))
            {
                MessageBox.Show("Vui lòng nhập Tên BN.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBN.Focus();
                return;
            }

            if (cboTinhTrang.SelectedValue == null || !int.TryParse(cboTinhTrang.SelectedValue.ToString(), out int maTT))
            {
                MessageBox.Show("Vui lòng chọn Tình Trạng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(bntxg) && string.Equals(maBN, bntxg, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bệnh nhân không thể lây nhiễm từ chính mình.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new Covid19Context();

                if (!string.IsNullOrEmpty(bntxg) && TaoChuTrinhLayNhiem(db, maBN, bntxg))
                {
                    MessageBox.Show("Chuỗi lây nhiễm không hợp lệ (bị vòng lặp).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existing = db.BenhNhans.FirstOrDefault(b => b.MaBN == maBN);
                bool isNew = existing == null;

                if (existing == null)
                {
                    db.BenhNhans.Add(new BenhNhan
                    {
                        MaBN = maBN,
                        TenBN = tenBN,
                        MaTT = maTT,
                        GhiChu = ghiChu,
                        BNTXG = bntxg
                    });
                }
                else
                {
                    existing.TenBN = tenBN;
                    existing.MaTT = maTT;
                    existing.GhiChu = ghiChu;
                    existing.BNTXG = bntxg;
                }

                db.SaveChanges();

                LoadComboBoxes();
                LoadGrid(maBN);

                MessageBox.Show(
                    isNew ? "Thêm bệnh nhân mới thành công!" : "Cập nhật thông tin bệnh nhân thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool TaoChuTrinhLayNhiem(Covid19Context db, string maBN, string bntxg)
        {
            var ds = db.BenhNhans.AsNoTracking().ToList();
            var map = BuildParentMap(ds);
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { maBN };
            string? cur = bntxg;

            while (!string.IsNullOrEmpty(cur))
            {
                if (!visited.Add(cur))
                    return true;
                if (!map.TryGetValue(cur, out cur))
                    break;
            }

            return false;
        }

        private void BtnThoat_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void MnuThongKe_Click(object? sender, EventArgs e)
        {
            using var f = new frmThongKe();
            f.ShowDialog(this);
        }

        private void MnuBieuDo_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Chức năng biểu đồ thống kê đang được hoàn thiện.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private sealed class NguonLayItem
        {
            public string MaBN { get; set; } = "";
            public string Display { get; set; } = "";
        }
    }
}