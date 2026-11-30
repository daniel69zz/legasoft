-- DDL del Sync Service, generado desde sus migraciones EF Core.
-- No se edita a mano: se regenera con modelos/bd/ddl/generar.sh.
-- Requiere antes deploy/postgres/01-schemas.sql (schemas y usuarios por servicio, ADR-005).

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'sync') THEN
        CREATE SCHEMA sync;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS sync.__ef_migrations_history (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'sync') THEN
        CREATE SCHEMA sync;
    END IF;
END $EF$;

CREATE TABLE sync.module_versions (
    device_id text NOT NULL,
    module text NOT NULL,
    version bigint NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_module_versions PRIMARY KEY (device_id, module)
);

CREATE TABLE sync.received_events (
    event_id uuid NOT NULL,
    device_id text NOT NULL,
    module text NOT NULL,
    event_type text NOT NULL,
    entity_id uuid NOT NULL,
    version integer NOT NULL,
    timestamp timestamp with time zone NOT NULL,
    received_at timestamp with time zone NOT NULL,
    payload text NOT NULL,
    CONSTRAINT pk_received_events PRIMARY KEY (event_id)
);

CREATE INDEX ix_received_events_device_id_timestamp ON sync.received_events (device_id, timestamp);

INSERT INTO sync.__ef_migrations_history (migration_id, product_version)
VALUES ('20261023172207_Inicial', '8.0.11');

COMMIT;

