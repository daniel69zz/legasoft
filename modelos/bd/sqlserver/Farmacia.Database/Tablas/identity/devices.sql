CREATE TABLE [identity].[devices]
(
    [device_id] NVARCHAR(100) NOT NULL,
    [description] NVARCHAR(1000) NOT NULL,
    [is_active] BIT NOT NULL,
    [allows_administrator] BIT NOT NULL DEFAULT 1,
    CONSTRAINT [pk_devices] PRIMARY KEY CLUSTERED ([device_id])
);
GO
