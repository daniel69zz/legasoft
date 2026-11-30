CREATE TABLE [cash].[arqueos]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [cash_session_id] UNIQUEIDENTIFIER NOT NULL,
    [device_id] NVARCHAR(200) NOT NULL,
    [user_name] NVARCHAR(200) NOT NULL,
    [expected_amount] DECIMAL(12,2) NOT NULL,
    [counted_amount] DECIMAL(12,2) NOT NULL,
    [difference] DECIMAL(12,2) NOT NULL,
    [note] NVARCHAR(1000) NOT NULL,
    [occurred_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_arqueos] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE NONCLUSTERED INDEX [ix_arqueos_cash_session_id]
    ON [cash].[arqueos] ([cash_session_id]);
GO
