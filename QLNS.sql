USE master;
GO

-- 1. Nếu đang có database này thì ngắt kết nối và xóa đi để làm lại từ đầu
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyNhanSu')
BEGIN
    ALTER DATABASE QuanLyNhanSu SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyNhanSu;
END
GO

-- 2. Tạo mới Database
CREATE DATABASE QuanLyNhanSu;
GO

USE QuanLyNhanSu;
GO

-- 3. Tạo các bảng
CREATE TABLE PhongBans (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenPhongBan NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(MAX)
);

CREATE TABLE ChucVus (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenChucVu NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(MAX)
);

CREATE TABLE NhanViens (
    Id INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(255) NOT NULL,
    NgaySinh DATETIME NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    CMND NVARCHAR(20) NOT NULL,
    NgayVaoLam DATETIME NOT NULL,
    DiaChi NVARCHAR(MAX) NOT NULL,
    SoDienThoai NVARCHAR(20) NOT NULL,
    HinhAnh NVARCHAR(MAX),
    PhongBanId INT NOT NULL,
    ChucVuId INT NOT NULL,
    CONSTRAINT FK_NhanVien_PhongBan FOREIGN KEY (PhongBanId) REFERENCES PhongBans(Id),
    CONSTRAINT FK_NhanVien_ChucVu FOREIGN KEY (ChucVuId) REFERENCES ChucVus(Id)
);

CREATE TABLE PhuCaps (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenPhuCap NVARCHAR(255) NOT NULL,
    MucPhuCap DECIMAL(18, 2) NOT NULL
);

CREATE TABLE BaoHiems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenBaoHiem NVARCHAR(255) NOT NULL,
    TyLeTrich DECIMAL(18, 4) NOT NULL
);

CREATE TABLE ChamCongs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NhanVienId INT NOT NULL,
    Ngay DATETIME NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL,
    GioVao DATETIME,
    GioRa DATETIME,
    GhiChu NVARCHAR(MAX),
    CONSTRAINT FK_ChamCong_NhanVien FOREIGN KEY (NhanVienId) REFERENCES NhanViens(Id)
);

CREATE TABLE TaiKhoans (
    MaTaiKhoan INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    QuyenHan NVARCHAR(50) NOT NULL,
    GhiChu NVARCHAR(200)
);

CREATE TABLE PhuCapNhanVien (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NhanVienId INT NOT NULL,
    PhuCapId INT NOT NULL,
    NgayApDung DATETIME NOT NULL,
    CONSTRAINT FK_PhuCapNhanVien_NhanVien FOREIGN KEY (NhanVienId) REFERENCES NhanViens(Id),
    CONSTRAINT FK_PhuCapNhanVien_PhuCap FOREIGN KEY (PhuCapId) REFERENCES PhuCaps(Id)
);

CREATE TABLE BaoHiemNhanViens (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NhanVienId INT NOT NULL,
    BaoHiemId INT NOT NULL,
    NgayApDung DATETIME NOT NULL,
    NgayHetHan DATETIME,
    CONSTRAINT FK_BaoHiemNhanVien_NhanVien FOREIGN KEY (NhanVienId) REFERENCES NhanViens(Id),
    CONSTRAINT FK_BaoHiemNhanVien_BaoHiem FOREIGN KEY (BaoHiemId) REFERENCES BaoHiems(Id)
);

CREATE TABLE ChamCongNhanViens (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NhanVienId INT NOT NULL,
    ThangNam DATETIME NOT NULL,
    SoNgayCong INT NOT NULL DEFAULT 0,
    SoNgayNghiPhep INT NOT NULL DEFAULT 0,
    SoNgayKhongPhep INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_ChamCongNhanVien_NhanVien FOREIGN KEY (NhanVienId) REFERENCES NhanViens(Id)
);

CREATE TABLE BangLuongs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NhanVienId INT NOT NULL,
    ThoiGian DATETIME NOT NULL,
    LuongCoBan DECIMAL(18, 2) NOT NULL,
    HeSoLuong FLOAT NOT NULL,
    TongPhuCap DECIMAL(18, 2),
    TienBaoHiem DECIMAL(18, 2) NOT NULL,
    SoNgayCong INT NOT NULL,
    TongLuong DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_BangLuong_NhanVien FOREIGN KEY (NhanVienId) REFERENCES NhanViens(Id)
);

CREATE TABLE Luongs (
    MaLuong INT PRIMARY KEY IDENTITY(1,1),
    MaNhanVien INT NOT NULL,
    ThangNam DATETIME NOT NULL,
    LuongCoBan REAL NOT NULL,
    HeSoLuong REAL NOT NULL,
    CONSTRAINT FK_Luongs_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanViens(Id)
);

-- 4. Chèn dữ liệu mẫu
INSERT INTO PhongBans (TenPhongBan, MoTa) VALUES (N'Hành chính', N'Phòng hành chính tổng hợp');
INSERT INTO ChucVus (TenChucVu, MoTa) VALUES (N'Nhân viên', N'Nhân viên chính thức');
GO
