CREATE TABLE [identity].[users]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [user_name] NVARCHAR(60) NOT NULL,
    [full_name] NVARCHAR(200) NOT NULL,
    [password_hash] NVARCHAR(1000) NOT NULL,
    [role] NVARCHAR(200) NOT NULL,
    [is_active] BIT NOT NULL,
    [failed_attempts] INT NOT NULL,
    [first_failed_at] DATETIMEOFFSET(7) NULL,
    [locked_until] DATETIMEOFFSET(7) NULL,
    [created_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_users] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_users_user_name]
    ON [identity].[users] ([user_name]);
GO
