CREATE TABLE [inventory].[supplier_prices]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [supplier_id] UNIQUEIDENTIFIER NOT NULL,
    [product_id] UNIQUEIDENTIFIER NOT NULL,
    [price] DECIMAL(12,2) NOT NULL,
    [registered_by] NVARCHAR(200) NOT NULL,
    [registered_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_supplier_prices] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE NONCLUSTERED INDEX [ix_supplier_prices_product_id]
    ON [inventory].[supplier_prices] ([product_id]);
GO

CREATE NONCLUSTERED INDEX [ix_supplier_prices_supplier_id_product_id]
    ON [inventory].[supplier_prices] ([supplier_id], [product_id]);
GO
