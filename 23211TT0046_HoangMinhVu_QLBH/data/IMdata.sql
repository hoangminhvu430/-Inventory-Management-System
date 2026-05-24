--tao database IM
create database IM
go
use IM
go

--tao bang Roles
create table Roles
(
	roleID INT PRIMARY KEY IDENTITY(1,1),
	RoleName NVARCHAR(50) NOT NULL
)
go
--tao bang Users

create table Users 
(
	UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    RoleId INT FOREIGN KEY REFERENCES Roles(RoleId),
    CreatedAt DATETIME DEFAULT GETDATE()
)
go
--tao bang Customers
create table Customers (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    CusAddress NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
)
go

-- Tạo bảng Categories
CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255)
)
go

-- Tạo bảng Products
CREATE TABLE Products (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId),
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
)
go

-- Tạo bảng Inventory
CREATE TABLE Inventory (
    InventoryId INT PRIMARY KEY IDENTITY(1,1),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    QuantityInStock INT NOT NULL,
    ReorderLevel INT NOT NULL
)
go

-- Tạo bảng Orders
CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY(1,1),
    CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customers(CustomerId),
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL
)
go

-- Tạo bảng OrderDetails
CREATE TABLE OrderDetails (
    OrderDetailId INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderId),
    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    TotalPrice AS (Quantity * Price) PERSISTED
)

go
-------------------------------------------------------------------------------------
--store produce
--tao proc them roles
create proc sp_ThemRoles(@rolename NVARCHAR(50))
as
insert into Roles values(@rolename)
--test thuc thi
--exec sp_ThemRoles 'Admin'
go
--tao proc sua roles
create proc sp_SuaRoles(@roleid int,@rolename NVARCHAR(50))
as
update Roles
set RoleName = @rolename
where roleID = @roleid
--test thuc thi
--exec sp_SuaRoles 1, 'Staff'
go
--tao proc xoa roles
create proc sp_XoaRoles(@roleid int)
as
delete Roles
where roleID = @roleid
--test thuc thi
--exec sp_XoaRoles 1
go
-------------------------------------------------------------------------
--tao proc them users
create proc sp_ThemUsers(@uname NVARCHAR(50),@upass NVARCHAR(255),@fname NVARCHAR(100),@roleid INT)
as
insert into Users values(@uname,@upass,@fname,@roleid,GETDATE())

--test thuc thi
--exec sp_ThemUsers 'admin', 'admin123', 'Hoang Minh Vu', 1
go
--tao proc sua users
create proc sp_SuaUsers(@userid int,@uname NVARCHAR(50),@upass NVARCHAR(255),@fname NVARCHAR(100),@roleid INT)
as
update Users
set Username = @uname,
	PasswordHash = @upass,
	FullName = @fname,
	RoleId = @roleid
where UserId = @userid
--test thuc thi
--exec sp_SuaUsers 1, 'vud321', 'vu123', 'Hoang Huy Dang', 2
go
--tao proc xoa users
create proc sp_XoaUsers(@userid int)
as
delete Users
where UserId = @userid
--test thuc thi
--exec sp_XoaUsers 1
-- Tạo proc thêm Customers
go
----------------------------------------------------------------------
CREATE PROCEDURE sp_ThemCustomers(
    @fullName NVARCHAR(100),
    @phone NVARCHAR(20),
    @address NVARCHAR(255)
)
AS
BEGIN
    INSERT INTO Customers (FullName, Phone, CusAddress, CreatedAt)
    VALUES (@fullName, @phone, @address, GETDATE());
END
GO

-- Tạo proc sửa Customers
CREATE PROCEDURE sp_SuaCustomers(
    @customerId INT,
    @fullName NVARCHAR(100),
    @phone NVARCHAR(20),
    @address NVARCHAR(255)
)
AS
BEGIN
    UPDATE Customers
    SET FullName = @fullName,
        Phone = @phone,
        CusAddress = @address
    WHERE CustomerId = @customerId;
END
GO

-- Tạo proc xóa Customers
CREATE PROCEDURE sp_XoaCustomers(
    @customerId INT
)
AS
BEGIN
    DELETE FROM Customers
    WHERE CustomerId = @customerId;
END
GO
--test thuc thi
-- Thêm một customer mới
--EXEC sp_ThemCustomers 'Nguyen Van A', '0123456789', '123 Nguyen Trai, TP.HCM';

-- Sửa thông tin customer
--EXEC sp_SuaCustomers 1, 'Nguyen Van B', '0987654321', '456 Le Loi, TP.HCM';

