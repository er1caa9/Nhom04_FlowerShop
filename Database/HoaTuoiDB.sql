-- Chạy file này trong SQL Server Management Studio (mỗi thành viên chạy 1 lần trên máy mình)
USE master;
GO
IF DB_ID('HoaTuoiDB') IS NOT NULL
BEGIN
    ALTER DATABASE HoaTuoiDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HoaTuoiDB;
END
GO
CREATE DATABASE HoaTuoiDB;
GO
USE HoaTuoiDB;
GO

CREATE TABLE LoaiHoa (
    MaLoai  INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

CREATE TABLE Hoa (
    MaHoa   INT IDENTITY(1,1) PRIMARY KEY,
    TenHoa  NVARCHAR(150) NOT NULL,
    MoTa    NVARCHAR(500) NULL,
    DonGia  DECIMAL(18,0) NOT NULL,
    HinhAnh NVARCHAR(200) NULL,
    MaLoai  INT NOT NULL REFERENCES LoaiHoa(MaLoai)
);

CREATE TABLE KhachHang (
    MaKH    INT IDENTITY(1,1) PRIMARY KEY,
    TenKH   NVARCHAR(100) NOT NULL,
    Email   VARCHAR(100) NOT NULL UNIQUE,
    MatKhau VARCHAR(100) NOT NULL,          -- lưu SHA256 (chữ HOA)
    SDT     VARCHAR(15) NULL,
    DiaChi  NVARCHAR(200) NULL,
    VaiTro  VARCHAR(20) NOT NULL DEFAULT 'KhachHang'   -- 'Admin' hoặc 'KhachHang'
);

CREATE TABLE DonHang (
    MaDH         INT IDENTITY(1,1) PRIMARY KEY,
    MaKH         INT NOT NULL REFERENCES KhachHang(MaKH),
    NgayDat      DATETIME NOT NULL DEFAULT GETDATE(),
    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SDTNguoiNhan VARCHAR(15) NOT NULL,
    DiaChiGiao   NVARCHAR(200) NOT NULL,
    LoiNhan      NVARCHAR(300) NULL,
    TrangThai    NVARCHAR(30) NOT NULL DEFAULT N'Chờ duyệt',
    TongTien     DECIMAL(18,0) NOT NULL
);

CREATE TABLE ChiTietDonHang (
    MaDH    INT NOT NULL REFERENCES DonHang(MaDH),
    MaHoa   INT NOT NULL REFERENCES Hoa(MaHoa),
    SoLuong INT NOT NULL,
    DonGia  DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaDH, MaHoa)
);
GO

-- ===== Dữ liệu mẫu =====
INSERT INTO LoaiHoa (TenLoai) VALUES
(N'Hoa hồng'), (N'Hoa hướng dương'), (N'Hoa lan'), (N'Bó hoa sinh nhật');

INSERT INTO Hoa (TenHoa, MoTa, DonGia, HinhAnh, MaLoai) VALUES
(N'Hồng đỏ 20 bông',      N'Bó hồng đỏ thắm tặng người thương',     450000, 'hong-do.jpg',   1),
(N'Hồng phấn 10 bông',    N'Hồng phấn nhẹ nhàng, gói giấy kraft',   280000, 'hong-phan.jpg', 1),
(N'Hướng dương rạng rỡ',  N'5 bông hướng dương tươi',               220000, 'huong-duong.jpg', 2),
(N'Hướng dương mix baby', N'Hướng dương kết hợp baby trắng',        320000, 'huong-duong-mix.jpg', 2),
(N'Lan hồ điệp trắng',    N'Chậu lan hồ điệp 5 cành',              1200000, 'lan-trang.jpg', 3),
(N'Lan hồ điệp tím',      N'Chậu lan hồ điệp tím sang trọng',      1350000, 'lan-tim.jpg',   3),
(N'Bó hoa sinh nhật vui', N'Hoa mix nhiều màu, kèm thiệp',          380000, 'sinh-nhat-1.jpg', 4),
(N'Bó hoa sinh nhật ngọt',N'Hoa mix tông hồng, kèm thiệp',          420000, 'sinh-nhat-2.jpg', 4);

-- Mật khẩu cả 2 tài khoản đều là: 123456
INSERT INTO KhachHang (TenKH, Email, MatKhau, SDT, DiaChi, VaiTro) VALUES
(N'Quản trị viên', 'admin@hoa.vn', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', '0900000001', N'TP.HCM', 'Admin'),
(N'Khách mẫu',     'khach@hoa.vn', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', '0900000002', N'TP.HCM', 'KhachHang');
GO