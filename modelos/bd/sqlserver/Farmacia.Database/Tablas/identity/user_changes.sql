CREATE TABLE [identity].[user_changes]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [occurred_at] DATETIMEOFFSET(7) NOT NULL,
    [changed_by] NVARCHAR(200) NOT NULL,
    [action] NVARCHAR(200) NOT NULL,
    [detail] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [pk_user_changes] PRIMARY KEY CLUSTERED ([id])
);
GO
