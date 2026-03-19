-- 1. Tạo database
IF DB_ID('QLSV_QLLH') IS NULL
BEGIN
    CREATE DATABASE QLSV_QLLH;
END
GO

USE QLSV_QLLH;
GO



-- 3. Tạo bảng Lớp học
CREATE TABLE dbo.LopHoc
(
    MaLop      NVARCHAR(20)  NOT NULL PRIMARY KEY,
    TenLop     NVARCHAR(100) NOT NULL,
    Khoa       NVARCHAR(20)  NULL,
    SiSo       INT           NULL
);
GO

-- 4. Tạo bảng Sinh viên
CREATE TABLE dbo.SinhVien
(
    MaSV     NVARCHAR(20)  NOT NULL PRIMARY KEY,
    HoTen    NVARCHAR(100) NOT NULL,
    MaLop    NVARCHAR(20)  NOT NULL,
    NgaySinh DATE          NULL,
    GioiTinh NVARCHAR(10)  NULL
);
GO

-- 5. Tạo khóa ngoại MaLop
ALTER TABLE dbo.SinhVien
ADD CONSTRAINT FK_SinhVien_LopHoc
FOREIGN KEY (MaLop) REFERENCES dbo.LopHoc(MaLop)
ON UPDATE CASCADE
ON DELETE CASCADE;
GO

-- 6. Tạo bảng Tài khoản đăng nhập
CREATE TABLE dbo.TaiKhoan
(
    TenDangNhap NVARCHAR(50) NOT NULL PRIMARY KEY,
    MatKhau     NVARCHAR(50) NOT NULL
);
GO

-- 7. Thêm dữ liệu mẫu cho Lớp học
INSERT INTO dbo.LopHoc (MaLop, TenLop, Khoa, SiSo) VALUES
(N'CNTT01', N'Công nghệ thông tin 01', N'K20', 45),
(N'CNTT02', N'Công nghệ thông tin 02', N'K20', 42),
(N'KT01',   N'Kế toán 01',              N'K20', 40);
GO

-- 8. Thêm dữ liệu mẫu cho Sinh viên
INSERT INTO dbo.SinhVien (MaSV, MaLop, HoTen, NgaySinh, GioiTinh) VALUES
(N'SV001', N'CNTT01', N'Nguyễn Văn A', '2003-01-01', N'Nam'),
(N'SV002', N'CNTT01', N'Trần Thị B',   '2003-05-15', N'Nữ'),
(N'SV003', N'CNTT02', N'Lê Văn C',     '2002-08-20', N'Nam');
GO

-- 9. Thêm tài khoản đăng nhập mặc định
INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau)
VALUES (N'admin', N'123456');
GO

-- 10. Kiểm tra nhanh
SELECT * FROM dbo.LopHoc;
SELECT * FROM dbo.SinhVien;
SELECT * FROM dbo.TaiKhoan;
GO