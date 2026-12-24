using CinemaManagement.CinemaManagement.DAL;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CinemaManagement
{
    public partial class frmReportNhanVien : Form
    {
        private readonly ReportNhanVienBLL bll = new ReportNhanVienBLL();
        private DataTable dtNhanVien;
        public frmReportNhanVien()
        {
            InitializeComponent();

            btnXembaocao.Click += (s, e) => LoadBaoCao();
            btnTatcaNV.Click += (s, e) =>
            {
                cboTrangThaiRP.SelectedIndex = 0;
                LoadBaoCao();
            };
            btnDanglamviec.Click += (s, e) =>
            {
                cboTrangThaiRP.SelectedIndex = 1;
                LoadBaoCao();
            };
            btnInbaocao.Click += (s, e) => rpvNhanVien.PrintDialog();

            cboRapChieuRP.SelectedIndexChanged += (s, e) => LoadBaoCao();
            cboTrangThaiRP.SelectedIndexChanged += (s, e) => LoadBaoCao();
        }

        private void frmReportNhanVien_Load(object sender, EventArgs e)
        {
            cboRapChieuRP.Items.Add("Tất cả rạp");
            cboRapChieuRP.SelectedIndex = 0;

            cboTrangThaiRP.Items.Add("Tất cả");
            cboTrangThaiRP.Items.Add("Đang làm việc");
            cboTrangThaiRP.Items.Add("Đã khóa");
            cboTrangThaiRP.SelectedIndex = 0;

            LoadDanhSachRap();
            LoadBaoCao();
            this.rpvNhanVien.RefreshReport();
        }

        private void LoadDanhSachRap()
        {
            DataTable dt = bll.GetDanhSachNhanVien();

            cboRapChieuRP.Items.Clear();
            cboRapChieuRP.Items.Add("Tất cả rạp");

            DataTable dtRap = dt.DefaultView.ToTable(true, "MaRap");
            foreach (DataRow row in dtRap.Rows)
            {
                if (row["MaRap"] != DBNull.Value)
                    cboRapChieuRP.Items.Add("Rạp " + row["MaRap"].ToString());
            }

            cboRapChieuRP.SelectedIndex = 0;
        }

        private void LoadBaoCao()
        {
            int? maRap = null;

            if (cboRapChieuRP.SelectedIndex > 0)
            {
                string value = cboRapChieuRP.SelectedItem.ToString()
                    .Replace("Rạp ", "");

                maRap = Convert.ToInt32(value);
            }

            dtNhanVien = bll.GetDanhSachNhanVien(maRap);

            // Thống kê theo dữ liệu đã lọc
            if (cboTrangThaiRP.SelectedIndex == 1)
            {
                DataRow[] rows = dtNhanVien.Select("TrangThai = 'Đang làm việc'");
                dtNhanVien = rows.Length > 0
                    ? rows.CopyToDataTable()
                    : dtNhanVien.Clone();
            }
            else if (cboTrangThaiRP.SelectedIndex == 2)
            {
                DataRow[] rows = dtNhanVien.Select("TrangThai = 'Đã khóa'");
                dtNhanVien = rows.Length > 0
                    ? rows.CopyToDataTable()
                    : dtNhanVien.Clone();
            }

            lblTong.Text =
                bll.DemTongNhanvien(dtNhanVien).ToString();

            lblDangLam.Text =
                bll.DemDangLam(dtNhanVien).ToString();

            lblQuanLy.Text =
                bll.DemQuanLy(dtNhanVien).ToString();

            lblDaKhoa.Text =
                bll.DemDaKhoa(dtNhanVien).ToString();

            HienThiReport(dtNhanVien);
        }
        private void HienThiReport(DataTable dt)
        {
            rpvNhanVien.LocalReport.DataSources.Clear();
            rpvNhanVien.LocalReport.ReportEmbeddedResource = "CinemaManagement.ReportNhanVien.rdlc";
            rpvNhanVien.LocalReport.DataSources.Add(new ReportDataSource("dsNhanVien", dt));

            rpvNhanVien.RefreshReport();
        }
    }
}
