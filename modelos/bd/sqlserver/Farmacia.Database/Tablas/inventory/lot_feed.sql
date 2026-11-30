CREATE TABLE [inventory].[lot_feed]
(
    [sequence] BIGINT IDENTITY(1,1) NOT NULL,
    [lot_id] UNIQUEIDENTIFIER NOT NULL,
    [product_id] UNIQUEIDENTIFIER NOT NULL,
    [lot_number] NVARCHAR(200) NOT NULL,
    [expiration_date] DATE NOT NULL,
    [quantity] INT NOT NULL,
    [created_at] DATETIMEOFFSET(7) NOT NULL,
    CONSTRAINT [pk_lot_feed] PRIMARY KEY CLUSTERED ([sequence])
);
GO
