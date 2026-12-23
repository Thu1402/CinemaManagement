using CinemaManagement.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.CinemaManagement.BLL
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL dal = new NhanVienDAL();
        public bool Login(string u, string p, string v)
        {
            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
                throw new Exception("Tên đăng nhập và mật khẩu không được để trống."); return dal.Login(u, p, v);
        }
        public DataTable GetDanhSachRap(string maRap = "", string tenRap = "")
        {
            return dal.GetDanhSachRap(maRap, tenRap);
        }
        public DataTable GetDanhSachNhanVien(string keyword = "")
        {
            return dal.GetDanhSachNhanVien(keyword);
        }
        public void insertNhanvien(string maRap, string hoTen, DateTime ngaySinh, bool gioiTinh, string sdt,
            string email, string chucVu, string tk, string mk, string vaiTro, bool trangThai, decimal luong, DateTime ngayVaoLam)
        {
            Validate(maRap, hoTen, sdt, tk, mk, luong); dal.insertNhanvien(maRap, hoTen, ngaySinh, gioiTinh ? "Nam" : "Nữ",
            sdt, email, chucVu, tk, mk, vaiTro, trangThai, luong, ngayVaoLam);
        }
        public void updateNhanvien(int maNV, string maRap, string hoTen, DateTime ngaySinh, bool gioiTinh,
            string sdt, string email, string chucVu, string tk, string mk, string vaiTro, bool trangThai, decimal luong, DateTime ngayVaoLam)
        {
            if (maNV <= 0) throw new Exception("Mã nhân viên không hợp lệ."); Validate(maRap, hoTen, sdt, tk, mk, luong);
            dal.updateNhanvien(maNV, maRap, hoTen, ngaySinh, gioiTinh ? "Nam" : "Nữ", sdt, email, chucVu, tk, mk, vaiTro, trangThai, luong, ngayVaoLam);
        }
        public void resetMatKhau(int maNV, string mk)
        {
            if (maNV <= 0) throw new Exception("Mã nhân viên không hợp lệ.");
            if (string.IsNullOrWhiteSpace(mk))
                throw new Exception("Vui lòng nhập mật khẩu mới."); dal.resetMatKhau(maNV, mk);
        }
        public void khoaTaiKhoan(int maNV, bool trangThai)
        {
            if (maNV <= 0)
                throw new Exception("Mã nhân viên không hợp lệ."); dal.khoaTaiKhoan(maNV, trangThai);
        }
        private void Validate(string r, string h, string s, string tk, string mk, decimal l)
        {

            if (string.IsNullOrWhiteSpace(r) || string.IsNullOrWhiteSpace(h) || string.IsNullOrWhiteSpace(s) || string.IsNullOrWhiteSpace(tk) || string.IsNullOrWhiteSpace(mk))
                throw new Exception("Vui lòng điền đầy đủ thông tin nhân viên.");
            if (l < 0)

                throw new Exception("Lương không được âm.");
        }
    }
}
