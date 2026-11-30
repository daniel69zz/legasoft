CREATE TABLE [inventory].[settings]
(
    [key] NVARCHAR(100) NOT NULL,
    [value] NVARCHAR(1000) NOT NULL,
    [updated_at] DATETIMEOFFSET(7) NOT NULL,
    [updated_by] NVARCHAR(200) NOT NULL,
    CONSTRAINT [pk_settings] PRIMARY KEY CLUSTERED ([key])
);
GO
