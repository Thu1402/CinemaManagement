using CinemaManagement.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement
{
    public class ReportNhanVienBLL
    {
        private readonly ReportNhanVienDAL reportNhanVienDAL = new ReportNhanVienDAL();

        public DataTable GetDanhSachNhanVien()
        {
            return reportNhanVienDAL.GetReportNhanVien();
        }

        public DataTable GetDanhSachNhanVien(int? maRap)
        {
            return reportNhanVienDAL.GetReportNhanVien(maRap);
        }
        public int DemTongNhanvien(DataTable dt)
        {
            if (dt == null)
                throw new Exception("Danh sách nhân viên không hợp lệ.");
            return dt.Rows.Count;
        }

        public int DemDangLam(DataTable dt)
        {
            if (dt == null)
                throw new Exception("Danh sách nhân viên không hợp lệ.");
            return dt.AsEnumerable().Count(row => row.Field<string>("TrangThai") == "Đang làm việc");
        }

        public int DemDaKhoa(DataTable dt)
        {

            return dt.Rows.Count - DemDangLam(dt);
        }

        public int DemQuanLy(DataTable dt)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["ChucVu"].ToString() == "Quản lý")
                {
                    count++;
                }
            }
            return count;
        }

    }
}
