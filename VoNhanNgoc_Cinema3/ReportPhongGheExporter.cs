using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;
using Cinema3.DTO;

namespace Cinema3.Reports
{
    public static class ReportPhongGheExporter
    {
        public static void XuatVaMoBaoCao(List<PhongChieuDTO> danhSachPhong, Func<int, List<GheDTO>> layGheTheoPhong)
        {
            if (danhSachPhong == null || danhSachPhong.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu phòng chiếu để xuất báo cáo!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tongPhong = danhSachPhong.Count;
            int tongGheAll = 0;
            int tongHongAll = 0;
            StringBuilder bodyRooms = new StringBuilder();

            foreach (PhongChieuDTO p in danhSachPhong)
            {
                List<GheDTO> ghes = layGheTheoPhong(p.MaPhong) ?? new List<GheDTO>();
                int vip = ghes.Count(g => g.TrangThai && (g.TenLoaiGhe ?? "").ToLower().Contains("vip"));
                int doi = ghes.Count(g => g.TrangThai && (g.TenLoaiGhe ?? "").ToLower().Contains("đôi"));
                int hong = ghes.Count(g => !g.TrangThai);
                int thuong = ghes.Count - vip - doi - hong;

                tongGheAll += ghes.Count;
                tongHongAll += hong;

                bodyRooms.AppendLine("<section class='room'>");
                bodyRooms.AppendFormat("<h3>[#{0}] {1} — {2} <span class='badge'>{3}</span> <span class='status'>{4}</span></h3>",
                    p.MaPhong, Enc(p.TenRap), Enc(p.TenPhong), Enc(p.LoaiPhong), Enc(p.TrangThaiHienThi));
                bodyRooms.AppendFormat("<p class='meta'>Kích thước: <b>{0} hàng × {1} cột ({2} ghế)</b> &nbsp;|&nbsp; Thường: <b>{3}</b> &nbsp;|&nbsp; VIP: <b>{4}</b> &nbsp;|&nbsp; Đôi: <b>{5}</b> &nbsp;|&nbsp; Hỏng: <b class='danger'>{6}</b></p>",
                    p.SoHang, p.SoCot, ghes.Count, thuong, vip, doi, hong);

                bodyRooms.AppendLine("<table><thead><tr><th>Mã ghế</th><th>Nhãn ghế</th><th>Hàng</th><th>Cột</th><th>Loại ghế</th><th>Phụ thu (VNĐ)</th><th>Trạng thái</th></tr></thead><tbody>");
                foreach (GheDTO g in ghes)
                {
                    string rowCls = !g.TrangThai ? " class='broken'" : "";
                    bodyRooms.AppendFormat("<tr{0}><td>{1}</td><td><b>{2}</b></td><td>{3}</td><td>{4}</td><td>{5}</td><td style='text-align:right'>{6:N0}</td><td>{7}</td></tr>",
                        rowCls, g.MaGhe, Enc(g.TenGhe), Enc(g.HangGhe), g.CotGhe, Enc(g.TenLoaiGhe), g.PhuThu, Enc(g.TrangThaiHienThi));
                }
                bodyRooms.AppendLine("</tbody></table></section>");
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang='vi'><head><meta charset='UTF-8'><title>Report 3 - Danh sách phòng chiếu và ghế</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;margin:28px;color:#0f172a;background:#f8fafc}");
            sb.AppendLine(".paper{max-width:960px;margin:auto;background:#fff;padding:32px;border:1px solid #e2e8f0;border-radius:8px}");
            sb.AppendLine("h1{margin:0;color:#0f172a;font-size:22px;text-align:center}");
            sb.AppendLine(".sub{text-align:center;color:#64748b;margin:4px 0 20px;font-size:13px}");
            sb.AppendLine(".kpi{display:flex;gap:12px;margin-bottom:24px}");
            sb.AppendLine(".kpi div{flex:1;background:#f1f5f9;padding:12px;border-left:4px solid #0f172a;border-radius:4px}");
            sb.AppendLine(".kpi b{font-size:18px;display:block;margin-top:4px}");
            sb.AppendLine("h3{background:#1e293b;color:#fff;padding:10px 14px;border-radius:4px;margin:22px 0 6px;font-size:15px}");
            sb.AppendLine(".badge{background:#e11d48;padding:2px 8px;border-radius:10px;font-size:12px;margin-left:8px}");
            sb.AppendLine(".status{float:right;font-weight:normal;font-size:12px;opacity:.9}");
            sb.AppendLine(".meta{margin:6px 0 10px;font-size:13px;color:#334155}");
            sb.AppendLine(".danger{color:#dc2626}");
            sb.AppendLine("table{width:100%;border-collapse:collapse;font-size:12.5px}");
            sb.AppendLine("th,td{border:1px solid #cbd5e1;padding:6px 8px;text-align:center}");
            sb.AppendLine("th{background:#f1f5f9;color:#0f172a}");
            sb.AppendLine("tr.broken{background:#fee2e2;color:#991b1b}");
            sb.AppendLine(".print-btn{display:block;margin:0 auto 18px;padding:9px 20px;background:#0f172a;color:#fff;border:0;border-radius:4px;cursor:pointer;font-weight:bold}");
            sb.AppendLine(".footer{margin-top:28px;text-align:right;font-size:12.5px;color:#475569}");
            sb.AppendLine("@media print{.print-btn{display:none}body{margin:0;background:#fff}.paper{border:none;padding:12px}.room{page-break-inside:avoid}}");
            sb.AppendLine("</style></head><body><div class='paper'>");
            sb.AppendLine("<button class='print-btn' onclick='window.print()'>In / Lưu PDF (Ctrl + P)</button>");
            sb.AppendLine("<h1>BÁO CÁO DANH SÁCH PHÒNG CHIẾU VÀ GHẾ</h1>");
            sb.AppendFormat("<p class='sub'>Hệ thống Quản lý Rạp chiếu phim (Report 3 — CinemaDB) &nbsp;•&nbsp; Ngày xuất: {0:dd/MM/yyyy HH:mm}</p>", DateTime.Now);
            sb.AppendFormat("<div class='kpi'><div>Tổng số phòng chiếu<b>{0} phòng</b></div><div>Tổng số ghế<b>{1} ghế</b></div><div>Ghế hoạt động<b>{2} ghế</b></div><div>Ghế hỏng<b>{3} ghế</b></div></div>",
                tongPhong, tongGheAll, tongGheAll - tongHongAll, tongHongAll);
            sb.Append(bodyRooms);
            sb.AppendLine("<div class='footer'><p>Người lập báo cáo: ________________________</p></div></div></body></html>");

            string folder = Path.Combine(Application.StartupPath, "ExportedReports");
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, "Report3_PhongChieu_Ghe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".html");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private static string Enc(string s)
        {
            return WebUtility.HtmlEncode(s ?? "");
        }
    }
}