-- DDL del Business Service, generado desde sus migraciones EF Core.
-- No se edita a mano: se regenera con modelos/bd/ddl/generar.sh.
-- Requiere antes deploy/postgres/01-schemas.sql (schemas y usuarios por servicio, ADR-005).

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'inventory') THEN
        CREATE SCHEMA inventory;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS inventory.__ef_migrations_history (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'audit') THEN
        CREATE SCHEMA audit;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'inventory') THEN
        CREATE SCHEMA inventory;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'cash') THEN
        CREATE SCHEMA cash;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'sales') THEN
        CREATE SCHEMA sales;
    END IF;
END $EF$;

CREATE TABLE audit.entries (
    id uuid NOT NULL,
    occurred_at timestamp with time zone NOT NULL,
    user_name text NOT NULL,
    device_id text NOT NULL,
    action text NOT NULL,
    detail text NOT NULL,
    event_id uuid,
    CONSTRAINT pk_entries PRIMARY KEY (id)
);

CREATE TABLE inventory.lots (
    id uuid NOT NULL,
    product_id uuid NOT NULL,
    lot_number text NOT NULL,
    expiration_date date NOT NULL,
    quantity integer NOT NULL,
    CONSTRAINT pk_lots PRIMARY KEY (id)
);

CREATE TABLE cash.movements (
    id uuid NOT NULL,
    cash_session_id uuid NOT NULL,
    type text NOT NULL,
    amount numeric(12,2) NOT NULL,
    reason text NOT NULL,
    category text NOT NULL,
    user_name text NOT NULL,
    occurred_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_movements PRIMARY KEY (id)
);

CREATE TABLE inventory.products (
    id uuid NOT NULL,
    code text NOT NULL,
    name text NOT NULL,
    active_ingredient text NOT NULL,
    concentration text NOT NULL,
    presentation text NOT NULL,
    laboratory text NOT NULL,
    category text NOT NULL,
    requires_prescription boolean NOT NULL,
    sale_price numeric(12,2) NOT NULL,
    minimum_stock integer NOT NULL,
    location text NOT NULL,
    is_active boolean NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_products PRIMARY KEY (id)
);

CREATE TABLE sales.sales (
    id uuid NOT NULL,
    receipt_number text NOT NULL,
    device_id text NOT NULL,
    cashier_name text NOT NULL,
    cash_session_id uuid NOT NULL,
    created_at timestamp with time zone NOT NULL,
    subtotal numeric(12,2) NOT NULL,
    discount numeric(12,2) NOT NULL,
    total numeric(12,2) NOT NULL,
    cash_received numeric(12,2) NOT NULL,
    change numeric(12,2) NOT NULL,
    prescription_number text NOT NULL,
    customer_name text NOT NULL,
    customer_tax_id text NOT NULL,
    status text NOT NULL,
    void_reason text NOT NULL,
    CONSTRAINT pk_sales PRIMARY KEY (id)
);

CREATE TABLE cash.sessions (
    id uuid NOT NULL,
    device_id text NOT NULL,
    cashier_name text NOT NULL,
    opened_at timestamp with time zone NOT NULL,
    opening_amount numeric(12,2) NOT NULL,
    status text NOT NULL,
    sales_total numeric(12,2),
    expenses_total numeric(12,2),
    expected_amount numeric(12,2),
    counted_amount numeric(12,2),
    difference numeric(12,2),
    justification text NOT NULL,
    closed_at timestamp with time zone,
    CONSTRAINT pk_sessions PRIMARY KEY (id)
);

CREATE TABLE inventory.stock_movements (
    id uuid NOT NULL,
    product_id uuid NOT NULL,
    lot_id uuid NOT NULL,
    type text NOT NULL,
    quantity integer NOT NULL,
    reason text NOT NULL,
    user_name text NOT NULL,
    occurred_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_stock_movements PRIMARY KEY (id)
);

