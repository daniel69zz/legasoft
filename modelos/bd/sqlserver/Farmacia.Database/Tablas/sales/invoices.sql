CREATE TABLE [sales].[invoices]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [number] INT NOT NULL,
    [sale_id] UNIQUEIDENTIFIER NOT NULL,
    [receipt_number] NVARCHAR(200) NOT NULL,
    [issued_at] DATETIMEOFFSET(7) NOT NULL,
    [issued_by] NVARCHAR(200) NOT NULL,
    [customer_name] NVARCHAR(200) NOT NULL,
    [customer_tax_id] NVARCHAR(200) NOT NULL,
    [subtotal] DECIMAL(12,2) NOT NULL,
    [discount] DECIMAL(12,2) NOT NULL,
    [total] DECIMAL(12,2) NOT NULL,
    CONSTRAINT [pk_invoices] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_invoices_number]
    ON [sales].[invoices] ([number]);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_invoices_sale_id]
    ON [sales].[invoices] ([sale_id]);
GO
