namespace CinemaManagement.CinemaManagement.GUI
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numLuong = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTKDangNhap = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboChucVu = new System.Windows.Forms.ComboBox();
            this.cboTrangThaiNV = new System.Windows.Forms.ComboBox();
            this.btnThemNV = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnUpdateNV = new System.Windows.Forms.Button();
            this.btnResetMKNV = new System.Windows.Forms.Button();
            this.btnKhoaTKNV = new System.Windows.Forms.Button();
            this.cboRapChieu = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtLoad = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.dtpNgayVaoLam);
            this.panel1.Controls.Add(this.cboRapChieu);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.cboTrangThaiNV);
            this.panel1.Controls.Add(this.cboChucVu);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtMatKhau);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtTKDangNhap);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtSDT);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.numLuong);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtHoTen);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtMaNV);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(10, 14);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1868, 562);
            this.panel1.TabIndex = 0;
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Location = new System.Drawing.Point(10, 713);
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.RowHeadersWidth = 102;
            this.dgvNhanVien.RowTemplate.Height = 40;
            this.dgvNhanVien.Size = new System.Drawing.Size(1866, 296);
            this.dgvNhanVien.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã Nhân viên";
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(29, 70);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.ReadOnly = true;
            this.txtMaNV.Size = new System.Drawing.Size(763, 38);
            this.txtMaNV.TabIndex = 1;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(896, 70);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(763, 38);
            this.txtHoTen.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(890, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 33);
            this.label2.TabIndex = 2;
            this.label2.Text = "Họ và Tên";
            // 
            // numLuong
            // 
            this.numLuong.Location = new System.Drawing.Point(896, 278);
            this.numLuong.Name = "numLuong";
            this.numLuong.Size = new System.Drawing.Size(763, 38);
            this.numLuong.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(890, 228);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(208, 33);
            this.label3.TabIndex = 6;
            this.label3.Text = "Lương cơ bản";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(23, 228);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(223, 33);
            this.label4.TabIndex = 4;
            this.label4.Text = "Chức vụ/Quyền";
            // 
            // txtTKDangNhap
            // 
            this.txtTKDangNhap.Location = new System.Drawing.Point(897, 393);
            this.txtTKDangNhap.Name = "txtTKDangNhap";
            this.txtTKDangNhap.Size = new System.Drawing.Size(763, 38);
            this.txtTKDangNhap.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(891, 346);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(298, 33);
            this.label5.TabIndex = 10;
            this.label5.Text = "Tài khoản đăng nhập";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(30, 393);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(763, 38);
            this.txtSDT.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(24, 346);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(192, 33);
            this.label6.TabIndex = 8;
            this.label6.Text = "Số điện thoại";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(890, 457);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(150, 33);
            this.label7.TabIndex = 14;
            this.label7.Text = "Trạng thái";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(29, 504);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(763, 38);
            this.txtMatKhau.TabIndex = 13;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(23, 457);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(139, 33);
            this.label8.TabIndex = 12;
            this.label8.Text = "Mật khẩu";
            // 
            // cboChucVu
            // 
            this.cboChucVu.FormattingEnabled = true;
            this.cboChucVu.Location = new System.Drawing.Point(29, 278);
            this.cboChucVu.Name = "cboChucVu";
            this.cboChucVu.Size = new System.Drawing.Size(763, 39);
            this.cboChucVu.TabIndex = 15;
            // 
            // cboTrangThaiNV
            // 
            this.cboTrangThaiNV.FormattingEnabled = true;
            this.cboTrangThaiNV.Location = new System.Drawing.Point(896, 504);
            this.cboTrangThaiNV.Name = "cboTrangThaiNV";
            this.cboTrangThaiNV.Size = new System.Drawing.Size(763, 39);
            this.cboTrangThaiNV.TabIndex = 16;
            // 
            // btnThemNV
            // 
            this.btnThemNV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnThemNV.BackColor = System.Drawing.Color.SteelBlue;
            this.btnThemNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemNV.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNV.ForeColor = System.Drawing.Color.White;
            this.btnThemNV.Location = new System.Drawing.Point(30, 23);
            this.btnThemNV.Name = "btnThemNV";
            this.btnThemNV.Size = new System.Drawing.Size(251, 75);
            this.btnThemNV.TabIndex = 0;
            this.btnThemNV.Text = "Thêm NV";
            this.btnThemNV.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnLoad);
            this.panel2.Controls.Add(this.txtLoad);
            this.panel2.Controls.Add(this.btnKhoaTKNV);
            this.panel2.Controls.Add(this.btnResetMKNV);
            this.panel2.Controls.Add(this.btnUpdateNV);
            this.panel2.Controls.Add(this.btnThemNV);
            this.panel2.Location = new System.Drawing.Point(10, 582);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1867, 119);
            this.panel2.TabIndex = 3;
            // 
            // btnUpdateNV
            // 
            this.btnUpdateNV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnUpdateNV.BackColor = System.Drawing.Color.Goldenrod;
            this.btnUpdateNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateNV.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateNV.ForeColor = System.Drawing.Color.White;
            this.btnUpdateNV.Location = new System.Drawing.Point(302, 23);
            this.btnUpdateNV.Name = "btnUpdateNV";
            this.btnUpdateNV.Size = new System.Drawing.Size(251, 75);
            this.btnUpdateNV.TabIndex = 1;
            this.btnUpdateNV.Text = "Cập nhật";
            this.btnUpdateNV.UseVisualStyleBackColor = false;
            // 
            // btnResetMKNV
            // 
            this.btnResetMKNV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnResetMKNV.BackColor = System.Drawing.Color.SlateGray;
            this.btnResetMKNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetMKNV.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetMKNV.ForeColor = System.Drawing.Color.White;
            this.btnResetMKNV.Location = new System.Drawing.Point(576, 24);
            this.btnResetMKNV.Name = "btnResetMKNV";
            this.btnResetMKNV.Size = new System.Drawing.Size(251, 75);
            this.btnResetMKNV.TabIndex = 2;
            this.btnResetMKNV.Text = "Reset Mật khẩu";
            this.btnResetMKNV.UseVisualStyleBackColor = false;
            // 
            // btnKhoaTKNV
            // 
            this.btnKhoaTKNV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnKhoaTKNV.BackColor = System.Drawing.Color.Brown;
            this.btnKhoaTKNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhoaTKNV.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKhoaTKNV.ForeColor = System.Drawing.Color.White;
            this.btnKhoaTKNV.Location = new System.Drawing.Point(846, 23);
            this.btnKhoaTKNV.Name = "btnKhoaTKNV";
            this.btnKhoaTKNV.Size = new System.Drawing.Size(251, 75);
            this.btnKhoaTKNV.TabIndex = 3;
            this.btnKhoaTKNV.Text = "Khóa tài khoản";
            this.btnKhoaTKNV.UseVisualStyleBackColor = false;
            // 
            // cboRapChieu
            // 
            this.cboRapChieu.FormattingEnabled = true;
            this.cboRapChieu.Location = new System.Drawing.Point(29, 175);
            this.cboRapChieu.Name = "cboRapChieu";
            this.cboRapChieu.Size = new System.Drawing.Size(763, 39);
            this.cboRapChieu.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(890, 125);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(198, 33);
            this.label9.TabIndex = 18;
            this.label9.Text = "Ngày vào làm";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(23, 125);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(150, 33);
            this.label10.TabIndex = 17;
            this.label10.Text = "Rạp chiếu";
            // 
            // txtLoad
            // 
            this.txtLoad.Location = new System.Drawing.Point(1222, 41);
            this.txtLoad.Name = "txtLoad";
            this.txtLoad.Size = new System.Drawing.Size(376, 38);
            this.txtLoad.TabIndex = 21;
            // 
            // btnLoad
            // 
            this.btnLoad.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLoad.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Arial", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(1625, 23);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(151, 75);
            this.btnLoad.TabIndex = 22;
            this.btnLoad.Text = "Tìm";
            this.btnLoad.UseVisualStyleBackColor = false;
            // 
            // dtpNgayVaoLam
            // 
            this.dtpNgayVaoLam.Location = new System.Drawing.Point(898, 176);
            this.dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            this.dtpNgayVaoLam.Size = new System.Drawing.Size(761, 38);
            this.dtpNgayVaoLam.TabIndex = 21;
            // 
            // frmNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1888, 1021);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.panel1);
            this.Name = "frmNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Nhân viên";
            this.Load += new System.EventHandler(this.frmNhanVien_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtTKDangNhap;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox numLuong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboTrangThaiNV;
        private System.Windows.Forms.ComboBox cboChucVu;
        private System.Windows.Forms.Button btnThemNV;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnKhoaTKNV;
        private System.Windows.Forms.Button btnResetMKNV;
        private System.Windows.Forms.Button btnUpdateNV;
        private System.Windows.Forms.ComboBox cboRapChieu;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.TextBox txtLoad;
        private System.Windows.Forms.DateTimePicker dtpNgayVaoLam;
    }
}