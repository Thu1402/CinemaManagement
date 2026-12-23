namespace CinemaManagement
{
    partial class frmLichChieu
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
            dgvLichChieu = new DataGridView();
            txtMaSuat = new TextBox();
            lblMaSuat = new Label();
            cboPhim = new ComboBox();
            lblPhim = new Label();
            lblPhong = new Label();
            cboPhong = new ComboBox();
            dtpBatDau = new DateTimePicker();
            lblBatDau = new Label();
            lblKetThuc = new Label();
            dtpKetThuc = new DateTimePicker();
            lblGiaVeCoBan = new Label();
            numGiaVeCoBan = new NumericUpDown();
            lblDinhDang = new Label();
            cboDinhDang = new ComboBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            groupBox1 = new GroupBox();
            btnLocNgay = new Button();
            lblLocNgay = new Label();
            dtpLocNgay = new DateTimePicker();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnKiemTraTrung = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLichChieu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaVeCoBan).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLichChieu
            // 
            dgvLichChieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichChieu.Location = new Point(21, 303);
            dgvLichChieu.Name = "dgvLichChieu";
            dgvLichChieu.Size = new Size(755, 135);
            dgvLichChieu.TabIndex = 0;
            // 
            // txtMaSuat
            // 
            txtMaSuat.Location = new Point(76, 12);
            txtMaSuat.Name = "txtMaSuat";
            txtMaSuat.Size = new Size(100, 23);
            txtMaSuat.TabIndex = 1;
            // 
            // lblMaSuat
            // 
            lblMaSuat.AutoSize = true;
            lblMaSuat.Location = new Point(21, 15);
            lblMaSuat.Name = "lblMaSuat";
            lblMaSuat.Size = new Size(49, 15);
            lblMaSuat.TabIndex = 2;
            lblMaSuat.Text = "Mã suất";
            // 
            // cboPhim
            // 
            cboPhim.FormattingEnabled = true;
            cboPhim.Location = new Point(261, 12);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(160, 23);
            cboPhim.TabIndex = 3;
            // 
            // lblPhim
            // 
            lblPhim.AutoSize = true;
            lblPhim.Location = new Point(220, 15);
            lblPhim.Name = "lblPhim";
            lblPhim.Size = new Size(35, 15);
            lblPhim.TabIndex = 4;
            lblPhim.Text = "Phim";
            // 
            // lblPhong
            // 
            lblPhong.AutoSize = true;
            lblPhong.Location = new Point(458, 15);
            lblPhong.Name = "lblPhong";
            lblPhong.Size = new Size(42, 15);
            lblPhong.TabIndex = 6;
            lblPhong.Text = "Phòng";
            // 
            // cboPhong
            // 
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(506, 12);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(121, 23);
            cboPhong.TabIndex = 5;
            // 
            // dtpBatDau
            // 
            dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBatDau.Location = new Point(74, 73);
            dtpBatDau.Name = "dtpBatDau";
            dtpBatDau.Size = new Size(200, 23);
            dtpBatDau.TabIndex = 7;
            // 
            // lblBatDau
            // 
            lblBatDau.AutoSize = true;
            lblBatDau.Location = new Point(21, 79);
            lblBatDau.Name = "lblBatDau";
            lblBatDau.Size = new Size(47, 15);
            lblBatDau.TabIndex = 8;
            lblBatDau.Text = "Bắt đầu";
            // 
            // lblKetThuc
            // 
            lblKetThuc.AutoSize = true;
            lblKetThuc.Location = new Point(370, 79);
            lblKetThuc.Name = "lblKetThuc";
            lblKetThuc.Size = new Size(51, 15);
            lblKetThuc.TabIndex = 10;
            lblKetThuc.Text = "Kết thúc";
            // 
            // dtpKetThuc
            // 
            dtpKetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpKetThuc.Location = new Point(427, 73);
            dtpKetThuc.Name = "dtpKetThuc";
            dtpKetThuc.Size = new Size(200, 23);
            dtpKetThuc.TabIndex = 9;
            // 
            // lblGiaVeCoBan
            // 
            lblGiaVeCoBan.AutoSize = true;
            lblGiaVeCoBan.Location = new Point(21, 144);
            lblGiaVeCoBan.Name = "lblGiaVeCoBan";
            lblGiaVeCoBan.Size = new Size(39, 15);
            lblGiaVeCoBan.TabIndex = 11;
            lblGiaVeCoBan.Text = "Giá vé";
            // 
            // numGiaVeCoBan
            // 
            numGiaVeCoBan.Location = new Point(65, 142);
            numGiaVeCoBan.Name = "numGiaVeCoBan";
            numGiaVeCoBan.Size = new Size(120, 23);
            numGiaVeCoBan.TabIndex = 12;
            // 
            // lblDinhDang
            // 
            lblDinhDang.AutoSize = true;
            lblDinhDang.Location = new Point(220, 144);
            lblDinhDang.Name = "lblDinhDang";
            lblDinhDang.Size = new Size(62, 15);
            lblDinhDang.TabIndex = 14;
            lblDinhDang.Text = "Định dạng";
            // 
            // cboDinhDang
            // 
            cboDinhDang.FormattingEnabled = true;
            cboDinhDang.Location = new Point(288, 141);
            cboDinhDang.Name = "cboDinhDang";
            cboDinhDang.Size = new Size(121, 23);
            cboDinhDang.TabIndex = 13;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(440, 144);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(60, 15);
            lblTrangThai.TabIndex = 16;
            lblTrangThai.Text = "Trạng thái";
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(506, 141);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(121, 23);
            cboTrangThai.TabIndex = 15;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLocNgay);
            groupBox1.Controls.Add(lblLocNgay);
            groupBox1.Controls.Add(dtpLocNgay);
            groupBox1.Location = new Point(21, 193);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(336, 85);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            // 
            // btnLocNgay
            // 
            btnLocNgay.Location = new Point(126, 51);
            btnLocNgay.Name = "btnLocNgay";
            btnLocNgay.Size = new Size(75, 23);
            btnLocNgay.TabIndex = 20;
            btnLocNgay.Text = "Lọc";
            btnLocNgay.UseVisualStyleBackColor = true;
            // 
            // lblLocNgay
            // 
            lblLocNgay.AutoSize = true;
            lblLocNgay.Location = new Point(31, 28);
            lblLocNgay.Name = "lblLocNgay";
            lblLocNgay.Size = new Size(55, 15);
            lblLocNgay.TabIndex = 19;
            lblLocNgay.Text = "Lọc ngày";
            // 
            // dtpLocNgay
            // 
            dtpLocNgay.Location = new Point(92, 22);
            dtpLocNgay.Name = "dtpLocNgay";
            dtpLocNgay.Size = new Size(200, 23);
            dtpLocNgay.TabIndex = 18;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(440, 213);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 18;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(530, 213);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 19;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(440, 242);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 20;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(530, 242);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 23);
            btnLamMoi.TabIndex = 21;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnKiemTraTrung
            // 
            btnKiemTraTrung.Location = new Point(621, 230);
            btnKiemTraTrung.Name = "btnKiemTraTrung";
            btnKiemTraTrung.Size = new Size(155, 23);
            btnKiemTraTrung.TabIndex = 22;
            btnKiemTraTrung.Text = "Kiểm tra trùng";
            btnKiemTraTrung.UseVisualStyleBackColor = true;
            // 
            // frmLichChieu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKiemTraTrung);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(groupBox1);
            Controls.Add(lblTrangThai);
            Controls.Add(cboTrangThai);
            Controls.Add(lblDinhDang);
            Controls.Add(cboDinhDang);
            Controls.Add(numGiaVeCoBan);
            Controls.Add(lblGiaVeCoBan);
            Controls.Add(lblKetThuc);
            Controls.Add(dtpKetThuc);
            Controls.Add(lblBatDau);
            Controls.Add(dtpBatDau);
            Controls.Add(lblPhong);
            Controls.Add(cboPhong);
            Controls.Add(lblPhim);
            Controls.Add(cboPhim);
            Controls.Add(lblMaSuat);
            Controls.Add(txtMaSuat);
            Controls.Add(dgvLichChieu);
            Name = "frmLichChieu";
            Text = "Lịch chiếu";
            ((System.ComponentModel.ISupportInitialize)dgvLichChieu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaVeCoBan).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLichChieu;
        private TextBox txtMaSuat;
        private Label lblMaSuat;
        private ComboBox cboPhim;
        private Label lblPhim;
        private Label lblPhong;
        private ComboBox cboPhong;
        private DateTimePicker dtpBatDau;
        private Label lblBatDau;
        private Label lblKetThuc;
        private DateTimePicker dtpKetThuc;
        private Label lblGiaVeCoBan;
        private NumericUpDown numGiaVeCoBan;
        private Label lblDinhDang;
        private ComboBox cboDinhDang;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private GroupBox groupBox1;
        private Button btnLocNgay;
        private Label lblLocNgay;
        private DateTimePicker dtpLocNgay;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnKiemTraTrung;
    }
}