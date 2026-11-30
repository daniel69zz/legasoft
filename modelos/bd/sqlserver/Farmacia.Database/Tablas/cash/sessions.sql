CREATE TABLE [cash].[sessions]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [device_id] NVARCHAR(200) NOT NULL,
    [cashier_name] NVARCHAR(200) NOT NULL,
    [opened_at] DATETIMEOFFSET(7) NOT NULL,
    [opening_amount] DECIMAL(12,2) NOT NULL,
    [status] NVARCHAR(200) NOT NULL,
    [sales_total] DECIMAL(12,2) NULL,
    [expenses_total] DECIMAL(12,2) NULL,
    [expected_amount] DECIMAL(12,2) NULL,
    [counted_amount] DECIMAL(12,2) NULL,
    [difference] DECIMAL(12,2) NULL,
    [justification] NVARCHAR(1000) NOT NULL,
    [closed_at] DATETIMEOFFSET(7) NULL,
    [handover_confirmed_at] DATETIMEOFFSET(7) NULL,
    [handover_received_amount] DECIMAL(12,2) NULL,
    [handover_to] NVARCHAR(200) NOT NULL DEFAULT N'',
    [branch] NVARCHAR(200) NOT NULL DEFAULT N'',
    CONSTRAINT [pk_sessions] PRIMARY KEY CLUSTERED ([id])
);
GO
