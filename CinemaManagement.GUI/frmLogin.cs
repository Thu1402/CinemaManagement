using CinemaManagement.CinemaManagement.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            picCinemaLoad();

            //chọn vai trò combobox
            cbxVaiTro.Items.Add("Quản lý");
            cbxVaiTro.Items.Add("Nhân viên bán hàng");   
            cbxVaiTro.SelectedIndex = 0;
        }
        //nút đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string dn = txtUserName.Text.Trim();
            string mk = txtPassWord.Text.Trim();
            string vt = cbxVaiTro.SelectedItem.ToString();
            if (dn == "admin" && mk == "admin.123" && vt == "Quản lý")
            {
                Session.MaNV = 1;
                Session.TenNV = "Phạm Thanh Tùng";
                Session.ChucVu = cbxVaiTro.SelectedItem.ToString();
            }
            else if (dn == "nvbanhang1" && mk == "nv.123" && vt == "Nhân viên bán hàng")
            {
                Session.MaNV = 2;
                Session.TenNV = "Võ Ngọc Mai";
                Session.ChucVu = cbxVaiTro.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu hoặc sai chức vụ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmMain f = new frmMain();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
        //nút thoát
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát chương trình?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
        private void picCinemaLoad()
        {
            picCinema.Image = Image.FromFile(Application.StartupPath + @"\Images\movie.png");
            picCinema.SizeMode = PictureBoxSizeMode.Zoom;
        }

        
    }
}
