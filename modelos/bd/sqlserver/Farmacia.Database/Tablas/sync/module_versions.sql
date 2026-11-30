CREATE TABLE [sync].[module_versions]
(
    [device_id] NVARCHAR(100) NOT NULL,
    [module] NVARCHAR(100) NOT NULL,
    [version] BIGINT NOT NULL,
    [updated_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_module_versions] PRIMARY KEY CLUSTERED ([device_id], [module])
);
GO
