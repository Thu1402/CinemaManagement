using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CinemaManagement.BLL;

namespace CinemaManagement.CinemaManagement.GUI
{
    public partial class frmNhanVien : Form
    {
        NhanVienBLL nhanVienBLL = new NhanVienBLL();
        public frmNhanVien()
        {
            InitializeComponent();

            btnThemNV.Click += btnThemNV_Click;
            btnUpdateNV.Click += btnCapNhatNV_Click;
            btnResetMKNV.Click += btnResetMatKhau_Click;
            btnKhoaTKNV.Click += btnKhoaTaiKhoan_Click;
            btnLoad.Click += btnTimKiemNV_Click;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            if (cboChucVu.Items.Count == 0) cboChucVu.Items.AddRange(new object[] { "Quản lý", "Nhân viên bán hàng" });
            if (cboTrangThaiNV.Items.Count == 0) cboTrangThaiNV.Items.AddRange(new object[] { "Đang làm việc", "Đã nghỉ việc" });
            if (cboChucVu.SelectedIndex < 0) cboChucVu.SelectedIndex = 0;
            if (cboTrangThaiNV.SelectedIndex < 0) cboTrangThaiNV.SelectedIndex = 0;
            LoadRapChieu();
        }
        private void cboChucVu_SelectedIndexChanged()
        {
            //chức vụ quyền
            string selectedValue = cboChucVu.SelectedItem == null ? "" : cboChucVu.SelectedItem.ToString();
            // Thực hiện các hành động dựa trên giá trị được chọn
            switch (selectedValue)
            {
                case "Quản lý":
                    // Thực hiện hành động cho vai trò Quản lý
                    break;
                case "Nhân viên bán hàng":
                    // Thực hiện hành động cho vai trò Nhân viên bán hàng
                    break;
                default:
                    // Xử lý cho các trường hợp khác nếu cần
                    break;
            }

            //trạng thái làm việc
            string selectedTrangThai = cboTrangThaiNV.SelectedItem == null ? "" : cboTrangThaiNV.SelectedItem.ToString();
            switch (selectedTrangThai)
            {
                case "Đang làm việc":
                    // Thực hiện hành động cho trạng thái Đang làm việc
                    break;
                case "Đã nghỉ việc":
                    // Thực hiện hành động cho trạng thái Đã nghỉ việc
                    break;
                default:
                    // Xử lý cho các trường hợp khác nếu cần
                    break;

            }
            //thiết lập lương
            numLuong.MaximumSize = new Size(10000000, 0);

        }


        private void LoadRapChieu()
        {
            DataTable dt = nhanVienBLL.GetDanhSachRap("", "");
            cboRapChieu.DataSource = dt;
            cboRapChieu.DisplayMember = "TenRap";
            cboRapChieu.ValueMember = "MaRap";
        }



        //button//
        private void btnThemNV_Click(object sender, EventArgs e)
        {
            try
            {
                string maRap = cboRapChieu.SelectedValue.ToString();
                string hoTen = txtHoTen.Text;
                DateTime ngaySinh = DateTime.Today;
                bool gioiTinh = true; // true nếu là nam, false nếu là nữ
                string soDienThoai = txtSDT.Text;
                string email = "";
                string chucVu = cboChucVu.SelectedItem.ToString();
                string tenDangNhap = txtTKDangNhap.Text;
                string matKhau = txtMatKhau.Text;
                string vaiTro = cboChucVu.SelectedItem.ToString();
                bool trangThai = cboTrangThaiNV.SelectedItem.ToString() == "Đang làm việc"; // true nếu đang làm việc, false nếu đã nghỉ việc
                decimal luong = decimal.Parse(numLuong.Text);
                DateTime ngayVaoLam = dtpNgayVaoLam.Value;
                nhanVienBLL.insertNhanvien(maRap, hoTen, ngaySinh, gioiTinh, soDienThoai, email, chucVu, tenDangNhap, matKhau, vaiTro, trangThai, luong, ngayVaoLam);
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnCapNhatNV_Click(object sender, EventArgs e)
        {
            try
            {
                int maNV = Convert.ToInt32(txtMaNV.Text);
                string maRap = cboRapChieu.SelectedValue.ToString();
                string hoTen = txtHoTen.Text;
                DateTime ngaySinh = DateTime.Today;
                bool gioiTinh = true; // true nếu là nam, false nếu là nữ
                string soDienThoai = txtSDT.Text;
                string email = "";
                string chucVu = cboChucVu.SelectedItem.ToString();
                string tenDangNhap = txtTKDangNhap.Text;
                string matKhau = txtMatKhau.Text;
                string vaiTro = cboChucVu.SelectedItem.ToString();
                bool trangThai = cboTrangThaiNV.SelectedItem.ToString() == "Đang làm việc"; // true nếu đang làm việc, false nếu đã nghỉ việc
                decimal luong = decimal.Parse(numLuong.Text);
                DateTime ngayVaoLam = dtpNgayVaoLam.Value;
                nhanVienBLL.updateNhanvien(maNV, maRap, hoTen, ngaySinh, gioiTinh, soDienThoai, email, chucVu, tenDangNhap, matKhau, vaiTro, trangThai, luong, ngayVaoLam);
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnResetMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                int maNV = Convert.ToInt32(txtMaNV.Text);
                string matKhauMoi = txtMatKhau.Text;
                nhanVienBLL.resetMatKhau(maNV, matKhauMoi);
                MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt lại mật khẩu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoaTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                int maNV = Convert.ToInt32(txtMaNV.Text);
                bool trangThai = cboTrangThaiNV.SelectedItem.ToString() == "Đang làm việc"; // true nếu đang làm việc, false nếu đã nghỉ việc
                nhanVienBLL.khoaTaiKhoan(maNV, trangThai);
                MessageBox.Show("Khóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khóa tài khoản: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnTimKiemNV_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtLoad.Text;
                DataTable dt = nhanVienBLL.GetDanhSachNhanVien(keyword);
                dgvNhanVien.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm nhân viên: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
            if (row.Cells["MaNV"].Value != null) txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
            if (row.Cells["HoTen"].Value != null) txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            if (row.Cells["SoDienThoai"].Value != null) txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
            if (row.Cells["TenDangNhap"].Value != null) txtTKDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
            if (row.Cells["Luong"].Value != null) numLuong.Text = row.Cells["Luong"].Value.ToString();
        }
    }
}
