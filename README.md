/*
    CINEMADB - HE THONG QUAN LY RAP CHIEU PHIM
    SQL Server / T-SQL
    Bao gom dung 17 bang:
    RapChieu, PhongChieu, LoaiGhe, Ghe, Phim, SuatChieu,
    GheSuatChieu, KhachHang, NhanVien, HangThanhVien, DatVe,
    Ve, LoaiSanPham, SanPham, ChiTietDatHang, ThanhToan, KhuyenMai.
*/

USE master;
GO
IF DB_ID(N'CinemaDB') IS NULL
    CREATE DATABASE CinemaDB;
GO
USE CinemaDB;
GO

/* Xoa cac bang cu neu chay lai script (theo thu tu phu thuoc) */
DROP TABLE IF EXISTS dbo.ThanhToan;
DROP TABLE IF EXISTS dbo.ChiTietDatHang;
DROP TABLE IF EXISTS dbo.Ve;
DROP TABLE IF EXISTS dbo.GheSuatChieu;
DROP TABLE IF EXISTS dbo.DatVe;
DROP TABLE IF EXISTS dbo.SanPham;
DROP TABLE IF EXISTS dbo.SuatChieu;
DROP TABLE IF EXISTS dbo.Ghe;
DROP TABLE IF EXISTS dbo.NhanVien;
DROP TABLE IF EXISTS dbo.KhachHang;
DROP TABLE IF EXISTS dbo.Phim;
DROP TABLE IF EXISTS dbo.PhongChieu;
DROP TABLE IF EXISTS dbo.KhuyenMai;
DROP TABLE IF EXISTS dbo.HangThanhVien;
DROP TABLE IF EXISTS dbo.LoaiSanPham;
DROP TABLE IF EXISTS dbo.LoaiGhe;
DROP TABLE IF EXISTS dbo.RapChieu;
GO

/* 1. RAP CHIEU */
CREATE TABLE dbo.RapChieu (
    MaRap INT IDENTITY(1,1) PRIMARY KEY,
    TenRap NVARCHAR(120) NOT NULL,
    DiaChi NVARCHAR(250) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,
    Email VARCHAR(120) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_RapChieu_TrangThai DEFAULT 1
);
GO

/* 2. PHONG CHIEU */
CREATE TABLE dbo.PhongChieu (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    MaRap INT NOT NULL,
    TenPhong NVARCHAR(80) NOT NULL,
    LoaiPhong NVARCHAR(20) NOT NULL CONSTRAINT DF_Phong_Loai DEFAULT N'2D',
    SoHang INT NOT NULL,
    SoCot INT NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_Phong_TrangThai DEFAULT 1,
    CONSTRAINT FK_Phong_Rap FOREIGN KEY (MaRap) REFERENCES dbo.RapChieu(MaRap),
    CONSTRAINT UQ_Phong_Rap_Ten UNIQUE (MaRap, TenPhong),
    CONSTRAINT CK_Phong_KichThuoc CHECK (SoHang > 0 AND SoCot > 0)
);
GO

/* 3. LOAI GHE */
CREATE TABLE dbo.LoaiGhe (
    MaLoaiGhe INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiGhe NVARCHAR(50) NOT NULL,
    PhuThu DECIMAL(12,2) NOT NULL CONSTRAINT DF_LoaiGhe_PhuThu DEFAULT 0,
    MoTa NVARCHAR(200) NULL,
    CONSTRAINT CK_LoaiGhe_PhuThu CHECK (PhuThu >= 0)
);
GO

/* 4. GHE */
CREATE TABLE dbo.Ghe (
    MaGhe INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NOT NULL,
    MaLoaiGhe INT NOT NULL,
    HangGhe CHAR(1) NOT NULL,
    CotGhe INT NOT NULL,
    TenGhe AS (CONVERT(VARCHAR(1), HangGhe) + RIGHT('00' + CONVERT(VARCHAR(2), CotGhe), 2)) PERSISTED,
    TrangThai BIT NOT NULL CONSTRAINT DF_Ghe_TrangThai DEFAULT 1,
    CONSTRAINT FK_Ghe_Phong FOREIGN KEY (MaPhong) REFERENCES dbo.PhongChieu(MaPhong),
    CONSTRAINT FK_Ghe_Loai FOREIGN KEY (MaLoaiGhe) REFERENCES dbo.LoaiGhe(MaLoaiGhe),
    CONSTRAINT UQ_Ghe_Phong_Hang_Cot UNIQUE (MaPhong, HangGhe, CotGhe),
    CONSTRAINT CK_Ghe_Cot CHECK (CotGhe > 0)
);
GO

