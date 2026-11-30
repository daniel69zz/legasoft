CREATE TABLE [sales].[sale_lines]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [sale_id] UNIQUEIDENTIFIER NOT NULL,
    [product_id] UNIQUEIDENTIFIER NOT NULL,
    [product_name] NVARCHAR(200) NOT NULL,
    [lot_id] UNIQUEIDENTIFIER NOT NULL,
    [lot_number] NVARCHAR(200) NOT NULL,
    [quantity] INT NOT NULL,
    [unit_price] DECIMAL(12,2) NOT NULL,
    CONSTRAINT [pk_sale_lines] PRIMARY KEY CLUSTERED ([id]),
    CONSTRAINT [fk_sale_lines_sales_sale_id] FOREIGN KEY ([sale_id]) REFERENCES [sales].[sales] ([id]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [ix_sale_lines_sale_id]
    ON [sales].[sale_lines] ([sale_id]);
GO
