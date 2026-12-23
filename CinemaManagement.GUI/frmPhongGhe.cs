using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaManagement.BLL;

namespace CinemaManagement
{
    public partial class frmPhongGhe : Form
    {
        readonly PhongGheBLL bll = new PhongGheBLL();

        private int _maPhongDangChon = 0;
        private int _soHangDangChon = 0;
        private int _soCotDangChon = 0;
        private int _maGheDangChon = 0;
        private string _tenGheDangChon = "";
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
                // TODO: Nếu CHECK constraint cột LoaiPhong trong CinemaDB chỉ cho '2D', '3D' thì xóa "IMAX"
                cboLoaiPhong.Items.AddRange(new string[] { "2D", "3D", "IMAX" });
                cboLoaiPhong.SelectedIndex = 0;

                cboTrangThaiPhong.Items.Clear();
                cboTrangThaiPhong.Items.AddRange(new string[] { "Hoạt động", "Bảo trì" });
                cboTrangThaiPhong.SelectedIndex = 0;

                cboTrangThaiGhe.Items.Clear();
                cboTrangThaiGhe.Items.AddRange(new string[] { "Hoạt động", "Hỏng" });
                cboTrangThaiGhe.SelectedIndex = 0;

                cboRapChieu.DisplayMember = "TenRap";
                cboRapChieu.ValueMember = "MaRap";
                cboRapChieu.DataSource = bll.GetAllRap();

                cboLoaiGhe.DisplayMember = "TenLoaiGhe";
                cboLoaiGhe.ValueMember = "MaLoaiGhe";
                cboLoaiGhe.DataSource = bll.GetAllLoaiGhe();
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
            DataTable dt = bll.GetAllPhong();
            dgvPhongChieu.DataSource = null;
            dgvPhongChieu.DataSource = dt;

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

            if (dt.Rows.Count == 0)
            {
                _maPhongDangChon = 0;
                _soHangDangChon = 0;
                _soCotDangChon = 0;
                pnlSoDoGhe.Controls.Clear();
                lblTenPhongDangXem.Text = "Chưa có phòng chiếu nào";
                lblThongKeGhe.Text = "";
                return;
            }

            DataRow target = dt.AsEnumerable()
                .FirstOrDefault(r => Convert.ToInt32(r["MaPhong"]) == chonMaPhong) ?? dt.Rows[0];
            NapThongTinPhong(target);
        }

        private void NapThongTinPhong(DataRow p)
        {
            _maPhongDangChon = Convert.ToInt32(p["MaPhong"]);
            _soHangDangChon = Convert.ToInt32(p["SoHang"]);
            _soCotDangChon = Convert.ToInt32(p["SoCot"]);

            txtMaPhong.Text = _maPhongDangChon.ToString();
            cboRapChieu.SelectedValue = Convert.ToInt32(p["MaRap"]);
            txtTenPhong.Text = p["TenPhong"].ToString();
            cboLoaiPhong.SelectedItem = p["LoaiPhong"].ToString();
            if (cboLoaiPhong.SelectedIndex < 0) cboLoaiPhong.SelectedIndex = 0;

            nudSoHang.Value = Math.Max(nudSoHang.Minimum, Math.Min(nudSoHang.Maximum, _soHangDangChon));
            nudSoCot.Value = Math.Max(nudSoCot.Minimum, Math.Min(nudSoCot.Maximum, _soCotDangChon));
            cboTrangThaiPhong.SelectedIndex = Convert.ToBoolean(p["TrangThai"]) ? 0 : 1;

            lblTenPhongDangXem.Text = p["TenRap"] + "  •  " + p["TenPhong"] + " (" + p["LoaiPhong"] + ")";
            VeSoDoGhe(_maPhongDangChon);
        }

        private Color LayMauGhe(DataRow g)
        {
            if (!Convert.ToBoolean(g["TrangThai"])) return _mauHong;
            string ten = (g["TenLoaiGhe"] ?? "").ToString().ToLower();
            if (ten.Contains("vip")) return _mauVIP;
            if (ten.Contains("đôi")) return _mauDoi;
            return _mauThuong;
        }

