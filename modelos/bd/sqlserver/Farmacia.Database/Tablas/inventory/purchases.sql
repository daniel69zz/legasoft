CREATE TABLE [inventory].[purchases]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [number] NVARCHAR(100) NOT NULL,
    [supplier_id] UNIQUEIDENTIFIER NOT NULL,
    [supplier_name] NVARCHAR(200) NOT NULL,
    [created_by] NVARCHAR(200) NOT NULL,
    [created_at] DATETIMEOFFSET(7) NOT NULL,
    [status] NVARCHAR(200) NOT NULL,
    [received_by] NVARCHAR(200) NOT NULL,
    [received_at] DATETIMEOFFSET(7) NULL,
    CONSTRAINT [pk_purchases] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_purchases_number]
    ON [inventory].[purchases] ([number]);
GO

CREATE NONCLUSTERED INDEX [ix_purchases_supplier_id]
    ON [inventory].[purchases] ([supplier_id]);
GO
