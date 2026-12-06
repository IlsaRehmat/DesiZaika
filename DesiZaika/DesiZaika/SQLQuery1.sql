
CREATE TABLE Orders
(
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    Subtotal DECIMAL(10,2) NOT NULL,
    GST DECIMAL(10,2) NOT NULL,
    QST DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL
);

CREATE TABLE OrderItems
(
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ItemName NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderID)
        REFERENCES Orders(OrderID)
);
CREATE TABLE FoodItems
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10,2) NOT NULL
);

INSERT INTO FoodItems (Name, Category, Description, Price)
VALUES
('Chicken Biryani', 'Main Course', 'Spiced chicken and rice', 14.99),
('Chicken Karahi', 'Main Course', 'Traditional chicken curry', 19.99),
('Samosa', 'Starter', 'Crispy pastry with filling', 3.49),
('Mango Lassi', 'Beverage', 'Mango yogurt drink', 5.99),
('Gulab Jamun', 'Dessert', 'Traditional milk dumplings', 4.99),
('Seekh Kebab', 'Starter', 'Grilled minced meat', 8.99),
('Nihari', 'Main Course', 'Slow-cooked beef stew', 16.99),
('Chai', 'Beverage', 'Traditional milk tea', 2.99);
