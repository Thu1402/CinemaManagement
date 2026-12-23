using CinemaManagement.BLL;
using CinemaManagement.CinemaManagement.BLL;
using CinemaManagement.CinemaManagement.GUI;
using CinemaManagement.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class frmLogin : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        public frmLogin()
        {
            InitializeComponent();
            picCinemaLoad();


            cbxVaiTro.Items.Clear();
            cbxVaiTro.Items.Add("Quản lý");
            cbxVaiTro.Items.Add("Nhân viên bán hàng");
            cbxVaiTro.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbxVaiTro.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn vai trò đăng nhập.");
                    return;
                }
                TaiKhoanDTO taiKhoan = taiKhoanBLL.DangNhap(
                    txtUserName.Text.Trim(), txtPassWord.Text, cbxVaiTro.SelectedItem.ToString());
                if (taiKhoan == null)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu hoặc chức vụ.",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassWord.Clear();
                    txtPassWord.Focus();
                    return;
                }

                Session.MaNV = taiKhoan.MaNV;
                Session.TenNV = taiKhoan.HoTen;
                Session.ChucVu = taiKhoan.ChucVu;
                Session.VaiTro = taiKhoan.VaiTro;

                using (frmMain f = new frmMain()) f.ShowDialog();
                Session.Clear();
                txtPassWord.Clear();
                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát chương trình?", "Thông báo",
               MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel) e.Cancel = true;
        }
        private void picCinemaLoad()
        {
            string path = Path.Combine(Application.StartupPath, "Images", "movie.png");
            if (File.Exists(path))
            {
                using (Image source = Image.FromFile(path)) picCinema.Image = new Bitmap(source);
                picCinema.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
