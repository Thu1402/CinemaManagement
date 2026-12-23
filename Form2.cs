using System;
using System.Windows.Forms;
using Cinema.BLL;
using Cinema.DTO;

namespace CinemaManagement
{
    public partial class frmLichChieu : Form
    {
        private readonly SuatChieuBLL _suatChieuBLL = new SuatChieuBLL();
        private readonly PhimBLL _phimBLL = new PhimBLL();

        public frmLichChieu()
        {
            InitializeComponent();
        }

        private void frmLichChieu_Load(object sender, EventArgs e)
        {
            cboPhim.DataSource = _phimBLL.LayTatCa();
            cboPhim.DisplayMember = "TenPhim";
            cboPhim.ValueMember = "MaPhim";

            cboPhong.DataSource = _suatChieuBLL.LayDanhSachPhong();
            cboPhong.DisplayMember = "TenHienThi";
            cboPhong.ValueMember = "MaPhong";

            cboDinhDang.Items.AddRange(new object[] { "2D", "3D", "IMAX" });
            cboDinhDang.SelectedIndex = 0;

            cboTrangThai.Items.AddRange(new object[] { "Đang mở bán", "Ngừng bán", "Đã chiếu" });
            cboTrangThai.SelectedIndex = 0;

            dtpBatDau.Format = DateTimePickerFormat.Custom;
            dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpKetThuc.Format = DateTimePickerFormat.Custom;
            dtpKetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpKetThuc.Enabled = false;

            CapNhatGioKetThuc();
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            DateTime? ngay = dtpLocNgay.Checked ? dtpLocNgay.Value.Date : (DateTime?)null;
            dgvLichChieu.DataSource = null;
            dgvLichChieu.DataSource = _suatChieuBLL.LayDanhSach(ngay);
        }

        private void CapNhatGioKetThuc()
        {
            if (cboPhim.SelectedValue is int maPhim)
            {
                dtpKetThuc.Value = _suatChieuBLL.TinhGioKetThuc(maPhim, dtpBatDau.Value);
            }
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e) => CapNhatGioKetThuc();
        private void dtpBatDau_ValueChanged(object sender, EventArgs e) => CapNhatGioKetThuc();

        private SuatChieuDTO LayDuLieuTuForm()
        {
            return new SuatChieuDTO
            {
                MaSuat = int.TryParse(txtMaSuat.Text, out int ma) ? ma : 0,
                MaPhim = (int)cboPhim.SelectedValue,
                MaPhong = (int)cboPhong.SelectedValue,
                ThoiGianBatDau = dtpBatDau.Value,
                ThoiGianKetThuc = dtpKetThuc.Value,
                GiaVeCoBan = numGiaVeCoBan.Value,
                DinhDang = cboDinhDang.Text,
                TrangThai = cboTrangThai.Text
            };
        }

        private void btnKiemTraTrung_Click(object sender, EventArgs e)
        {
            var sc = LayDuLieuTuForm();
            int? boQua = sc.MaSuat > 0 ? sc.MaSuat : (int?)null;

            bool biTrung = _suatChieuBLL.KiemTraTrungLich(sc.MaPhong, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, boQua);
            if (biTrung)
                MessageBox.Show("Phòng chiếu đã BỊ TRÙNG LỊCH trong khung giờ này!", "Trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("Khung giờ hợp lệ, phòng chiếu còn trống.", "Hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (_suatChieuBLL.Them(LayDuLieuTuForm(), out string msg))
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
            }
            else
            {
                MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_suatChieuBLL.Sua(LayDuLieuTuForm(), out string msg))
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
            if (!int.TryParse(txtMaSuat.Text, out int maSuat)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa suất chiếu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_suatChieuBLL.Xoa(maSuat, out string msg))
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach();
                    txtMaSuat.Clear();
                }
                else
                {
                    MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLoc_Click(object sender, EventArgs e) => TaiDanhSach();

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSuat.Clear();
            dtpBatDau.Value = DateTime.Now;
            numGiaVeCoBan.Value = 85000;
            cboDinhDang.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            dtpLocNgay.Checked = false;
            TaiDanhSach();
        }

        private void dgvLichChieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var sc = dgvLichChieu.Rows[e.RowIndex].DataBoundItem as SuatChieuDTO;
            if (sc == null) return;

            txtMaSuat.Text = sc.MaSuat.ToString();
            cboPhim.SelectedValue = sc.MaPhim;
            cboPhong.SelectedValue = sc.MaPhong;
            dtpBatDau.Value = sc.ThoiGianBatDau;
            dtpKetThuc.Value = sc.ThoiGianKetThuc;
            numGiaVeCoBan.Value = sc.GiaVeCoBan;
            cboDinhDang.Text = sc.DinhDang;
            cboTrangThai.Text = sc.TrangThai;
        }
    }
}