/* 5. PHIM */
CREATE TABLE dbo.Phim (
    MaPhim INT IDENTITY(1,1) PRIMARY KEY,
    TenPhim NVARCHAR(200) NOT NULL,
    TheLoai NVARCHAR(80) NOT NULL,
    ThoiLuong INT NOT NULL,
    NgayKhoiChieu DATE NULL,
    NgayKetThuc DATE NULL,
    DoTuoi NVARCHAR(10) NULL,
    DaoDien NVARCHAR(120) NULL,
    MoTa NVARCHAR(500) NULL,
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_Phim_TrangThai DEFAULT N'Đang chiếu',
    CONSTRAINT CK_Phim_ThoiLuong CHECK (ThoiLuong > 0),
    CONSTRAINT CK_Phim_Ngay CHECK (NgayKetThuc IS NULL OR NgayKhoiChieu IS NULL OR NgayKetThuc >= NgayKhoiChieu)
);
GO

/* 6. SUAT CHIEU */
CREATE TABLE dbo.SuatChieu (
    MaSuat INT IDENTITY(1,1) PRIMARY KEY,
    MaPhim INT NOT NULL,
    MaPhong INT NOT NULL,
    ThoiGianBatDau DATETIME2(0) NOT NULL,
    ThoiGianKetThuc DATETIME2(0) NOT NULL,
    GiaVeCoBan DECIMAL(12,2) NOT NULL,
    DinhDang NVARCHAR(10) NOT NULL CONSTRAINT DF_Suat_DinhDang DEFAULT N'2D',
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_Suat_TrangThai DEFAULT N'Đang mở bán',
    CONSTRAINT FK_Suat_Phim FOREIGN KEY (MaPhim) REFERENCES dbo.Phim(MaPhim),
    CONSTRAINT FK_Suat_Phong FOREIGN KEY (MaPhong) REFERENCES dbo.PhongChieu(MaPhong),
    CONSTRAINT CK_Suat_ThoiGian CHECK (ThoiGianKetThuc > ThoiGianBatDau),
    CONSTRAINT CK_Suat_Gia CHECK (GiaVeCoBan > 0)
);
GO

/* 7. GHE SUAT CHIEU */
CREATE TABLE dbo.GheSuatChieu (
    MaGheSuat INT IDENTITY(1,1) PRIMARY KEY,
    MaSuat INT NOT NULL,
    MaGhe INT NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_GheSuat_TrangThai DEFAULT N'Còn trống',
    GiaVe DECIMAL(12,2) NOT NULL,
    CONSTRAINT FK_GheSuat_Suat FOREIGN KEY (MaSuat) REFERENCES dbo.SuatChieu(MaSuat),
    CONSTRAINT FK_GheSuat_Ghe FOREIGN KEY (MaGhe) REFERENCES dbo.Ghe(MaGhe),
    CONSTRAINT UQ_GheSuat UNIQUE (MaSuat, MaGhe),
    CONSTRAINT CK_GheSuat_TrangThai CHECK (TrangThai IN (N'Còn trống', N'Đã giữ', N'Đã bán', N'Ngừng bán')),
    CONSTRAINT CK_GheSuat_Gia CHECK (GiaVe > 0)
);
GO

/* 8. KHACH HANG */
CREATE TABLE dbo.KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(120) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(10) NULL,
    SoDienThoai VARCHAR(15) NOT NULL UNIQUE,
    Email VARCHAR(120) NULL,
    DiaChi NVARCHAR(250) NULL,
    MaHang INT NULL,
    DiemTichLuy INT NOT NULL CONSTRAINT DF_KH_Diem DEFAULT 0,
    NgayDangKy DATE NOT NULL CONSTRAINT DF_KH_NgayDK DEFAULT (CONVERT(date, GETDATE())),
    CONSTRAINT CK_KH_Diem CHECK (DiemTichLuy >= 0)
);
GO

