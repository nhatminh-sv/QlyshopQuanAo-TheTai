CREATE DATABASE QuanLyQuanAo;
GO
USE QuanLyQuanAo;
GO

-- Bảng người dùng
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(50) NOT NULL
);
GO

-- Bảng loại quần áo
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL
);
GO

-- Bảng quần áo
CREATE TABLE Clothes (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TenQuanAo NVARCHAR(100) NOT NULL,
    CategoryID INT,
    Gia DECIMAL(18,2),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
GO

-- Dữ liệu mẫu cho Users
INSERT INTO Users (Username, Password) VALUES
('admin', '123'),
('staff', '456');
GO

-- Dữ liệu mẫu cho Categories
INSERT INTO Categories (CategoryName) VALUES
(N'Áo'),
(N'Quần'),
(N'Váy'),
(N'Khác');
GO

-- Dữ liệu mẫu cho Clothes
INSERT INTO Clothes (TenQuanAo, CategoryID, Gia) VALUES
(N'Áo thun nam', 1, 150000),
(N'Quần jeans nữ', 2, 300000),
(N'Váy công sở', 3, 450000),
(N'Áo khoác da', 1, 800000),
(N'Quần short', 2, 200000);
GO

