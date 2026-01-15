--using System;
--using System.Collections.Generic;
--using System.Linq;
--using System.Text;
--using System.Threading.Tasks;

--namespace ADONET_UpdateDeleteLab_Wilkerson
--{
--    class CreateDatabase
--    {
--    }
--}

-- Create Database

//----------------------------------------------------------



--USE master;
--GO

--IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'OrderDB')
--BEGIN
--    CREATE DATABASE OrderDB;
--END
--GO

--USE OrderDB;
--GO

---- Create Tables
--IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
--BEGIN
--    CREATE TABLE Orders (
--        OrderID INT PRIMARY KEY IDENTITY(1001,1),
--        CustomerID INT NOT NULL,
--        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
--        TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
--        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
--        ShippedDate DATETIME NULL
--    );
--END

--IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderItems')
--BEGIN
--    CREATE TABLE OrderItems (
--        OrderItemID INT PRIMARY KEY IDENTITY(5001,1),
--        OrderID INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderID),
--        ProductID INT NOT NULL,
--        ProductName NVARCHAR(100) NOT NULL,
--        Quantity INT NOT NULL,
--        UnitPrice DECIMAL(10,2) NOT NULL,
--        Subtotal AS (Quantity * UnitPrice)
--    );
--END
--GO

---- Insert Sample Data
--IF NOT EXISTS (SELECT 1 FROM Orders WHERE OrderID = 1001)
--BEGIN
--    INSERT INTO Orders (CustomerID, Status, TotalAmount) 
--    VALUES (1, 'Processing', 500.00);
    
--    INSERT INTO Orders (CustomerID, Status, TotalAmount) 
--    VALUES (2, 'Pending', 750.50);
    
--    INSERT INTO OrderItems (OrderID, ProductID, ProductName, Quantity, UnitPrice)
--    VALUES (1001, 101, 'Laptop', 1, 450.00),
--           (1001, 102, 'Mouse', 2, 25.00),
--           (1002, 103, 'Keyboard', 1, 75.50),
--           (1002, 104, 'Monitor', 1, 675.00);
    
--    -- Update totals
--    UPDATE o
--    SET TotalAmount = (SELECT SUM(Quantity * UnitPrice) 
--                       FROM OrderItems oi 
--                       WHERE oi.OrderID = o.OrderID)
--    FROM Orders o;
--END
--GO

--SELECT 'Database setup complete!' AS Status;
--SELECT * FROM Orders;
--SELECT * FROM OrderItems;
