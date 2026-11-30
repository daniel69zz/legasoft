CREATE TABLE [inventory].[products]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [code] NVARCHAR(100) NOT NULL,
    [name] NVARCHAR(200) NOT NULL,
    [active_ingredient] NVARCHAR(200) NOT NULL,
    [concentration] NVARCHAR(200) NOT NULL,
    [presentation] NVARCHAR(200) NOT NULL,
    [laboratory] NVARCHAR(200) NOT NULL,
    [category] NVARCHAR(200) NOT NULL,
    [requires_prescription] BIT NOT NULL,
    [sale_price] DECIMAL(12,2) NOT NULL,
    [minimum_stock] INT NOT NULL,
    [location] NVARCHAR(200) NOT NULL,
    [is_active] BIT NOT NULL,
    [updated_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_products] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_products_code]
    ON [inventory].[products] ([code]);
GO
