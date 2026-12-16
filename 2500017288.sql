
-- Kiểm tra nếu DB đã tồn tại thì xóa để tạo mới sạch sẽ
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'2500017288')
BEGIN
    ALTER DATABASE [2500017288] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [2500017288]
END
GO
CREATE DATABASE [2500017288]
GO

USE [2500017288]
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL
)
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL,
    Price DECIMAL(18, 0) NOT NULL,
    Description NVARCHAR(MAX) NULL
)
CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 0) NOT NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
)
CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    UnitPrice DECIMAL(18, 0) NOT NULL,
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
)

INSERT INTO Users (Username, Password, FullName) VALUES 
(N'admin', N'123456', N'Quản Trị Viên')

INSERT INTO Products (ProductName, Price, Description) VALUES 
(N'Trà Sữa Truyền Thống Trân Châu Đen', 35000, N'Hương vị trà đen đậm đà hòa quyện cùng sữa béo ngậy và trân châu đường đen dẻo mềm.'),
(N'Trà Sữa Thái Xanh', 42000, N'Sắc xanh bắt mắt cùng hương thơm thảo mộc nồng nàn đặc trưng của trà Thái, ngọt ngào và giải nhiệt cực đã.'),
(N'Trà Sữa Oolong Nướng Kem Cheese', 45000, N'Trà Oolong rang thơm lừng phủ lớp kem phô mai mặn béo đặc trưng.'),
(N'Trà Sữa Khoai Môn Nghiền', 43000, N'Sự kết hợp bùi béo, thơm lừng của khoai môn tươi nghiền nhuyễn cùng nền trà sữa dịu nhẹ.')

EXEC sp_msforeachtable 'SELECT * FROM ?';