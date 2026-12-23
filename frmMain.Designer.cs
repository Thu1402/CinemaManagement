namespace Cinema3
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNavThongKe = new System.Windows.Forms.Button();
            this.btnNavHoaDon = new System.Windows.Forms.Button();
            this.btnNavBanVe = new System.Windows.Forms.Button();
            this.btnNavKhachHang = new System.Windows.Forms.Button();
            this.btnNavNhanVien = new System.Windows.Forms.Button();
            this.btnNavLichChieu = new System.Windows.Forms.Button();
            this.btnNavPhongGhe = new System.Windows.Forms.Button();
            this.btnNavPhim = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblClock = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tmrClock = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnNavThongKe);
            this.pnlSidebar.Controls.Add(this.btnNavHoaDon);
            this.pnlSidebar.Controls.Add(this.btnNavBanVe);
            this.pnlSidebar.Controls.Add(this.btnNavKhachHang);
            this.pnlSidebar.Controls.Add(this.btnNavNhanVien);
            this.pnlSidebar.Controls.Add(this.btnNavLichChieu);
            this.pnlSidebar.Controls.Add(this.btnNavPhongGhe);
            this.pnlSidebar.Controls.Add(this.btnNavPhim);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(307, 863);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 804);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(307, 59);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnNavThongKe
            // 
            this.btnNavThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavThongKe.FlatAppearance.BorderSize = 0;
            this.btnNavThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavThongKe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavThongKe.ForeColor = System.Drawing.Color.White;
            this.btnNavThongKe.Location = new System.Drawing.Point(0, 511);
            this.btnNavThongKe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavThongKe.Name = "btnNavThongKe";
            this.btnNavThongKe.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavThongKe.Size = new System.Drawing.Size(307, 54);
            this.btnNavThongKe.TabIndex = 9;
            this.btnNavThongKe.Text = "Thống kê";
            this.btnNavThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavThongKe.UseVisualStyleBackColor = false;
            this.btnNavThongKe.Click += new System.EventHandler(this.btnNavThongKe_Click);
            // 
            // btnNavHoaDon
            // 
            this.btnNavHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHoaDon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavHoaDon.FlatAppearance.BorderSize = 0;
            this.btnNavHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHoaDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnNavHoaDon.Location = new System.Drawing.Point(0, 457);
            this.btnNavHoaDon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavHoaDon.Name = "btnNavHoaDon";
            this.btnNavHoaDon.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavHoaDon.Size = new System.Drawing.Size(307, 54);
            this.btnNavHoaDon.TabIndex = 8;
            this.btnNavHoaDon.Text = "Hóa đơn";
            this.btnNavHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHoaDon.UseVisualStyleBackColor = false;
            this.btnNavHoaDon.Click += new System.EventHandler(this.btnNavHoaDon_Click);
            // 
            // btnNavBanVe
            // 
            this.btnNavBanVe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavBanVe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBanVe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavBanVe.FlatAppearance.BorderSize = 0;
            this.btnNavBanVe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBanVe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavBanVe.ForeColor = System.Drawing.Color.White;
            this.btnNavBanVe.Location = new System.Drawing.Point(0, 403);
            this.btnNavBanVe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavBanVe.Name = "btnNavBanVe";
            this.btnNavBanVe.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavBanVe.Size = new System.Drawing.Size(307, 54);
            this.btnNavBanVe.TabIndex = 7;
            this.btnNavBanVe.Text = "Bán vé";
            this.btnNavBanVe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBanVe.UseVisualStyleBackColor = false;
            this.btnNavBanVe.Click += new System.EventHandler(this.btnNavBanVe_Click);
            // 
            // btnNavKhachHang
            // 
            this.btnNavKhachHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavKhachHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavKhachHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavKhachHang.FlatAppearance.BorderSize = 0;
            this.btnNavKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavKhachHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavKhachHang.ForeColor = System.Drawing.Color.White;
            this.btnNavKhachHang.Location = new System.Drawing.Point(0, 349);
            this.btnNavKhachHang.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavKhachHang.Name = "btnNavKhachHang";
            this.btnNavKhachHang.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavKhachHang.Size = new System.Drawing.Size(307, 54);
            this.btnNavKhachHang.TabIndex = 6;
            this.btnNavKhachHang.Text = "Khách hàng";
            this.btnNavKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavKhachHang.UseVisualStyleBackColor = false;
            this.btnNavKhachHang.Click += new System.EventHandler(this.btnNavKhachHang_Click);
            // 
            // btnNavNhanVien
            // 
            this.btnNavNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavNhanVien.FlatAppearance.BorderSize = 0;
            this.btnNavNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnNavNhanVien.Location = new System.Drawing.Point(0, 295);
            this.btnNavNhanVien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavNhanVien.Name = "btnNavNhanVien";
            this.btnNavNhanVien.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavNhanVien.Size = new System.Drawing.Size(307, 54);
            this.btnNavNhanVien.TabIndex = 5;
            this.btnNavNhanVien.Text = "Nhân viên";
            this.btnNavNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavNhanVien.UseVisualStyleBackColor = false;
            this.btnNavNhanVien.Click += new System.EventHandler(this.btnNavNhanVien_Click);
            // 
            // btnNavLichChieu
            // 
            this.btnNavLichChieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavLichChieu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLichChieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavLichChieu.FlatAppearance.BorderSize = 0;
            this.btnNavLichChieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavLichChieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavLichChieu.ForeColor = System.Drawing.Color.White;
            this.btnNavLichChieu.Location = new System.Drawing.Point(0, 241);
            this.btnNavLichChieu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavLichChieu.Name = "btnNavLichChieu";
            this.btnNavLichChieu.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavLichChieu.Size = new System.Drawing.Size(307, 54);
            this.btnNavLichChieu.TabIndex = 4;
            this.btnNavLichChieu.Text = "Lịch chiếu";
            this.btnNavLichChieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavLichChieu.UseVisualStyleBackColor = false;
            this.btnNavLichChieu.Click += new System.EventHandler(this.btnNavLichChieu_Click);
            // 
            // btnNavPhongGhe
            // 
            this.btnNavPhongGhe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavPhongGhe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPhongGhe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavPhongGhe.FlatAppearance.BorderSize = 0;
            this.btnNavPhongGhe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPhongGhe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavPhongGhe.ForeColor = System.Drawing.Color.White;
            this.btnNavPhongGhe.Location = new System.Drawing.Point(0, 187);
            this.btnNavPhongGhe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavPhongGhe.Name = "btnNavPhongGhe";
            this.btnNavPhongGhe.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavPhongGhe.Size = new System.Drawing.Size(307, 54);
            this.btnNavPhongGhe.TabIndex = 3;
            this.btnNavPhongGhe.Text = "Phòng & Ghế";
            this.btnNavPhongGhe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPhongGhe.UseVisualStyleBackColor = false;
            this.btnNavPhongGhe.Click += new System.EventHandler(this.btnNavPhongGhe_Click);
            // 
            // btnNavPhim
            // 
            this.btnNavPhim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavPhim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPhim.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavPhim.FlatAppearance.BorderSize = 0;
            this.btnNavPhim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPhim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavPhim.ForeColor = System.Drawing.Color.White;
            this.btnNavPhim.Location = new System.Drawing.Point(0, 133);
            this.btnNavPhim.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavPhim.Name = "btnNavPhim";
            this.btnNavPhim.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavPhim.Size = new System.Drawing.Size(307, 54);
            this.btnNavPhim.TabIndex = 2;
            this.btnNavPhim.Text = "Quản lý Phim";
            this.btnNavPhim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPhim.UseVisualStyleBackColor = false;
            this.btnNavPhim.Click += new System.EventHandler(this.btnNavPhim_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 79);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(307, 54);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Text = "Tổng quan";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // lblBrand
            // 
            this.lblBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(307, 79);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "CINEMA MANAGER";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblClock);
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(307, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1109, 79);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblClock
            // 
            this.lblClock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblClock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblClock.Location = new System.Drawing.Point(717, 42);
            this.lblClock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(367, 22);
            this.lblClock.TabIndex = 2;
            this.lblClock.Text = "00/00/0000  00:00:00";
            this.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUserInfo.Location = new System.Drawing.Point(717, 15);
            this.lblUserInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(367, 25);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "Admin  |  Quản trị viên";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPageTitle.Location = new System.Drawing.Point(27, 22);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(290, 32);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "TỔNG QUAN HỆ THỐNG";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(307, 79);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1109, 784);
            this.pnlContent.TabIndex = 2;
            // 
            // tmrClock
            // 
            this.tmrClock.Enabled = true;
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1416, 863);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1434, 777);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Rạp chiếu phim";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavPhim;
        private System.Windows.Forms.Button btnNavPhongGhe;
        private System.Windows.Forms.Button btnNavLichChieu;
        private System.Windows.Forms.Button btnNavNhanVien;
        private System.Windows.Forms.Button btnNavKhachHang;
        private System.Windows.Forms.Button btnNavBanVe;
        private System.Windows.Forms.Button btnNavHoaDon;
        private System.Windows.Forms.Button btnNavThongKe;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Timer tmrClock;
    }
}