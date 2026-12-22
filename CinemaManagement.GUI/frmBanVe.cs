using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaManagement.BLL;

namespace CinemaManagement
{
    public partial class frmBanVe : Form
    {
        private ucBapNuoc bapNuoc = new ucBapNuoc();
        private ucThanhToan thanhToan = new ucThanhToan();
        readonly BanVeBLL bll = new BanVeBLL();

        public frmBanVe()
        {
            InitializeComponent();
        }

        private void frmBanVe_Load(object sender, EventArgs e)
        {
            bapNuoc.HoaDon = thanhToan;
            thanhToan.DaThanhToan += (s, ev) => HienThiGhe();
            bapNuoc.Dock = DockStyle.Fill;
            thanhToan.Dock = DockStyle.Fill;
            pnlPhai.Controls.Add(thanhToan);
            pnlPhai.Controls.Add(bapNuoc);
            bapNuoc.BringToFront();

            cboRap.DisplayMember = "TenRap";
            cboRap.ValueMember = "MaRap";
            cboRap.DataSource = bll.RapChieu();

            cboPhim.DisplayMember = "TenPhim";
            cboPhim.ValueMember = "MaPhim";
            cboPhim.DataSource = new PhimBLL().TimKiem();

            HienThiGhe();
        }

        private void btnTimSuatChieu_Click(object sender, EventArgs e)
        {
            if (cboRap.SelectedValue == null || cboPhim.SelectedValue == null) return;

            // BLL trả mọi suất trong ngày, form tự lọc theo rạp và phim
            int maRap = Convert.ToInt32(cboRap.SelectedValue);
            DataTable dt = new DataTable();
            dt.Columns.Add("MaSuat", typeof(int));
            dt.Columns.Add("TenSuat", typeof(string));

            DataView dsSuat = bll.SuatTheoNgay(dtpNgayChieu.Value).DefaultView;
            dsSuat.Sort = "ThoiGianBatDau";

            foreach (DataRowView r in dsSuat)
                if (Convert.ToInt32(r["MaRap"]) == maRap && r["TenPhim"].ToString() == cboPhim.Text)
                    dt.Rows.Add(r["MaSuat"],
                        ((DateTime)r["ThoiGianBatDau"]).ToString("HH:mm") + " - " + r["TenPhong"]);

            cboSuatChieu.DisplayMember = "TenSuat";
            cboSuatChieu.ValueMember = "MaSuat";
            cboSuatChieu.DataSource = dt;
            HienThiGhe();

            if (dt.Rows.Count == 0)
                MessageBox.Show("Không có suất chiếu!");
        }

        private void cboSuatChieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiGhe();
        }

        void HienThiGhe()
        {
            DataTable dt = null;

            if (cboSuatChieu.SelectedValue is int maSuat)
            {
                thanhToan.MaSuat = maSuat;
                dt = bll.GheCuaSuat(maSuat);
            }

            foreach (Button btn in groupBox2.Controls.OfType<Button>())
            {
                // Bỏ vé đang chọn của suất cũ khỏi hóa đơn
                if (btn.BackColor == Color.Gold)
                    thanhToan.XoaMon("Vé " + btn.Text);

                btn.Tag = null;
                btn.Enabled = false;
                btn.BackColor = Color.LightGray;

                if (dt == null) continue;

                // Nút ghi "A1", database ghi "A01"
                string tenGhe = btn.Text.Substring(0, 1) + btn.Text.Substring(1).PadLeft(2, '0');

                foreach (DataRow r in dt.Rows)
                {
                    if (r["TenGhe"].ToString() != tenGhe) continue;

                    btn.Tag = r;
                    btn.Enabled = r["TrangThai"].ToString() == "Còn trống";
                    btn.BackColor = btn.Enabled ? Color.White : Color.IndianRed;
                }
            }
        }

        private void btnGhe_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            DataRow r = (DataRow)btn.Tag;
            string tenVe = "Vé " + btn.Text;

            if (btn.BackColor == Color.Gold)
            {
                btn.BackColor = Color.White;
                thanhToan.XoaMon(tenVe);
            }
            else
            {
                btn.BackColor = Color.Gold;
                thanhToan.ThemMon(tenVe, 1, (decimal)r["GiaVe"], (int)r["MaGheSuat"]);
            }
        }
    }
}
