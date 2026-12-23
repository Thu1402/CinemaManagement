namespace CinemaManagement
{
    partial class frmPhongGhe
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnXuatReport = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.dgvPhongChieu = new System.Windows.Forms.DataGridView();
            this.lblDsPhong = new System.Windows.Forms.Label();
            this.btnSinhGhe = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoaPhong = new System.Windows.Forms.Button();
            this.btnSuaPhong = new System.Windows.Forms.Button();
            this.btnThemPhong = new System.Windows.Forms.Button();
            this.cboTrangThaiPhong = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiPhong = new System.Windows.Forms.Label();
            this.nudSoCot = new System.Windows.Forms.NumericUpDown();
            this.lblSoCot = new System.Windows.Forms.Label();
            this.nudSoHang = new System.Windows.Forms.NumericUpDown();
            this.lblSoHang = new System.Windows.Forms.Label();
            this.cboLoaiPhong = new System.Windows.Forms.ComboBox();
            this.lblLoaiPhong = new System.Windows.Forms.Label();
            this.txtTenPhong = new System.Windows.Forms.TextBox();
            this.lblTenPhong = new System.Windows.Forms.Label();
            this.cboRapChieu = new System.Windows.Forms.ComboBox();
            this.lblRapChieu = new System.Windows.Forms.Label();
            this.txtMaPhong = new System.Windows.Forms.TextBox();
            this.lblMaPhong = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlSoDoGhe = new System.Windows.Forms.Panel();
            this.pnlEditGhe = new System.Windows.Forms.Panel();
            this.btnCapNhatGhe = new System.Windows.Forms.Button();
            this.cboTrangThaiGhe = new System.Windows.Forms.ComboBox();
            this.lblTTGhe = new System.Windows.Forms.Label();
            this.lblPhuThuVal = new System.Windows.Forms.Label();
            this.lblPhuThu = new System.Windows.Forms.Label();
            this.cboLoaiGhe = new System.Windows.Forms.ComboBox();
            this.lblLoaiGhe = new System.Windows.Forms.Label();
            this.lblGheDangChon = new System.Windows.Forms.Label();
            this.lblTxtHong = new System.Windows.Forms.Label();
            this.lblBoxHong = new System.Windows.Forms.Label();
            this.lblTxtDoi = new System.Windows.Forms.Label();
            this.lblBoxDoi = new System.Windows.Forms.Label();
            this.lblTxtVIP = new System.Windows.Forms.Label();
            this.lblBoxVIP = new System.Windows.Forms.Label();
            this.lblTxtThuong = new System.Windows.Forms.Label();
            this.lblBoxThuong = new System.Windows.Forms.Label();
            this.pnlRightTop = new System.Windows.Forms.Panel();
            this.lblManHinh = new System.Windows.Forms.Label();
            this.lblThongKeGhe = new System.Windows.Forms.Label();
            this.lblTenPhongDangXem = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongChieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoCot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoHang)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.pnlEditGhe.SuspendLayout();
            this.pnlRightTop.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlTop.Controls.Add(this.btnXuatReport);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1050, 56);
            this.pnlTop.TabIndex = 0;
            //
            // btnXuatReport
            //
            this.btnXuatReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnXuatReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatReport.FlatAppearance.BorderSize = 0;
            this.btnXuatReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuatReport.ForeColor = System.Drawing.Color.White;
            this.btnXuatReport.Location = new System.Drawing.Point(882, 11);
            this.btnXuatReport.Name = "btnXuatReport";
            this.btnXuatReport.Size = new System.Drawing.Size(150, 34);
            this.btnXuatReport.TabIndex = 1;
            this.btnXuatReport.Text = "Xuất Report 3";
            this.btnXuatReport.UseVisualStyleBackColor = false;
            this.btnXuatReport.Click += new System.EventHandler(this.btnXuatReport_Click);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(344, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ PHÒNG CHIẾU & SƠ ĐỒ GHẾ";
            //
            // pnlLeft
            //
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.dgvPhongChieu);
            this.pnlLeft.Controls.Add(this.lblDsPhong);
            this.pnlLeft.Controls.Add(this.btnSinhGhe);
            this.pnlLeft.Controls.Add(this.btnLamMoi);
            this.pnlLeft.Controls.Add(this.btnXoaPhong);
            this.pnlLeft.Controls.Add(this.btnSuaPhong);
            this.pnlLeft.Controls.Add(this.btnThemPhong);
            this.pnlLeft.Controls.Add(this.cboTrangThaiPhong);
            this.pnlLeft.Controls.Add(this.lblTrangThaiPhong);
            this.pnlLeft.Controls.Add(this.nudSoCot);
            this.pnlLeft.Controls.Add(this.lblSoCot);
            this.pnlLeft.Controls.Add(this.nudSoHang);
            this.pnlLeft.Controls.Add(this.lblSoHang);
            this.pnlLeft.Controls.Add(this.cboLoaiPhong);
            this.pnlLeft.Controls.Add(this.lblLoaiPhong);
            this.pnlLeft.Controls.Add(this.txtTenPhong);
            this.pnlLeft.Controls.Add(this.lblTenPhong);
            this.pnlLeft.Controls.Add(this.cboRapChieu);
            this.pnlLeft.Controls.Add(this.lblRapChieu);
            this.pnlLeft.Controls.Add(this.txtMaPhong);
            this.pnlLeft.Controls.Add(this.lblMaPhong);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 56);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(420, 624);
            this.pnlLeft.TabIndex = 1;
            //
            // dgvPhongChieu
            //
            this.dgvPhongChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPhongChieu.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhongChieu.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvPhongChieu.ColumnHeadersHeight = 32;
            this.dgvPhongChieu.Location = new System.Drawing.Point(16, 322);
            this.dgvPhongChieu.Name = "dgvPhongChieu";
            this.dgvPhongChieu.Size = new System.Drawing.Size(388, 286);
            this.dgvPhongChieu.TabIndex = 20;
            this.dgvPhongChieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhongChieu_CellClick);
            //
            // lblDsPhong
            //
            this.lblDsPhong.AutoSize = true;
            this.lblDsPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDsPhong.Location = new System.Drawing.Point(16, 298);
            this.lblDsPhong.Name = "lblDsPhong";
            this.lblDsPhong.Size = new System.Drawing.Size(156, 17);
            this.lblDsPhong.TabIndex = 19;
            this.lblDsPhong.Text = "Danh sách phòng chiếu:";
            //
            // btnSinhGhe
            //
            this.btnSinhGhe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnSinhGhe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSinhGhe.FlatAppearance.BorderSize = 0;
            this.btnSinhGhe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSinhGhe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSinhGhe.ForeColor = System.Drawing.Color.White;
            this.btnSinhGhe.Location = new System.Drawing.Point(16, 254);
            this.btnSinhGhe.Name = "btnSinhGhe";
            this.btnSinhGhe.Size = new System.Drawing.Size(388, 34);
            this.btnSinhGhe.TabIndex = 18;
            this.btnSinhGhe.Text = "Sinh lại sơ đồ ghế";
            this.btnSinhGhe.UseVisualStyleBackColor = false;
            this.btnSinhGhe.Click += new System.EventHandler(this.btnSinhGhe_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(312, 212);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(92, 34);
            this.btnLamMoi.TabIndex = 17;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnXoaPhong
            //
            this.btnXoaPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnXoaPhong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaPhong.FlatAppearance.BorderSize = 0;
            this.btnXoaPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaPhong.ForeColor = System.Drawing.Color.White;
            this.btnXoaPhong.Location = new System.Drawing.Point(213, 212);
            this.btnXoaPhong.Name = "btnXoaPhong";
            this.btnXoaPhong.Size = new System.Drawing.Size(92, 34);
            this.btnXoaPhong.TabIndex = 16;
            this.btnXoaPhong.Text = "Xóa";
            this.btnXoaPhong.UseVisualStyleBackColor = false;
            this.btnXoaPhong.Click += new System.EventHandler(this.btnXoaPhong_Click);
            //
            // btnSuaPhong
            //
            this.btnSuaPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSuaPhong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaPhong.FlatAppearance.BorderSize = 0;
            this.btnSuaPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSuaPhong.ForeColor = System.Drawing.Color.White;
            this.btnSuaPhong.Location = new System.Drawing.Point(114, 212);
            this.btnSuaPhong.Name = "btnSuaPhong";
            this.btnSuaPhong.Size = new System.Drawing.Size(92, 34);
            this.btnSuaPhong.TabIndex = 15;
            this.btnSuaPhong.Text = "Sửa";
            this.btnSuaPhong.UseVisualStyleBackColor = false;
            this.btnSuaPhong.Click += new System.EventHandler(this.btnSuaPhong_Click);
            //
            // btnThemPhong
            //
            this.btnThemPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnThemPhong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemPhong.FlatAppearance.BorderSize = 0;
            this.btnThemPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemPhong.ForeColor = System.Drawing.Color.White;
            this.btnThemPhong.Location = new System.Drawing.Point(16, 212);
            this.btnThemPhong.Name = "btnThemPhong";
            this.btnThemPhong.Size = new System.Drawing.Size(92, 34);
            this.btnThemPhong.TabIndex = 14;
            this.btnThemPhong.Text = "Thêm";
            this.btnThemPhong.UseVisualStyleBackColor = false;
            this.btnThemPhong.Click += new System.EventHandler(this.btnThemPhong_Click);
            //
            // cboTrangThaiPhong
            //
            this.cboTrangThaiPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiPhong.FormattingEnabled = true;
            this.cboTrangThaiPhong.Location = new System.Drawing.Point(118, 172);
            this.cboTrangThaiPhong.Name = "cboTrangThaiPhong";
            this.cboTrangThaiPhong.Size = new System.Drawing.Size(286, 25);
            this.cboTrangThaiPhong.TabIndex = 13;
            //
            // lblTrangThaiPhong
            //
            this.lblTrangThaiPhong.AutoSize = true;
            this.lblTrangThaiPhong.Location = new System.Drawing.Point(16, 175);
            this.lblTrangThaiPhong.Name = "lblTrangThaiPhong";
            this.lblTrangThaiPhong.Size = new System.Drawing.Size(70, 17);
            this.lblTrangThaiPhong.TabIndex = 12;
            this.lblTrangThaiPhong.Text = "Trạng thái:";
            //
            // nudSoCot
            //
            this.nudSoCot.Location = new System.Drawing.Point(298, 140);
            this.nudSoCot.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudSoCot.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoCot.Name = "nudSoCot";
            this.nudSoCot.Size = new System.Drawing.Size(106, 25);
            this.nudSoCot.TabIndex = 11;
            this.nudSoCot.Value = new decimal(new int[] { 5, 0, 0, 0 });
            //
            // lblSoCot
            //
            this.lblSoCot.AutoSize = true;
            this.lblSoCot.Location = new System.Drawing.Point(236, 143);
            this.lblSoCot.Name = "lblSoCot";
            this.lblSoCot.Size = new System.Drawing.Size(49, 17);
            this.lblSoCot.TabIndex = 10;
            this.lblSoCot.Text = "Số cột:";
            //
            // nudSoHang
            //
            this.nudSoHang.Location = new System.Drawing.Point(118, 140);
            this.nudSoHang.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            this.nudSoHang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoHang.Name = "nudSoHang";
            this.nudSoHang.Size = new System.Drawing.Size(96, 25);
            this.nudSoHang.TabIndex = 9;
            this.nudSoHang.Value = new decimal(new int[] { 4, 0, 0, 0 });
            //
            // lblSoHang
            //
            this.lblSoHang.AutoSize = true;
            this.lblSoHang.Location = new System.Drawing.Point(16, 143);
            this.lblSoHang.Name = "lblSoHang";
            this.lblSoHang.Size = new System.Drawing.Size(60, 17);
            this.lblSoHang.TabIndex = 8;
            this.lblSoHang.Text = "Số hàng:";
            //
            // cboLoaiPhong
            //
            this.cboLoaiPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiPhong.FormattingEnabled = true;
            this.cboLoaiPhong.Location = new System.Drawing.Point(118, 108);
            this.cboLoaiPhong.Name = "cboLoaiPhong";
            this.cboLoaiPhong.Size = new System.Drawing.Size(286, 25);
            this.cboLoaiPhong.TabIndex = 7;
            //
            // lblLoaiPhong
            //
            this.lblLoaiPhong.AutoSize = true;
            this.lblLoaiPhong.Location = new System.Drawing.Point(16, 111);
            this.lblLoaiPhong.Name = "lblLoaiPhong";
            this.lblLoaiPhong.Size = new System.Drawing.Size(77, 17);
            this.lblLoaiPhong.TabIndex = 6;
            this.lblLoaiPhong.Text = "Loại phòng:";
            //
            // txtTenPhong
            //
            this.txtTenPhong.Location = new System.Drawing.Point(118, 76);
            this.txtTenPhong.Name = "txtTenPhong";
            this.txtTenPhong.Size = new System.Drawing.Size(286, 25);
            this.txtTenPhong.TabIndex = 5;
            //
            // lblTenPhong
            //
            this.lblTenPhong.AutoSize = true;
            this.lblTenPhong.Location = new System.Drawing.Point(16, 79);
            this.lblTenPhong.Name = "lblTenPhong";
            this.lblTenPhong.Size = new System.Drawing.Size(73, 17);
            this.lblTenPhong.TabIndex = 4;
            this.lblTenPhong.Text = "Tên phòng:";
            //
            // cboRapChieu
            //
            this.cboRapChieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRapChieu.FormattingEnabled = true;
            this.cboRapChieu.Location = new System.Drawing.Point(118, 44);
            this.cboRapChieu.Name = "cboRapChieu";
            this.cboRapChieu.Size = new System.Drawing.Size(286, 25);
            this.cboRapChieu.TabIndex = 3;
            //
            // lblRapChieu
            //
            this.lblRapChieu.AutoSize = true;
            this.lblRapChieu.Location = new System.Drawing.Point(16, 47);
            this.lblRapChieu.Name = "lblRapChieu";
            this.lblRapChieu.Size = new System.Drawing.Size(69, 17);
            this.lblRapChieu.TabIndex = 2;
            this.lblRapChieu.Text = "Rạp chiếu:";
            //
            // txtMaPhong
            //
            this.txtMaPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtMaPhong.Location = new System.Drawing.Point(118, 12);
            this.txtMaPhong.Name = "txtMaPhong";
            this.txtMaPhong.ReadOnly = true;
            this.txtMaPhong.Size = new System.Drawing.Size(286, 25);
            this.txtMaPhong.TabIndex = 1;
            this.txtMaPhong.Text = "(Tự động)";
            //
            // lblMaPhong
            //
            this.lblMaPhong.AutoSize = true;
            this.lblMaPhong.Location = new System.Drawing.Point(16, 15);
            this.lblMaPhong.Name = "lblMaPhong";
            this.lblMaPhong.Size = new System.Drawing.Size(70, 17);
            this.lblMaPhong.TabIndex = 0;
            this.lblMaPhong.Text = "Mã phòng:";
            //
            // pnlRight
            //
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlRight.Controls.Add(this.pnlSoDoGhe);
            this.pnlRight.Controls.Add(this.pnlEditGhe);
            this.pnlRight.Controls.Add(this.pnlRightTop);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(420, 56);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(630, 624);
            this.pnlRight.TabIndex = 2;
            //
            // pnlSoDoGhe
            //
            this.pnlSoDoGhe.AutoScroll = true;
            this.pnlSoDoGhe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlSoDoGhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoDoGhe.Location = new System.Drawing.Point(0, 96);
            this.pnlSoDoGhe.Name = "pnlSoDoGhe";
            this.pnlSoDoGhe.Size = new System.Drawing.Size(630, 412);
            this.pnlSoDoGhe.TabIndex = 2;
            //
            // pnlEditGhe
            //
            this.pnlEditGhe.BackColor = System.Drawing.Color.White;
            this.pnlEditGhe.Controls.Add(this.btnCapNhatGhe);
            this.pnlEditGhe.Controls.Add(this.cboTrangThaiGhe);
            this.pnlEditGhe.Controls.Add(this.lblTTGhe);
            this.pnlEditGhe.Controls.Add(this.lblPhuThuVal);
            this.pnlEditGhe.Controls.Add(this.lblPhuThu);
            this.pnlEditGhe.Controls.Add(this.cboLoaiGhe);
            this.pnlEditGhe.Controls.Add(this.lblLoaiGhe);
            this.pnlEditGhe.Controls.Add(this.lblGheDangChon);
            this.pnlEditGhe.Controls.Add(this.lblTxtHong);
            this.pnlEditGhe.Controls.Add(this.lblBoxHong);
            this.pnlEditGhe.Controls.Add(this.lblTxtDoi);
            this.pnlEditGhe.Controls.Add(this.lblBoxDoi);
            this.pnlEditGhe.Controls.Add(this.lblTxtVIP);
            this.pnlEditGhe.Controls.Add(this.lblBoxVIP);
            this.pnlEditGhe.Controls.Add(this.lblTxtThuong);
            this.pnlEditGhe.Controls.Add(this.lblBoxThuong);
            this.pnlEditGhe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEditGhe.Location = new System.Drawing.Point(0, 508);
            this.pnlEditGhe.Name = "pnlEditGhe";
            this.pnlEditGhe.Size = new System.Drawing.Size(630, 116);
            this.pnlEditGhe.TabIndex = 1;
            //
            // btnCapNhatGhe
            //
            this.btnCapNhatGhe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCapNhatGhe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatGhe.FlatAppearance.BorderSize = 0;
            this.btnCapNhatGhe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatGhe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCapNhatGhe.ForeColor = System.Drawing.Color.White;
            this.btnCapNhatGhe.Location = new System.Drawing.Point(466, 65);
            this.btnCapNhatGhe.Name = "btnCapNhatGhe";
            this.btnCapNhatGhe.Size = new System.Drawing.Size(138, 33);
            this.btnCapNhatGhe.TabIndex = 15;
            this.btnCapNhatGhe.Text = "Cập nhật ghế";
            this.btnCapNhatGhe.UseVisualStyleBackColor = false;
            this.btnCapNhatGhe.Click += new System.EventHandler(this.btnCapNhatGhe_Click);
            //
            // cboTrangThaiGhe
            //
            this.cboTrangThaiGhe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiGhe.FormattingEnabled = true;
            this.cboTrangThaiGhe.Location = new System.Drawing.Point(342, 69);
            this.cboTrangThaiGhe.Name = "cboTrangThaiGhe";
            this.cboTrangThaiGhe.Size = new System.Drawing.Size(108, 25);
            this.cboTrangThaiGhe.TabIndex = 14;
            //
            // lblTTGhe
            //
            this.lblTTGhe.AutoSize = true;
            this.lblTTGhe.Location = new System.Drawing.Point(316, 72);
            this.lblTTGhe.Name = "lblTTGhe";
            this.lblTTGhe.Size = new System.Drawing.Size(27, 17);
            this.lblTTGhe.TabIndex = 13;
            this.lblTTGhe.Text = "TT:";
            //
            // lblPhuThuVal
            //
            this.lblPhuThuVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhuThuVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.lblPhuThuVal.Location = new System.Drawing.Point(236, 72);
            this.lblPhuThuVal.Name = "lblPhuThuVal";
            this.lblPhuThuVal.Size = new System.Drawing.Size(74, 19);
            this.lblPhuThuVal.TabIndex = 12;
            this.lblPhuThuVal.Text = "+0 đ";
            //
            // lblPhuThu
            //
            this.lblPhuThu.AutoSize = true;
            this.lblPhuThu.Location = new System.Drawing.Point(178, 72);
            this.lblPhuThu.Name = "lblPhuThu";
            this.lblPhuThu.Size = new System.Drawing.Size(58, 17);
            this.lblPhuThu.TabIndex = 11;
            this.lblPhuThu.Text = "Phụ thu:";
            //
            // cboLoaiGhe
            //
            this.cboLoaiGhe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiGhe.FormattingEnabled = true;
            this.cboLoaiGhe.Location = new System.Drawing.Point(50, 69);
            this.cboLoaiGhe.Name = "cboLoaiGhe";
            this.cboLoaiGhe.Size = new System.Drawing.Size(118, 25);
            this.cboLoaiGhe.TabIndex = 10;
            this.cboLoaiGhe.SelectedIndexChanged += new System.EventHandler(this.cboLoaiGhe_SelectedIndexChanged);
            //
            // lblLoaiGhe
            //
            this.lblLoaiGhe.AutoSize = true;
            this.lblLoaiGhe.Location = new System.Drawing.Point(14, 72);
            this.lblLoaiGhe.Name = "lblLoaiGhe";
            this.lblLoaiGhe.Size = new System.Drawing.Size(37, 17);
            this.lblLoaiGhe.TabIndex = 9;
            this.lblLoaiGhe.Text = "Loại:";
            //
            // lblGheDangChon
            //
            this.lblGheDangChon.AutoSize = true;
            this.lblGheDangChon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGheDangChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lblGheDangChon.Location = new System.Drawing.Point(14, 40);
            this.lblGheDangChon.Name = "lblGheDangChon";
            this.lblGheDangChon.Size = new System.Drawing.Size(277, 17);
            this.lblGheDangChon.TabIndex = 8;
            this.lblGheDangChon.Text = "Chưa chọn ghế (nhấn vào 1 ghế trên sơ đồ)";
            //
            // lblTxtHong
            //
            this.lblTxtHong.AutoSize = true;
            this.lblTxtHong.Location = new System.Drawing.Point(280, 12);
            this.lblTxtHong.Name = "lblTxtHong";
            this.lblTxtHong.Size = new System.Drawing.Size(39, 17);
            this.lblTxtHong.TabIndex = 7;
            this.lblTxtHong.Text = "Hỏng";
            //
            // lblBoxHong
            //
            this.lblBoxHong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblBoxHong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBoxHong.Location = new System.Drawing.Point(256, 13);
            this.lblBoxHong.Name = "lblBoxHong";
            this.lblBoxHong.Size = new System.Drawing.Size(18, 14);
            this.lblBoxHong.TabIndex = 6;
            //
            // lblTxtDoi
            //
            this.lblTxtDoi.AutoSize = true;
            this.lblTxtDoi.Location = new System.Drawing.Point(208, 12);
            this.lblTxtDoi.Name = "lblTxtDoi";
            this.lblTxtDoi.Size = new System.Drawing.Size(28, 17);
            this.lblTxtDoi.TabIndex = 5;
            this.lblTxtDoi.Text = "Đôi";
            //
            // lblBoxDoi
            //
            this.lblBoxDoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(72)))), ((int)(((byte)(153)))));
            this.lblBoxDoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBoxDoi.Location = new System.Drawing.Point(184, 13);
            this.lblBoxDoi.Name = "lblBoxDoi";
            this.lblBoxDoi.Size = new System.Drawing.Size(18, 14);
            this.lblBoxDoi.TabIndex = 4;
            //
            // lblTxtVIP
            //
            this.lblTxtVIP.AutoSize = true;
            this.lblTxtVIP.Location = new System.Drawing.Point(138, 12);
            this.lblTxtVIP.Name = "lblTxtVIP";
            this.lblTxtVIP.Size = new System.Drawing.Size(28, 17);
            this.lblTxtVIP.TabIndex = 3;
            this.lblTxtVIP.Text = "VIP";
            //
            // lblBoxVIP
            //
            this.lblBoxVIP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblBoxVIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBoxVIP.Location = new System.Drawing.Point(114, 13);
            this.lblBoxVIP.Name = "lblBoxVIP";
            this.lblBoxVIP.Size = new System.Drawing.Size(18, 14);
            this.lblBoxVIP.TabIndex = 2;
            //
            // lblTxtThuong
            //
            this.lblTxtThuong.AutoSize = true;
            this.lblTxtThuong.Location = new System.Drawing.Point(38, 12);
            this.lblTxtThuong.Name = "lblTxtThuong";
            this.lblTxtThuong.Size = new System.Drawing.Size(55, 17);
            this.lblTxtThuong.TabIndex = 1;
            this.lblTxtThuong.Text = "Thường";
            //
            // lblBoxThuong
            //
            this.lblBoxThuong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblBoxThuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBoxThuong.Location = new System.Drawing.Point(14, 13);
            this.lblBoxThuong.Name = "lblBoxThuong";
            this.lblBoxThuong.Size = new System.Drawing.Size(18, 14);
            this.lblBoxThuong.TabIndex = 0;
            //
            // pnlRightTop
            //
            this.pnlRightTop.Controls.Add(this.lblManHinh);
            this.pnlRightTop.Controls.Add(this.lblThongKeGhe);
            this.pnlRightTop.Controls.Add(this.lblTenPhongDangXem);
            this.pnlRightTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRightTop.Location = new System.Drawing.Point(0, 0);
            this.pnlRightTop.Name = "pnlRightTop";
            this.pnlRightTop.Size = new System.Drawing.Size(630, 96);
            this.pnlRightTop.TabIndex = 0;
            //
            // lblManHinh
            //
            this.lblManHinh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblManHinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblManHinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblManHinh.ForeColor = System.Drawing.Color.White;
            this.lblManHinh.Location = new System.Drawing.Point(40, 62);
            this.lblManHinh.Name = "lblManHinh";
            this.lblManHinh.Size = new System.Drawing.Size(550, 26);
            this.lblManHinh.TabIndex = 2;
            this.lblManHinh.Text = "MÀN HÌNH CHIẾU";
            this.lblManHinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblThongKeGhe
            //
            this.lblThongKeGhe.AutoSize = true;
            this.lblThongKeGhe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblThongKeGhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblThongKeGhe.Location = new System.Drawing.Point(18, 36);
            this.lblThongKeGhe.Name = "lblThongKeGhe";
            this.lblThongKeGhe.Size = new System.Drawing.Size(74, 15);
            this.lblThongKeGhe.TabIndex = 1;
            this.lblThongKeGhe.Text = "Tổng: 0 ghế";
            //
            // lblTenPhongDangXem
            //
            this.lblTenPhongDangXem.AutoSize = true;
            this.lblTenPhongDangXem.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTenPhongDangXem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTenPhongDangXem.Location = new System.Drawing.Point(18, 10);
            this.lblTenPhongDangXem.Name = "lblTenPhongDangXem";
            this.lblTenPhongDangXem.Size = new System.Drawing.Size(87, 21);
            this.lblTenPhongDangXem.TabIndex = 0;
            this.lblTenPhongDangXem.Text = "Sơ đồ ghế:";
            //
            // frmPhongGhe
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 680);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmPhongGhe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý phòng chiếu & sơ đồ ghế";
            this.Load += new System.EventHandler(this.frmPhongGhe_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongChieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoCot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoHang)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.pnlEditGhe.ResumeLayout(false);
            this.pnlEditGhe.PerformLayout();
            this.pnlRightTop.ResumeLayout(false);
            this.pnlRightTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnXuatReport;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblMaPhong;
        private System.Windows.Forms.TextBox txtMaPhong;
        private System.Windows.Forms.Label lblRapChieu;
        private System.Windows.Forms.ComboBox cboRapChieu;
        private System.Windows.Forms.Label lblTenPhong;
        private System.Windows.Forms.TextBox txtTenPhong;
        private System.Windows.Forms.Label lblLoaiPhong;
        private System.Windows.Forms.ComboBox cboLoaiPhong;
        private System.Windows.Forms.Label lblSoHang;
        private System.Windows.Forms.NumericUpDown nudSoHang;
        private System.Windows.Forms.Label lblSoCot;
        private System.Windows.Forms.NumericUpDown nudSoCot;
        private System.Windows.Forms.Label lblTrangThaiPhong;
        private System.Windows.Forms.ComboBox cboTrangThaiPhong;
        private System.Windows.Forms.Button btnThemPhong;
        private System.Windows.Forms.Button btnSuaPhong;
        private System.Windows.Forms.Button btnXoaPhong;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnSinhGhe;
        private System.Windows.Forms.Label lblDsPhong;
        private System.Windows.Forms.DataGridView dgvPhongChieu;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlRightTop;
        private System.Windows.Forms.Label lblTenPhongDangXem;
        private System.Windows.Forms.Label lblThongKeGhe;
        private System.Windows.Forms.Label lblManHinh;
        private System.Windows.Forms.Panel pnlEditGhe;
        private System.Windows.Forms.Label lblBoxThuong;
        private System.Windows.Forms.Label lblTxtThuong;
        private System.Windows.Forms.Label lblBoxVIP;
        private System.Windows.Forms.Label lblTxtVIP;
        private System.Windows.Forms.Label lblBoxDoi;
        private System.Windows.Forms.Label lblTxtDoi;
        private System.Windows.Forms.Label lblBoxHong;
        private System.Windows.Forms.Label lblTxtHong;
        private System.Windows.Forms.Label lblGheDangChon;
        private System.Windows.Forms.Label lblLoaiGhe;
        private System.Windows.Forms.ComboBox cboLoaiGhe;
        private System.Windows.Forms.Label lblPhuThu;
        private System.Windows.Forms.Label lblPhuThuVal;
        private System.Windows.Forms.Label lblTTGhe;
        private System.Windows.Forms.ComboBox cboTrangThaiGhe;
        private System.Windows.Forms.Button btnCapNhatGhe;
        private System.Windows.Forms.Panel pnlSoDoGhe;
    }
}