-- Xóa một customer
--EXEC sp_XoaCustomers 1; 
----------------------------------------------------------------------------------------------
-- Tạo proc thêm Categories
CREATE PROCEDURE sp_ThemCategories(
    @name NVARCHAR(100),
    @description NVARCHAR(255)
)
AS
BEGIN
    INSERT INTO Categories (Name, Description)
    VALUES (@name, @description);
END
GO

-- Tạo proc sửa Categories
CREATE PROCEDURE sp_SuaCategories(
    @categoryId INT,
    @name NVARCHAR(100),
    @description NVARCHAR(255)
)
AS
BEGIN
    UPDATE Categories
    SET Name = @name,
        Description = @description
    WHERE CategoryId = @categoryId;
END
GO

-- Tạo proc xóa Categories
CREATE PROCEDURE sp_XoaCategories(
    @categoryId INT
)
AS
BEGIN
    DELETE FROM Categories
    WHERE CategoryId = @categoryId;
END
GO

--test thuc thi
-- Thêm một category mới
--EXEC sp_ThemCategories 'Electronics', 'Devices and gadgets';

-- Sửa thông tin category
--EXEC sp_SuaCategories 1, 'Home Appliances', 'Appliances for home use'; 

-- Xóa một category
--EXEC sp_XoaCategories 2; 
--select * from Categories
---------------------------------------------------------------------------------------------------------
-- Tạo proc thêm Products
CREATE PROCEDURE sp_ThemProducts(
    @name NVARCHAR(100),
    @categoryId INT,
    @price DECIMAL(10,2),
    @quantity INT
)
AS
BEGIN
    INSERT INTO Products (Name, CategoryId, Price, Quantity, CreatedAt)
    VALUES (@name, @categoryId, @price, @quantity, GETDATE());
END
GO

-- Tạo proc sửa Products
CREATE PROCEDURE sp_SuaProducts(
    @productId INT,
    @name NVARCHAR(100),
    @categoryId INT,
    @price DECIMAL(10,2),
    @quantity INT
)
AS
BEGIN
    UPDATE Products
    SET Name = @name,
        CategoryId = @categoryId,
        Price = @price,
        Quantity = @quantity
    WHERE ProductId = @productId;
END
GO

-- Tạo proc xóa Products
CREATE PROCEDURE sp_XoaProducts(
    @productId INT
)
AS
BEGIN
    DELETE FROM Products
    WHERE ProductId = @productId;
END
GO

--test thuc thi
-- Thêm một product mới
--EXEC sp_ThemProducts 'Smartphone', 3, 699.99, 100; 

-- Sửa thông tin product
--EXEC sp_SuaProducts 1, 'Smartphone Pro', 3, 899.99, 50; 

-- Xóa một product
--EXEC sp_XoaProducts 3; 
--select * from Products
go
----------------------------------------------------------------------------------
-- Tạo proc thêm Inventory
CREATE PROCEDURE sp_ThemInventory(
    @productId INT,
    @quantityInStock INT,
    @reorderLevel INT
)
AS
BEGIN
    INSERT INTO Inventory (ProductId, QuantityInStock, ReorderLevel)
    VALUES (@productId, @quantityInStock, @reorderLevel);
END
GO

-- Tạo proc sửa Inventory
CREATE PROCEDURE sp_SuaInventory(
    @inventoryId INT,
    @quantityInStock INT,
    @reorderLevel INT
)
AS
BEGIN
    UPDATE Inventory
    SET QuantityInStock = @quantityInStock,
        ReorderLevel = @reorderLevel
    WHERE InventoryId = @inventoryId;
END
GO

-- Tạo proc xóa Inventory
CREATE PROCEDURE sp_XoaInventory(
    @inventoryId INT
)
AS
BEGIN
    DELETE FROM Inventory
    WHERE InventoryId = @inventoryId;
END
GO

--test thuc thi
-- Thêm một entry vào inventory
--EXEC sp_ThemInventory 1, 150, 20;

-- Sửa thông tin inventory
--EXEC sp_SuaInventory 1, 100, 30;

-- Xóa một entry trong inventory
--EXEC sp_XoaInventory 1;

----------------------------------------------------------------------------
-- Tạo proc thêm Orders
CREATE PROCEDURE sp_ThemOrders(
    @customerId INT,
    @userId INT,
    @totalAmount DECIMAL(10,2),
    @status NVARCHAR(50)
)
AS
BEGIN
    INSERT INTO Orders (CustomerId, UserId, OrderDate, TotalAmount, Status)
    VALUES (@customerId, @userId, GETDATE(), @totalAmount, @status);
END
GO