/* 9. NHAN VIEN (Đã tích hợp TenDangNhap, MatKhau, VaiTro) */
CREATE TABLE dbo.NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    MaRap INT NOT NULL,
    HoTen NVARCHAR(120) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(10) NULL,
    SoDienThoai VARCHAR(15) NOT NULL UNIQUE,
    Email VARCHAR(120) NULL,
    ChucVu NVARCHAR(50) NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL CONSTRAINT DF_NV_VaiTro DEFAULT N'Nhân viên bán hàng',
    NgayVaoLam DATE NOT NULL,
    Luong DECIMAL(14,2) NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_NV_TrangThai DEFAULT 1,
    CONSTRAINT FK_NV_Rap FOREIGN KEY (MaRap) REFERENCES dbo.RapChieu(MaRap),
    CONSTRAINT CK_NV_Luong CHECK (Luong >= 0),
    CONSTRAINT CK_NV_VaiTro CHECK (VaiTro IN (N'Quản lý', N'Nhân viên bán hàng'))
);
GO

/* 10. HANG THANH VIEN */
CREATE TABLE dbo.HangThanhVien (
    MaHang INT IDENTITY(1,1) PRIMARY KEY,
    TenHang NVARCHAR(50) NOT NULL UNIQUE,
    DiemToiThieu INT NOT NULL,
    TyLeGiam DECIMAL(5,2) NOT NULL CONSTRAINT DF_Hang_TyLe DEFAULT 0,
    MoTa NVARCHAR(200) NULL,
    CONSTRAINT CK_Hang_Diem CHECK (DiemToiThieu >= 0),
    CONSTRAINT CK_Hang_Giam CHECK (TyLeGiam BETWEEN 0 AND 100)
);
GO

/* 11. DAT VE (Đã tích hợp TongTienSanPham) */
CREATE TABLE dbo.DatVe (
    MaDatVe INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NULL,
    MaNV INT NULL,
    MaSuat INT NOT NULL,
    MaKhuyenMai INT NULL,
    NgayDat DATETIME2(0) NOT NULL CONSTRAINT DF_DatVe_Ngay DEFAULT SYSDATETIME(),
    TongTienVe DECIMAL(14,2) NOT NULL CONSTRAINT DF_DatVe_TienVe DEFAULT 0,
    TongTienSanPham DECIMAL(14,2) NOT NULL CONSTRAINT DF_DatVe_TienSP DEFAULT 0,
    TienGiam DECIMAL(14,2) NOT NULL CONSTRAINT DF_DatVe_TienGiam DEFAULT 0,
    TongThanhToan DECIMAL(14,2) NOT NULL CONSTRAINT DF_DatVe_Tong DEFAULT 0,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_DatVe_TrangThai DEFAULT N'Chờ thanh toán',
    CONSTRAINT FK_DatVe_KH FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang(MaKH),
    CONSTRAINT FK_DatVe_NV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT FK_DatVe_Suat FOREIGN KEY (MaSuat) REFERENCES dbo.SuatChieu(MaSuat),
    CONSTRAINT CK_DatVe_Tien CHECK (TongTienVe >= 0 AND TongTienSanPham >= 0 AND TienGiam >= 0 AND TongThanhToan >= 0),
    CONSTRAINT CK_DatVe_TrangThai CHECK (TrangThai IN (N'Chờ thanh toán', N'Đã thanh toán', N'Đã hủy'))
);
GO

/* 12. VE */
CREATE TABLE dbo.Ve (
    MaVe INT IDENTITY(1,1) PRIMARY KEY,
    MaDatVe INT NOT NULL,
    MaGheSuat INT NOT NULL UNIQUE,
    MaVeCode VARCHAR(30) NOT NULL UNIQUE,
    GiaVe DECIMAL(12,2) NOT NULL,
    NgayPhatHanh DATETIME2(0) NOT NULL CONSTRAINT DF_Ve_Ngay DEFAULT SYSDATETIME(),
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_Ve_TrangThai DEFAULT N'Đã phát hành',
    CONSTRAINT FK_Ve_DatVe FOREIGN KEY (MaDatVe) REFERENCES dbo.DatVe(MaDatVe),
    CONSTRAINT FK_Ve_GheSuat FOREIGN KEY (MaGheSuat) REFERENCES dbo.GheSuatChieu(MaGheSuat),
    CONSTRAINT CK_Ve_Gia CHECK (GiaVe > 0)
);
GO

