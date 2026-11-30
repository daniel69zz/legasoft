CREATE TABLE [inventory].[suppliers]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [tax_id] NVARCHAR(100) NOT NULL,
    [name] NVARCHAR(200) NOT NULL,
    [contact_name] NVARCHAR(200) NOT NULL,
    [phone] NVARCHAR(200) NOT NULL,
    [email] NVARCHAR(200) NOT NULL,
    [address] NVARCHAR(1000) NOT NULL,
    [is_active] BIT NOT NULL,
    [updated_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_suppliers] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_suppliers_tax_id]
    ON [inventory].[suppliers] ([tax_id]);
GO
