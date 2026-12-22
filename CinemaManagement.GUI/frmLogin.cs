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
            try {
                if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassWord.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    if (dn == "admin" && mk == "admin.123" && vt == "Quản lý")
                    {
                        Session.MaNV = 1;
                        Session.TenNV = "Admin";
                        Session.ChucVu = "Quản lý";
                    }
                    else if (dn == "nvbanhang" && mk == "123456" && vt == "Nhân viên bán hàng")
                    {
                        Session.MaNV = 2;
                        Session.TenNV = "Nguyễn Văn A";
                        Session.ChucVu = "Nhân viên bán hàng";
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

            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đăng nhập được!" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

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