        private void VeSoDoGhe(int maPhong)
        {
            _maGheDangChon = 0;
            _tenGheDangChon = "";
            _nutGheDangChon = null;
            lblGheDangChon.Text = "Chưa chọn ghế (nhấn vào 1 ghế trên sơ đồ)";

            DataTable dtGhe = bll.GetGheByPhong(maPhong);
            var rows = dtGhe.AsEnumerable().ToList();

            pnlSoDoGhe.SuspendLayout();
            pnlSoDoGhe.Controls.Clear();

            if (rows.Count > 0)
            {
                int btnW = 50, btnH = 38, gapX = 7, gapY = 7;
                var nhomHang = rows.GroupBy(g => g["HangGhe"].ToString().Trim())
                                   .OrderBy(gr => gr.Key)
                                   .ToList();
                int maxCot = rows.Max(g => Convert.ToInt32(g["CotGhe"]));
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

                    foreach (DataRow g in nhomHang[r].OrderBy(x => Convert.ToInt32(x["CotGhe"])))
                    {
                        int cot = Convert.ToInt32(g["CotGhe"]);
                        int x = startX + (cot - 1) * (btnW + gapX);
                        string tenLoai = (g["TenLoaiGhe"] ?? "").ToString().ToLower();
                        bool trangThai = Convert.ToBoolean(g["TrangThai"]);
                        bool laDoi = tenLoai.Contains("đôi");

                        Button btn = new Button
                        {
                            Text = g["TenGhe"].ToString(),
                            Tag = g,
                            Size = new Size(btnW, btnH),
                            Location = new Point(x, y),
                            FlatStyle = FlatStyle.Flat,
                            BackColor = LayMauGhe(g),
                            ForeColor = (!trangThai || laDoi) ? Color.White : Color.FromArgb(15, 23, 42),
                            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                            Cursor = Cursors.Hand
                        };
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
                        btn.Click += BtnGhe_Click;

                        _toolTip.SetToolTip(btn, string.Format("{0} (ID: {1}) | {2} (+{3:N0}đ) | {4}",
                            g["TenGhe"], g["MaGhe"], g["TenLoaiGhe"],
                            Convert.ToDecimal(g["PhuThu"]), g["TrangThaiHienThi"]));
                        pnlSoDoGhe.Controls.Add(btn);
                    }
                }
            }

            pnlSoDoGhe.ResumeLayout();

