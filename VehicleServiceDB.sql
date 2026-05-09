-- Vehicle Service & Maintenance Management System

CREATE DATABASE VehicleServiceDB;
GO

USE VehicleServiceDB;
GO

CREATE TABLE Users 
(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Customer', 'Mechanic'))
);

CREATE TABLE Customers 
(
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    Name NVARCHAR(100) NOT NULL,
    CNIC NVARCHAR(15) NOT NULL UNIQUE,
    Contact NVARCHAR(15) NOT NULL,
    Address NVARCHAR(200) NOT NULL
);

CREATE TABLE Vehicles 
(
    VehicleID INT PRIMARY KEY IDENTITY(1,1),
    VehicleNumber NVARCHAR(20) NOT NULL UNIQUE,
    Model NVARCHAR(50) NOT NULL,
    Type NVARCHAR(20) NOT NULL CHECK (Type IN ('Car', 'Bike', 'Truck', 'Bus', 'Other')),
    CustomerID INT NOT NULL FOREIGN KEY REFERENCES Customers(CustomerID)
);

CREATE TABLE Mechanics 
(
    MechanicID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    Name NVARCHAR(100) NOT NULL,
    Specialization NVARCHAR(50) NOT NULL,
    Contact NVARCHAR(15) NOT NULL
);

CREATE TABLE ServiceRequests 
(
    RequestID INT PRIMARY KEY IDENTITY(1,1),
    VehicleID INT NOT NULL FOREIGN KEY REFERENCES Vehicles(VehicleID),
    ProblemDescription NVARCHAR(500) NOT NULL,
    Priority NVARCHAR(10) NOT NULL CHECK (Priority IN ('Low', 'Medium', 'High')),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'In Progress', 'Completed', 'Delivered')),
    RequestDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE ServiceOrders 
(
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    VehicleID INT NOT NULL FOREIGN KEY REFERENCES Vehicles(VehicleID),
    RequestID INT NULL FOREIGN KEY REFERENCES ServiceRequests(RequestID),
    MechanicID INT NULL FOREIGN KEY REFERENCES Mechanics(MechanicID),
    ServiceType NVARCHAR(100) NOT NULL,
    EstimatedCost DECIMAL(10,2) NOT NULL,
    ServiceDate DATETIME NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'In Progress', 'Completed', 'Delivered'))
);

CREATE TABLE Payments 
(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL FOREIGN KEY REFERENCES ServiceOrders(OrderID),
    AmountPaid DECIMAL(10,2) NOT NULL CHECK (AmountPaid > 0),
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE()
);

-- Sample Data
INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin123', 'Admin');
INSERT INTO Users (Username, Password, Role) VALUES ('customer1', 'cust123', 'Customer');
INSERT INTO Users (Username, Password, Role) VALUES ('customer2', 'cust456', 'Customer');
INSERT INTO Users (Username, Password, Role) VALUES ('mechanic1', 'mech123', 'Mechanic');
INSERT INTO Users (Username, Password, Role) VALUES ('mechanic2', 'mech456', 'Mechanic');

INSERT INTO Customers (UserID, Name, CNIC, Contact, Address) VALUES (2, 'Ali Ahmed', '35201-1234567-1', '0300-1234567', '123 Main St, Lahore');
INSERT INTO Customers (UserID, Name, CNIC, Contact, Address) VALUES (3, 'Sara Khan', '35201-7654321-2', '0301-7654321', '456 Park Ave, Islamabad');

INSERT INTO Vehicles (VehicleNumber, Model, Type, CustomerID) VALUES ('LEA-1234', 'Civic 2022', 'Car', 1);
INSERT INTO Vehicles (VehicleNumber, Model, Type, CustomerID) VALUES ('ISB-5678', 'CD70', 'Bike', 2);
INSERT INTO Vehicles (VehicleNumber, Model, Type, CustomerID) VALUES ('LHR-9012', 'Corolla 2023', 'Car', 1);

INSERT INTO Mechanics (UserID, Name, Specialization, Contact) VALUES (4, 'Usman Tariq', 'Engine', '0302-1112233');
INSERT INTO Mechanics (UserID, Name, Specialization, Contact) VALUES (5, 'Bilal Hussain', 'Electrical', '0303-4445566');

INSERT INTO ServiceRequests (VehicleID, ProblemDescription, Priority, Status) VALUES (1, 'Engine making unusual noise', 'High', 'Pending');
INSERT INTO ServiceRequests (VehicleID, ProblemDescription, Priority, Status) VALUES (2, 'Battery not charging properly', 'Medium', 'Pending');

INSERT INTO ServiceOrders (VehicleID, RequestID, MechanicID, ServiceType, EstimatedCost, ServiceDate, Status)
VALUES (1, 1, 1, 'Engine Repair', 15000.00, GETDATE(), 'Pending');
INSERT INTO ServiceOrders (VehicleID, RequestID, MechanicID, ServiceType, EstimatedCost, ServiceDate, Status)
VALUES (2, 2, 2, 'Battery Replacement', 5000.00, GETDATE(), 'In Progress');

INSERT INTO Payments (OrderID, AmountPaid, PaymentDate) 
VALUES (2, 2000.00, GETDATE());


SELECT * FROM Users;
SELECT * FROM Customers;
SELECT * FROM Payments;
SELECT * FROM Mechanics;
SELECT * FROM ServiceOrders;
SELECT * FROM ServiceRequests;
SELECT * FROM Vehicles;