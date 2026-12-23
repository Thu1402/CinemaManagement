using System;
using System.Windows.Forms;
using Cinema.BLL;
using Cinema.DTO;

namespace CinemaManagement
{
    public partial class frmPhim: Form
    {
        private readonly PhimBLL _phimBLL = new PhimBLL();

        public frmPhim()
        {
            InitializeComponent();
        }

        private void frmPhim_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            TaiDanhSach();
        }

        private void KhoiTaoComboBox()
        {
            string[] theLoais = { "Hành động", "Tình cảm", "Hài", "Kinh dị", "Hoạt hình", "Tâm lý, gia đình", "Khoa học viễn tưởng" };
            cboTheLoai.Items.AddRange(theLoais);

            cboLocTheLoai.Items.Add("Tất cả");
            cboLocTheLoai.Items.AddRange(theLoais);
            cboLocTheLoai.SelectedIndex = 0;

            cboDoTuoi.Items.AddRange(new object[] { "P", "K", "T13", "T16", "T18" });
            cboTrangThai.Items.AddRange(new object[] { "Đang chiếu", "Sắp chiếu", "Ngừng chiếu" });
            cboTrangThai.SelectedIndex = 0;
        }

        private void TaiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string theLoai = cboLocTheLoai.SelectedIndex <= 0 ? "" : cboLocTheLoai.Text;

            dgvPhim.DataSource = null;
            dgvPhim.DataSource = _phimBLL.LayTatCa(tuKhoa, theLoai);
        }

        private PhimDTO LayDuLieuTuForm()
        {
            return new PhimDTO
            {
                MaPhim = int.TryParse(txtMaPhim.Text, out int ma) ? ma : 0,
                TenPhim = txtTenPhim.Text.Trim(),
                TheLoai = cboTheLoai.Text.Trim(),
                ThoiLuong = (int)numThoiLuong.Value,
                NgayKhoiChieu = dtpKhoiChieu.Checked ? dtpKhoiChieu.Value.Date : (DateTime?)null,
                NgayKetThuc = dtpKetThuc.Checked ? dtpKetThuc.Value.Date : (DateTime?)null,
                DoTuoi = cboDoTuoi.Text.Trim(),
                DaoDien = txtDaoDien.Text.Trim(),
                MoTa = txtMoTa.Text.Trim(),
                TrangThai = cboTrangThai.Text
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (_phimBLL.Them(LayDuLieuTuForm(), out string msg))
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_phimBLL.Sua(LayDuLieuTuForm(), out string msg))
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
            }
            else
            {
                MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaPhim.Text, out int maPhim)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa phim này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_phimBLL.Xoa(maPhim, out string msg))
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e) => TaiDanhSach();
        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoiForm();

        private void dgvPhim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var p = dgvPhim.Rows[e.RowIndex].DataBoundItem as PhimDTO;
            if (p == null) return;

            txtMaPhim.Text = p.MaPhim.ToString();
            txtTenPhim.Text = p.TenPhim;
            cboTheLoai.Text = p.TheLoai;
            numThoiLuong.Value = p.ThoiLuong > 0 ? p.ThoiLuong : 1;
            dtpKhoiChieu.Checked = p.NgayKhoiChieu.HasValue;
            if (p.NgayKhoiChieu.HasValue) dtpKhoiChieu.Value = p.NgayKhoiChieu.Value;
            dtpKetThuc.Checked = p.NgayKetThuc.HasValue;
            if (p.NgayKetThuc.HasValue) dtpKetThuc.Value = p.NgayKetThuc.Value;
            cboDoTuoi.Text = p.DoTuoi;
            txtDaoDien.Text = p.DaoDien;
            txtMoTa.Text = p.MoTa;
            cboTrangThai.Text = p.TrangThai;
        }

        private void LamMoiForm()
        {
            txtMaPhim.Clear();
            txtTenPhim.Clear();
            cboTheLoai.Text = "";
            numThoiLuong.Value = 90;
            dtpKhoiChieu.Checked = false;
            dtpKetThuc.Checked = false;
            cboDoTuoi.SelectedIndex = -1;
            txtDaoDien.Clear();
            txtMoTa.Clear();
            cboTrangThai.SelectedIndex = 0;
        }
    }
}