            int vip = rows.Count(g => Convert.ToBoolean(g["TrangThai"]) && g["TenLoaiGhe"].ToString().ToLower().Contains("vip"));
            int doi = rows.Count(g => Convert.ToBoolean(g["TrangThai"]) && g["TenLoaiGhe"].ToString().ToLower().Contains("đôi"));
            int hong = rows.Count(g => !Convert.ToBoolean(g["TrangThai"]));
            int thuong = rows.Count - vip - doi - hong;
            lblThongKeGhe.Text = string.Format("Tổng: {0} ghế  |  Thường: {1}  |  VIP: {2}  |  Đôi: {3}  |  Hỏng: {4}",
                rows.Count, thuong, vip, doi, hong);
        }

        private void BtnGhe_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DataRow g = btn?.Tag as DataRow;
            if (g == null) return;

            if (_nutGheDangChon != null)
            {
                _nutGheDangChon.FlatAppearance.BorderSize = 1;
                _nutGheDangChon.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            }

            _nutGheDangChon = btn;
            _maGheDangChon = Convert.ToInt32(g["MaGhe"]);
            _tenGheDangChon = g["TenGhe"].ToString();
            btn.FlatAppearance.BorderSize = 3;
            btn.FlatAppearance.BorderColor = _mauVienChon;

            lblGheDangChon.Text = string.Format("Đang chọn ghế: {0} (Mã ghế: {1})", _tenGheDangChon, _maGheDangChon);
            cboLoaiGhe.SelectedValue = Convert.ToInt32(g["MaLoaiGhe"]);
            cboTrangThaiGhe.SelectedIndex = Convert.ToBoolean(g["TrangThai"]) ? 0 : 1;
            CapNhatNhanPhuThu();
        }

        private void cboLoaiGhe_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNhanPhuThu();
        }

        private void CapNhatNhanPhuThu()
        {
            DataRowView row = cboLoaiGhe.SelectedItem as DataRowView;
            lblPhuThuVal.Text = row != null ? "+" + Convert.ToDecimal(row["PhuThu"]).ToString("N0") + " đ" : "+0 đ";
        }

        private void dgvPhongChieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView drv = dgvPhongChieu.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv != null) NapThongTinPhong(drv.Row);
        }

        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            if (cboRapChieu.SelectedValue == null)
            {
                MessageBox.Show("Chưa có dữ liệu rạp chiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maRap = Convert.ToInt32(cboRapChieu.SelectedValue);
            int soHang = (int)nudSoHang.Value;
            int soCot = (int)nudSoCot.Value;
            bool trangThai = (cboTrangThaiPhong.SelectedIndex == 0);

            int newMaPhong;
            string err;
            if (!bll.AddPhong(maRap, txtTenPhong.Text, cboLoaiPhong.Text, soHang, soCot, trangThai, out newMaPhong, out err))
            {
                MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong(newMaPhong);
            MessageBox.Show("Đã thêm " + txtTenPhong.Text + " (Mã #" + newMaPhong + ") và sinh " + (soHang * soCot) + " ghế vào CinemaDB!",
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
            bool doiKichThuoc = (_soHangDangChon != soHangMoi || _soCotDangChon != soCotMoi);

            bool sinhLai = false;
            if (doiKichThuoc)
            {
                DialogResult dr = MessageBox.Show(
                    "Bạn đã thay đổi kích thước phòng. Có muốn sinh lại sơ đồ ghế theo số hàng/cột mới không?\n(Chọn No nếu chỉ muốn cập nhật thông tin chung.)",
                    "Cập nhật phòng", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Cancel) return;
                sinhLai = (dr == DialogResult.Yes);
            }

            string err;
            if (!bll.UpdatePhong(_maPhongDangChon, Convert.ToInt32(cboRapChieu.SelectedValue),
                    txtTenPhong.Text, cboLoaiPhong.Text, soHangMoi, soCotMoi,
                    cboTrangThaiPhong.SelectedIndex == 0, sinhLai, out err))
            {
                MessageBox.Show(err, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong(_maPhongDangChon);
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
            if (!bll.DeletePhong(_maPhongDangChon, out err))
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
            _soHangDangChon = 0;
            _soCotDangChon = 0;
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

            string err;
            if (!bll.UpdatePhong(_maPhongDangChon, Convert.ToInt32(cboRapChieu.SelectedValue),
                    txtTenPhong.Text, cboLoaiPhong.Text, (int)nudSoHang.Value, (int)nudSoCot.Value,
                    cboTrangThaiPhong.SelectedIndex == 0, true, out err))
            {
                MessageBox.Show(err, "Không thể sinh lại ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDanhSachPhong(_maPhongDangChon);
            MessageBox.Show("Đã sinh lại sơ đồ ghế thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCapNhatGhe_Click(object sender, EventArgs e)
        {
            if (_maGheDangChon <= 0)
            {
                MessageBox.Show("Vui lòng click chọn một ghế trên sơ đồ bên trên!", "Chưa chọn ghế",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string err;
            if (!bll.UpdateGhe(_maGheDangChon, Convert.ToInt32(cboLoaiGhe.SelectedValue),
                    cboTrangThaiGhe.SelectedIndex == 0, out err))
            {
                MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VeSoDoGhe(_maPhongDangChon);
            MessageBox.Show("Đã lưu thay đổi ghế " + _tenGheDangChon + " vào CinemaDB!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXuatReport_Click(object sender, EventArgs e)
        {
            using (var frm = new frmReportPhongGhe())
            {
                frm.ShowDialog(this);
            }
        }
    }
}
