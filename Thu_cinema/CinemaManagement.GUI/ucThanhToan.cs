using System;
using System.Data;
using System.Windows.Forms;
using CinemaManagement.BLL;
using CinemaManagement.DTO;

namespace CinemaManagement
{
    public partial class ucThanhToan : UserControl
    {
        readonly BanVeBLL bll = new BanVeBLL();

        // Ưu đãi đang áp dụng
        private string loaiGiam = "";
        private decimal giaTriGiam = 0;
        private decimal donToiThieu = 0;

        private string maUuDai = "";
        private int? maKH;              // khách đã tìm thấy
        private decimal tyLeHang = 0;   // % giảm theo hạng, tự áp dụng
        public int MaSuat;                      // frmBanVe gán vào
        public event EventHandler DaThanhToan;  // báo frmBanVe cập nhật ghế
        public ucThanhToan()
        {
            InitializeComponent();

            dgvDanhSachSP.Columns.Add("ten", "Sản phẩm");
            dgvDanhSachSP.Columns.Add("sl", "SL");
            dgvDanhSachSP.Columns.Add("gia", "Đơn giá");
            dgvDanhSachSP.Columns.Add("tien", "Thành tiền");
            dgvDanhSachSP.Columns.Add("ma", "Mã");      // MaGheSuat hoặc MaSP
            dgvDanhSachSP.Columns["ma"].Visible = false;
            dgvDanhSachSP.Columns["gia"].DefaultCellStyle.Format = "N0";
            dgvDanhSachSP.Columns["tien"].DefaultCellStyle.Format = "N0";
            dgvDanhSachSP.AllowUserToAddRows = false;
            dgvDanhSachSP.ReadOnly = true;
            dgvDanhSachSP.RowHeadersVisible = false;
            dgvDanhSachSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvUuDai.Columns.Add("ma", "Ưu đãi");
            dgvUuDai.Columns.Add("loai", "Loại");
            dgvUuDai.Columns.Add("giatri", "Giá trị");
            dgvUuDai.Columns.Add("toithieu", "Đơn từ");
            dgvUuDai.Columns["loai"].Visible = false;
            dgvUuDai.Columns["giatri"].DefaultCellStyle.Format = "N0";
            dgvUuDai.Columns["toithieu"].DefaultCellStyle.Format = "N0";
            dgvUuDai.AllowUserToAddRows = false;
            dgvUuDai.ReadOnly = true;
            dgvUuDai.MultiSelect = false;
            dgvUuDai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUuDai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            TinhTien();
        }