-- Tạo proc sửa Orders
CREATE PROCEDURE sp_SuaOrders(
    @orderId INT,
    @status NVARCHAR(50)
)
AS
BEGIN
    UPDATE Orders
    SET Status = @status
    WHERE OrderId = @orderId;
END
GO

-- Tạo proc xóa Orders
CREATE PROCEDURE sp_XoaOrders(
    @orderId INT
)
AS
BEGIN
    DELETE FROM Orders
    WHERE OrderId = @orderId;
END
GO

--test thuc thi
-- Thêm một order mới
--EXEC sp_ThemOrders 1, 1, 1599.99, 'Pending'; 

-- Sửa thông tin order
--EXEC sp_SuaOrders 1, 'Completed'; 

-- Xóa một order
--EXEC sp_XoaOrders 1; 

-------------------------------------------------------------------------
-- Tạo proc thêm OrderDetails
CREATE PROCEDURE sp_ThemOrderDetails(
    @orderId INT,
    @productId INT,
    @quantity INT,
    @price DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price)
    VALUES (@orderId, @productId, @quantity, @price);
END
GO

-- Tạo proc sửa OrderDetails
CREATE PROCEDURE sp_SuaOrderDetails(
    @orderDetailId INT,
    @quantity INT,
    @price DECIMAL(10,2)
)
AS
BEGIN
    UPDATE OrderDetails
    SET Quantity = @quantity,
        Price = @price
    WHERE OrderDetailId = @orderDetailId;
END
GO

-- Tạo proc xóa OrderDetails
CREATE PROCEDURE sp_XoaOrderDetails(
    @orderDetailId INT
)
AS
BEGIN
    DELETE FROM OrderDetails
    WHERE OrderDetailId = @orderDetailId;
END
GO

--test thuc thi
-- Thêm một order detail mới
--EXEC sp_ThemOrderDetails 1, 1, 2, 699.99; 

-- Sửa thông tin order detail
--EXEC sp_SuaOrderDetails 1, 3, 649.99; 

-- Xóa một order detail
--EXEC sp_XoaOrderDetails 1; 
-----------------------------------------------------------
--lay danh sach Roles
create proc sp_DSRoles
as
select * from Roles
--test thuc thi
--exec sp_DSRoles
go
--lay danh sach Users
create proc sp_DSUsers
as
select * from Users
--test thuc thi
--exec sp_DSUsers
go
--lay danh sach Customers
create proc sp_DSCustomers
as
select * from Customers
--test thuc thi
--exec sp_DSCustomers
go
--lay danh sach Categories
create proc sp_DSCategories
as
select * from Categories
--test thuc thi
--exec sp_DSCategories
go
--lay danh sach Products
create proc sp_DSProducts
as
select * from Products
--test thuc thi
--exec sp_DSProducts
go
--lay danh sach Inventory
create proc sp_DSInventory
as
select * from Inventory
--test thuc thi
--exec sp_DSInventory
go
--lay danh sach Orders
create proc sp_DSOrders
as
select * from Orders
--test thuc thi
--exec sp_DSOrders
go
--lay danh sach OrderDetails
create proc sp_OrderDetails
as
select * from OrderDetails
--test thuc thi
--exec sp_OrderDetails
go
------------------------------------------
--lay danh sach oder khach hang
create proc sp_LayDSOderKH(@orderId int)
as
select od.OrderDetailId, od.OrderId, od.ProductId, od.Quantity, od.Price, od.TotalPrice
from OrderDetails od inner join Orders o on o.OrderId = od.OrderId
where od.OrderId = @orderId

--exec sp_LayDSOderKH 1
go

---------------------------------------------------------
-- lấy hóa đơn (receipt)
 -- Lấy thông tin đơn hàng và khách hàng
create proc sp_LayThongTinDHVaKH(@orderId int)
as
SELECT 
        o.OrderId,
        o.OrderDate,
        o.TotalAmount,
        o.Status,
        c.CustomerId,
        c.FullName AS CustomerName,
        c.Phone AS CustomerPhone,
        c.CusAddress AS CustomerAddress,
        u.UserId,
        u.FullName AS UserName
    FROM Orders o
    INNER JOIN Customers c ON o.CustomerId = c.CustomerId
    INNER JOIN Users u ON o.UserId = u.UserId
    WHERE o.OrderId = @orderId;

--exec sp_LayThongTinDHVaKH 1
go
-----------------------------------
-- Lấy chi tiết sản phẩm trong đơn hàng
create proc sp_LayChiTietDH(@orderId int)
as
 SELECT 
        od.OrderDetailId,
        p.Name AS ProductName,
        od.Quantity,
        od.Price,
        od.TotalPrice
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    WHERE od.OrderId = @orderId;

--exec sp_LayChiTietDH 1

