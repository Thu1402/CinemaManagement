using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using CinemaManagement.BLL;

namespace CinemaManagement
{
    public partial class ucBapNuoc : UserControl
    {
        public ucThanhToan HoaDon;

        readonly BanVeBLL bll = new BanVeBLL();

        public ucBapNuoc()
        {
            InitializeComponent();

            dgvSanPham.Columns.Add("ma", "Mã SP");
            dgvSanPham.Columns.Add("loai", "Loại");
            dgvSanPham.Columns.Add("ten", "Tên");
            dgvSanPham.Columns.Add("gia", "Giá");
            dgvSanPham.Columns["gia"].DefaultCellStyle.Format = "N0";
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cboLoaiSP.DropDownStyle = ComboBoxStyle.DropDownList;
            numSoLuong.Minimum = 1;
        }

        private void ucBapNuoc_Load(object sender, EventArgs e)
        {
            DataTable dt = bll.LoaiSanPham();

            DataRow tatCa = dt.NewRow();
            tatCa["MaLoaiSP"] = 0;
            tatCa["TenLoaiSP"] = "Tất cả";
            dt.Rows.InsertAt(tatCa, 0);

            cboLoaiSP.DisplayMember = "TenLoaiSP";
            cboLoaiSP.ValueMember = "MaLoaiSP";
            cboLoaiSP.DataSource = dt;

            TimSanPham();
        }

        void TimSanPham()
        {
            if (!(cboLoaiSP.SelectedValue is int maLoai)) return;

            string ten = txtTenSP.Text.Trim();
            var soSanh = CultureInfo.InvariantCulture.CompareInfo;
            var boQua = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;  // không phân biệt hoa thường, dấu

            dgvSanPham.Rows.Clear();
            foreach (DataRow r in bll.SanPham().Rows)
            {
                if (maLoai != 0 && (int)r["MaLoaiSP"] != maLoai) continue;
                if (soSanh.IndexOf(r["TenSP"].ToString(), ten, boQua) < 0) continue;
                dgvSanPham.Rows.Add(r["MaSP"], r["TenLoaiSP"], r["TenSP"], r["DonGia"]);
            }
        }

        private void cboLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            TimSanPham();
        }

        private void btnTimSanPham_Click(object sender, EventArgs e)
        {
            TimSanPham();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var d = dgvSanPham.CurrentRow;
            if (d == null) return;

            string ten = d.Cells["ten"].Value.ToString();
            decimal gia = Convert.ToDecimal(d.Cells["gia"].Value);

            HoaDon.ThemMon(ten, (int)numSoLuong.Value, gia, Convert.ToInt32(d.Cells["ma"].Value));
            lbTongTienSanPham.Text = "Đã thêm: " + ten;
            numSoLuong.Value = 1;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            var d = dgvSanPham.CurrentRow;
            if (d == null) return;

            string ten = d.Cells["ten"].Value.ToString();

            HoaDon.GiamMon(ten, (int)numSoLuong.Value);
            lbTongTienSanPham.Text = "Đã giảm: " + ten;
            numSoLuong.Value = 1;
        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            HoaDon.BringToFront();
        }
    }
}
