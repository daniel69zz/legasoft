CREATE TABLE [sync].[received_events]
(
    [event_id] UNIQUEIDENTIFIER NOT NULL,
    [device_id] NVARCHAR(100) NOT NULL,
    [module] NVARCHAR(200) NOT NULL,
    [event_type] NVARCHAR(200) NOT NULL,
    [entity_id] UNIQUEIDENTIFIER NOT NULL,
    [version] INT NOT NULL,
    [timestamp] DATETIMEOFFSET(7) NOT NULL,
    [received_at] DATETIMEOFFSET(7) NOT NULL,
    [payload] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [pk_received_events] PRIMARY KEY CLUSTERED ([event_id])
);
GO

CREATE NONCLUSTERED INDEX [ix_received_events_device_id_timestamp]
    ON [sync].[received_events] ([device_id], [timestamp]);
GO
