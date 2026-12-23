namespace CinemaManagement.CinemaManagement.GUI
{
    partial class frmThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.btnNamNay = new System.Windows.Forms.Button();
            this.btnThangNay = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.pnlKPI = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardSP = new System.Windows.Forms.Panel();
            this.lblValTienSP = new System.Windows.Forms.Label();
            this.lblCapTienSP = new System.Windows.Forms.Label();
            this.pnlCardVe = new System.Windows.Forms.Panel();
            this.lblValTienVe = new System.Windows.Forms.Label();
            this.lblCapTienVe = new System.Windows.Forms.Label();
            this.pnlCardHD = new System.Windows.Forms.Panel();
            this.lblValSoHD = new System.Windows.Forms.Label();
            this.lblCapSoHD = new System.Windows.Forms.Label();
            this.pnlCardDoanhThu = new System.Windows.Forms.Panel();
            this.lblValDoanhThu = new System.Windows.Forms.Label();
            this.lblCapDoanhThu = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabTongQuan = new System.Windows.Forms.TabPage();
            this.tblDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tblTables = new System.Windows.Forms.TableLayoutPanel();
            this.grpDoanhThu = new System.Windows.Forms.GroupBox();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.grpPhimHot = new System.Windows.Forms.GroupBox();
            this.dgvPhimNoiBat = new System.Windows.Forms.DataGridView();
            this.tabBaoCao = new System.Windows.Forms.TabPage();
            this.reportViewerDoanhThu = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlFilter.SuspendLayout();
            this.pnlKPI.SuspendLayout();
            this.pnlCardSP.SuspendLayout();
            this.pnlCardVe.SuspendLayout();
            this.pnlCardHD.SuspendLayout();
            this.pnlCardDoanhThu.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabTongQuan.SuspendLayout();
            this.tblDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.tblTables.SuspendLayout();
            this.grpDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.grpPhimHot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhimNoiBat)).BeginInit();
            this.tabBaoCao.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFilter.Controls.Add(this.btnXemBaoCao);
            this.pnlFilter.Controls.Add(this.btnNamNay);
            this.pnlFilter.Controls.Add(this.btnThangNay);
            this.pnlFilter.Controls.Add(this.btnThongKe);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1080, 56);
            this.pnlFilter.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTuNgay.Location = new System.Drawing.Point(16, 19);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(63, 16);
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Arial", 9.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(85, 16);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 22);
            this.dtpTuNgay.TabIndex = 0;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDenNgay.Location = new System.Drawing.Point(235, 19);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(72, 16);
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Arial", 9.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(312, 16);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 22);
            this.dtpDenNgay.TabIndex = 1;
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(460, 11);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(105, 34);
            this.btnThongKe.TabIndex = 2;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnThangNay
            // 
            this.btnThangNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThangNay.Font = new System.Drawing.Font("Arial", 9F);
            this.btnThangNay.Location = new System.Drawing.Point(575, 11);
            this.btnThangNay.Name = "btnThangNay";
            this.btnThangNay.Size = new System.Drawing.Size(95, 34);
            this.btnThangNay.TabIndex = 3;
            this.btnThangNay.Text = "Tháng này";
            this.btnThangNay.UseVisualStyleBackColor = true;
            this.btnThangNay.Click += new System.EventHandler(this.btnThangNay_Click);
            // 
            // btnNamNay
            // 
            this.btnNamNay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNamNay.Font = new System.Drawing.Font("Arial", 9F);
            this.btnNamNay.Location = new System.Drawing.Point(678, 11);
            this.btnNamNay.Name = "btnNamNay";
            this.btnNamNay.Size = new System.Drawing.Size(85, 34);
            this.btnNamNay.TabIndex = 4;
            this.btnNamNay.Text = "Năm nay";
            this.btnNamNay.UseVisualStyleBackColor = true;
            this.btnNamNay.Click += new System.EventHandler(this.btnNamNay_Click);
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.BackColor = System.Drawing.Color.FromArgb(102, 84, 217);
            this.btnXemBaoCao.FlatAppearance.BorderSize = 0;
            this.btnXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemBaoCao.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXemBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnXemBaoCao.Location = new System.Drawing.Point(780, 11);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(160, 34);
            this.btnXemBaoCao.TabIndex = 5;
            this.btnXemBaoCao.Text = "Xem Báo cáo (In)";
            this.btnXemBaoCao.UseVisualStyleBackColor = false;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // pnlKPI
            // 
            this.pnlKPI.ColumnCount = 4;
            this.pnlKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKPI.Controls.Add(this.pnlCardDoanhThu, 0, 0);
            this.pnlKPI.Controls.Add(this.pnlCardHD, 1, 0);
            this.pnlKPI.Controls.Add(this.pnlCardVe, 2, 0);
            this.pnlKPI.Controls.Add(this.pnlCardSP, 3, 0);
            this.pnlKPI.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKPI.Location = new System.Drawing.Point(0, 56);
            this.pnlKPI.Name = "pnlKPI";
            this.pnlKPI.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.pnlKPI.RowCount = 1;
            this.pnlKPI.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlKPI.Size = new System.Drawing.Size(1080, 96);
            this.pnlKPI.TabIndex = 1;
            // 
            // pnlCardDoanhThu
            // 
            this.pnlCardDoanhThu.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlCardDoanhThu.Controls.Add(this.lblValDoanhThu);
            this.pnlCardDoanhThu.Controls.Add(this.lblCapDoanhThu);
            this.pnlCardDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardDoanhThu.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardDoanhThu.Name = "pnlCardDoanhThu";
            this.pnlCardDoanhThu.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            // 
            // lblCapDoanhThu
            // 
            this.lblCapDoanhThu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCapDoanhThu.Font = new System.Drawing.Font("Arial", 9F);
            this.lblCapDoanhThu.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblCapDoanhThu.Name = "lblCapDoanhThu";
            this.lblCapDoanhThu.Size = new System.Drawing.Size(220, 18);
            this.lblCapDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // lblValDoanhThu
            // 
            this.lblValDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValDoanhThu.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblValDoanhThu.ForeColor = System.Drawing.Color.White;
            this.lblValDoanhThu.Name = "lblValDoanhThu";
            this.lblValDoanhThu.Text = "0 VNĐ";
            this.lblValDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardHD
            // 
            this.pnlCardHD.BackColor = System.Drawing.Color.FromArgb(102, 84, 217);
            this.pnlCardHD.Controls.Add(this.lblValSoHD);
            this.pnlCardHD.Controls.Add(this.lblCapSoHD);
            this.pnlCardHD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardHD.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardHD.Name = "pnlCardHD";
            this.pnlCardHD.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            // 
            // lblCapSoHD
            // 
            this.lblCapSoHD.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCapSoHD.Font = new System.Drawing.Font("Arial", 9F);
            this.lblCapSoHD.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblCapSoHD.Name = "lblCapSoHD";
            this.lblCapSoHD.Size = new System.Drawing.Size(220, 18);
            this.lblCapSoHD.Text = "TỔNG SỐ HÓA ĐƠN";
            // 
            // lblValSoHD
            // 
            this.lblValSoHD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValSoHD.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblValSoHD.ForeColor = System.Drawing.Color.White;
            this.lblValSoHD.Name = "lblValSoHD";
            this.lblValSoHD.Text = "0";
            this.lblValSoHD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardVe
            // 
            this.pnlCardVe.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.pnlCardVe.Controls.Add(this.lblValTienVe);
            this.pnlCardVe.Controls.Add(this.lblCapTienVe);
            this.pnlCardVe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardVe.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardVe.Name = "pnlCardVe";
            this.pnlCardVe.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            // 
            // lblCapTienVe
            // 
            this.lblCapTienVe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCapTienVe.Font = new System.Drawing.Font("Arial", 9F);
            this.lblCapTienVe.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblCapTienVe.Name = "lblCapTienVe";
            this.lblCapTienVe.Size = new System.Drawing.Size(220, 18);
            this.lblCapTienVe.Text = "DOANH THU VÉ";
            // 
            // lblValTienVe
            // 
            this.lblValTienVe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValTienVe.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblValTienVe.ForeColor = System.Drawing.Color.White;
            this.lblValTienVe.Name = "lblValTienVe";
            this.lblValTienVe.Text = "0 VNĐ";
            this.lblValTienVe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardSP
            // 
            this.pnlCardSP.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.pnlCardSP.Controls.Add(this.lblValTienSP);
            this.pnlCardSP.Controls.Add(this.lblCapTienSP);
            this.pnlCardSP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSP.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardSP.Name = "pnlCardSP";
            this.pnlCardSP.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            // 
            // lblCapTienSP
            // 
            this.lblCapTienSP.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCapTienSP.Font = new System.Drawing.Font("Arial", 9F);
            this.lblCapTienSP.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblCapTienSP.Name = "lblCapTienSP";
            this.lblCapTienSP.Size = new System.Drawing.Size(220, 18);
            this.lblCapTienSP.Text = "DOANH THU BẮP NƯỚC";
            // 
            // lblValTienSP
            // 
            this.lblValTienSP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValTienSP.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblValTienSP.ForeColor = System.Drawing.Color.White;
            this.lblValTienSP.Name = "lblValTienSP";
            this.lblValTienSP.Text = "0 VNĐ";
            this.lblValTienSP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabTongQuan);
            this.tabMain.Controls.Add(this.tabBaoCao);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Arial", 9.5F);
            this.tabMain.Location = new System.Drawing.Point(0, 152);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1080, 528);
            this.tabMain.TabIndex = 2;
            // 
            // tabTongQuan
            // 
            this.tabTongQuan.BackColor = System.Drawing.Color.White;
            this.tabTongQuan.Controls.Add(this.tblDashboard);
            this.tabTongQuan.Name = "tabTongQuan";
            this.tabTongQuan.Padding = new System.Windows.Forms.Padding(8);
            this.tabTongQuan.Text = "Tổng quan & Biểu đồ";
            // 
            // tblDashboard
            // 
            this.tblDashboard.ColumnCount = 1;
            this.tblDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblDashboard.Controls.Add(this.chartDoanhThu, 0, 0);
            this.tblDashboard.Controls.Add(this.tblTables, 0, 1);
            this.tblDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblDashboard.Name = "tblDashboard";
            this.tblDashboard.RowCount = 2;
            this.tblDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tblDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            // 
            // chartDoanhThu
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            this.chartDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Color = System.Drawing.Color.FromArgb(102, 84, 217);
            series1.Legend = "Legend1";
            series1.Name = "Doanh thu";
            this.chartDoanhThu.Series.Add(series1);
            // 
            // tblTables
            // 
            this.tblTables.ColumnCount = 2;
            this.tblTables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tblTables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tblTables.Controls.Add(this.grpDoanhThu, 0, 0);
            this.tblTables.Controls.Add(this.grpPhimHot, 1, 0);
            this.tblTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblTables.Name = "tblTables";
            this.tblTables.RowCount = 1;
            this.tblTables.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // grpDoanhThu
            // 
            this.grpDoanhThu.Controls.Add(this.dgvDoanhThu);
            this.grpDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDoanhThu.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDoanhThu.Name = "grpDoanhThu";
            this.grpDoanhThu.TabStop = false;
            this.grpDoanhThu.Text = "Chi tiết doanh thu theo ngày";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThu.Font = new System.Drawing.Font("Arial", 9F);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersVisible = false;
            this.dgvDoanhThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // grpPhimHot
            // 
            this.grpPhimHot.Controls.Add(this.dgvPhimNoiBat);
            this.grpPhimHot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPhimHot.Font = new System.Drawing.Font("Arial", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPhimHot.Name = "grpPhimHot";
            this.grpPhimHot.TabStop = false;
            this.grpPhimHot.Text = "Top 5 phim nổi bật";
            // 
            // dgvPhimNoiBat
            // 
            this.dgvPhimNoiBat.AllowUserToAddRows = false;
            this.dgvPhimNoiBat.AllowUserToDeleteRows = false;
            this.dgvPhimNoiBat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhimNoiBat.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhimNoiBat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhimNoiBat.Font = new System.Drawing.Font("Arial", 9F);
            this.dgvPhimNoiBat.Name = "dgvPhimNoiBat";
            this.dgvPhimNoiBat.ReadOnly = true;
            this.dgvPhimNoiBat.RowHeadersVisible = false;
            this.dgvPhimNoiBat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // tabBaoCao
            // 
            this.tabBaoCao.BackColor = System.Drawing.Color.White;
            this.tabBaoCao.Controls.Add(this.reportViewerDoanhThu);
            this.tabBaoCao.Name = "tabBaoCao";
            this.tabBaoCao.Padding = new System.Windows.Forms.Padding(6);
            this.tabBaoCao.Text = "Báo cáo doanh thu (Report 5)";
            // 
            // reportViewerDoanhThu
            // 
            this.reportViewerDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerDoanhThu.Name = "reportViewerDoanhThu";
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1080, 680);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlKPI);
            this.Controls.Add(this.pnlFilter);
            this.Name = "frmThongKe";
            this.Text = "Thống kê & Báo cáo doanh thu";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlKPI.ResumeLayout(false);
            this.pnlCardSP.ResumeLayout(false);
            this.pnlCardVe.ResumeLayout(false);
            this.pnlCardHD.ResumeLayout(false);
            this.pnlCardDoanhThu.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabTongQuan.ResumeLayout(false);
            this.tblDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.tblTables.ResumeLayout(false);
            this.grpDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.grpPhimHot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhimNoiBat)).EndInit();
            this.tabBaoCao.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnThangNay;
        private System.Windows.Forms.Button btnNamNay;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.TableLayoutPanel pnlKPI;
        private System.Windows.Forms.Panel pnlCardDoanhThu;
        private System.Windows.Forms.Label lblCapDoanhThu;
        private System.Windows.Forms.Label lblValDoanhThu;
        private System.Windows.Forms.Panel pnlCardHD;
        private System.Windows.Forms.Label lblCapSoHD;
        private System.Windows.Forms.Label lblValSoHD;
        private System.Windows.Forms.Panel pnlCardVe;
        private System.Windows.Forms.Label lblCapTienVe;
        private System.Windows.Forms.Label lblValTienVe;
        private System.Windows.Forms.Panel pnlCardSP;
        private System.Windows.Forms.Label lblCapTienSP;
        private System.Windows.Forms.Label lblValTienSP;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabTongQuan;
        private System.Windows.Forms.TableLayoutPanel tblDashboard;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private System.Windows.Forms.TableLayoutPanel tblTables;
        private System.Windows.Forms.GroupBox grpDoanhThu;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.GroupBox grpPhimHot;
        private System.Windows.Forms.DataGridView dgvPhimNoiBat;
        private System.Windows.Forms.TabPage tabBaoCao;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerDoanhThu;
    }
}
