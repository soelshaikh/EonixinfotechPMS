CREATE TABLE [dbo].[Products]
(
    [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    [ProductNo] INT NOT NULL,
    [ProductName] NVARCHAR(100) NOT NULL,
    [CostPrice] DECIMAL(18,2) NOT NULL,
    [Qty] INT NOT NULL,
    [SalesPrice] DECIMAL(18,2) NOT NULL,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [ModifiedDate] DATETIME NULL
);