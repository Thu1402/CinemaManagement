using CinemaManagement;
using CinemaManagement.BLL;
using CinemaManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace Cinema3
{
    public partial class frmMain : Form
    {
        private Button _activeButton;
        private Form _currentChildForm;

        // Khớp đúng tên vai trò trong bảng NhanVien của CinemaDB: "Quản lý" hoặc "Nhân viên bán hàng"
        private readonly string _tenNguoiDung = "Võ Nhân Ngọc";
        private readonly string _vaiTro = "Quản lý";

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximumSize = Size.Empty;
            this.MaximizeBox = true;
            this.WindowState = FormWindowState.Maximized;

            pnlSidebar.SendToBack();
            pnlContent.BringToFront();
            pnlContent.AutoScroll = true;
            this.PerformLayout();

            btnNavPhongGhe.UseMnemonic = false; // Hiển thị đúng dấu & trên "Phòng & Ghế"
            lblUserInfo.Text = _tenNguoiDung + "  |  " + _vaiTro;
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
            ApDungPhanQuyen();
            MoTrangDashboard(btnNavDashboard);
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
        }

        private void ApDungPhanQuyen()
        {
            bool laQuanLy = string.Equals((_vaiTro ?? "").Trim(), "Quản lý", StringComparison.OrdinalIgnoreCase);

            if (!laQuanLy)
            {
                btnNavNhanVien.Enabled = false;
                btnNavNhanVien.Visible = false;

                btnNavThongKe.Enabled = false;
                btnNavThongKe.Visible = false;

                btnNavPhongGhe.Enabled = false;
                btnNavPhongGhe.Visible = false;
            }
        }

        private void HighlightButton(Button btn)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(15, 23, 42);
                _activeButton.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            }
            _activeButton = btn;
            _activeButton.BackColor = Color.FromArgb(225, 29, 72);
            _activeButton.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }

        private void ClearContent()
        {
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
                _currentChildForm = null;
            }
            pnlContent.Controls.Clear();
        }

        private void LoadChildForm(Form child, string title, Button navBtn)
        {
            ClearContent();
            HighlightButton(navBtn);
            lblPageTitle.Text = title;
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);

            _currentChildForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            child.AutoScroll = true;
            pnlContent.Controls.Add(child);
            pnlContent.Tag = child;
            child.BringToFront();
            child.Show();
        }

        private void MoTrangDashboard(Button navBtn)
        {
            ClearContent();
            HighlightButton(navBtn);
            lblPageTitle.Text = "TỔNG QUAN HỆ THỐNG";
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);

            DashboardSummaryDTO data;
            System.Collections.Generic.List<PhongChieuDTO> dsPhong;
            try
            {
                var bll = new PhongGheBLL();
                DataTable dtSummary = bll.GetDashboardSummary();
                DataTable dtPhongRaw = bll.GetAllPhong();
                data = new DashboardSummaryDTO();
                if (dtSummary.Rows.Count > 0)
                {
                    DataRow r = dtSummary.Rows[0];
                    data.TongDoanhThu = Convert.ToDecimal(r["TongDoanhThu"]);
                    data.VeDaPhatHanh = Convert.ToInt32(r["VeDaPhatHanh"]);
                    data.PhimDangChieu = Convert.ToInt32(r["PhimDangChieu"]);
                    data.TongSoPhong = Convert.ToInt32(r["TongSoPhong"]);
                    data.TongSoGheHoatDong = Convert.ToInt32(r["TongSoGheHoatDong"]);
                }

                dsPhong = new List<PhongChieuDTO>();
                foreach (DataRow r in dtPhongRaw.Rows)
                {
                    dsPhong.Add(new PhongChieuDTO
                    {
                        MaPhong = Convert.ToInt32(r["MaPhong"]),
                        MaRap = Convert.ToInt32(r["MaRap"]),
                        TenRap = r["TenRap"].ToString(),
                        TenPhong = r["TenPhong"].ToString(),
                        LoaiPhong = r["LoaiPhong"].ToString(),
                        SoHang = Convert.ToInt32(r["SoHang"]),
                        SoCot = Convert.ToInt32(r["SoCot"]),
                        TongSoGhe = Convert.ToInt32(r["TongSoGhe"]),
                        TrangThai = Convert.ToBoolean(r["TrangThai"])
                    });
                }
                DataTable dtPhong = bll.GetAllPhong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được SQL Server (CinemaDB):\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Panel wrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), AutoScroll = true };

            TableLayoutPanel tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 125,
                ColumnCount = 4,
                RowCount = 1
            };
            for (int i = 0; i < 4; i++)
                tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            tlpKpi.Controls.Add(TaoKpiCard("TỔNG DOANH THU", data.TongDoanhThu.ToString("N0") + " đ", Color.FromArgb(16, 185, 129)), 0, 0);
            tlpKpi.Controls.Add(TaoKpiCard("VÉ ĐÃ PHÁT HÀNH", data.VeDaPhatHanh + " vé", Color.FromArgb(37, 99, 235)), 1, 0);
            tlpKpi.Controls.Add(TaoKpiCard("PHIM ĐANG CHIẾU", data.PhimDangChieu + " phim", Color.FromArgb(245, 158, 11)), 2, 0);
            tlpKpi.Controls.Add(TaoKpiCard("PHÒNG / GHẾ HOẠT ĐỘNG", data.TongSoPhong + " phòng (" + data.TongSoGheHoatDong + " ghế)", Color.FromArgb(225, 29, 72)), 3, 0);

            Panel pnlQuick = new Panel { Dock = DockStyle.Top, Height = 320, BackColor = Color.White, Padding = new Padding(16) };
            Label lblSub = new Label
            {
                Text = "Tình trạng phòng chiếu hiện tại",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Top,
                Height = 32
            };

            DataGridView dgvQuick = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                DataSource = dsPhong
            };
            dgvQuick.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvQuick.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvQuick.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvQuick.ColumnHeadersHeight = 34;
            dgvQuick.RowTemplate.Height = 32;
            dgvQuick.DataBindingComplete += (s, ev) =>
            {
                if (dgvQuick.Columns["MaPhong"] != null) dgvQuick.Columns["MaPhong"].HeaderText = "Mã phòng";
                if (dgvQuick.Columns["MaRap"] != null) dgvQuick.Columns["MaRap"].Visible = false;
                if (dgvQuick.Columns["TenRap"] != null) dgvQuick.Columns["TenRap"].HeaderText = "Rạp chiếu";
                if (dgvQuick.Columns["TenPhong"] != null) dgvQuick.Columns["TenPhong"].HeaderText = "Tên phòng";
                if (dgvQuick.Columns["LoaiPhong"] != null) dgvQuick.Columns["LoaiPhong"].HeaderText = "Loại";
                if (dgvQuick.Columns["SoHang"] != null) dgvQuick.Columns["SoHang"].Visible = false;
                if (dgvQuick.Columns["SoCot"] != null) dgvQuick.Columns["SoCot"].Visible = false;
                if (dgvQuick.Columns["TrangThai"] != null) dgvQuick.Columns["TrangThai"].Visible = false;
                if (dgvQuick.Columns["TongSoGhe"] != null) dgvQuick.Columns["TongSoGhe"].HeaderText = "Tổng ghế";
                if (dgvQuick.Columns["TrangThaiHienThi"] != null) dgvQuick.Columns["TrangThaiHienThi"].HeaderText = "Trạng thái";
            };

            Button btnNhanh = new Button
            {
                Text = "Mở Quản lý Phòng & Sơ đồ ghế →",
                Dock = DockStyle.Bottom,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNhanh.FlatAppearance.BorderSize = 0;
            btnNhanh.Click += (s, ev) => LoadChildForm(new frmPhongGhe(), "QUẢN LÝ PHÒNG CHIẾU & SƠ ĐỒ GHẾ", btnNavPhongGhe);

            pnlQuick.Controls.Add(dgvQuick);
            pnlQuick.Controls.Add(lblSub);
            pnlQuick.Controls.Add(btnNhanh);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 18 };
            wrapper.Controls.Add(pnlQuick);
            wrapper.Controls.Add(spacer);
            wrapper.Controls.Add(tlpKpi);
            pnlContent.Controls.Add(wrapper);
        }

        private Panel TaoKpiCard(string tieuDe, string giaTri, Color accent)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                BackColor = Color.White,
                Padding = new Padding(14)
            };
            Panel stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            Label lblTitle = new Label
            {
                Text = tieuDe,
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Padding = new Padding(10, 4, 0, 0)
            };
            Label lblVal = new Label
            {
                Text = giaTri,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(10, 4, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            return card;
        }

        private void MoTrangTrong(Button navBtn)
        {
            ClearContent();
            HighlightButton(navBtn);
            lblPageTitle.Text = navBtn.Text.ToUpper();
            pnlContent.BackColor = Color.White;
        }

        private void btnNavDashboard_Click(object sender, EventArgs e) { MoTrangDashboard(btnNavDashboard); }
        private void btnNavPhim_Click(object sender, EventArgs e) { MoTrangTrong(btnNavPhim); }
        private void btnNavPhongGhe_Click(object sender, EventArgs e) { LoadChildForm(new frmPhongGhe(), "QUẢN LÝ PHÒNG CHIẾU & SƠ ĐỒ GHẾ", btnNavPhongGhe); }
        private void btnNavLichChieu_Click(object sender, EventArgs e) { MoTrangTrong(btnNavLichChieu); }
        private void btnNavNhanVien_Click(object sender, EventArgs e) { MoTrangTrong(btnNavNhanVien); }
        private void btnNavKhachHang_Click(object sender, EventArgs e) { MoTrangTrong(btnNavKhachHang); }
        private void btnNavBanVe_Click(object sender, EventArgs e) { MoTrangTrong(btnNavBanVe); }
        private void btnNavHoaDon_Click(object sender, EventArgs e) { MoTrangTrong(btnNavHoaDon); }
        private void btnNavThongKe_Click(object sender, EventArgs e) { MoTrangTrong(btnNavThongKe); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}