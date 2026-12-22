using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CinemaManagement.BLL;
using Microsoft.Reporting.WinForms;

namespace CinemaManagement.CinemaManagement.GUI
{
    public partial class frmThongKe : Form
    {
        private readonly BaoCaoBLL bll = new BaoCaoBLL();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiThongKe();
        }

        private void TaiThongKe()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value.Date;
                DateTime den = dtpDenNgay.Value.Date;

                DataTable dtDoanhThu = bll.DoanhThu(tu, den);
                DataTable dtPhim = bll.PhimNoiBat(tu, den);

                // 1. Đổ 2 bảng dữ liệu
                dgvDoanhThu.DataSource = dtDoanhThu;
                dgvPhimNoiBat.DataSource = dtPhim;
                DinhDangBang();

                // 2. Tính 4 thẻ KPI tổng quan
                decimal tongDT = 0, tongVe = 0, tongSP = 0;
                int tongHD = 0;

                foreach (DataRow r in dtDoanhThu.Rows)
                {
                    tongHD += Convert.ToInt32(r["SoHoaDon"]);
                    tongVe += Convert.ToDecimal(r["TienVe"]);
                    tongSP += Convert.ToDecimal(r["TienSanPham"]);
                    tongDT += Convert.ToDecimal(r["DoanhThu"]);
                }

                lblValDoanhThu.Text = string.Format("{0:N0} VNĐ", tongDT);
                lblValSoHD.Text = tongHD.ToString("N0");
                lblValTienVe.Text = string.Format("{0:N0} VNĐ", tongVe);
                lblValTienSP.Text = string.Format("{0:N0} VNĐ", tongSP);

                // 3. Vẽ biểu đồ doanh thu theo ngày
                VeBieuDo(dtDoanhThu);

                // 4. Nạp dữ liệu cho Report 5 (ReportDoanhThu.rdlc)
                NapReportDoanhThu(dtDoanhThu, tu, den);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangBang()
        {
            if (dgvDoanhThu.Columns.Count > 0)
            {
                dgvDoanhThu.Columns["Ngay"].HeaderText = "Ngày";
                dgvDoanhThu.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvDoanhThu.Columns["SoHoaDon"].HeaderText = "Số HĐ";
                dgvDoanhThu.Columns["TienVe"].HeaderText = "Tiền vé";
                dgvDoanhThu.Columns["TienVe"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["TienSanPham"].HeaderText = "Bắp nước";
                dgvDoanhThu.Columns["TienSanPham"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["TienGiam"].HeaderText = "Giảm giá";
                dgvDoanhThu.Columns["TienGiam"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["DoanhThu"].HeaderText = "Doanh thu";
                dgvDoanhThu.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            }

            if (dgvPhimNoiBat.Columns.Count > 0)
            {
                dgvPhimNoiBat.Columns["TenPhim"].HeaderText = "Tên phim";
                dgvPhimNoiBat.Columns["SoVe"].HeaderText = "Số vé bán";
                dgvPhimNoiBat.Columns["TienVe"].HeaderText = "Doanh thu vé";
                dgvPhimNoiBat.Columns["TienVe"].DefaultCellStyle.Format = "N0";
            }
        }

        private void VeBieuDo(DataTable dtDoanhThu)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            chartDoanhThu.Titles.Add("BIỂU ĐỒ DOANH THU THEO NGÀY");

            Series s = new Series("Doanh thu (VNĐ)")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "N0",
                Color = System.Drawing.Color.FromArgb(102, 84, 217)
            };

            foreach (DataRow r in dtDoanhThu.Rows)
            {
                string ngay = Convert.ToDateTime(r["Ngay"]).ToString("dd/MM");
                decimal doanhThu = Convert.ToDecimal(r["DoanhThu"]);
                s.Points.AddXY(ngay, doanhThu);
            }

            chartDoanhThu.Series.Add(s);
            chartDoanhThu.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
        }

        private void NapReportDoanhThu(DataTable dtDoanhThu, DateTime tu, DateTime den)
        {
            string resourceName = Assembly.GetExecutingAssembly()
                .GetManifestResourceNames()
                .FirstOrDefault(x => x.EndsWith("ReportDoanhThu.rdlc", StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(resourceName)) return;

            reportViewerDoanhThu.LocalReport.ReportEmbeddedResource = resourceName;
            reportViewerDoanhThu.LocalReport.DataSources.Clear();
            reportViewerDoanhThu.LocalReport.DataSources.Add(
                new ReportDataSource("DataSetDoanhThu", dtDoanhThu));

            reportViewerDoanhThu.LocalReport.SetParameters(new[]
            {
                new ReportParameter("TuNgay", tu.ToString("dd/MM/yyyy")),
                new ReportParameter("DenNgay", den.ToString("dd/MM/yyyy"))
            });

            reportViewerDoanhThu.RefreshReport();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            TaiThongKe();
        }

        private void btnThangNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiThongKe();
        }

        private void btnNamNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiThongKe();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            TaiThongKe();
            tabMain.SelectedTab = tabBaoCao;
        }
    }
}
