-- SQLite 3. Chạy trên cơ sở dữ liệu demo mới, trong cùng một kết nối.
PRAGMA foreign_keys = ON;
BEGIN TRANSACTION;
CREATE TABLE Categories (
    CategoryId INTEGER PRIMARY KEY,
    CategoryName TEXT NOT NULL UNIQUE,
    Description TEXT
);
CREATE TABLE Customers (
    CustomerId INTEGER PRIMARY KEY,
    CustomerName TEXT NOT NULL CHECK(length(CustomerName) BETWEEN 2 AND 100),
    PhoneNumber TEXT NOT NULL UNIQUE CHECK(length(PhoneNumber)=10 AND PhoneNumber LIKE '0%' AND PhoneNumber NOT GLOB '*[^0-9]*'),
    Address TEXT CHECK(length(Address)<=250),
    RewardPoints INTEGER NOT NULL CHECK(RewardPoints BETWEEN 0 AND 1000000),
    MembershipRank TEXT NOT NULL
);
CREATE TABLE Employees (
    EmployeeId INTEGER PRIMARY KEY,
    Username TEXT NOT NULL UNIQUE,
    DisplayName TEXT NOT NULL,
    Role TEXT NOT NULL CHECK(Role IN ('Admin','Cashier'))
);
CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    CategoryId INTEGER NOT NULL REFERENCES Categories,
    ProductName TEXT NOT NULL,
    Unit TEXT NOT NULL,
    Price INTEGER NOT NULL CHECK(Price>0),
    Stock INTEGER NOT NULL CHECK(Stock>=0)
);
CREATE TABLE Invoices (
    InvoiceId INTEGER PRIMARY KEY,
    CustomerId INTEGER REFERENCES Customers,
    EmployeeId INTEGER NOT NULL REFERENCES Employees,
    SoldAt TEXT NOT NULL
);
CREATE TABLE InvoiceItems (
    InvoiceId INTEGER NOT NULL REFERENCES Invoices,
    ProductId INTEGER NOT NULL REFERENCES Products,
    Quantity INTEGER NOT NULL CHECK(Quantity>0),
    UnitPrice INTEGER NOT NULL CHECK(UnitPrice>0),
    PRIMARY KEY (InvoiceId, ProductId)
);
INSERT INTO Categories VALUES
    (1,'Đậu và chế phẩm','Sản phẩm từ đậu nành'),
    (2,'Nấm tươi','Nấm đóng gói theo khối lượng'),
    (3,'Gia vị chay','Gia vị dùng trong món chay');
INSERT INTO Customers VALUES
    (1,'Khách mẫu An','0000000001',NULL,0,'Chuẩn'),
    (2,'Khách mẫu Bình','0000000002','Địa chỉ mẫu An Lạc',120,'Bạc');
INSERT INTO Employees VALUES
    (1,'admin','Quản lý An Lạc','Admin'),
    (2,'cashier','Thu ngân An Lạc','Cashier');
INSERT INTO Products VALUES
    (1,1,'Đậu hũ trắng','Hộp 300 g',12000,18),
    (2,1,'Sữa đậu nành','Chai 330 ml',10000,0),
    (3,2,'Nấm bào ngư','Gói 200 g',22000,9),
    (4,3,'Nước tương nấm','Chai 250 ml',28000,7);
INSERT INTO Invoices VALUES
    (1,2,2,'2026-12-10T09:15:00+07:00'),
    (2,NULL,2,'2026-12-10T10:30:00+07:00');
INSERT INTO InvoiceItems VALUES
    (1,1,2,12000), (1,3,1,22000),
    (2,2,1,10000), (2,4,1,26000);
COMMIT;
