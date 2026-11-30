-- DDL del Identity Service, generado desde sus migraciones EF Core.
-- No se edita a mano: se regenera con modelos/bd/ddl/generar.sh.
-- Requiere antes deploy/postgres/01-schemas.sql (schemas y usuarios por servicio, ADR-005).

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'identity') THEN
        CREATE SCHEMA identity;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS identity.__ef_migrations_history (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'identity') THEN
        CREATE SCHEMA identity;
    END IF;
END $EF$;

CREATE TABLE identity.attendance (
    id uuid NOT NULL,
    user_name text NOT NULL,
    device_id text NOT NULL,
    day date NOT NULL,
    first_login_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_attendance PRIMARY KEY (id)
);

CREATE TABLE identity.devices (
    device_id text NOT NULL,
    description text NOT NULL,
    is_active boolean NOT NULL,
    CONSTRAINT pk_devices PRIMARY KEY (device_id)
);

CREATE TABLE identity.user_changes (
    id uuid NOT NULL,
    occurred_at timestamp with time zone NOT NULL,
    changed_by text NOT NULL,
    action text NOT NULL,
    detail text NOT NULL,
    CONSTRAINT pk_user_changes PRIMARY KEY (id)
);

CREATE TABLE identity.users (
    id uuid NOT NULL,
    user_name character varying(60) NOT NULL,
    full_name text NOT NULL,
    password_hash text NOT NULL,
    role text NOT NULL,
    is_active boolean NOT NULL,
    failed_attempts integer NOT NULL,
    first_failed_at timestamp with time zone,
    locked_until timestamp with time zone,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_users PRIMARY KEY (id)
);

CREATE UNIQUE INDEX ix_attendance_user_name_day_device_id ON identity.attendance (user_name, day, device_id);

CREATE UNIQUE INDEX ix_users_user_name ON identity.users (user_name);

INSERT INTO identity.__ef_migrations_history (migration_id, product_version)
VALUES ('20261023172154_Inicial', '8.0.11');

COMMIT;

START TRANSACTION;

ALTER TABLE identity.devices ADD allows_administrator boolean NOT NULL DEFAULT TRUE;

INSERT INTO identity.__ef_migrations_history (migration_id, product_version)
VALUES ('20261113141047_AdministradorEnEquiposAutorizados', '8.0.11');

COMMIT;

