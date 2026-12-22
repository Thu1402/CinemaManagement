using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using CinemaManagement.BLL;
using CinemaManagement.DTO;

namespace CinemaManagement.CinemaManagement.GUI
{
    public partial class frmKhachHang : Form
    {
        private readonly KhachHangBLL bll = new KhachHangBLL();
        private List<KhachHang> dsHienTai = new List<KhachHang>();

        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cboGioiTinh.SelectedIndex = 0;

            cboLocHang.Items.AddRange(new object[] { "Tất cả", "Đồng", "Bạc", "Vàng" });
            cboLocHang.SelectedIndex = 0;

            dtpNgaySinh.Checked = false;
            TaiDanhSach();
        }

        private string LayTenHang(int? maHang)
        {
            if (maHang == 2) return "Bạc";
            if (maHang == 3) return "Vàng";
            return "Đồng";
        }

        private void TaiDanhSach()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                dsHienTai = bll.TimKiem(tuKhoa);

                IEnumerable<KhachHang> ketQua = dsHienTai;
                if (cboLocHang.SelectedIndex == 1)
                    ketQua = ketQua.Where(x => x.MaHang == 1 || x.MaHang == null);
                else if (cboLocHang.SelectedIndex == 2)
                    ketQua = ketQua.Where(x => x.MaHang == 2);
                else if (cboLocHang.SelectedIndex == 3)
                    ketQua = ketQua.Where(x => x.MaHang == 3);

                dgvKhachHang.DataSource = ketQua.Select(k => new
                {
                    k.MaKH,
                    k.HoTen,
                    NgaySinh = k.NgaySinh.HasValue ? k.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                    k.GioiTinh,
                    k.SoDienThoai,
                    k.Email,
                    k.DiaChi,
                    HangThanhVien = LayTenHang(k.MaHang),
                    k.DiemTichLuy,
                    NgayDangKy = k.NgayDangKy.ToString("dd/MM/yyyy")
                }).ToList();

                DinhDangCot();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCot()
        {
            if (dgvKhachHang.Columns.Count == 0) return;
            dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            dgvKhachHang.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhachHang.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvKhachHang.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dgvKhachHang.Columns["Email"].HeaderText = "Email";
            dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dgvKhachHang.Columns["HangThanhVien"].HeaderText = "Hạng TV";
            dgvKhachHang.Columns["DiemTichLuy"].HeaderText = "Điểm tích lũy";
            dgvKhachHang.Columns["NgayDangKy"].HeaderText = "Ngày đăng ký";
        }

        private KhachHang LayDuLieuForm(int maKH)
        {
            return new KhachHang
            {
                MaKH = maKH,
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value.Date : null,
                GioiTinh = cboGioiTinh.SelectedItem != null ? cboGioiTinh.SelectedItem.ToString() : "Nam",
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim()
            };
        }

        private void LamMoiForm()
        {
            txtMaKH.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Checked = false;
            cboGioiTinh.SelectedIndex = 0;
            txtSoDienThoai.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
            txtHangTV.Text = "Đồng";
            txtDiemTichLuy.Text = "0";
            txtNgayDangKy.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtHoTen.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Luu(LayDuLieuForm(0));
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
                LamMoiForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKH.Text, out int maKH) || maKH <= 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật trên bảng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bll.Luu(LayDuLieuForm(maKH));
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Số điện thoại này đã được dùng bởi khách hàng khác!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKH.Text, out int maKH) || maKH <= 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                bll.Xoa(maKH);
                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
                LamMoiForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Không thể xóa khách hàng đã có lịch sử đặt vé!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cboLocHang.SelectedIndex = 0;
            LamMoiForm();
            TaiDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void cboLocHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int maKH = Convert.ToInt32(dgvKhachHang.Rows[e.RowIndex].Cells["MaKH"].Value);
            KhachHang kh = dsHienTai.FirstOrDefault(x => x.MaKH == maKH);
            if (kh == null) return;

            txtMaKH.Text = kh.MaKH.ToString();
            txtHoTen.Text = kh.HoTen;
            if (kh.NgaySinh.HasValue)
            {
                dtpNgaySinh.Checked = true;
                dtpNgaySinh.Value = kh.NgaySinh.Value;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }

            int idxGT = cboGioiTinh.FindStringExact(kh.GioiTinh ?? "Nam");
            cboGioiTinh.SelectedIndex = idxGT >= 0 ? idxGT : 0;

            txtSoDienThoai.Text = kh.SoDienThoai;
            txtEmail.Text = kh.Email ?? "";
            txtDiaChi.Text = kh.DiaChi ?? "";
            txtHangTV.Text = LayTenHang(kh.MaHang);
            txtDiemTichLuy.Text = kh.DiemTichLuy.ToString();
            txtNgayDangKy.Text = kh.NgayDangKy.ToString("dd/MM/yyyy");
        }
    }
}
