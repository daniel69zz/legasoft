CREATE TABLE [sales].[sales]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [receipt_number] NVARCHAR(200) NOT NULL,
    [device_id] NVARCHAR(200) NOT NULL,
    [cashier_name] NVARCHAR(200) NOT NULL,
    [cash_session_id] UNIQUEIDENTIFIER NOT NULL,
    [created_at] DATETIMEOFFSET(7) NOT NULL,
    [subtotal] DECIMAL(12,2) NOT NULL,
    [discount] DECIMAL(12,2) NOT NULL,
    [total] DECIMAL(12,2) NOT NULL,
    [cash_received] DECIMAL(12,2) NOT NULL,
    [change] DECIMAL(12,2) NOT NULL,
    [prescription_number] NVARCHAR(200) NOT NULL,
    [customer_name] NVARCHAR(200) NOT NULL,
    [customer_tax_id] NVARCHAR(200) NOT NULL,
    [status] NVARCHAR(200) NOT NULL,
    [void_reason] NVARCHAR(1000) NOT NULL,
    [branch] NVARCHAR(200) NOT NULL DEFAULT N'',
    [discount_authorized_by] NVARCHAR(200) NOT NULL DEFAULT N'',
    [prescription_doctor] NVARCHAR(200) NOT NULL DEFAULT N'',
    [prescription_issued_on] DATE NULL,
    [prescription_patient] NVARCHAR(200) NOT NULL DEFAULT N'',
    CONSTRAINT [pk_sales] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE NONCLUSTERED INDEX [ix_sales_created_at]
    ON [sales].[sales] ([created_at]);
GO
