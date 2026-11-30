CREATE TABLE [inventory].[purchase_lines]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [purchase_id] UNIQUEIDENTIFIER NOT NULL,
    [position] INT NOT NULL,
    [product_id] UNIQUEIDENTIFIER NOT NULL,
    [product_name] NVARCHAR(200) NOT NULL,
    [quantity] INT NOT NULL,
    [unit_cost] DECIMAL(12,2) NOT NULL,
    [received_quantity] INT NOT NULL,
    [damaged_quantity] INT NOT NULL,
    [lot_number] NVARCHAR(200) NOT NULL,
    [expiration_date] DATE NULL,
    [lot_id] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [pk_purchase_lines] PRIMARY KEY CLUSTERED ([id]),
    CONSTRAINT [fk_purchase_lines_purchases_purchase_id] FOREIGN KEY ([purchase_id]) REFERENCES [inventory].[purchases] ([id]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [ix_purchase_lines_product_id]
    ON [inventory].[purchase_lines] ([product_id]);
GO

CREATE NONCLUSTERED INDEX [ix_purchase_lines_purchase_id]
    ON [inventory].[purchase_lines] ([purchase_id]);
GO