/* 13. LOAI SAN PHAM */
CREATE TABLE dbo.LoaiSanPham (
    MaLoaiSP INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiSP NVARCHAR(80) NOT NULL UNIQUE,
    MoTa NVARCHAR(200) NULL
);
GO

/* 14. SAN PHAM */
CREATE TABLE dbo.SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    MaLoaiSP INT NOT NULL,
    TenSP NVARCHAR(120) NOT NULL,
    DonViTinh NVARCHAR(20) NOT NULL,
    DonGia DECIMAL(12,2) NOT NULL,
    SoLuongTon INT NOT NULL CONSTRAINT DF_SP_Ton DEFAULT 0,
    TrangThai BIT NOT NULL CONSTRAINT DF_SP_TrangThai DEFAULT 1,
    CONSTRAINT FK_SP_Loai FOREIGN KEY (MaLoaiSP) REFERENCES dbo.LoaiSanPham(MaLoaiSP),
    CONSTRAINT CK_SP_GiaTon CHECK (DonGia >= 0 AND SoLuongTon >= 0)
);
GO

/* 15. CHI TIET DAT HANG */
CREATE TABLE dbo.ChiTietDatHang (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaDatVe INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(12,2) NOT NULL,
    ThanhTien AS (SoLuong * DonGia) PERSISTED,
    CONSTRAINT FK_CTDH_DatVe FOREIGN KEY (MaDatVe) REFERENCES dbo.DatVe(MaDatVe),
    CONSTRAINT FK_CTDH_SP FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT UQ_CTDH_DatVe_SP UNIQUE (MaDatVe, MaSP),
    CONSTRAINT CK_CTDH_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_DonGia CHECK (DonGia >= 0)
);
GO

/* 16. THANH TOAN */
CREATE TABLE dbo.ThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaDatVe INT NOT NULL,
    PhuongThuc NVARCHAR(30) NOT NULL,
    SoTien DECIMAL(14,2) NOT NULL,
    ThoiGianThanhToan DATETIME2(0) NOT NULL CONSTRAINT DF_TT_Ngay DEFAULT SYSDATETIME(),
    MaGiaoDich VARCHAR(60) NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_TT_TrangThai DEFAULT N'Thành công',
    CONSTRAINT FK_TT_DatVe FOREIGN KEY (MaDatVe) REFERENCES dbo.DatVe(MaDatVe),
    CONSTRAINT CK_TT_SoTien CHECK (SoTien > 0),
    CONSTRAINT CK_TT_TrangThai CHECK (TrangThai IN (N'Thành công', N'Thất bại', N'Hoàn tiền'))
);
GO

/* 17. KHUYEN MAI */
CREATE TABLE dbo.KhuyenMai (
    MaKhuyenMai INT IDENTITY(1,1) PRIMARY KEY,
    MaCode VARCHAR(30) NOT NULL UNIQUE,
    TenKhuyenMai NVARCHAR(120) NOT NULL,
    LoaiKhuyenMai NVARCHAR(20) NOT NULL,
    GiaTri DECIMAL(12,2) NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    DieuKienToiThieu DECIMAL(14,2) NOT NULL CONSTRAINT DF_KM_DieuKien DEFAULT 0,
    TrangThai BIT NOT NULL CONSTRAINT DF_KM_TrangThai DEFAULT 1,
    CONSTRAINT CK_KM_Loai CHECK (LoaiKhuyenMai IN (N'PhanTram', N'TienMat')),
    CONSTRAINT CK_KM_GiaTri CHECK (GiaTri > 0),
    CONSTRAINT CK_KM_Ngay CHECK (NgayKetThuc >= NgayBatDau),
    CONSTRAINT CK_KM_DieuKien CHECK (DieuKienToiThieu >= 0)
);
GO

