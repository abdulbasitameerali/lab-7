-- Creates the BooksManagementDb database, dbo.Books table, and sample seed rows.
-- Safe to re-run: checks whether the database, table, and seed rows already exist.

IF DB_ID('BooksManagementDb') IS NULL
BEGIN
    CREATE DATABASE BooksManagementDb;
END
GO

USE BooksManagementDb;
GO

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id              INT            IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        Title           NVARCHAR(150)  NOT NULL,
        Author          NVARCHAR(100)  NOT NULL,
        Genre           NVARCHAR(60)   NOT NULL,
        ISBN            NVARCHAR(20)   NULL,
        PublicationYear INT            NULL,
        Price           DECIMAL(10, 2) NOT NULL,
        StockQuantity   INT            NOT NULL CONSTRAINT DF_Books_StockQuantity DEFAULT (1),
        CreatedAt       DATETIME2      NOT NULL CONSTRAINT DF_Books_CreatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    INSERT INTO dbo.Books (Title, Author, Genre, ISBN, PublicationYear, Price, StockQuantity)
    VALUES
        (N'Clean Code', N'Robert C. Martin', N'Software Engineering', N'978-0132350884', 2008, 39.99, 12),
        (N'The Pragmatic Programmer', N'Andrew Hunt, David Thomas', N'Software Engineering', N'978-0135957059', 2019, 44.50, 8),
        (N'Dune', N'Frank Herbert', N'Science Fiction', N'978-0441172719', 1965, 16.99, 20),
        (N'Atomic Habits', N'James Clear', N'Self-Help', N'978-0735211292', 2018, 21.00, 15);
END
GO
