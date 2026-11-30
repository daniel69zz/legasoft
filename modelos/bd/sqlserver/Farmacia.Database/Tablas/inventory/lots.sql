CREATE TABLE [inventory].[lots]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [product_id] UNIQUEIDENTIFIER NOT NULL,
    [lot_number] NVARCHAR(200) NOT NULL,
    [expiration_date] DATE NOT NULL,
    [quantity] INT NOT NULL,
    CONSTRAINT [pk_lots] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE NONCLUSTERED INDEX [ix_lots_product_id]
    ON [inventory].[lots] ([product_id]);
GO
