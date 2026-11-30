CREATE TABLE [audit].[entries]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [occurred_at] DATETIMEOFFSET(7) NOT NULL,
    [user_name] NVARCHAR(200) NOT NULL,
    [device_id] NVARCHAR(200) NOT NULL,
    [action] NVARCHAR(200) NOT NULL,
    [detail] NVARCHAR(MAX) NOT NULL,
    [event_id] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [pk_entries] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE NONCLUSTERED INDEX [ix_entries_occurred_at]
    ON [audit].[entries] ([occurred_at]);
GO
