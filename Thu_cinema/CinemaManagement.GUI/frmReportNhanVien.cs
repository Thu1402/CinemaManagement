using CinemaManagement.CinemaManagement.BLL;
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

namespace CinemaManagement.CinemaManagement.GUI
{
    public partial class frmReportNhanVien : Form
    {
        private readonly ReportNhanVienBLL bll = new ReportNhanVienBLL();
        private bool dangNapDuLieu;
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

            cboRapChieuRP.SelectedIndexChanged += (s, e) =>
            {
                if (!dangNapDuLieu) LoadBaoCao();
            };
            cboTrangThaiRP.SelectedIndexChanged += (s, e) =>
            {
                if (!dangNapDuLieu) LoadBaoCao();
            };
        }

        private void frmReportNhanVien_Load(object sender, EventArgs e)
        {
            dangNapDuLieu = true;
            try
            {
                cboTrangThaiRP.Items.Clear();
                cboTrangThaiRP.Items.AddRange(new object[]
                {
                    "Tất cả", "Đang làm việc", "Đã khóa"
                });
                cboTrangThaiRP.SelectedIndex = 0;

                LoadDanhSachRap();
            }
            finally
            {
                dangNapDuLieu = false;
            }

            LoadBaoCao();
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
            if (cboRapChieuRP.SelectedIndex < 0 ||
                cboTrangThaiRP.SelectedIndex < 0)
                return;

            try
            {
                DataTable dt = bll.GetDanhSachNhanVien();
                DataView view = dt.DefaultView;
                string dieuKien = "";

                if (cboRapChieuRP.SelectedIndex > 0)
                {
                    string maRap = cboRapChieuRP.SelectedItem.ToString().Replace("Rạp ", "");
                    dieuKien = "MaRap = " + Convert.ToInt32(maRap);
                }

                if (cboTrangThaiRP.SelectedIndex == 1)
                {
                    if (dieuKien.Length > 0) dieuKien += " AND ";
                    dieuKien += "TrangThai = 'Đang làm việc'";
                }
                else if (cboTrangThaiRP.SelectedIndex == 2)
                {
                    if (dieuKien.Length > 0) dieuKien += " AND ";
                    dieuKien += "TrangThai = 'Đã khóa'";
                }

                view.RowFilter = dieuKien;
                DataTable dtLoc = view.ToTable();

                lblTong.Text = bll.DemTongNhanvien(dtLoc).ToString();
                lblDangLam.Text = bll.DemDangLam(dtLoc).ToString();
                lblQuanLy.Text = bll.DemQuanLy(dtLoc).ToString();
                lblDaKhoa.Text = bll.DemDaKhoa(dtLoc).ToString();

                HienThiReport(dtLoc);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo nhân viên: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void HienThiReport(DataTable dt)
        {
            rpvNhanVien.LocalReport.DataSources.Clear();
            rpvNhanVien.LocalReport.ReportEmbeddedResource ="CinemaManagement.CinemaManagement.GUI.ReportNhanVien.rdlc";
            rpvNhanVien.LocalReport.DataSources.Add(new ReportDataSource("dsNhanVien", dt));

            rpvNhanVien.RefreshReport();
        }
    }

}
