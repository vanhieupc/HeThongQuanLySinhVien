USE [master]
GO

/****** Tự động xóa DB cũ nếu đã tồn tại để tránh lỗi khi chạy lại nhiều lần ******/
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLySinhVien_D')
    DROP DATABASE [QuanLySinhVien_D];
GO

CREATE DATABASE [QuanLySinhVien_D]
GO

ALTER DATABASE [QuanLySinhVien_D] SET COMPATIBILITY_LEVEL = 170
GO

USE [QuanLySinhVien_D]
GO

-- ==========================================
-- 1. TẠO BẢNG (TABLES)
-- ==========================================

CREATE TABLE [dbo].[ChuyenNganh](
    [MaCN] [int] IDENTITY(1,1) NOT NULL,
    [TenCN] [nvarchar](100) NOT NULL,
    PRIMARY KEY CLUSTERED ([MaCN] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Diem](
    [MaSV] [bigint] NOT NULL,
    [MaMH] [varchar](20) NOT NULL,
    [DiemSo] [float] NULL,
    [HocKy] [nvarchar](20) NULL,
    [DiemChuyenCan] [float] NULL,
    [DiemGiuaKy] [float] NULL,
    [DiemCuoiKy] [float] NULL,
    [DiemTrungBinh] [float] NULL,
    [Lop] [nvarchar](50) NULL,
    [TrangThai] [nvarchar](50) NULL,
    [Nganh] [nvarchar](100) NULL,
    [NamHoc] [int] NULL,
    CONSTRAINT [PK_Diem] PRIMARY KEY CLUSTERED ([MaSV] ASC, [MaMH] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[GiangVien](
    [MaGV] [nvarchar](250) NOT NULL,
    [HoTen] [nvarchar](100) NOT NULL,
    [Email] [nvarchar](100) NULL,
    [MaCN] [int] NULL,
    [SoDienThoai] [nvarchar](20) NULL,
    [Khoa] [nvarchar](100) NULL,
    [ChucDanh] [nvarchar](50) NULL,
    [TrangThai] [nvarchar](50) NULL,
    CONSTRAINT [PK_GiangVien] PRIMARY KEY CLUSTERED ([MaGV] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[MonHoc](
    [MaMH] [nvarchar](50) NOT NULL,
    [TenMH] [nvarchar](100) NOT NULL,
    [SoTinChi] [int] NOT NULL,
    [MaGV] [nvarchar](250) NULL,
    [HocKy] [nvarchar](50) NULL,
    [Khoa] [nvarchar](100) NULL,
    [SiSoHienTai] [int] NULL DEFAULT ((0)),
    [SiSoToiDa] [int] NULL DEFAULT ((60)),
    [TrangThai] [nvarchar](50) NULL DEFAULT (N'Đang mở'),
    CONSTRAINT [PK_MonHoc] PRIMARY KEY CLUSTERED ([MaMH] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[SinhVien](
    [MaSV] [bigint] NOT NULL,
    [HoTen] [nvarchar](100) NOT NULL,
    [NgaySinh] [date] NULL,
    [GioiTinh] [nvarchar](10) NULL,
    [QueQuan] [nvarchar](200) NULL,
    [MaCN] [int] NULL,
    [TrangThai] [nvarchar](50) NULL DEFAULT (N'Đang học'),
    [Email] [nvarchar](255) NULL,
    [SoDienThoai] [nvarchar](20) NULL,
    [Nganh] [nvarchar](200) NULL,
    [NamHoc] [int] NULL,
    [Sdt] [nvarchar](20) NULL,
    [LopHoc] [nvarchar](100) NULL,
    [TenCN_TuNhap] [nvarchar](255) NULL,
    [TenMonHoc] [nvarchar](250) NULL,
    [NamThu] [int] NULL,
    [GpaTuNhap] [float] NULL,
    [GpaNam1] [float] NULL,
    [GpaNam2] [float] NULL,
    [GpaNam3] [float] NULL,
    [GpaNam4] [float] NULL,
    [NganhHoc] [nvarchar](255) NULL,
    CONSTRAINT [PK_SinhVien] PRIMARY KEY CLUSTERED ([MaSV] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[TaiKhoan](
    [Username] [varchar](50) NOT NULL,
    [Password] [varchar](255) NOT NULL,
    [HoTen] [nvarchar](100) NULL,
    [Role] [nvarchar](20) NULL DEFAULT ('Admin'),
    PRIMARY KEY CLUSTERED ([Username] ASC)
) ON [PRIMARY]
GO

-- ==========================================
-- 2. THÊM DỮ LIỆU (INSERT)
-- ==========================================

SET IDENTITY_INSERT [dbo].[ChuyenNganh] ON 
INSERT [dbo].[ChuyenNganh] ([MaCN], [TenCN]) VALUES 
(1, N'CNTT'), (2, N'Kế toán'), (3, N'Luật kinh tế'), 
(4, N'CNTT'), (5, N'Kế toán'), (6, N'Luật kinh tế')
SET IDENTITY_INSERT [dbo].[ChuyenNganh] OFF
GO

INSERT [dbo].[Diem] ([MaSV], [MaMH], [DiemSo], [HocKy], [DiemChuyenCan], [DiemGiuaKy], [DiemCuoiKy], [DiemTrungBinh], [Lop], [TrangThai], [Nganh], [NamHoc]) VALUES 
(1, N'CNTT18-02', NULL, N'HK1-2026', 9, 7, 7, 7.2, N'CNTT18-02', N'Đang học', N'Công nghệ thông tin', 4),
(2, N'CKO18-01', NULL, N'HK1-2026', 10, 7, 6, 6.7, N'CNTT18-02', N'Đang học', NULL, 4),
(2, N'MKT18-02', NULL, N'HK1-2026', 8, 7, 6, 6.5, N'MKT18-02', N'Sắp tốt nghiệp', NULL, 4),
(3, N'KTXD18-08', NULL, N'HK1-2026', 10, 8.5, 9, 8.95, N'KTXD18-08', N'Sắp tốt nghiệp', N'Công nghệ thông tin', 4),
(1671020403, N'ATTT', NULL, N'HK1', 10, 8, 9, 8.8, N'QTKD16-03', N'Hoàn thành', NULL, NULL),
(1871020471, N'CNTT18-02', NULL, N'HK1-2026', 6, 5, 4, 4.5, N'CNTT18-02', N'Nghỉ học', NULL, NULL),
(1871020473, N'MKT18-02', NULL, N'HK3-2026', 9, 9, 9, 9, N'KTXD16-03', N'Đang học', NULL, 1),
(1871020474, N'GD', NULL, N'HK3-2026', 8, 9, 9.5, 9.2, N'GD16-05', N'Đang học', NULL, 1)
GO

INSERT [dbo].[GiangVien] ([MaGV], [HoTen], [Email], [MaCN], [SoDienThoai], [Khoa], [ChucDanh], [TrangThai]) VALUES 
(N'GV01', N'Trần Quỳnh Huyền', N'huyentran@dnu.com', NULL, N'0967132162', N'Luật Kinh Tế', N'Thạc Sĩ', N'Đang làm việc'),
(N'GV02', N'Nguyễn Văn A', N'qnva@dnu.com', NULL, N'09883832', N'Marketing', N'Thạc sĩ', N'Đang làm việc'),
(N'GV03', N'Phạm Danh Thái', N'thaidamh@dnu.com', NULL, N'0923373355', N'Luật', N'Tiến Sĩ', N'Nghỉ phép'),
(N'GV04', N'Phạm Thị Tí', N'chuotti@dnu.com', 1, N'093898332', N'Dược', N'giảng viên', N'Đã nghỉ việc'),
(N'GV05', N'Phạm Thị Nở', N'thino@dnu.com', 4, N'098327833', N'Hàn Quốc', N'Giảng viên', N'Đang làm việc'),
(N'GV06', N'Trần Ngọc Anh', N'Ngocanh@dnu.com', 6, N'0937631278', N'Y Khoa', N'Thạc Sĩ', N'Đang làm việc'),
(N'GV07', N'Lê Thị Diệu Anh', N'DieuAnh@dnu.com', NULL, N'086383783', N'An Toàn Thông Tin', N'Giảng viên', N'Đang làm việc')
GO


INSERT [dbo].[MonHoc] ([MaMH], [TenMH], [SoTinChi], [MaGV], [HocKy], [Khoa], [SiSoHienTai], [SiSoToiDa], [TrangThai]) VALUES 
(N'CĐT', N'Vi điều khiển', 2, N'GV01', N'1', N'Cơ Điện Tử', 49, 60, N'Đang mở'),
(N'CNSH', N'Di Truyền Học', 3, N'GV02', N'2', N'Công Nghệ Sinh Học', 60, 60, N'Đang mở'),
(N'DL', N'Quản trị khách sạn', 3, N'GV03', N'3', N'Du lịch', 31, 60, N'Đang mở'),
(N'GD', N'Thiết Kế Nhận Diện Thương Hiệu', 3, N'GV04', N'3', N'Thiết Đồ Họa', 50, 60, N'Đang mở'),
(N'HTTT', N'Mật mã học', 3, N'GV05', N'2', N'Hệ Thông Thông Tin', 56, 60, N'Đang mở'),
(N'IoT', N'Hệ Thống Nhúng', 3, N'GV06', N'2', N'Internet vạn vật', 40, 60, N'Đang mở'),
(N'KHMT', N'Trí tuệ nhân tạo', 3, N'GV07', N'3', N'Khoa Học Máy Tính', 59, 60, N'Đang mở'),
(N'LKT', N'Luật Doanh Nghiệp', 3, N'GV01', N'3', N'Luật Quốc Tế', 60, 60, N'Đang mở'),
(N'Logistics', N'Quản lý chuỗi công ứng', 3, N'GV02', N'1', N'Logistics', 50, 60, N'Đang mở'),
(N'NNJ', N'Giao tiếp tiếng nhật', 3, N'GV03', N'2', N'Ngôn ngữ nhật', 60, 60, N'Đang mở'),
(N'TKTTR', N'Mỹ Thuật Thời Trang', 3, N'GV04', N'1', N'Thiết Kế Thời Trang', 57, 60, N'Đang mở')
GO

INSERT [dbo].[SinhVien] ([MaSV], [HoTen], [NgaySinh], [GioiTinh], [QueQuan], [MaCN], [TrangThai], [Email], [SoDienThoai], [Nganh], [NamHoc], [Sdt], [LopHoc], [TenCN_TuNhap], [TenMonHoc], [NamThu], [GpaTuNhap], [GpaNam1], [GpaNam2], [GpaNam3], [GpaNam4], [NganhHoc]) VALUES 
(1661020457, N'Trần Quỳnh Huyền', '2004-08-24', NULL, NULL, 1, N'Sắp tốt nghiệp', N'huyencute@dnu.com', NULL, NULL, NULL, N'0967132162', N'LKT16-05', N'Luật Doanh Nghiệp', N'Luật Thương Mại', 4, 9, 9, 9, 9, 9, N'Luật Kinh Tế'),
(1671020403, N'Lê Thị Diệu Anh', '2004-11-03', NULL, NULL, 1, N'Sắp tốt nghiệp', N'DieuAnh@dnu.com', NULL, NULL, NULL, N'097643856', N'KTKD16-03', N'Marketing', N'Marketing', 4, 6.12, 6, 5, 6, 7.5, N'Quản Trị Kinh Doanh'),
(1681020342, N'Lê Thị Hiền', '2004-02-12', NULL, NULL, 1, N'Sắp tốt nghiệp', N'lethihien@dnu.com', NULL, NULL, NULL, N'0321892744', N'CNSH16-05', N'Công Nghệ Gen', N'Di Truyền Học', 4, 8.38, 8, 8.5, 8.5, 8.5, N'Công Nghệ Sinh Học'),
(1771020321, N'Trần Đình Đức Toàn', NULL, NULL, NULL, 1, N'Đang học', N'toantaytio@dnu.com', NULL, NULL, NULL, N'090865447', N'KTD-17-04', N'Điện Công Nghiệp', N'Máy Điện', 3, 8.33, 8, 8, 9, NULL, NULL),
(1871020470, N'Phạm Văn Trí', '2006-08-09', NULL, NULL, 1, N'Đang học', N'Vtri@dnu.com', NULL, NULL, NULL, N'0987654321', N'ATTT18-01', N'An Toàn Thông Tin', N' Mật Mã Học', 2, 9, 9, 9, 9, NULL, NULL),
(1871020687, N'Ngô Văn Hiếu', '2006-03-10', NULL, NULL, 1, N'Đang học', N'hieungo@dnu.com', NULL, NULL, NULL, N'053268323', N'HTTT18-01', N'Business Analyst', N'Phân Tích Nghiệp Vụ', 2, 8.25, 7.5, 9, NULL, NULL, NULL),
(1971020467, N'Phạm Hữu Tùng', '2007-12-02', NULL, NULL, 1, N'Đang học', N'lehongvan@dnu.com', NULL, NULL, NULL, N'098376534', N'CĐT-19-08', N'Cơ Điện Tử', N'Vi Điều khiển', 1, 5, 5, NULL, NULL, NULL, NULL),
(1981020687, N'Trần Thùy Trang', '2007-12-21', NULL, NULL, 1, N'Đang học', N'TLTrang@dnu.com', NULL, NULL, NULL, N'097836236', N'DL19-06', N'Hướng Dẫn Viên', N'Văn Hóa Du Lịch', 1, 8, 8, NULL, NULL, NULL, NULL)
GO

INSERT [dbo].[TaiKhoan] ([Username], [Password], [HoTen], [Role]) VALUES 
(N'admin', N'123', N'Anh Quân', N'Admin')
GO

-- ==========================================
-- 3. RÀNG BUỘC (CONSTRAINTS)
-- ==========================================

ALTER TABLE [dbo].[GiangVien] WITH NOCHECK ADD CONSTRAINT [FK_GiangVien_ChuyenNganh] FOREIGN KEY([MaCN]) REFERENCES [dbo].[ChuyenNganh] ([MaCN])
GO

ALTER TABLE [dbo].[SinhVien] WITH NOCHECK ADD CONSTRAINT [FK_SinhVien_ChuyenNganh] FOREIGN KEY([MaCN]) REFERENCES [dbo].[ChuyenNganh] ([MaCN])
GO

ALTER TABLE [dbo].[MonHoc] WITH NOCHECK ADD CONSTRAINT [FK_MonHoc_GiangVien] FOREIGN KEY([MaGV]) REFERENCES [dbo].[GiangVien] ([MaGV])
GO

ALTER TABLE [dbo].[Diem] WITH CHECK ADD CHECK (([DiemSo]>=(0) AND [DiemSo]<=(10)))
GO

USE [master]
GO
ALTER DATABASE [QuanLySinhVien_D] SET READ_WRITE 
GO