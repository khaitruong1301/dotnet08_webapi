CREATE DATABASE DOTNET08_DB_DEMO;
USE DOTNET08_DB_DEMO;

/*Script tạo bảng NHAN_VIEN*/
CREATE TABLE NHAN_VIEN(
    ID INT PRIMARY KEY,
    Ho NVARCHAR(50),
    Ten NVARCHAR(50),
    NgaySinh DATE,
    DiaChi NVARCHAR(100),
    Email NVARCHAR(100)
)

/*Dùng script cập nhật thêm trường*/
ALTER TABLE NHAN_VIEN
ADD SoDienThoai NVARCHAR(20);

/*Script thêm dữ liệu */
insert into NHAN_VIEN( Ho, Ten, NgaySinh, DiaChi, Email, SoDienThoai)
values(N'Nguyễn', N'Văn A', '1990-01-01', N'123 Lê Lợi, HCM', 'vana@example.com', '0123456789');

INSERT INTO NHAN_VIEN (Ho, Ten, NgaySinh, DiaChi, Email, SoDienThoai)
VALUES
(N'Nguyễn', N'Văn A', '1990-01-01', N'123 Lê Lợi, HCM', 'vana@example.com', '0123456789'),
(N'Trần', N'Thị Bình', '1992-03-15', N'45 Nguyễn Trãi, Quận 1, HCM', 'binh@example.com', '0912345678'),
(N'Lê', N'Văn Cường', '1988-07-20', N'78 Lê Văn Sỹ, Quận 3, HCM', 'cuong@example.com', '0987654321'),
(N'Phạm', N'Thị Dung', '1995-11-10', N'12 Phan Xích Long, Phú Nhuận, HCM', 'dung@example.com', '0901234567'),
(N'Hoàng', N'Minh Đức', '1991-05-25', N'56 Cộng Hòa, Tân Bình, HCM', 'duc@example.com', '0934567890'),
(N'Võ', N'Thị Hạnh', '1994-09-08', N'89 Âu Cơ, Tân Phú, HCM', 'hanh@example.com', '0971234568'),
(N'Đặng', N'Quốc Huy', '1987-12-12', N'23 Lý Thường Kiệt, Quận 10, HCM', 'huy@example.com', '0918765432'),
(N'Bùi', N'Thị Lan', '1996-04-18', N'34 Điện Biên Phủ, Bình Thạnh, HCM', 'lan@example.com', '0962345678'),
(N'Đỗ', N'Anh Minh', '1990-08-30', N'67 Nguyễn Văn Linh, Quận 7, HCM', 'minh@example.com', '0909876543'),
(N'Ngô', N'Thị Ngọc', '1993-06-14', N'90 Võ Văn Ngân, Thủ Đức, HCM', 'ngoc@example.com', '0937654321'),

(N'Dương', N'Thanh Phong', '1989-02-05', N'15 Trường Chinh, Tân Bình, HCM', 'phong@example.com', '0913456789'),
(N'Lý', N'Thị Quỳnh', '1997-10-22', N'28 Nguyễn Oanh, Gò Vấp, HCM', 'quynh@example.com', '0982345670'),
(N'Mai', N'Văn Sơn', '1992-01-17', N'44 Quang Trung, Gò Vấp, HCM', 'son@example.com', '0903456781'),
(N'Phan', N'Thị Thảo', '1995-07-09', N'77 Tô Hiến Thành, Quận 10, HCM', 'thao@example.com', '0974567891'),
(N'Trương', N'Hoàng Tuấn', '1986-11-28', N'19 Nguyễn Thị Minh Khai, Quận 1, HCM', 'tuan@example.com', '0935678901'),
(N'Đinh', N'Thị Uyên', '1998-03-03', N'50 Phạm Văn Đồng, Thủ Đức, HCM', 'uyen@example.com', '0967890123'),
(N'Cao', N'Văn Việt', '1991-09-19', N'63 Kha Vạn Cân, Thủ Đức, HCM', 'viet@example.com', '0915678902'),
(N'Hồ', N'Thị Xuân', '1994-12-07', N'82 Hậu Giang, Quận 6, HCM', 'xuan@example.com', '0986789012'),
(N'Vương', N'Gia Bảo', '1999-05-11', N'36 Nguyễn Văn Cừ, Quận 5, HCM', 'bao@example.com', '0904567892'),
(N'Tạ', N'Thị Cẩm', '1993-08-24', N'91 Hồng Bàng, Quận 5, HCM', 'cam@example.com', '0978901234'),

(N'Chu', N'Minh Hải', '1988-04-16', N'25 An Dương Vương, Quận 5, HCM', 'hai@example.com', '0936789012'),
(N'Kiều', N'Thị Kim', '1996-06-29', N'71 Lạc Long Quân, Quận 11, HCM', 'kim@example.com', '0968901234'),
(N'Lâm', N'Quốc Long', '1990-10-04', N'18 Hòa Bình, Tân Phú, HCM', 'long@example.com', '0916789012'),
(N'Châu', N'Thị Mai', '1997-02-13', N'49 Thống Nhất, Gò Vấp, HCM', 'mai@example.com', '0987890123'),
(N'Tô', N'Văn Nam', '1985-07-27', N'80 Nguyễn Kiệm, Phú Nhuận, HCM', 'nam@example.com', '0905678903'),
(N'Quách', N'Thị Oanh', '1992-12-21', N'14 Bạch Đằng, Bình Thạnh, HCM', 'oanh@example.com', '0979012345'),
(N'Tăng', N'Minh Phúc', '1994-01-31', N'39 Phan Văn Trị, Bình Thạnh, HCM', 'phuc@example.com', '0937890123'),
(N'Tống', N'Thị Trang', '1995-05-06', N'65 Nguyễn Sơn, Tân Phú, HCM', 'trang@example.com', '0969012345'),
(N'La', N'Văn Vinh', '1987-09-23', N'22 Lũy Bán Bích, Tân Phú, HCM', 'vinh@example.com', '0917890123'),
(N'Mạc', N'Thị Yến', '1998-11-15', N'53 Tân Kỳ Tân Quý, Tân Phú, HCM', 'yen@example.com', '0988901234'),
(N'Nguyễn', N'Thành Đạt', '1993-04-09', N'88 Lê Trọng Tấn, Tân Phú, HCM', 'dat@example.com', '0906789014');

/*thêm 1 trường mark xoá*/
ALTER TABLE NHAN_VIEN
ADD DaXoa BIT DEFAULT 0;

update NHAN_VIEN
set DaXoa = 0


/*Script xem dữ liệu*/
SELECT *
FROM NHAN_VIEN

/*Update*/
UPDATE NHAN_VIEN
SET Ten = N'Văn An'
WHERE ID = 2;

/*delete => trên thực tế dữ liệu xoá chỉ là update trường mark xoá*/
delete from NHAN_VIEN
WHERE ID = 2;

update NHAN_VIEN
set DaXoa = 1
where ID = 3;

SELECT *
FROM NHAN_VIEN
WHERE DaXoa = 0;


/*Xoá table*/
DROP TABLE NHAN_VIEN;




