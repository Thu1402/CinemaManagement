using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinema3.BLL;
using Cinema3.DTO;
using Cinema3.Reports;

namespace Cinema3
{
    public partial class frmPhongGhe : Form
    {
        private int _maPhongDangChon = 0;
        private PhongChieuDTO _phongDangChon = null;
        private GheDTO _gheDangChon = null;
        private Button _nutGheDangChon = null;
        private readonly ToolTip _toolTip = new ToolTip();

        private readonly Color _mauThuong = Color.FromArgb(226, 232, 240);
        private readonly Color _mauVIP = Color.FromArgb(245, 158, 11);
        private readonly Color _mauDoi = Color.FromArgb(236, 72, 153);
        private readonly Color _mauHong = Color.FromArgb(100, 116, 139);
        private readonly Color _mauVienChon = Color.FromArgb(37, 99, 235);

        public frmPhongGhe()
        {
            InitializeComponent();
        }

        private void frmPhongGhe_Load(object sender, EventArgs e)
        {
            try
            {
                cboLoaiPhong.Items.Clear();
                cboLoaiPhong.Items.AddRange(new string[] { "2D", "3D", "IMAX" });
                cboLoaiPhong.SelectedIndex = 0;

                cboTrangThaiPhong.Items.Clear();
                cboTrangThaiPhong.Items.AddRange(new string[] { "Hoạt động", "Bảo trì" });
                cboTrangThaiPhong.SelectedIndex = 0;

                cboTrangThaiGhe.Items.Clear();
                cboTrangThaiGhe.Items.AddRange(new string[] { "Hoạt động", "Hỏng" });
                cboTrangThaiGhe.SelectedIndex = 0;

                List<RapChieuDTO> raps = PhongGheBLL.GetAllRap();
                cboRapChieu.DisplayMember = "TenRap";
                cboRapChieu.ValueMember = "MaRap";
                cboRapChieu.DataSource = raps;

                List<LoaiGheDTO> loaiGhes = PhongGheBLL.GetAllLoaiGhe();
                cboLoaiGhe.DisplayMember = "TenLoaiGhe";
                cboLoaiGhe.ValueMember = "MaLoaiGhe";
                cboLoaiGhe.DataSource = loaiGhes;
                CapNhatNhanPhuThu();

                CauHinhGrid();
                TaiDanhSachPhong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu từ SQL Server (CinemaDB):\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CauHinhGrid()
        {
            dgvPhongChieu.ReadOnly = true;
            dgvPhongChieu.AllowUserToAddRows = false;
            dgvPhongChieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhongChieu.MultiSelect = false;
            dgvPhongChieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongChieu.RowHeadersVisible = false;
            dgvPhongChieu.EnableHeadersVisualStyles = false;
            dgvPhongChieu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvPhongChieu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhongChieu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvPhongChieu.RowTemplate.Height = 30;
        }

        private void TaiDanhSachPhong(int chonMaPhong = 0)
        {
            List<PhongChieuDTO> list = PhongGheBLL.GetAllPhong();
            dgvPhongChieu.DataSource = null;
            dgvPhongChieu.DataSource = list;

            if (dgvPhongChieu.Columns["MaPhong"] != null)
            {
                dgvPhongChieu.Columns["MaPhong"].HeaderText = "Mã";
                dgvPhongChieu.Columns["MaPhong"].FillWeight = 36;
            }
            if (dgvPhongChieu.Columns["MaRap"] != null) dgvPhongChieu.Columns["MaRap"].Visible = false;
            if (dgvPhongChieu.Columns["TenRap"] != null)
            {
                dgvPhongChieu.Columns["TenRap"].HeaderText = "Rạp";
                dgvPhongChieu.Columns["TenRap"].FillWeight = 128;
            }
            if (dgvPhongChieu.Columns["TenPhong"] != null)
            {
                dgvPhongChieu.Columns["TenPhong"].HeaderText = "Phòng";
                dgvPhongChieu.Columns["TenPhong"].FillWeight = 78;
            }
            if (dgvPhongChieu.Columns["LoaiPhong"] != null)
            {
                dgvPhongChieu.Columns["LoaiPhong"].HeaderText = "Loại";
                dgvPhongChieu.Columns["LoaiPhong"].FillWeight = 46;
            }
            if (dgvPhongChieu.Columns["SoHang"] != null) dgvPhongChieu.Columns["SoHang"].Visible = false;
            if (dgvPhongChieu.Columns["SoCot"] != null) dgvPhongChieu.Columns["SoCot"].Visible = false;
            if (dgvPhongChieu.Columns["TrangThai"] != null) dgvPhongChieu.Columns["TrangThai"].Visible = false;
            if (dgvPhongChieu.Columns["TongSoGhe"] != null)
            {
                dgvPhongChieu.Columns["TongSoGhe"].HeaderText = "Ghế";
                dgvPhongChieu.Columns["TongSoGhe"].FillWeight = 42;
            }
            if (dgvPhongChieu.Columns["TrangThaiHienThi"] != null)
            {
                dgvPhongChieu.Columns["TrangThaiHienThi"].HeaderText = "Trạng thái";
                dgvPhongChieu.Columns["TrangThaiHienThi"].FillWeight = 80;
            }

            if (list.Count == 0)
            {
                _maPhongDangChon = 0;
                _phongDangChon = null;
                pnlSoDoGhe.Controls.Clear();
                lblTenPhongDangXem.Text = "Chưa có phòng chiếu nào";
                lblThongKeGhe.Text = "";
                return;
            }

            PhongChieuDTO target = list.FirstOrDefault(p => p.MaPhong == chonMaPhong) ?? list[0];
            NapThongTinPhong(target);
        }

        private void NapThongTinPhong(PhongChieuDTO p)
        {
            _maPhongDangChon = p.MaPhong;
            _phongDangChon = p;

            txtMaPhong.Text = p.MaPhong.ToString();
            cboRapChieu.SelectedValue = p.MaRap;
            txtTenPhong.Text = p.TenPhong;
            cboLoaiPhong.SelectedItem = p.LoaiPhong;
            if (cboLoaiPhong.SelectedIndex < 0) cboLoaiPhong.SelectedIndex = 0;

            nudSoHang.Value = Math.Max(nudSoHang.Minimum, Math.Min(nudSoHang.Maximum, p.SoHang));
            nudSoCot.Value = Math.Max(nudSoCot.Minimum, Math.Min(nudSoCot.Maximum, p.SoCot));
            cboTrangThaiPhong.SelectedIndex = p.TrangThai ? 0 : 1;

            lblTenPhongDangXem.Text = p.TenRap + "  •  " + p.TenPhong + " (" + p.LoaiPhong + ")";
            VeSoDoGhe(p.MaPhong);
        }

        private Color LayMauGhe(GheDTO g)
        {
            if (!g.TrangThai) return _mauHong;
            string ten = (g.TenLoaiGhe ?? "").ToLower();
            if (ten.Contains("vip")) return _mauVIP;
            if (ten.Contains("đôi")) return _mauDoi;
            return _mauThuong;
        }

        private void VeSoDoGhe(int maPhong)
        {
            _gheDangChon = null;
            _nutGheDangChon = null;
            lblGheDangChon.Text = "Chưa chọn ghế (nhấn vào 1 ghế trên sơ đồ)";

            List<GheDTO> danhSachGhe = PhongGheBLL.GetGheByPhong(maPhong);

            pnlSoDoGhe.SuspendLayout();
            pnlSoDoGhe.Controls.Clear();

            if (danhSachGhe.Count > 0)
            {
                int btnW = 50, btnH = 38, gapX = 7, gapY = 7;
                var nhomHang = danhSachGhe.GroupBy(g => g.HangGhe).OrderBy(gr => gr.Key).ToList();
                int maxCot = danhSachGhe.Max(g => g.CotGhe);
                int totalRowWidth = maxCot * btnW + (maxCot - 1) * gapX;
                int startX = Math.Max(46, (pnlSoDoGhe.ClientSize.Width - totalRowWidth) / 2);
                int startY = 18;

                for (int r = 0; r < nhomHang.Count; r++)
                {
                    int y = startY + r * (btnH + gapY);

                    Label lblHang = new Label
                    {
                        Text = nhomHang[r].Key,
                        Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                        ForeColor = Color.FromArgb(71, 85, 105),
                        Size = new Size(28, btnH),
                        Location = new Point(startX - 34, y),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pnlSoDoGhe.Controls.Add(lblHang);

                    foreach (GheDTO g in nhomHang[r].OrderBy(x => x.CotGhe))
                    {
                        int x = startX + (g.CotGhe - 1) * (btnW + gapX);
                        bool laDoi = (g.TenLoaiGhe ?? "").ToLower().Contains("đôi");
                        Button btn = new Button
                        {
                            Text = g.TenGhe,
                            Tag = g,
                            Size = new Size(btnW, btnH),
                            Location = new Point(x, y),
                            FlatStyle = FlatStyle.Flat,
                            BackColor = LayMauGhe(g),
                            ForeColor = (!g.TrangThai || laDoi) ? Color.White : Color.FromArgb(15, 23, 42),
                            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                            Cursor = Cursors.Hand
                        };
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
                        btn.Click += BtnGhe_Click;

                        _toolTip.SetToolTip(btn, string.Format("{0} (ID: {1}) | {2} (+{3:N0}đ) | {4}",
                            g.TenGhe, g.MaGhe, g.TenLoaiGhe, g.PhuThu, g.TrangThaiHienThi));
                        pnlSoDoGhe.Controls.Add(btn);
                    }
                }
            }

            pnlSoDoGhe.ResumeLayout();

            int vip = danhSachGhe.Count(g => g.TrangThai && (g.TenLoaiGhe ?? "").ToLower().Contains("vip"));
            int doi = danhSachGhe.Count(g => g.TrangThai && (g.TenLoaiGhe ?? "").ToLower().Contains("đôi"));
            int hong = danhSachGhe.Count(g => !g.TrangThai);
            int thuong = danhSachGhe.Count - vip - doi - hong;
            lblThongKeGhe.Text = string.Format("Tổng: {0} ghế  |  Thường: {1}  |  VIP: {2}  |  Đôi: {3}  |  Hỏng: {4}",
                danhSachGhe.Count, thuong, vip, doi, hong);
        }

        private void BtnGhe_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            GheDTO g = btn?.Tag as GheDTO;
            if (g == null) return;

            if (_nutGheDangChon != null)
            {
                _nutGheDangChon.FlatAppearance.BorderSize = 1;
                _nutGheDangChon.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            }

            _nutGheDangChon = btn;
            _gheDangChon = g;
            btn.FlatAppearance.BorderSize = 3;
            btn.FlatAppearance.BorderColor = _mauVienChon;

            lblGheDangChon.Text = string.Format("Đang chọn ghế: {0} (Mã ghế: {1})", g.TenGhe, g.MaGhe);
            cboLoaiGhe.SelectedValue = g.MaLoaiGhe;
            cboTrangThaiGhe.SelectedIndex = g.TrangThai ? 0 : 1;
            CapNhatNhanPhuThu();
        }

        private void cboLoaiGhe_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNhanPhuThu();
        }

        private void CapNhatNhanPhuThu()
        {
            LoaiGheDTO lg = cboLoaiGhe.SelectedItem as LoaiGheDTO;
            lblPhuThuVal.Text = lg != null ? "+" + lg.PhuThu.ToString("N0") + " đ" : "+0 đ";
        }

        private void dgvPhongChieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PhongChieuDTO p = dgvPhongChieu.Rows[e.RowIndex].DataBoundItem as PhongChieuDTO;
            if (p != null) NapThongTinPhong(p);
        }

        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            if (cboRapChieu.SelectedValue == null)
            {
                MessageBox.Show("Chưa có dữ liệu rạp chiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PhongChieuDTO p = new PhongChieuDTO
            {
                MaRap = Convert.ToInt32(cboRapChieu.SelectedValue),
                TenPhong = txtTenPhong.Text,
                LoaiPhong = cboLoaiPhong.Text,
                SoHang = (int)nudSoHang.Value,
                SoCot = (int)nudSoCot.Value,
                TrangThai = (cboTrangThaiPhong.SelectedIndex == 0)
            };

            int newMaPhong;
            string err;
            if (!PhongGheBLL.AddPhong(p, out newMaPhong, out err))
            {
                MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong(newMaPhong);
            MessageBox.Show("Đã thêm " + p.TenPhong + " (Mã #" + newMaPhong + ") và sinh " + (p.SoHang * p.SoCot) + " ghế vào CinemaDB!",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSuaPhong_Click(object sender, EventArgs e)
        {
            if (_maPhongDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn một phòng chiếu trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soHangMoi = (int)nudSoHang.Value;
            int soCotMoi = (int)nudSoCot.Value;
            bool doiKichThuoc = _phongDangChon != null && (_phongDangChon.SoHang != soHangMoi || _phongDangChon.SoCot != soCotMoi);

            bool sinhLai = false;
            if (doiKichThuoc)
            {
                DialogResult dr = MessageBox.Show(
                    "Bạn đã thay đổi kích thước phòng. Có muốn sinh lại sơ đồ ghế theo số hàng/cột mới không?\n(Chọn No nếu chỉ muốn cập nhật thông tin chung.)",
                    "Cập nhật phòng", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Cancel) return;
                sinhLai = (dr == DialogResult.Yes);
            }

            PhongChieuDTO p = new PhongChieuDTO
            {
                MaPhong = _maPhongDangChon,
                MaRap = Convert.ToInt32(cboRapChieu.SelectedValue),
                TenPhong = txtTenPhong.Text,
                LoaiPhong = cboLoaiPhong.Text,
                SoHang = soHangMoi,
                SoCot = soCotMoi,
                TrangThai = (cboTrangThaiPhong.SelectedIndex == 0)
            };

            string err;
            if (!PhongGheBLL.UpdatePhong(p, sinhLai, out err))
            {
                MessageBox.Show(err, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong(p.MaPhong);
            MessageBox.Show("Cập nhật phòng chiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoaPhong_Click(object sender, EventArgs e)
        {
            if (_maPhongDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa phòng #" + _maPhongDangChon + " (" + txtTenPhong.Text + ") và toàn bộ ghế?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string err;
            if (!PhongGheBLL.DeletePhong(_maPhongDangChon, out err))
            {
                MessageBox.Show(err, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong();
            MessageBox.Show("Đã xóa phòng chiếu khỏi CinemaDB!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            _maPhongDangChon = 0;
            _phongDangChon = null;
            txtMaPhong.Text = "(Tự động)";
            txtTenPhong.Clear();
            cboLoaiPhong.SelectedIndex = 0;
            cboTrangThaiPhong.SelectedIndex = 0;
            nudSoHang.Value = 4;
            nudSoCot.Value = 5;
            txtTenPhong.Focus();
        }

        private void btnSinhGhe_Click(object sender, EventArgs e)
        {
            if (_maPhongDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn một phòng chiếu trước!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Sinh lại sơ đồ " + nudSoHang.Value + "×" + nudSoCot.Value + " cho phòng #" + _maPhongDangChon + "?\n(Chỉ thực hiện được nếu phòng chưa tạo ghế suất chiếu.)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            PhongChieuDTO p = new PhongChieuDTO
            {
                MaPhong = _maPhongDangChon,
                MaRap = Convert.ToInt32(cboRapChieu.SelectedValue),
                TenPhong = txtTenPhong.Text,
                LoaiPhong = cboLoaiPhong.Text,
                SoHang = (int)nudSoHang.Value,
                SoCot = (int)nudSoCot.Value,
                TrangThai = (cboTrangThaiPhong.SelectedIndex == 0)
            };

            string err;
            if (!PhongGheBLL.UpdatePhong(p, true, out err))
            {
                MessageBox.Show(err, "Không thể sinh lại ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong(_maPhongDangChon);
            MessageBox.Show("Đã sinh lại sơ đồ ghế thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCapNhatGhe_Click(object sender, EventArgs e)
        {
            if (_gheDangChon == null)
            {
                MessageBox.Show("Vui lòng click chọn một ghế trên sơ đồ bên trên!", "Chưa chọn ghế",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenGheDaSua = _gheDangChon.TenGhe;
            int maGheDaSua = _gheDangChon.MaGhe;
            int maLoaiMoi = Convert.ToInt32(cboLoaiGhe.SelectedValue);
            bool trangThaiMoi = (cboTrangThaiGhe.SelectedIndex == 0);

            string err;
            if (!PhongGheBLL.UpdateGhe(maGheDaSua, maLoaiMoi, trangThaiMoi, out err))
            {
                MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VeSoDoGhe(_maPhongDangChon);
            MessageBox.Show("Đã lưu thay đổi ghế " + tenGheDaSua + " vào CinemaDB!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXuatReport_Click(object sender, EventArgs e)
        {
            try
            {
                ReportPhongGheExporter.XuatVaMoBaoCao(PhongGheBLL.GetAllPhong(), PhongGheBLL.GetGheByPhong);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Report 3:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}