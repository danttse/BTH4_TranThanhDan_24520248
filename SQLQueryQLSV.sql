CREATE DATABASE QuanLySinhVien_TH4_LTTQ;

USE QuanLySinhVien_TH4_LTTQ;

CREATE TABLE Khoa
(
	MaKhoa NVARCHAR(10) NOT NULL,
	TenKhoa NVARCHAR(40),
);

CREATE TABLE SinhVien 
(
	MaSV NVARCHAR(10) NOT NULL,
	TenSV NVARCHAR(20),
	MaKhoa NVARCHAR(10),
	DiemTB FLOAT
);

ALTER TABLE Khoa ADD CONSTRAINT pk_khoa PRIMARY KEY (MaKhoa);
ALTER TABLE SinhVien ADD CONSTRAINT pk_sinhvien PRIMARY KEY (MaSV);
ALTER TABLE SinhVien ADD CONSTRAINT fk_sinhvien FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa);

INSERT INTO Khoa VALUES ('CNPM',  N'Khoa Công nghệ Phần mềm');
INSERT INTO Khoa VALUES ('HTTT',  N'Khoa Hệ thống Thông tin');
INSERT INTO Khoa VALUES ('KTMT',  N'Khoa Kỹ thuật Máy tính');
INSERT INTO Khoa VALUES ('MMT',   N'Khoa MMT & Truyền thông');
INSERT INTO Khoa VALUES ('KHMT',  N'Khoa Khoa học Máy tính');
INSERT INTO Khoa VALUES ('KHKTTT',N'Khoa Khoa học và Kỹ thuật Thông tin');

SELECT * FROM Khoa;

INSERT INTO SinhVien VALUES ('SV001', N'Nguyễn Văn An',        'CNPM', 8.2);
INSERT INTO SinhVien VALUES ('SV002', N'Lê Thị Bình',          'HTTT', 7.5);
INSERT INTO SinhVien VALUES ('SV003', N'Trần Đình Cường',      'KTMT', 6.8);
INSERT INTO SinhVien VALUES ('SV004', N'Phạm Thu Dung',        'KHMT', 9.1);
INSERT INTO SinhVien VALUES ('SV005', N'Hoàng Trung Hiếu',     'MMT',  7.9);

SELECT * FROM SinhVien;


