using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using CinemaManagement.BLL;
using Microsoft.Reporting.WinForms;

namespace CinemaManagement
{
    // Form hiển thị Report 3 bằng ReportViewer (.rdlc) theo đúng luồng Chương 4.1:
    // DataTable (từ BLL -> DAL EF6) -> .rdlc (Embedded Resource) -> ReportDataSource
    public class frmReportPhongGhe : Form
    {
        private readonly PhongGheBLL _bll = new PhongGheBLL();
        private readonly ReportViewer _reportViewer = new ReportViewer();

        public frmReportPhongGhe()
        {
            Text = "Report 3 - Danh sách phòng chiếu và ghế";
            Width = 1050;
            Height = 680;
            StartPosition = FormStartPosition.CenterParent;

            _reportViewer.Dock = DockStyle.Fill;
            _reportViewer.ProcessingMode = ProcessingMode.Local;
            Controls.Add(_reportViewer);

            Load += frmReportPhongGhe_Load;
        }

        private void frmReportPhongGhe_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = _bll.GetBaoCaoPhongGhe();

                _reportViewer.LocalReport.DataSources.Clear();

                string embeddedName = Assembly.GetExecutingAssembly()
                    .GetManifestResourceNames()
                    .FirstOrDefault(n => n.EndsWith("ReportPhongGhe.rdlc", StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrEmpty(embeddedName))
                {
                    _reportViewer.LocalReport.ReportEmbeddedResource = embeddedName;
                }
                else
                {
                    string fallbackPath = Path.Combine(
                        Application.StartupPath, "CinemaManagement.GUI", "Reports", "ReportPhongGhe.rdlc");
                    if (!File.Exists(fallbackPath))
                        fallbackPath = Path.Combine(Application.StartupPath, "Reports", "ReportPhongGhe.rdlc");

                    _reportViewer.LocalReport.ReportPath = fallbackPath;
                }

                _reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetPhongGhe", dt));
                _reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể nạp Report 3 (.rdlc):\n" + ex.Message,
                    "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
