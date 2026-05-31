-- Tạo database
CREATE DATABASE DB_QLCGP;
GO
USE DB_QLCGP;
GO
--------------------------------------------------
-- Bảng QueQuan
CREATE TABLE QueQuan (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenQueQuan NVARCHAR(100) NOT NULL
);

--------------------------------------------------
-- Bảng NgheNghiep
CREATE TABLE NgheNghiep (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenNgheNghiep NVARCHAR(100) NOT NULL
);
--------------------------------------------------
-- Bảng ThanhTich
CREATE TABLE ThanhTich (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MoTa NVARCHAR(255)
);
--------------------------------------------------
-- Bảng NguyenNhan
CREATE TABLE NguyenNhan (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MoTa NVARCHAR(255)
);
--------------------------------------------------
-- Bảng DiaDiemMaiTang
CREATE TABLE DiaDiemMaiTang (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenDiaDiem NVARCHAR(150)
);
-- Bảng QuanHe
CREATE TABLE QuanHe (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    LoaiQuanHe NVARCHAR(50) NOT NULL,
);
--------------------------------------------------
-- Bảng ThanhVien
CREATE TABLE ThanhVien (
    ID INT PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(255),
    NgayPhatSinh DATE,
    ID_Cha INT NULL,
    ID_Me INT NULL,
    ID_QueQuan INT NULL,
    ID_NgheNghiep INT NULL,
    ID_NguyenNhan INT NULL,
    ID_DiaDiemMaiTang INT NULL,
    FOREIGN KEY (ID_Cha) REFERENCES ThanhVien(ID),
    FOREIGN KEY (ID_Me) REFERENCES ThanhVien(ID),
    FOREIGN KEY (ID_QueQuan) REFERENCES QueQuan(ID),
    FOREIGN KEY (ID_NgheNghiep) REFERENCES NgheNghiep(ID),
    FOREIGN KEY (ID_NguyenNhan) REFERENCES NguyenNhan(ID),
    FOREIGN KEY (ID_DiaDiemMaiTang) REFERENCES DiaDiemMaiTang(ID)
);
--------------------------------------------------
-- Bảng QuanHe_ThanhVien
CREATE TABLE QuanHe_ThanhVien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    LoaiQuanHe NVARCHAR(50) NOT NULL,
    ID_TV1 INT NOT NULL,
    ID_TV2 INT NOT NULL,
    NgayPhatSinh DATE,
    FOREIGN KEY (ID_TV1) REFERENCES ThanhVien(ID),
    FOREIGN KEY (ID_TV2) REFERENCES ThanhVien(ID)
);
-- Bảng ThanhTich_ThanhVien
CREATE TABLE ThanhTich_ThanhVien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    ID_TV INT NOT NULL,
    ID_TT INT NOT NULL,
    NgayPhatSinh DATE,
    FOREIGN KEY (ID_TV) REFERENCES ThanhVien(ID),
    FOREIGN KEY (ID_TT) REFERENCES ThanhTich(ID)
);
-- Bảng KetThuc_ThanhVien
CREATE TABLE KetThuc_ThanhVien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    ID_TV INT NOT NULL,
    ID_NN INT NOT NULL,
    ID_DDMT INT NOT NULL,
    NgayPhatSinh DATE,
    FOREIGN KEY (ID_TV) REFERENCES ThanhVien(ID),
    FOREIGN KEY (ID_NN) REFERENCES NguyenNhan(ID),
    FOREIGN KEY (ID_DDMT) REFERENCES DiaDiemMaiTang(ID)
);
--------------------------------------------------
INSERT INTO NgheNghiep(TenNgheNghiep) VALUES 
(N'Giáo viên'),
(N'Bác sĩ'),
(N'Kỹ sư'),
(N'Nông dân'),
(N'Công nhân'),
(N'Lập trình viên'),
(N'Luật sư'),
(N'Kế toán'),
(N'Nhà báo'),
(N'Nhà thiết kế'),
(N'Tài xế'),
(N'Dược sĩ'),
(N'Nhân viên bán hàng'),
(N'Quản lý dự án'),
(N'Nhà nghiên cứu');
INSERT INTO QueQuan(TenQueQuan) VALUES 
(N'Tây Ninh'),
(N'TP Hồ Chí Minh'),
(N'Vĩnh Long'),
(N'Cà Mau');
INSERT INTO QuanHe(LoaiQuanHe) VALUES
('Con'),
(N'Vợ/Chồng');
INSERT INTO ThanhTich (MoTa) VALUES 
(N'Học sinh giỏi cấp Tỉnh/Thành phố'),
(N'Học sinh giỏi cấp Quốc gia'),
(N'Tốt nghiệp Đại học loại Giỏi/Xuất sắc'),
(N'Nhận học bổng du học toàn phần'),
(N'Đạt học vị Thạc sĩ/Tiến sĩ'),
(N'Có công trình nghiên cứu khoa học được công nhận'),
(N'Chiến sĩ thi đua cấp cơ sở/toàn quốc'),
(N'Đạt giải thưởng văn hóa - nghệ thuật - thể thao'),
(N'Có đóng góp xuất sắc cho cộng đồng/xã hội'),
(N'Doanh nhân tiêu biểu/Thành đạt');
INSERT INTO NguyenNhan (MoTa) VALUES 
(N'Tuổi già sức yếu'),
(N'Tai biến mạch máu não'),
(N'Nhồi máu cơ tim'),
(N'Ung thư'),
(N'Tai nạn giao thông'),
(N'Suy thận mãn tính'),
(N'Viêm phổi nặng'),
(N'Sốc nhiễm khuẩn'),
(N'Đột quỵ'),
(N'Bệnh tiểu đường biến chứng'),
(N'Suy gan'),
(N'Đuối nước');
INSERT INTO DiaDiemMaiTang (TenDiaDiem) VALUES 
(N'Nghĩa trang Đa Phước (Bình Chánh, TP.HCM)'),
(N'Công viên Nghĩa trang Phúc An Viên (Quận 9, TP.HCM)'),
(N'Sơn Trang Tiên Cảnh (Hòa Thành, Tây Ninh)');
-- Reset thông tin ThanhVien
-- Xóa bảng con
DELETE FROM ThanhTich_ThanhVien;
DELETE FROM KetThuc_ThanhVien;
DELETE FROM QuanHe_ThanhVien;

-- Xóa bảng chính
DELETE FROM ThanhVien;

-- Reset lại tất cả các ID về 0
DBCC CHECKIDENT ('ThanhTich_ThanhVien', RESEED, 0);
DBCC CHECKIDENT ('KetThuc_ThanhVien', RESEED, 0);
DBCC CHECKIDENT ('QuanHe_ThanhVien', RESEED, 0);
DBCC CHECKIDENT ('ThanhVien', RESEED, 0);