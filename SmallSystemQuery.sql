

create Database SmallSystemDB  
Go
Use SmallSystemDB
Go

CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode NVARCHAR(20) NOT NULL UNIQUE,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL,
    CurrentStock INT NOT NULL DEFAULT 0,
    MinimumStock INT NOT NULL DEFAULT 0,
    UnitPrice DECIMAL(18,2) NOT NULL ,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Products_Category FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE StockMovements (
    MovementId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    MovementType INT NOT NULL CHECK (MovementType IN (1, 2)),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    MovementDate DATETIME NOT NULL DEFAULT GETDATE(),
    Notes NVARCHAR(500) NULL,
    InsertUserId INT NOT NULL,
    CONSTRAINT FK_StockMovements_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    CONSTRAINT FK_StockMovements_User FOREIGN KEY (InsertUserId) REFERENCES Users(UserId)
);