/* Bo sung cac khoa ngoai phu thuoc bang tao sau */
ALTER TABLE dbo.KhachHang
ADD CONSTRAINT FK_KH_Hang FOREIGN KEY (MaHang) REFERENCES dbo.HangThanhVien(MaHang);
GO
ALTER TABLE dbo.DatVe
ADD CONSTRAINT FK_DatVe_KM FOREIGN KEY (MaKhuyenMai) REFERENCES dbo.KhuyenMai(MaKhuyenMai);
GO

/* ======================== DU LIEU MAU ======================== */

/* Rap chieu */
SET IDENTITY_INSERT dbo.RapChieu ON;
INSERT dbo.RapChieu (MaRap, TenRap, DiaChi, SoDienThoai, Email, TrangThai) VALUES
(1, N'CGV Sư Vạn Hạnh', N'Vạn Hạnh Mall, Quận 10, TP. Hồ Chí Minh', '02838620001', 'svh@cinema.test', 1),
(2, N'CGV Crescent Mall', N'101 Tôn Dật Tiên, Quận 7, TP. Hồ Chí Minh', '02838620002', 'crescent@cinema.test', 1);
SET IDENTITY_INSERT dbo.RapChieu OFF;
GO

/* Phong chieu */
SET IDENTITY_INSERT dbo.PhongChieu ON;
INSERT dbo.PhongChieu (MaPhong, MaRap, TenPhong, LoaiPhong, SoHang, SoCot, TrangThai) VALUES
(1, 1, N'Phòng 01', N'2D', 4, 5, 1),
(2, 1, N'Phòng 02', N'3D', 4, 5, 1),
(3, 2, N'Phòng 01', N'2D', 4, 5, 1);
SET IDENTITY_INSERT dbo.PhongChieu OFF;
GO

/* Loai ghe */
SET IDENTITY_INSERT dbo.LoaiGhe ON;
INSERT dbo.LoaiGhe (MaLoaiGhe, TenLoaiGhe, PhuThu, MoTa) VALUES
(1, N'Ghế thường', 0, N'Ghế tiêu chuẩn'),
(2, N'Ghế VIP', 20000, N'Ghế có đệm ngồi cao cấp'),
(3, N'Ghế đôi', 50000, N'Ghế dành cho hai người');
SET IDENTITY_INSERT dbo.LoaiGhe OFF;
GO

/* Ghe: moi phong co 20 ghe (A-D, cot 1-5) */
INSERT dbo.Ghe (MaPhong, MaLoaiGhe, HangGhe, CotGhe)
SELECT p.MaPhong,
       CASE WHEN r.HangGhe = 'D' THEN 2 ELSE 1 END,
       r.HangGhe, c.CotGhe
FROM dbo.PhongChieu p
CROSS JOIN (VALUES ('A'),('B'),('C'),('D')) r(HangGhe)
CROSS JOIN (VALUES (1),(2),(3),(4),(5)) c(CotGhe);
GO

/* Phim */
SET IDENTITY_INSERT dbo.Phim ON;
INSERT dbo.Phim (MaPhim, TenPhim, TheLoai, ThoiLuong, NgayKhoiChieu, NgayKetThuc, DoTuoi, DaoDien, MoTa, TrangThai) VALUES
(1, N'Lật Mặt 8: Vòng Tay Nắng', N'Tâm lý, gia đình', 135, '2026-05-01', '2026-12-31', N'K', N'Lý Hải', N'Phim gia đình Việt Nam.', N'Đang chiếu'),
(2, N'Doraemon: Nobita và vùng đất mới', N'Hoạt hình', 105, '2026-06-01', '2026-12-31', N'P', N'Takumi Doyama', N'Phim hoạt hình phiêu lưu.', N'Đang chiếu'),
(3, N'Người Vợ Cuối Cùng', N'Kinh dị', 110, '2026-07-01', '2026-12-31', N'T16', N'Đạo diễn mẫu', N'Phim kinh dị giả lập.', N'Đang chiếu');
SET IDENTITY_INSERT dbo.Phim OFF;
GO