        private void btnTimKH_Click(object sender, EventArgs e)
        {
            XoaUuDai();
            txtTenKH.Clear();

            // Tìm được bằng mã KH hoặc số điện thoại
            DataTable khach = bll.TimKhach(txtMaKH.Text.Trim());
            if (khach.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng!");
                return;
            }

            DataRow kh = khach.Rows[0];
            maKH = (int)kh["MaKH"];
            tyLeHang = kh["TyLeGiam"] == DBNull.Value ? 0 : (decimal)kh["TyLeGiam"];
            txtTenKH.Text = kh["HoTen"] + " - " + kh["TenHang"] + " (giảm " + tyLeHang.ToString("0.##") + "%)";

            foreach (DataRow r in bll.KhuyenMai().Rows)
                dgvUuDai.Rows.Add(r["MaCode"], r["LoaiKhuyenMai"], r["GiaTri"], r["DieuKienToiThieu"]);

            TinhTien();
        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {
            // Đổi mã khách thì bỏ thông tin và ưu đãi của khách cũ
            txtTenKH.Clear();
            XoaUuDai();
        }

        void XoaUuDai()
        {
            dgvUuDai.Rows.Clear();
            maKH = null;
            tyLeHang = 0;
            maUuDai = "";
            loaiGiam = "";
            giaTriGiam = 0;
            donToiThieu = 0;
            TinhTien();
        }

        public void ThemMon(string ten, int sl, decimal gia, int ma)
        {
            foreach (DataGridViewRow r in dgvDanhSachSP.Rows)
                if (r.Cells["ten"].Value.ToString() == ten)
                {
                    sl += (int)r.Cells["sl"].Value;
                    r.Cells["sl"].Value = sl;
                    r.Cells["tien"].Value = sl * gia;
                    TinhTien();
                    return;
                }
            dgvDanhSachSP.Rows.Add(ten, sl, gia, sl * gia, ma);
            TinhTien();
        }

        public void GiamMon(string ten, int sl)
        {
            foreach (DataGridViewRow r in dgvDanhSachSP.Rows)
                if (r.Cells["ten"].Value.ToString() == ten)
                {
                    int conLai = (int)r.Cells["sl"].Value - sl;

                    if (conLai <= 0)
                        dgvDanhSachSP.Rows.Remove(r);
                    else
                    {
                        r.Cells["sl"].Value = conLai;
                        r.Cells["tien"].Value = conLai * (decimal)r.Cells["gia"].Value;
                    }

                    TinhTien();
                    return;
                }
        }

        public void XoaMon(string ten)
        {
            foreach (DataGridViewRow r in dgvDanhSachSP.Rows)
                if (r.Cells["ten"].Value.ToString() == ten)
                {
                    dgvDanhSachSP.Rows.Remove(r);
                    break;
                }
            TinhTien();
        }

        private decimal TamTinh()
        {
            decimal tam = 0;
            foreach (DataGridViewRow r in dgvDanhSachSP.Rows)
                tam += (decimal)r.Cells["tien"].Value;
            return tam;
        }
        // Tính giống BanVeDAL: giảm theo hạng + giảm theo mã
        private decimal TienGiam()
        {
            decimal tam = TamTinh();
            decimal giam = tam * tyLeHang / 100;

            if (tam >= donToiThieu)
            {
                if (loaiGiam == "PhanTram") giam += tam * giaTriGiam / 100;
                else if (loaiGiam == "TienMat") giam += giaTriGiam;
            }
            return Math.Min(giam, tam);
        }

        private void TinhTien()
        {
            decimal tam = TamTinh();
            decimal giam = TienGiam();

            lbTongCong.Text = "Tổng cộng: " + tam.ToString("N0") + " đ";
            lbGiamGia.Text = "Giảm giá: " + giam.ToString("N0") + " đ";
            lbThanhTien.Text = "Thành tiền: " + (tam - giam).ToString("N0") + " đ";
        }

        private void btnApDung_Click(object sender, EventArgs e)
        {
            var d = dgvUuDai.CurrentRow;
            if (d == null) return;

            decimal toiThieu = Convert.ToDecimal(d.Cells["toithieu"].Value);
            if (TamTinh() < toiThieu)
            {
                MessageBox.Show("Đơn hàng phải từ " + toiThieu.ToString("N0") + " đ!");
                return;
            }

            loaiGiam = d.Cells["loai"].Value.ToString();
            giaTriGiam = Convert.ToDecimal(d.Cells["giatri"].Value);
            donToiThieu = toiThieu;
            TinhTien();
            maUuDai = d.Cells["ma"].Value.ToString();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            loaiGiam = "";
            giaTriGiam = 0;
            donToiThieu = 0;
            maUuDai = "";
            TinhTien();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            SendToBack();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            var don = new DonBanVe
            {
                MaSuat = MaSuat,
                MaKH = maKH,
                MaCode = TamTinh() >= donToiThieu ? maUuDai : ""
            };

            foreach (DataGridViewRow r in dgvDanhSachSP.Rows)
            {
                int ma = (int)r.Cells["ma"].Value;
                if (r.Cells["ten"].Value.ToString().StartsWith("Vé "))
                    don.MaGheSuat.Add(ma);
                else
                    don.SanPham[ma] = (int)r.Cells["sl"].Value;
            }

            if (don.MaGheSuat.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi thanh toán!");
                return;
            }

            decimal tong = TamTinh() - TienGiam();
            if (MessageBox.Show("Thanh toán " + tong.ToString("N0") + " đ?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            int maDatVe;
            try
            {
                maDatVe = bll.ThanhToan(don);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thanh toán thất bại: " + ex.Message);
                return;
            }

            MessageBox.Show("Tạo hóa đơn thành công! Số HĐ: " + maDatVe);

            dgvDanhSachSP.Rows.Clear();
            txtMaKH.Clear();
            txtTenKH.Clear();
            XoaUuDai();
            DaThanhToan?.Invoke(this, EventArgs.Empty);
            SendToBack();
        }
    }
}
