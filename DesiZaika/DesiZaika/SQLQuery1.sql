
-- =============================================
-- DESI ZAIKA
-- Pakistani Restaurant Ordering and Billing System
-- Developed by Ilsa Rehmat Bediya and Manal Fayyaz
-- Database Setup Script
-- =============================================

USE master;
GO

-- Create database if it does not exist
IF DB_ID('DesiZaikaDB') IS NULL
BEGIN
    CREATE DATABASE DesiZaikaDB;
END;
GO

USE DesiZaikaDB;
GO

-- =============================================
-- TABLE 1: FoodItems
-- =============================================

IF OBJECT_ID('dbo.FoodItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FoodItems
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500),
        Price DECIMAL(10,2) NOT NULL
            CHECK (Price >= 0)
    );
END;
GO

-- =============================================
-- TABLE 2: Orders
-- =============================================

IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        Subtotal DECIMAL(10,2) NOT NULL,
        GST DECIMAL(10,2) NOT NULL,
        QST DECIMAL(10,2) NOT NULL,
        Total DECIMAL(10,2) NOT NULL
    );
END;
GO

-- =============================================
-- TABLE 3: OrderItems
-- =============================================

IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems
    (
        OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
        OrderID INT NOT NULL,
        ItemName NVARCHAR(100) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        Amount DECIMAL(10,2) NOT NULL,

        CONSTRAINT FK_OrderItems_Orders
            FOREIGN KEY (OrderID)
            REFERENCES dbo.Orders(OrderID)
    );
END;
GO

-- =============================================
-- Insert default Pakistani food menu
-- Existing dishes are preserved
-- =============================================

INSERT INTO dbo.FoodItems
    (Name, Category, Description, Price)

SELECT
    menu.Name,
    menu.Category,
    menu.Description,
    menu.Price

FROM
(
    VALUES

    ('Chicken Biryani', 'Main Course',
     'Traditional Pakistani basmati rice cooked with chicken and aromatic spices.',
     15.99),

    ('Chicken Karahi', 'Main Course',
     'Tender chicken cooked with tomatoes, ginger, garlic and traditional spices.',
     19.99),

    ('Beef Nihari', 'Main Course',
     'Slow-cooked beef stew in a rich, flavourful spiced gravy.',
     18.99),

    ('Seekh Kebab', 'Starter',
     'Grilled minced meat skewers seasoned with herbs and Pakistani spices.',
     8.99),

    ('Samosa', 'Starter',
     'Crispy golden pastry filled with spiced potatoes and peas.',
     3.99),

    ('Garlic Naan', 'Bread',
     'Soft tandoor-baked flatbread topped with garlic and butter.',
     2.99),

    ('Plain Naan', 'Bread',
     'Traditional soft and fluffy tandoor-baked flatbread.',
     1.99),

    ('Gulab Jamun', 'Dessert',
     'Soft golden milk dumplings soaked in fragrant sugar syrup.',
     5.99),

    ('Kheer', 'Dessert',
     'Creamy traditional rice pudding flavoured with cardamom and nuts.',
     4.99),

    ('Mango Lassi', 'Beverage',
     'Refreshing yogurt-based drink blended with sweet mangoes.',
     5.99),

    ('Chai', 'Beverage',
     'Traditional Pakistani milk tea brewed with aromatic spices.',
     2.99)

) AS menu (Name, Category, Description, Price)

WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.FoodItems AS existing
    WHERE existing.Name = menu.Name
);
GO

-- =============================================
-- Verify database setup
-- =============================================

SELECT * FROM dbo.FoodItems;
SELECT * FROM dbo.Orders;
SELECT * FROM dbo.OrderItems;

PRINT 'Desi Zaika database setup completed successfully.';
GO