/* Suat chieu */
SET IDENTITY_INSERT dbo.SuatChieu ON;
INSERT dbo.SuatChieu (MaSuat, MaPhim, MaPhong, ThoiGianBatDau, ThoiGianKetThuc, GiaVeCoBan, DinhDang, TrangThai) VALUES
(1, 1, 1, '2026-12-20T09:00:00', '2026-12-20T11:15:00', 85000, N'2D', N'Đang mở bán'),
(2, 2, 1, '2026-12-20T13:00:00', '2026-12-20T14:45:00', 80000, N'2D', N'Đang mở bán'),
(3, 3, 2, '2026-12-20T18:00:00', '2026-12-20T19:50:00', 100000, N'3D', N'Đang mở bán'),
(4, 1, 3, '2026-12-21T10:00:00', '2026-12-21T12:15:00', 85000, N'2D', N'Đang mở bán');
SET IDENTITY_INSERT dbo.SuatChieu OFF;
GO

/* Hang thanh vien */
SET IDENTITY_INSERT dbo.HangThanhVien ON;
INSERT dbo.HangThanhVien (MaHang, TenHang, DiemToiThieu, TyLeGiam, MoTa) VALUES
(1, N'Đồng', 0, 0, N'Thành viên mới'),
(2, N'Bạc', 500, 5, N'Ưu đãi 5 phần trăm'),
(3, N'Vàng', 1500, 10, N'Ưu đãi 10 phần trăm');
SET IDENTITY_INSERT dbo.HangThanhVien OFF;
GO

/* Khach hang */
SET IDENTITY_INSERT dbo.KhachHang ON;
INSERT dbo.KhachHang (MaKH, HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, MaHang, DiemTichLuy, NgayDangKy) VALUES
(1, N'Nguyễn Minh Anh', '2002-03-15', N'Nữ', '0901000001', 'minhanh@example.test', N'Quận 10, TP.HCM', 2, 650, '2025-04-10'),
(2, N'Trần Quốc Bảo', '2001-08-22', N'Nam', '0901000002', 'quocbao@example.test', N'Quận 7, TP.HCM', 1, 120, '2026-01-12'),
(3, N'Lê Thu Hà', '1999-11-02', N'Nữ', '0901000003', 'thuha@example.test', N'Quận 3, TP.HCM', 3, 1800, '2024-09-20'),
(4, N'Phạm Gia Huy', '2003-06-18', N'Nam', '0901000004', 'giahuy@example.test', N'Thủ Đức, TP.HCM', 1, 80, '2026-03-01');
SET IDENTITY_INSERT dbo.KhachHang OFF;
GO

/* Nhan vien (Kem tai khoan dang nhap & vai tro) */
SET IDENTITY_INSERT dbo.NhanVien ON;
INSERT dbo.NhanVien (MaNV, MaRap, HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, ChucVu, TenDangNhap, MatKhau, VaiTro, NgayVaoLam, Luong, TrangThai) VALUES
(1, 1, N'Phạm Thanh Tùng', '1995-02-10', N'Nam', '0912000001', 'tung@cinema.test', N'Quản lý', 'admin', 'admin.123', N'Quản lý', '2022-03-01', 15000000, 1),
(2, 1, N'Võ Ngọc Mai', '1998-07-25', N'Nữ', '0912000002', 'mai@cinema.test', N'Nhân viên bán hàng', 'mai', 'mai.123', N'Nhân viên bán hàng', '2023-06-15', 8500000, 1),
(3, 2, N'Nguyễn Hoàng Long', '1997-12-05', N'Nam', '0912000003', 'long@cinema.test', N'Nhân viên bán hàng', 'long', 'long.123', N'Nhân viên bán hàng', '2024-01-10', 8000000, 1);
SET IDENTITY_INSERT dbo.NhanVien OFF;
GO

/* Loai san pham */
SET IDENTITY_INSERT dbo.LoaiSanPham ON;
INSERT dbo.LoaiSanPham (MaLoaiSP, TenLoaiSP, MoTa) VALUES
(1, N'Nước uống', N'Nước đóng chai và nước có gas'),
(2, N'Bắp rang', N'Các loại bắp rang'),
(3, N'Đồ ăn nhanh', N'Xúc xích, snack và thức ăn nhanh'),
(4, N'Combo', N'Combo bắp và nước');
SET IDENTITY_INSERT dbo.LoaiSanPham OFF;
GO

