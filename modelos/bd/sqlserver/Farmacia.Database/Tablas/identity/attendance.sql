CREATE TABLE [identity].[attendance]
(
    [id] UNIQUEIDENTIFIER NOT NULL,
    [user_name] NVARCHAR(100) NOT NULL,
    [device_id] NVARCHAR(100) NOT NULL,
    [day] DATE NOT NULL,
    [first_login_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_attendance] PRIMARY KEY CLUSTERED ([id])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [ix_attendance_user_name_day_device_id]
    ON [identity].[attendance] ([user_name], [day], [device_id]);
GO
