CREATE TABLE [sales].[customers]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [name] NVARCHAR(100) NOT NULL,
    [tax_id] NVARCHAR(100) NOT NULL,
    [phone] NVARCHAR(200) NOT NULL,
    [email] NVARCHAR(200) NOT NULL,
    [created_at] DATETIMEOFFSET(7) NOT NULL,
    [created_by] NVARCHAR(200) NOT NULL,
    CONSTRAINT [pk_customers] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE NONCLUSTERED INDEX [ix_customers_name]
    ON [sales].[customers] ([name]);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_customers_tax_id]
    ON [sales].[customers] ([tax_id]);
GO