/* San pham */
SET IDENTITY_INSERT dbo.SanPham ON;
INSERT dbo.SanPham (MaSP, MaLoaiSP, TenSP, DonViTinh, DonGia, SoLuongTon, TrangThai) VALUES
(1, 1, N'Coca-Cola vừa', N'Ly', 35000, 100, 1),
(2, 1, N'Nước suối', N'Chai', 20000, 80, 1),
(3, 2, N'Bắp rang vị bơ', N'Phần', 45000, 70, 1),
(4, 2, N'Bắp rang vị caramel', N'Phần', 50000, 60, 1),
(5, 3, N'Xúc xích', N'Cây', 30000, 50, 1),
(6, 4, N'Combo bắp nước', N'Combo', 75000, 40, 1);
SET IDENTITY_INSERT dbo.SanPham OFF;
GO

/* Khuyen mai */
SET IDENTITY_INSERT dbo.KhuyenMai ON;
INSERT dbo.KhuyenMai (MaKhuyenMai, MaCode, TenKhuyenMai, LoaiKhuyenMai, GiaTri, NgayBatDau, NgayKetThuc, DieuKienToiThieu, TrangThai) VALUES
(1, 'WELCOME10', N'Chào mừng thành viên', N'PhanTram', 10, '2026-01-01', '2026-12-31', 100000, 1),
(2, 'GIAM20000', N'Giảm trực tiếp 20.000 đồng', N'TienMat', 20000, '2026-01-01', '2026-12-31', 150000, 1);
SET IDENTITY_INSERT dbo.KhuyenMai OFF;
GO

/* Tao trang thai ghe cho moi suat chieu */
INSERT dbo.GheSuatChieu (MaSuat, MaGhe, TrangThai, GiaVe)
SELECT sc.MaSuat, g.MaGhe, N'Còn trống',
       sc.GiaVeCoBan + lg.PhuThu
FROM dbo.SuatChieu sc
JOIN dbo.PhongChieu pc ON pc.MaPhong = sc.MaPhong
JOIN dbo.Ghe g ON g.MaPhong = pc.MaPhong
JOIN dbo.LoaiGhe lg ON lg.MaLoaiGhe = g.MaLoaiGhe;
GO

/* Dat ve mau (TongThanhToan = TongTienVe + TongTienSanPham - TienGiam) */
SET IDENTITY_INSERT dbo.DatVe ON;
INSERT dbo.DatVe (MaDatVe, MaKH, MaNV, MaSuat, MaKhuyenMai, NgayDat, TongTienVe, TongTienSanPham, TienGiam, TongThanhToan, TrangThai) VALUES
(1, 1, 2, 1, 1, '2026-12-18T10:15:00', 170000, 115000, 17000, 268000, N'Đã thanh toán'),
(2, 2, 2, 2, NULL, '2026-12-18T11:20:00', 80000, 75000, 0, 155000, N'Đã thanh toán'),
(3, 3, 3, 3, 2, '2026-12-18T14:05:00', 120000, 50000, 20000, 150000, N'Đã thanh toán');
SET IDENTITY_INSERT dbo.DatVe OFF;
GO

/* Ve mau: ghe A01, A02 va D01 o tung suat */
INSERT dbo.Ve (MaDatVe, MaGheSuat, MaVeCode, GiaVe, TrangThai)
SELECT 1, gs.MaGheSuat, 'VE0001', gs.GiaVe, N'Đã phát hành'
FROM dbo.GheSuatChieu gs JOIN dbo.Ghe g ON g.MaGhe = gs.MaGhe
WHERE gs.MaSuat = 1 AND g.HangGhe = 'A' AND g.CotGhe = 1;

INSERT dbo.Ve (MaDatVe, MaGheSuat, MaVeCode, GiaVe, TrangThai)
SELECT 1, gs.MaGheSuat, 'VE0002', gs.GiaVe, N'Đã phát hành'
FROM dbo.GheSuatChieu gs JOIN dbo.Ghe g ON g.MaGhe = gs.MaGhe
WHERE gs.MaSuat = 1 AND g.HangGhe = 'A' AND g.CotGhe = 2;

