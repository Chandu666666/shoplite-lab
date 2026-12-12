IF DB_ID(N'ShopLiteDb') IS NULL CREATE DATABASE ShopLiteDb;
GO
USE ShopLiteDb;
GO
IF OBJECT_ID(N'dbo.OrderLines', N'U') IS NOT NULL DROP TABLE dbo.OrderLines;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL DROP TABLE dbo.Products;
GO
CREATE TABLE dbo.Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    CustomerEmail NVARCHAR(200) NOT NULL,
    Status INT NOT NULL,
    Total DECIMAL(10,2) NOT NULL DEFAULT 0
);
CREATE TABLE dbo.OrderLines (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES dbo.Orders(Id),
    ProductName NVARCHAR(120) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL
);
CREATE TABLE dbo.Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    Category NVARCHAR(80) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL
);
INSERT dbo.Orders (CustomerName, CustomerEmail, Status, Total) VALUES
(N'Alex Morgan', N'alex@example.test', 1, 0),
(N'Jamie Lee', N'jamie@example.test', 2, 0),
(N'Taylor Reed', N'taylor@example.test', 3, 0),
(N'Casey Brooks', N'casey@example.test', 1, 0);
INSERT dbo.OrderLines (OrderId, ProductName, UnitPrice, Quantity) VALUES
(1,N'Wireless Mouse',24.99,2),(1,N'Keyboard',59.00,1),
(2,N'Monitor',249.00,2),(2,N'USB-C Hub',39.50,1),
(3,N'Laptop Stand',45.00,1),(4,N'Webcam',89.00,2),(4,N'Microphone',129.00,1);
INSERT dbo.Products (Name, Category, Price, Stock) VALUES
(N'Wireless Mouse',N'Accessories',24.99,45),
(N'Keyboard',N'Accessories',59.00,20),
(N'Monitor',N'Displays',249.00,12),
(N'USB-C Hub',N'Accessories',39.50,31),
(N'Laptop Stand',N'Office',45.00,18),
(N'Webcam',N'Video',89.00,9),
(N'Microphone',N'Audio',129.00,7);
GO
