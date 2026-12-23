namespace CinemaManagement
{
    partial class frmPhim
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMaPhim = new Label();
            txtMaPhim = new TextBox();
            txtTenPhim = new TextBox();
            lblTenPhim = new Label();
            lblTheLoai = new Label();
            cboTheLoai = new ComboBox();
            lblThoiLuong = new Label();
            numThoiLuong = new NumericUpDown();
            dtpKhoiChieu = new DateTimePicker();
            lblKhoiChieu = new Label();
            lblKetThuc = new Label();
            dtpKetThuc = new DateTimePicker();
            cboDoTuoi = new ComboBox();
            lblDoTuoi = new Label();
            txtDaoDien = new TextBox();
            lblDaoDien = new Label();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            cboTrangThai = new ComboBox();
            lblTrangThai = new Label();
            groupBox1 = new GroupBox();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            dgvPhim = new DataGridView();
            groupBox2 = new GroupBox();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            cboLocTheLoai = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numThoiLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhim).BeginInit();
            groupBox2.SuspendLayout();
            // 
            // lblMaPhim
            // 
            lblMaPhim.AutoSize = true;
            lblMaPhim.Location = new Point(19, 15);
            lblMaPhim.Name = "lblMaPhim";
            lblMaPhim.Size = new Size(55, 15);
            lblMaPhim.TabIndex = 0;
            lblMaPhim.Text = "Mã Phim";
            // 
            // txtMaPhim
            // 
            txtMaPhim.Location = new Point(80, 12);
            txtMaPhim.Name = "txtMaPhim";
            txtMaPhim.Size = new Size(100, 23);
            txtMaPhim.TabIndex = 1;
            // 
            // txtTenPhim
            // 
            txtTenPhim.Location = new Point(302, 15);
            txtTenPhim.Name = "txtTenPhim";
            txtTenPhim.Size = new Size(254, 23);
            txtTenPhim.TabIndex = 3;
            // 
            // lblTenPhim
            // 
            lblTenPhim.AutoSize = true;
            lblTenPhim.Location = new Point(239, 20);
            lblTenPhim.Name = "lblTenPhim";
            lblTenPhim.Size = new Size(57, 15);
            lblTenPhim.TabIndex = 2;
            lblTenPhim.Text = "Tên Phim";
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Location = new Point(598, 18);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(49, 15);
            lblTheLoai.TabIndex = 4;
            lblTheLoai.Text = "Thể loại";
            // 
            // cboTheLoai
            // 
            cboTheLoai.FormattingEnabled = true;
            cboTheLoai.Location = new Point(653, 15);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(121, 23);
            cboTheLoai.TabIndex = 5;
            // 
            // lblThoiLuong
            // 
            lblThoiLuong.AutoSize = true;
            lblThoiLuong.Location = new Point(16, 84);
            lblThoiLuong.Name = "lblThoiLuong";
            lblThoiLuong.Size = new Size(65, 15);
            lblThoiLuong.TabIndex = 6;
            lblThoiLuong.Text = "Thời lượng";
            // 
            // numThoiLuong
            // 
            numThoiLuong.Location = new Point(90, 82);
            numThoiLuong.Name = "numThoiLuong";
            numThoiLuong.Size = new Size(120, 23);
            numThoiLuong.TabIndex = 7;
            // 
            // dtpKhoiChieu
            // 
            dtpKhoiChieu.Location = new Point(343, 56);
            dtpKhoiChieu.Name = "dtpKhoiChieu";
            dtpKhoiChieu.Size = new Size(200, 23);
            dtpKhoiChieu.TabIndex = 8;
            // 
            // lblKhoiChieu
            // 
            lblKhoiChieu.AutoSize = true;
            lblKhoiChieu.Location = new Point(274, 62);
            lblKhoiChieu.Name = "lblKhoiChieu";
            lblKhoiChieu.Size = new Size(63, 15);
            lblKhoiChieu.TabIndex = 9;
            lblKhoiChieu.Text = "Khởi chiếu";
            // 
            // lblKetThuc
            // 
            lblKetThuc.AutoSize = true;
            lblKetThuc.Location = new Point(274, 107);
            lblKetThuc.Name = "lblKetThuc";
            lblKetThuc.Size = new Size(51, 15);
            lblKetThuc.TabIndex = 11;
            lblKetThuc.Text = "Kết thúc";
            // 
            // dtpKetThuc
            // 
            dtpKetThuc.Location = new Point(343, 101);
            dtpKetThuc.Name = "dtpKetThuc";
            dtpKetThuc.Size = new Size(200, 23);
            dtpKetThuc.TabIndex = 10;
            // 
            // cboDoTuoi
            // 
            cboDoTuoi.FormattingEnabled = true;
            cboDoTuoi.Location = new Point(81, 183);
            cboDoTuoi.Name = "cboDoTuoi";
            cboDoTuoi.Size = new Size(121, 23);
            cboDoTuoi.TabIndex = 13;
            // 
            // lblDoTuoi
            // 
            lblDoTuoi.AutoSize = true;
            lblDoTuoi.Location = new Point(29, 186);
            lblDoTuoi.Name = "lblDoTuoi";
            lblDoTuoi.Size = new Size(46, 15);
            lblDoTuoi.TabIndex = 12;
            lblDoTuoi.Text = "Độ tuổi";
            // 
            // txtDaoDien
            // 
            txtDaoDien.Location = new Point(302, 183);
            txtDaoDien.Name = "txtDaoDien";
            txtDaoDien.Size = new Size(134, 23);
            txtDaoDien.TabIndex = 15;
            // 
            // lblDaoDien
            // 
            lblDaoDien.AutoSize = true;
            lblDaoDien.Location = new Point(242, 186);
            lblDaoDien.Name = "lblDaoDien";
            lblDaoDien.Size = new Size(54, 15);
            lblDaoDien.TabIndex = 14;
            lblDaoDien.Text = "Đạo diễn";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(522, 186);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(252, 23);
            txtMoTa.TabIndex = 17;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(468, 189);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(38, 15);
            lblMoTa.TabIndex = 16;
            lblMoTa.Text = "Mô tả";
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(370, 233);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(121, 23);
            cboTrangThai.TabIndex = 19;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(304, 236);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(60, 15);
            lblTrangThai.TabIndex = 18;
            lblTrangThai.Text = "Trạng thái";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(29, 262);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(221, 88);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(123, 51);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 23);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(123, 22);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 2;
            btnSua.Text = "Chỉnh sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(17, 51);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(17, 22);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // dgvPhim
            // 
            dgvPhim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhim.Location = new Point(19, 365);
            dgvPhim.Name = "dgvPhim";
            dgvPhim.Size = new Size(755, 110);
            dgvPhim.TabIndex = 21;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboLocTheLoai);
            groupBox2.Controls.Add(btnTimKiem);
            groupBox2.Controls.Add(txtTimKiem);
            groupBox2.Location = new Point(335, 262);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(439, 88);
            groupBox2.TabIndex = 21;
            groupBox2.TabStop = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(17, 22);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(319, 23);
            txtTimKiem.TabIndex = 2;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(342, 22);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 23);
            btnTimKiem.TabIndex = 3;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // cboLocTheLoai
            // 
            cboLocTheLoai.FormattingEnabled = true;
            cboLocTheLoai.Location = new Point(17, 59);
            cboLocTheLoai.Name = "cboLocTheLoai";
            cboLocTheLoai.Size = new Size(319, 23);
            cboLocTheLoai.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 487);
            Controls.Add(groupBox2);
            Controls.Add(dgvPhim);
            Controls.Add(groupBox1);
            Controls.Add(cboTrangThai);
            Controls.Add(lblTrangThai);
            Controls.Add(txtMoTa);
            Controls.Add(lblMoTa);
            Controls.Add(txtDaoDien);
            Controls.Add(lblDaoDien);
            Controls.Add(cboDoTuoi);
            Controls.Add(lblDoTuoi);
            Controls.Add(lblKetThuc);
            Controls.Add(dtpKetThuc);
            Controls.Add(lblKhoiChieu);
            Controls.Add(dtpKhoiChieu);
            Controls.Add(numThoiLuong);
            Controls.Add(lblThoiLuong);
            Controls.Add(cboTheLoai);
            Controls.Add(lblTheLoai);
            Controls.Add(txtTenPhim);
            Controls.Add(lblTenPhim);
            Controls.Add(txtMaPhim);
            Controls.Add(lblMaPhim);
            Name = "Form1";
            Text = "Quản lý phim";
            ((System.ComponentModel.ISupportInitialize)numThoiLuong).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhim).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaPhim;
        private TextBox txtMaPhim;
        private TextBox txtTenPhim;
        private Label lblTenPhim;
        private Label lblTheLoai;
        private ComboBox cboTheLoai;
        private Label lblThoiLuong;
        private NumericUpDown numThoiLuong;
        private DateTimePicker dtpKhoiChieu;
        private Label lblKhoiChieu;
        private Label lblKetThuc;
        private DateTimePicker dtpKetThuc;
        private ComboBox cboDoTuoi;
        private Label lblDoTuoi;
        private TextBox txtDaoDien;
        private Label lblDaoDien;
        private TextBox txtMoTa;
        private Label lblMoTa;
        private ComboBox cboTrangThai;
        private Label lblTrangThai;
        private GroupBox groupBox1;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private DataGridView dgvPhim;
        private GroupBox groupBox2;
        private ComboBox cboLocTheLoai;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
    }
}
