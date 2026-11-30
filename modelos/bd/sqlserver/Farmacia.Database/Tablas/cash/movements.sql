CREATE TABLE [cash].[movements]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [cash_session_id] UNIQUEIDENTIFIER NOT NULL,
    [type] NVARCHAR(200) NOT NULL,
    [amount] DECIMAL(12,2) NOT NULL,
    [reason] NVARCHAR(1000) NOT NULL,
    [category] NVARCHAR(200) NOT NULL,
    [user_name] NVARCHAR(200) NOT NULL,
    [occurred_at] DATETIMEOFFSET(7) NOT NULL,
    [branch] NVARCHAR(200) NOT NULL DEFAULT N'',
    CONSTRAINT [pk_movements] PRIMARY KEY CLUSTERED ([id])
);
GO
