using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagement.CinemaManagement.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            //mặc định ẩn thanh menu
            pnlSlideBar.Visible = false;
            //hiển thị thông tin từ đăng nhập
            lblUserName.Text =$"{Session.TenNV}\n({Session.VaiTro})";
            //ẩn nút quản lý nhân viên nếu vai trò là nhân viên bán hàng
            if (Session.VaiTro == "Nhân viên bán hàng")
            {
                btnNhanVien.Visible = false;
                OpenChildForm(
                    new frmBanVe(),
                    "Bán Vé Và Chọn Ghế"
                );
            }
            else
            {
                OpenChildForm(
                    new frmThongKe(),
                    "Báo Cáo & Thống Kê Doanh Thu"
                );
            }

            //thiết lập timer
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            timerClock.Start();
        }

        //ẩn và hiện menu
        private bool isMenuExpanded = false;
        private void btnMenu_Click(object sender, EventArgs e)
        {
            isMenuExpanded = !isMenuExpanded;
            pnlSlideBar.Visible = isMenuExpanded;
        }
        //hiển thị form con trong pnlContent
        private void OpenChildForm (Form childForm, string title)
        {
            // Đóng form con hiện tại nếu có
            if (pnlContent.Controls.Count > 0)
                pnlContent.Controls[0].Dispose();
            // Thiết lập form con mới
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            // Thêm form con vào panel và hiển thị
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            // Cập nhật tiêu đề
            lblTitle.Text = title;
        }

        //click button để mở form con tương ứng
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKe(), "THỐNG KÊ & BÁO CÁO");
        }
        private void btnBanVe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBanVe(), "BÁN VÉ & CHỌN GHẾ");
        }
        private void btnQuanlyPhim_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmPhim(), "QUẢN LÝ PHIM");
        }
        private void btnPhongGhe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmPhongGhe(), "QUẢN LÝ PHÒNG GHẾ");
        }
        private void btnLichChieu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLichChieu(), "QUẢN LÝ LỊCH CHIẾU");
        }
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon(), "QUẢN LÝ HÓA ĐƠN");
        }
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang(), "QUẢN LÝ KHÁCH HÀNG");
        }
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien(), "QUẢN LÝ NHÂN VIÊN");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn đăng xuất?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");
        }

        
    }
}
