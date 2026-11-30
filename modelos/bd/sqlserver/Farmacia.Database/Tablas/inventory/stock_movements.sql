CREATE TABLE [inventory].[stock_movements]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [product_id] UNIQUEIDENTIFIER NOT NULL,
    [lot_id] UNIQUEIDENTIFIER NOT NULL,
    [type] NVARCHAR(200) NOT NULL,
    [quantity] INT NOT NULL,
    [reason] NVARCHAR(1000) NOT NULL,
    [user_name] NVARCHAR(200) NOT NULL,
    [occurred_at] DATETIMEOFFSET(7) NOT NULL,
    [branch] NVARCHAR(200) NULL DEFAULT N'',
    CONSTRAINT [pk_stock_movements] PRIMARY KEY CLUSTERED ([id])
);
GO