INSERT dbo.Ve (MaDatVe, MaGheSuat, MaVeCode, GiaVe, TrangThai)
SELECT 2, gs.MaGheSuat, 'VE0003', gs.GiaVe, N'Đã phát hành'
FROM dbo.GheSuatChieu gs JOIN dbo.Ghe g ON g.MaGhe = gs.MaGhe
WHERE gs.MaSuat = 2 AND g.HangGhe = 'A' AND g.CotGhe = 1;

INSERT dbo.Ve (MaDatVe, MaGheSuat, MaVeCode, GiaVe, TrangThai)
SELECT 3, gs.MaGheSuat, 'VE0004', gs.GiaVe, N'Đã phát hành'
FROM dbo.GheSuatChieu gs JOIN dbo.Ghe g ON g.MaGhe = gs.MaGhe
WHERE gs.MaSuat = 3 AND g.HangGhe = 'D' AND g.CotGhe = 1;
GO

/* Cap nhat trang thai ghe da ban theo ve */
UPDATE gs SET TrangThai = N'Đã bán'
FROM dbo.GheSuatChieu gs
JOIN dbo.Ve v ON v.MaGheSuat = gs.MaGheSuat;
GO

/* Chi tiet do an, nuoc uong */
INSERT dbo.ChiTietDatHang (MaDatVe, MaSP, SoLuong, DonGia) VALUES
(1, 3, 1, 45000),
(1, 1, 2, 35000),
(2, 6, 1, 75000),
(3, 4, 1, 50000);
GO

/* Thanh toan (Da dong bo theo TongThanhToan cua DatVe) */
INSERT dbo.ThanhToan (MaDatVe, PhuongThuc, SoTien, ThoiGianThanhToan, MaGiaoDich, TrangThai) VALUES
(1, N'Tiền mặt', 268000, '2026-12-18T10:17:00', 'TXN-CGV-0001', N'Thành công'),
(2, N'Ví điện tử', 155000, '2026-12-18T11:22:00', 'TXN-CGV-0002', N'Thành công'),
(3, N'Thẻ ngân hàng', 150000, '2026-12-18T14:08:00', 'TXN-CGV-0003', N'Thành công');
GO

/* ======================== KIEM TRA DU LIEU ======================== */
SELECT N'RapChieu' AS TenBang, COUNT(*) AS SoDong FROM dbo.RapChieu
UNION ALL SELECT N'PhongChieu', COUNT(*) FROM dbo.PhongChieu
UNION ALL SELECT N'LoaiGhe', COUNT(*) FROM dbo.LoaiGhe
UNION ALL SELECT N'Ghe', COUNT(*) FROM dbo.Ghe
UNION ALL SELECT N'Phim', COUNT(*) FROM dbo.Phim
UNION ALL SELECT N'SuatChieu', COUNT(*) FROM dbo.SuatChieu
UNION ALL SELECT N'GheSuatChieu', COUNT(*) FROM dbo.GheSuatChieu
UNION ALL SELECT N'KhachHang', COUNT(*) FROM dbo.KhachHang
UNION ALL SELECT N'NhanVien', COUNT(*) FROM dbo.NhanVien
UNION ALL SELECT N'HangThanhVien', COUNT(*) FROM dbo.HangThanhVien
UNION ALL SELECT N'DatVe', COUNT(*) FROM dbo.DatVe
UNION ALL SELECT N'Ve', COUNT(*) FROM dbo.Ve
UNION ALL SELECT N'LoaiSanPham', COUNT(*) FROM dbo.LoaiSanPham
UNION ALL SELECT N'SanPham', COUNT(*) FROM dbo.SanPham
UNION ALL SELECT N'ChiTietDatHang', COUNT(*) FROM dbo.ChiTietDatHang
UNION ALL SELECT N'ThanhToan', COUNT(*) FROM dbo.ThanhToan
UNION ALL SELECT N'KhuyenMai', COUNT(*) FROM dbo.KhuyenMai
ORDER BY TenBang;
GO
