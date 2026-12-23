using CinemaManagement.CinemaManagement.DAL;
using CinemaManagement.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.CinemaManagement.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Vui lòng nhập tên đăng nhập.");
            if (string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Vui lòng nhập mật khẩu.");
            if (string.IsNullOrWhiteSpace(vaiTro))
                throw new Exception("Vui lòng chọn vai trò.");
            return taiKhoanDAL.DangNhap(tenDangNhap.Trim(), matKhau, vaiTro);
        }
    }
}