CREATE TABLE sales.sale_lines (
    id uuid NOT NULL,
    sale_id uuid NOT NULL,
    product_id uuid NOT NULL,
    product_name text NOT NULL,
    lot_id uuid NOT NULL,
    lot_number text NOT NULL,
    quantity integer NOT NULL,
    unit_price numeric(12,2) NOT NULL,
    CONSTRAINT pk_sale_lines PRIMARY KEY (id),
    CONSTRAINT fk_sale_lines_sales_sale_id FOREIGN KEY (sale_id) REFERENCES sales.sales (id) ON DELETE CASCADE
);

CREATE INDEX ix_entries_occurred_at ON audit.entries (occurred_at);

CREATE INDEX ix_lots_product_id ON inventory.lots (product_id);

CREATE UNIQUE INDEX ix_products_code ON inventory.products (code);

CREATE INDEX ix_sale_lines_sale_id ON sales.sale_lines (sale_id);

CREATE INDEX ix_sales_created_at ON sales.sales (created_at);

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261023172200_Inicial', '8.0.11');

COMMIT;

START TRANSACTION;

CREATE TABLE inventory.suppliers (
    id uuid NOT NULL,
    tax_id text NOT NULL,
    name text NOT NULL,
    contact_name text NOT NULL,
    phone text NOT NULL,
    email text NOT NULL,
    address text NOT NULL,
    is_active boolean NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_suppliers PRIMARY KEY (id)
);

CREATE UNIQUE INDEX ix_suppliers_tax_id ON inventory.suppliers (tax_id);

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261113144731_Proveedores', '8.0.11');

COMMIT;

START TRANSACTION;

CREATE TABLE inventory.lot_feed (
    sequence bigint GENERATED BY DEFAULT AS IDENTITY,
    lot_id uuid NOT NULL,
    product_id uuid NOT NULL,
    lot_number text NOT NULL,
    expiration_date date NOT NULL,
    quantity integer NOT NULL,
    created_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_lot_feed PRIMARY KEY (sequence)
);

CREATE TABLE inventory.purchases (
    id uuid NOT NULL,
    number text NOT NULL,
    supplier_id uuid NOT NULL,
    supplier_name text NOT NULL,
    created_by text NOT NULL,
    created_at timestamp with time zone NOT NULL,
    status text NOT NULL,
    received_by text NOT NULL,
    received_at timestamp with time zone,
    CONSTRAINT pk_purchases PRIMARY KEY (id)
);

CREATE TABLE inventory.purchase_lines (
    id uuid NOT NULL,
    purchase_id uuid NOT NULL,
    position integer NOT NULL,
    product_id uuid NOT NULL,
    product_name text NOT NULL,
    quantity integer NOT NULL,
    unit_cost numeric(12,2) NOT NULL,
    received_quantity integer NOT NULL,
    damaged_quantity integer NOT NULL,
    lot_number text NOT NULL,
    expiration_date date,
    lot_id uuid,
    CONSTRAINT pk_purchase_lines PRIMARY KEY (id),
    CONSTRAINT fk_purchase_lines_purchases_purchase_id FOREIGN KEY (purchase_id) REFERENCES inventory.purchases (id) ON DELETE CASCADE
);

CREATE INDEX ix_purchase_lines_product_id ON inventory.purchase_lines (product_id);

CREATE INDEX ix_purchase_lines_purchase_id ON inventory.purchase_lines (purchase_id);

CREATE UNIQUE INDEX ix_purchases_number ON inventory.purchases (number);

CREATE INDEX ix_purchases_supplier_id ON inventory.purchases (supplier_id);

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261113144755_ComprasYRecepcion', '8.0.11');

COMMIT;

START TRANSACTION;

CREATE TABLE inventory.settings (
    key text NOT NULL,
    value text NOT NULL,
    updated_at timestamp with time zone NOT NULL,
    updated_by text NOT NULL,
    CONSTRAINT pk_settings PRIMARY KEY (key)
);

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261113144855_ParametrosOperativos', '8.0.11');

COMMIT;

START TRANSACTION;

CREATE TABLE inventory.supplier_prices (
    id uuid NOT NULL,
    supplier_id uuid NOT NULL,
    product_id uuid NOT NULL,
    price numeric(12,2) NOT NULL,
    registered_by text NOT NULL,
    registered_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_supplier_prices PRIMARY KEY (id)
);

CREATE INDEX ix_supplier_prices_product_id ON inventory.supplier_prices (product_id);

