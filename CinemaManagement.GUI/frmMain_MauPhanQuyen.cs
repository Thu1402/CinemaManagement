using System;
using System.Data;
using System.Windows.Forms;
using CinemaManagement.BLL;

namespace CinemaManagement
{
    // FILE THAM KHẢO - KHÔNG ĐÈ LÊN frmMain.cs / frmMain.Designer.cs CÓ SẴN CỦA NHÓM.
    // Dùng để đối chiếu cách đọc Session phân quyền và lấy thống kê tổng quan qua PhongGheBLL (EF6).
    public static class FrmMainPhanQuyenMau
    {
        public static void ApDungPhanQuyen(
            string vaiTro,
            Control btnNhanVien,
            Control btnThongKe,
            Control btnPhongGhe)
        {
            // Khớp bảng phân quyền Chương 1 & mục 3.5:
            // Quản lý (admin): hiện đầy đủ menu
            // Nhân viên bán hàng (mai): ẩn/khóa Nhân viên, Thống kê, Phòng ghế
            bool laQuanLy = string.Equals((vaiTro ?? "").Trim(), "Quản lý", StringComparison.OrdinalIgnoreCase);

            if (btnNhanVien != null) btnNhanVien.Visible = laQuanLy;
            if (btnThongKe != null) btnThongKe.Visible = laQuanLy;
            if (btnPhongGhe != null) btnPhongGhe.Visible = laQuanLy;
        }

        public static void NapDashboardSample(
            Label lblDoanhThu,
            Label lblVeBan,
            Label lblPhimDangChieu,
            Label lblTongPhong,
            Label lblTongGhe)
        {
            var bll = new PhongGheBLL();
            DataTable dt = bll.GetDashboardSummary();
            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];
            if (lblDoanhThu != null) lblDoanhThu.Text = Convert.ToDecimal(row["TongDoanhThu"]).ToString("N0") + " VNĐ";
            if (lblVeBan != null) lblVeBan.Text = row["VeDaPhatHanh"].ToString();
            if (lblPhimDangChieu != null) lblPhimDangChieu.Text = row["PhimDangChieu"].ToString();
            if (lblTongPhong != null) lblTongPhong.Text = row["TongSoPhong"].ToString();
            if (lblTongGhe != null) lblTongGhe.Text = row["TongSoGheHoatDong"].ToString();
        }
    }
}
