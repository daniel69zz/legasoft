-- SCRUM-13 · HU-20 (RF-075): la bitácora de auditoría solo admite inserciones.
-- Equivale al trigger audit.reject_change() de PostgreSQL.
CREATE TRIGGER [audit].[entries_append_only]
    ON [audit].[entries]
    INSTEAD OF UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 51000, N'La bitácora de auditoría no se puede modificar ni borrar (RF-075).', 1;
END;
GO