CREATE INDEX ix_supplier_prices_supplier_id_product_id ON inventory.supplier_prices (supplier_id, product_id);

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261113145014_PreciosDeProveedores', '8.0.11');

COMMIT;

START TRANSACTION;

ALTER TABLE cash.sessions ADD handover_confirmed_at timestamp with time zone;

ALTER TABLE cash.sessions ADD handover_received_amount numeric(12,2);

ALTER TABLE cash.sessions ADD handover_to text NOT NULL DEFAULT '';

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261113145140_EntregaDeCaja', '8.0.11');

COMMIT;

START TRANSACTION;

ALTER TABLE inventory.stock_movements ADD branch text DEFAULT '';

ALTER TABLE cash.sessions ADD branch text NOT NULL DEFAULT '';

ALTER TABLE sales.sales ADD branch text NOT NULL DEFAULT '';

ALTER TABLE sales.sales ADD discount_authorized_by text NOT NULL DEFAULT '';

ALTER TABLE sales.sales ADD prescription_doctor text NOT NULL DEFAULT '';

ALTER TABLE sales.sales ADD prescription_issued_on date;

ALTER TABLE sales.sales ADD prescription_patient text NOT NULL DEFAULT '';

ALTER TABLE cash.movements ADD branch text NOT NULL DEFAULT '';

CREATE TABLE cash.arqueos (
    id uuid NOT NULL,
    cash_session_id uuid NOT NULL,
    device_id text NOT NULL,
    user_name text NOT NULL,
    expected_amount numeric(12,2) NOT NULL,
    counted_amount numeric(12,2) NOT NULL,
    difference numeric(12,2) NOT NULL,
    note text NOT NULL,
    occurred_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_arqueos PRIMARY KEY (id)
);

CREATE TABLE sales.customers (
    id uuid NOT NULL,
    name text NOT NULL,
    tax_id text NOT NULL,
    phone text NOT NULL,
    email text NOT NULL,
    created_at timestamp with time zone NOT NULL,
    created_by text NOT NULL,
    CONSTRAINT pk_customers PRIMARY KEY (id)
);

CREATE TABLE sales.invoices (
    id uuid NOT NULL,
    number integer NOT NULL,
    sale_id uuid NOT NULL,
    receipt_number text NOT NULL,
    issued_at timestamp with time zone NOT NULL,
    issued_by text NOT NULL,
    customer_name text NOT NULL,
    customer_tax_id text NOT NULL,
    subtotal numeric(12,2) NOT NULL,
    discount numeric(12,2) NOT NULL,
    total numeric(12,2) NOT NULL,
    CONSTRAINT pk_invoices PRIMARY KEY (id)
);

CREATE INDEX ix_arqueos_cash_session_id ON cash.arqueos (cash_session_id);

CREATE INDEX ix_customers_name ON sales.customers (name);

CREATE UNIQUE INDEX ix_customers_tax_id ON sales.customers (tax_id);

CREATE UNIQUE INDEX ix_invoices_number ON sales.invoices (number);

CREATE UNIQUE INDEX ix_invoices_sale_id ON sales.invoices (sale_id);

UPDATE sales.sales SET branch = 'Sopocachi' WHERE branch = '';

UPDATE cash.sessions SET branch = 'Sopocachi' WHERE branch = '';

UPDATE cash.movements SET branch = 'Sopocachi' WHERE branch = '';

UPDATE inventory.stock_movements SET branch = 'Sopocachi' WHERE branch = '';

CREATE OR REPLACE FUNCTION audit.reject_change() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    RAISE EXCEPTION 'La bitácora de auditoría no se puede modificar ni borrar (RF-075)';
END $$;
CREATE TRIGGER entries_append_only BEFORE UPDATE OR DELETE ON audit.entries
    FOR EACH ROW EXECUTE FUNCTION audit.reject_change();
CREATE TRIGGER entries_no_truncate BEFORE TRUNCATE ON audit.entries
    FOR EACH STATEMENT EXECUTE FUNCTION audit.reject_change();

INSERT INTO inventory.__ef_migrations_history (migration_id, product_version)
VALUES ('20261127141638_Sprint3', '8.0.11');

COMMIT;

