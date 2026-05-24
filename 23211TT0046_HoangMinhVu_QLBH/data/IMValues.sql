-- Thêm dữ liệu vào bảng Roles
INSERT INTO Roles (RoleName) VALUES ('Admin');
INSERT INTO Roles (RoleName) VALUES ('Staff');


-- Thêm dữ liệu vào bảng Users
INSERT INTO Users (Username, PasswordHash, FullName, RoleId) VALUES ('admin', 'hashed_admin_pass', 'Admin User', 1);
INSERT INTO Users (Username, PasswordHash, FullName, RoleId) VALUES ('staff1', 'hashed_staff1_pass', 'Staff User 1', 2);
INSERT INTO Users (Username, PasswordHash, FullName, RoleId) VALUES ('staff2', 'hashed_staff2_pass', 'Staff User 2', 2);

-- Thêm dữ liệu vào bảng Customers
INSERT INTO Customers (FullName, Phone, CusAddress) VALUES ('Nguyen Van A', '0123456789', '123 Nguyen Trai, TP.HCM');
INSERT INTO Customers (FullName, Phone, CusAddress) VALUES ('Tran Thi B', '0987654321', '456 Le Loi, TP.HCM');
INSERT INTO Customers (FullName, Phone, CusAddress) VALUES ('Le Van C', '0912345678', '789 Phan Dang Luu, TP.HCM');

-- Thêm dữ liệu vào bảng Categories
INSERT INTO Categories (Name, Description) VALUES ('Electronics', 'Devices and gadgets');
INSERT INTO Categories (Name, Description) VALUES ('Household', 'Household items');
INSERT INTO Categories (Name, Description) VALUES ('Clothing', 'Apparel and accessories');

-- Thêm dữ liệu vào bảng Products
INSERT INTO Products (Name, CategoryId, Price, Quantity) VALUES ('Smartphone', 1, 699.99, 100);
INSERT INTO Products (Name, CategoryId, Price, Quantity) VALUES ('Washing Machine', 2, 299.99, 50);
INSERT INTO Products (Name, CategoryId, Price, Quantity) VALUES ('T-Shirt', 3, 19.99, 200);

-- Thêm dữ liệu vào bảng Inventory
INSERT INTO Inventory (ProductId, QuantityInStock, ReorderLevel) VALUES (1, 150, 20); -- ProductId 1
INSERT INTO Inventory (ProductId, QuantityInStock, ReorderLevel) VALUES (2, 30, 5);   -- ProductId 2
INSERT INTO Inventory (ProductId, QuantityInStock, ReorderLevel) VALUES (3, 180, 50); -- ProductId 3

-- Thêm dữ liệu vào bảng Orders
INSERT INTO Orders (CustomerId, UserId, TotalAmount, Status) VALUES (1, 1, 719.99, 'Pending'); -- CustomerId 1, UserId 1
INSERT INTO Orders (CustomerId, UserId, TotalAmount, Status) VALUES (2, 2, 299.99, 'Completed'); -- CustomerId 2, UserId 2
INSERT INTO Orders (CustomerId, UserId, TotalAmount, Status) VALUES (3, 3, 39.99, 'Pending'); -- CustomerId 3, UserId 2

-- Thêm dữ liệu vào bảng OrderDetails
INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price) VALUES (1, 1, 1, 699.99); -- OrderId 1, ProductId 1
INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price) VALUES (1, 2, 1, 19.99);  -- OrderId 1, ProductId 2
INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price) VALUES (2, 2, 1, 299.99); -- OrderId 2, ProductId 2