namespace CinemaManagement
{
    partial class frmBanVe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBanVe));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cboPhim = new System.Windows.Forms.ComboBox();
            this.dtpNgayChieu = new System.Windows.Forms.DateTimePicker();
            this.cboSuatChieu = new System.Windows.Forms.ComboBox();
            this.btnTimSuatChieu = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cboRap = new System.Windows.Forms.ComboBox();
            this.btnA1 = new System.Windows.Forms.Button();
            this.btnA2 = new System.Windows.Forms.Button();
            this.btnA3 = new System.Windows.Forms.Button();
            this.btnA4 = new System.Windows.Forms.Button();
            this.btnA5 = new System.Windows.Forms.Button();
            this.btnB1 = new System.Windows.Forms.Button();
            this.btnB2 = new System.Windows.Forms.Button();
            this.btnB3 = new System.Windows.Forms.Button();
            this.btnB4 = new System.Windows.Forms.Button();
            this.btnB5 = new System.Windows.Forms.Button();
            this.btnC1 = new System.Windows.Forms.Button();
            this.btnC2 = new System.Windows.Forms.Button();
            this.btnC3 = new System.Windows.Forms.Button();
            this.btnC4 = new System.Windows.Forms.Button();
            this.btnC5 = new System.Windows.Forms.Button();
            this.btnD1 = new System.Windows.Forms.Button();
            this.btnD2 = new System.Windows.Forms.Button();
            this.btnD3 = new System.Windows.Forms.Button();
            this.btnD4 = new System.Windows.Forms.Button();
            this.btnD5 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(294, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "BÁN VÉ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày chiếu: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Phim: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Suất chiếu: ";
            // 
            // cboPhim
            // 
            this.cboPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhim.FormattingEnabled = true;
            this.cboPhim.Location = new System.Drawing.Point(101, 58);
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.Size = new System.Drawing.Size(222, 24);
            this.cboPhim.TabIndex = 4;
            // 
            // dtpNgayChieu
            // 
            this.dtpNgayChieu.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayChieu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayChieu.Location = new System.Drawing.Point(103, 88);
            this.dtpNgayChieu.Name = "dtpNgayChieu";
            this.dtpNgayChieu.Size = new System.Drawing.Size(222, 22);
            this.dtpNgayChieu.TabIndex = 5;
            // 
            // cboSuatChieu
            // 
            this.cboSuatChieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSuatChieu.FormattingEnabled = true;
            this.cboSuatChieu.Location = new System.Drawing.Point(103, 116);
            this.cboSuatChieu.Name = "cboSuatChieu";
            this.cboSuatChieu.Size = new System.Drawing.Size(154, 24);
            this.cboSuatChieu.TabIndex = 6;
            this.cboSuatChieu.SelectedIndexChanged += new System.EventHandler(this.cboSuatChieu_SelectedIndexChanged);
            // 
            // btnTimSuatChieu
            // 
            this.btnTimSuatChieu.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnTimSuatChieu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTimSuatChieu.Location = new System.Drawing.Point(263, 113);
            this.btnTimSuatChieu.Name = "btnTimSuatChieu";
            this.btnTimSuatChieu.Size = new System.Drawing.Size(62, 32);
            this.btnTimSuatChieu.TabIndex = 7;
            this.btnTimSuatChieu.Text = "Tìm";
            this.btnTimSuatChieu.UseVisualStyleBackColor = false;
            this.btnTimSuatChieu.Click += new System.EventHandler(this.btnTimSuatChieu_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Rạp: ";
            // 
            // cboRap
            // 
            this.cboRap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRap.FormattingEnabled = true;
            this.cboRap.Location = new System.Drawing.Point(101, 28);
            this.cboRap.Name = "cboRap";
            this.cboRap.Size = new System.Drawing.Size(222, 24);
            this.cboRap.TabIndex = 10;
            // 
            // btnA1
            // 
            this.btnA1.Location = new System.Drawing.Point(5, 21);
            this.btnA1.Name = "btnA1";
            this.btnA1.Size = new System.Drawing.Size(57, 35);
            this.btnA1.TabIndex = 0;
            this.btnA1.Text = "A1";
            this.btnA1.UseVisualStyleBackColor = true;
            this.btnA1.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnA2
            // 
            this.btnA2.Location = new System.Drawing.Point(68, 21);
            this.btnA2.Name = "btnA2";
            this.btnA2.Size = new System.Drawing.Size(57, 35);
            this.btnA2.TabIndex = 1;
            this.btnA2.Text = "A2";
            this.btnA2.UseVisualStyleBackColor = true;
            this.btnA2.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnA3
            // 
            this.btnA3.Location = new System.Drawing.Point(131, 21);
            this.btnA3.Name = "btnA3";
            this.btnA3.Size = new System.Drawing.Size(57, 35);
            this.btnA3.TabIndex = 2;
            this.btnA3.Text = "A3";
            this.btnA3.UseVisualStyleBackColor = true;
            this.btnA3.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnA4
            // 
            this.btnA4.Location = new System.Drawing.Point(194, 21);
            this.btnA4.Name = "btnA4";
            this.btnA4.Size = new System.Drawing.Size(57, 35);
            this.btnA4.TabIndex = 3;
            this.btnA4.Text = "A4";
            this.btnA4.UseVisualStyleBackColor = true;
            this.btnA4.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnA5
            // 
            this.btnA5.Location = new System.Drawing.Point(257, 21);
            this.btnA5.Name = "btnA5";
            this.btnA5.Size = new System.Drawing.Size(57, 35);
            this.btnA5.TabIndex = 4;
            this.btnA5.Text = "A5";
            this.btnA5.UseVisualStyleBackColor = true;
            this.btnA5.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnB1
            // 
            this.btnB1.Location = new System.Drawing.Point(5, 62);
            this.btnB1.Name = "btnB1";
            this.btnB1.Size = new System.Drawing.Size(57, 35);
            this.btnB1.TabIndex = 5;
            this.btnB1.Text = "B1";
            this.btnB1.UseVisualStyleBackColor = true;
            this.btnB1.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnB2
            // 
            this.btnB2.Location = new System.Drawing.Point(68, 62);
            this.btnB2.Name = "btnB2";
            this.btnB2.Size = new System.Drawing.Size(57, 35);
            this.btnB2.TabIndex = 6;
            this.btnB2.Text = "B2";
            this.btnB2.UseVisualStyleBackColor = true;
            this.btnB2.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnB3
            // 
            this.btnB3.Location = new System.Drawing.Point(131, 62);
            this.btnB3.Name = "btnB3";
            this.btnB3.Size = new System.Drawing.Size(57, 35);
            this.btnB3.TabIndex = 7;
            this.btnB3.Text = "B3";
            this.btnB3.UseVisualStyleBackColor = true;
            this.btnB3.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnB4
            // 
            this.btnB4.Location = new System.Drawing.Point(194, 62);
            this.btnB4.Name = "btnB4";
            this.btnB4.Size = new System.Drawing.Size(57, 35);
            this.btnB4.TabIndex = 8;
            this.btnB4.Text = "B4";
            this.btnB4.UseVisualStyleBackColor = true;
            this.btnB4.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnB5
            // 
            this.btnB5.Location = new System.Drawing.Point(257, 62);
            this.btnB5.Name = "btnB5";
            this.btnB5.Size = new System.Drawing.Size(57, 35);
            this.btnB5.TabIndex = 9;
            this.btnB5.Text = "B5";
            this.btnB5.UseVisualStyleBackColor = true;
            this.btnB5.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnC1
            // 
            this.btnC1.Location = new System.Drawing.Point(5, 103);
            this.btnC1.Name = "btnC1";
            this.btnC1.Size = new System.Drawing.Size(57, 35);
            this.btnC1.TabIndex = 10;
            this.btnC1.Text = "C1";
            this.btnC1.UseVisualStyleBackColor = true;
            this.btnC1.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnC2
            // 
            this.btnC2.Location = new System.Drawing.Point(68, 103);
            this.btnC2.Name = "btnC2";
            this.btnC2.Size = new System.Drawing.Size(57, 35);
            this.btnC2.TabIndex = 11;
            this.btnC2.Text = "C2";
            this.btnC2.UseVisualStyleBackColor = true;
            this.btnC2.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnC3
            // 
            this.btnC3.Location = new System.Drawing.Point(131, 103);
            this.btnC3.Name = "btnC3";
            this.btnC3.Size = new System.Drawing.Size(57, 35);
            this.btnC3.TabIndex = 12;
            this.btnC3.Text = "C3";
            this.btnC3.UseVisualStyleBackColor = true;
            this.btnC3.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnC4
            // 
            this.btnC4.Location = new System.Drawing.Point(194, 103);
            this.btnC4.Name = "btnC4";
            this.btnC4.Size = new System.Drawing.Size(57, 35);
            this.btnC4.TabIndex = 13;
            this.btnC4.Text = "C4";
            this.btnC4.UseVisualStyleBackColor = true;
            this.btnC4.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnC5
            // 
            this.btnC5.Location = new System.Drawing.Point(257, 103);
            this.btnC5.Name = "btnC5";
            this.btnC5.Size = new System.Drawing.Size(57, 35);
            this.btnC5.TabIndex = 14;
            this.btnC5.Text = "C5";
            this.btnC5.UseVisualStyleBackColor = true;
            this.btnC5.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnD1
            // 
            this.btnD1.Location = new System.Drawing.Point(5, 144);
            this.btnD1.Name = "btnD1";
            this.btnD1.Size = new System.Drawing.Size(57, 35);
            this.btnD1.TabIndex = 15;
            this.btnD1.Text = "D1";
            this.btnD1.UseVisualStyleBackColor = true;
            this.btnD1.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnD2
            // 
            this.btnD2.Location = new System.Drawing.Point(68, 144);
            this.btnD2.Name = "btnD2";
            this.btnD2.Size = new System.Drawing.Size(57, 35);
            this.btnD2.TabIndex = 16;
            this.btnD2.Text = "D2";
            this.btnD2.UseVisualStyleBackColor = true;
            this.btnD2.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnD3
            // 
            this.btnD3.Location = new System.Drawing.Point(131, 144);
            this.btnD3.Name = "btnD3";
            this.btnD3.Size = new System.Drawing.Size(57, 35);
            this.btnD3.TabIndex = 17;
            this.btnD3.Text = "D3";
            this.btnD3.UseVisualStyleBackColor = true;
            this.btnD3.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnD4
            // 
            this.btnD4.Location = new System.Drawing.Point(194, 144);
            this.btnD4.Name = "btnD4";
            this.btnD4.Size = new System.Drawing.Size(57, 35);
            this.btnD4.TabIndex = 18;
            this.btnD4.Text = "D4";
            this.btnD4.UseVisualStyleBackColor = true;
            this.btnD4.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // btnD5
            // 
            this.btnD5.Location = new System.Drawing.Point(257, 144);
            this.btnD5.Name = "btnD5";
            this.btnD5.Size = new System.Drawing.Size(57, 35);
            this.btnD5.TabIndex = 19;
            this.btnD5.Text = "D5";
            this.btnD5.UseVisualStyleBackColor = true;
            this.btnD5.Click += new System.EventHandler(this.btnGhe_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.cboPhim);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cboRap);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.dtpNgayChieu);
            this.groupBox1.Controls.Add(this.btnTimSuatChieu);
            this.groupBox1.Controls.Add(this.cboSuatChieu);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(486, 575);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Suất chiếu";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnA1);
            this.groupBox2.Controls.Add(this.btnB4);
            this.groupBox2.Controls.Add(this.btnA2);
            this.groupBox2.Controls.Add(this.btnD3);
            this.groupBox2.Controls.Add(this.btnA5);
            this.groupBox2.Controls.Add(this.btnC3);
            this.groupBox2.Controls.Add(this.btnA4);
            this.groupBox2.Controls.Add(this.btnC2);
            this.groupBox2.Controls.Add(this.btnD2);
            this.groupBox2.Controls.Add(this.btnB3);
            this.groupBox2.Controls.Add(this.btnB1);
            this.groupBox2.Controls.Add(this.btnB5);
            this.groupBox2.Controls.Add(this.btnD4);
            this.groupBox2.Controls.Add(this.btnC5);
            this.groupBox2.Controls.Add(this.btnD1);
            this.groupBox2.Controls.Add(this.btnD5);
            this.groupBox2.Controls.Add(this.btnC4);
            this.groupBox2.Controls.Add(this.btnC1);
            this.groupBox2.Controls.Add(this.btnA3);
            this.groupBox2.Controls.Add(this.btnB2);
            this.groupBox2.Location = new System.Drawing.Point(6, 199);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(319, 193);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sơ đồ ghế";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label8.Location = new System.Drawing.Point(128, 156);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Màn hình";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(6, 173);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(312, 34);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // pnlPhai
            // 
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(495, 3);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(487, 575);
            this.pnlPhai.TabIndex = 19;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlPhai, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 50);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 98.0198F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(985, 581);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // frmBanVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.label1);
            this.Name = "frmBanVe";
            this.Text = "Bán Vé";
            this.Load += new System.EventHandler(this.frmBanVe_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboPhim;
        private System.Windows.Forms.DateTimePicker dtpNgayChieu;
        private System.Windows.Forms.ComboBox cboSuatChieu;
        private System.Windows.Forms.Button btnTimSuatChieu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboRap;
        private System.Windows.Forms.Button btnA1;
        private System.Windows.Forms.Button btnA2;
        private System.Windows.Forms.Button btnA3;
        private System.Windows.Forms.Button btnA4;
        private System.Windows.Forms.Button btnA5;
        private System.Windows.Forms.Button btnB1;
        private System.Windows.Forms.Button btnB2;
        private System.Windows.Forms.Button btnB3;
        private System.Windows.Forms.Button btnB4;
        private System.Windows.Forms.Button btnB5;
        private System.Windows.Forms.Button btnC1;
        private System.Windows.Forms.Button btnC2;
        private System.Windows.Forms.Button btnC3;
        private System.Windows.Forms.Button btnC4;
        private System.Windows.Forms.Button btnC5;
        private System.Windows.Forms.Button btnD1;
        private System.Windows.Forms.Button btnD2;
        private System.Windows.Forms.Button btnD3;
        private System.Windows.Forms.Button btnD4;
        private System.Windows.Forms.Button btnD5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}

