using System;
using System.Data;
using System.Windows.Forms;
using CinemaManagement.BLL;
using Microsoft.Reporting.WinForms;

namespace CinemaManagement
{
    public partial class frmHoaDon : Form
    {
        readonly BaoCaoBLL bll = new BaoCaoBLL();

        public frmHoaDon()
        {
            InitializeComponent();
        }

        void LoadHoaDon()
        {
            DataTable dt;
            string tuKhoa = textBox1.Text.Trim();

            if (tuKhoa == "")
            {
                if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
                {
                    MessageBox.Show("Từ ngày phải trước đến ngày!");
                    return;
                }
                dt = bll.HoaDon(dateTimePicker1.Value, dateTimePicker2.Value);
            }
            else if (int.TryParse(tuKhoa, out int maHD))
            {
                // Lấy tất cả hóa đơn rồi lọc theo mã
                DataView dv = bll.HoaDon(new DateTime(2000, 1, 1), new DateTime(2100, 1, 1)).DefaultView;
                dv.RowFilter = "MaDatVe = " + maHD;
                dt = dv.ToTable();
            }
            else
            {
                MessageBox.Show("Mã hóa đơn phải là số!");
                return;
            }

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["MaDatVe"].HeaderText = "Mã HĐ";
            dataGridView1.Columns["NgayDat"].HeaderText = "Ngày lập";
            dataGridView1.Columns["KhachHang"].HeaderText = "Khách hàng";
            dataGridView1.Columns["TongThanhToan"].HeaderText = "Tổng tiền";
            dataGridView1.Columns["TongThanhToan"].DefaultCellStyle.Format = "N0";
            dataGridView1.Columns["TrangThai"].HeaderText = "Trạng thái";

            // DAL trả thêm 3 cột này, ẩn đi cho giống giao diện cũ
            dataGridView1.Columns["TongTienVe"].Visible = false;
            dataGridView1.Columns["TongTienSanPham"].Visible = false;
            dataGridView1.Columns["TienGiam"].Visible = false;

            if (dt.Rows.Count > 0)
                LoadReport((int)dt.Rows[0]["MaDatVe"]);
            else
            {
                repoHoaDon.Clear();
                MessageBox.Show("Không tìm thấy hóa đơn!");
            }
        }

        void LoadReport(int maDatVe)
        {
            repoHoaDon.LocalReport.ReportPath = "Report1HoaDonrdlc.rdlc";
            repoHoaDon.LocalReport.DataSources.Clear();
            repoHoaDon.LocalReport.DataSources.Add(
                new ReportDataSource("dsThongTin", bll.ThongTinHoaDon(maDatVe)));
            repoHoaDon.LocalReport.DataSources.Add(
                new ReportDataSource("dsChiTiet", bll.ChiTietHoaDon(maDatVe)));
            repoHoaDon.SetDisplayMode(DisplayMode.PrintLayout);
            repoHoaDon.ZoomMode = ZoomMode.PageWidth;
            repoHoaDon.RefreshReport();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dateTimePicker2.Value = DateTime.Today;
            LoadHoaDon();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                LoadReport((int)dataGridView1.Rows[e.RowIndex].Cells["MaDatVe"].Value);
        }
    }
}
