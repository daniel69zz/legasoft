# Modelo de base de datos

Modelo entidad-relación del **Sistema de Gestión para Farmacéutica**, tal como lo
crean las migraciones EF Core de los Sprints 1 y 2. Sigue el ADR-005: una sola instancia
de PostgreSQL, un *schema* por dominio y un usuario de base de datos por servicio.
Cada puesto de caja guarda además una copia local en SQLite (ADR-002).

| Código | Contenido | Fuente |
| --- | --- | --- |
| `LGS-MOD-BD-1` | Base central PostgreSQL (schemas `identity`, `inventory`, `sales`, `cash`, `audit`, `sync`) | Migraciones de cada servicio (tabla siguiente) |
| `LGS-MOD-BD-2` | Base local SQLite del puesto | `src/frontend/Pharmacy.Desktop/Data/LocalDb.cs` |

Para entender de qué trata cada grupo de tablas, con ejemplos del negocio, lee
[`contexto-tablas.md`](contexto-tablas.md).

El análisis de normalización (1FN, 2FN y 3FN tabla por tabla, con la desnormalización
controlada y su justificación) está en [`normalizacion-3fn.md`](normalizacion-3fn.md).

## Migraciones

| Servicio | Schemas | Migración | Historial |
| --- | --- | --- | --- |
| Identity Service | `identity` | `Inicial`, `AdministradorEnEquiposAutorizados` (SCRUM-127) | `identity.__ef_migrations_history` |
| Business Service | `inventory`, `sales`, `cash`, `audit` | `Inicial`, `Proveedores` (SCRUM-18), `ComprasYRecepcion` (SCRUM-19), `ParametrosOperativos` (SCRUM-130), `PreciosDeProveedores` (SCRUM-124), `EntregaDeCaja` (SCRUM-126), `Sprint3` | `inventory.__ef_migrations_history` |
| Sync Service | `sync` | `src/backend/Sync.Api/Migrations/*_Inicial.cs` | `sync.__ef_migrations_history` |

Cada servicio aplica sus migraciones pendientes al arrancar (`MigrateAsync` en
`Pharmacy.ServiceDefaults`). Para agregar una migración nueva:

```sh
dotnet tool install -g dotnet-ef --version 8.0.11
dotnet ef migrations add <Nombre> -p src/backend/Business.Api -o Migrations
```

El esquema completo en SQL (tablas, PK/FK e índices), generado desde estas migraciones,
está en [`ddl/`](ddl/README.md). Esa carpeta cumple el papel de un proyecto `.sqlproj`
de SQL Server y se regenera con `./modelos/bd/ddl/generar.sh` después de cada migración.

Los servicios no comparten tablas: se comunican por API. Por eso las relaciones
entre schemas (por ejemplo, `sales.sale_lines.product_id` → `inventory.products`)
son **referencias lógicas** sin clave foránea, y en el diagrama se dibujan con
línea punteada. Las únicas claves foráneas físicas son `sale_lines.sale_id` →
`sales.id` y `purchase_lines.purchase_id` → `purchases.id`.

Las tablas de proveedores, compras, precios, parámetros y lotes publicados del
Sprint 2 van en el schema `inventory`, que ya pertenece a `business_svc`: un
schema nuevo obligaría a recrear el volumen de PostgreSQL del VPS.

## Imágenes

| Diagrama | SVG (vectorial) | PNG | Fuente Mermaid |
| --- | --- | --- | --- |
| Identity Service | `er-identity.svg` | `er-identity.png` | `er-identity.mmd` |
| Business Service | `er-business.svg` | `er-business.png` | `er-business.mmd` |
| Sync Service y auditoría | `er-sync-audit.svg` | `er-sync-audit.png` | `er-sync-audit.mmd` |
| Base central completa | `er-completo.svg` | `er-completo.png` | `er-completo.mmd` |

Se regeneran con Mermaid CLI:

```sh
docker run --rm -v "$PWD/modelos/bd":/data minlag/mermaid-cli:11.4.2 \
  -i /data/er-business.mmd -o /data/er-business.svg -b white
```

![Identity Service](er-identity.svg)

![Business Service](er-business.svg)

![Sync Service y auditoría](er-sync-audit.svg)

## Base central (PostgreSQL)

```mermaid
erDiagram
    %% ---------- identity (Identity Service) ----------
    USERS {
        uuid id PK
        varchar user_name UK "único, máx. 60"
        text full_name
        text password_hash "PBKDF2 (PasswordHasher)"
        text role "uno de los 7 roles del SRS"
        boolean is_active
        int failed_attempts
        timestamptz first_failed_at "nullable"
        timestamptz locked_until "nullable"
        timestamptz created_at
    }
    DEVICES {
        text device_id PK
        text description
        boolean is_active
        boolean allows_administrator "admite al perfil Administrador (RF-007)"
    }
    ATTENDANCE {
        uuid id PK
        text user_name
        text device_id
        date day
        timestamptz first_login_at
    }
    USER_CHANGES {
        uuid id PK
        timestamptz occurred_at
        text changed_by
        text action
        text detail
    }
    USERS ||..o{ ATTENDANCE : "registra asistencia"
    DEVICES ||..o{ ATTENDANCE : "en el equipo"
    USERS ||..o{ USER_CHANGES : "cambios auditados"

    %% ---------- inventory (Business Service) ----------
    PRODUCTS {
        uuid id PK
        text code UK "código de producto"
        text name "nombre comercial"
        text active_ingredient
        text concentration
        text presentation
        text laboratory
        text category
        boolean requires_prescription
        numeric sale_price "12,2"
        int minimum_stock
        text location
        boolean is_active
        timestamptz updated_at "versión para la descarga incremental"
    }
    LOTS {
        uuid id PK
        uuid product_id
        text lot_number
        date expiration_date
        int quantity
    }
    STOCK_MOVEMENTS {
        uuid id PK
        uuid product_id
        uuid lot_id
        text type "Venta, Compra, Ajuste, Retiro, Entrada, Salida"
        int quantity
        text reason
        text user_name
        timestamptz occurred_at
    }
    PRODUCTS ||..o{ LOTS : "tiene"
    LOTS ||..o{ STOCK_MOVEMENTS : "registra"
    SUPPLIERS ||..o{ PURCHASES : "provee"
    PURCHASES ||--|{ PURCHASE_LINES : "contiene"
    PRODUCTS ||..o{ PURCHASE_LINES : "comprado en"
    PURCHASE_LINES |o..o| LOTS : "crea el lote"
    LOTS ||..o| LOT_FEED : "se publica a los puestos"
    SUPPLIERS ||..o{ SUPPLIER_PRICES : "ofrece"
    PRODUCTS ||..o{ SUPPLIER_PRICES : "precio de"

    %% ---------- inventory: compras, precios y parámetros (Sprint 2) ----------
    SUPPLIERS {
        uuid id PK
        text tax_id UK "NIT"
        text name "razón social"
        text contact_name
        text phone
        text email
        text address
        boolean is_active
        timestamptz updated_at
    }
    PURCHASES {
        uuid id PK
        text number UK "OC-00001"
        uuid supplier_id
        text supplier_name
        text created_by
        timestamptz created_at
        text status "Pendiente, Recibida"
        text received_by
        timestamptz received_at "nullable"
    }
    PURCHASE_LINES {
        uuid id PK
        uuid purchase_id FK
        int position "orden de registro"
        uuid product_id
        text product_name
        int quantity "pedida"
        numeric unit_cost "12,2"
        int received_quantity "en buen estado"
        int damaged_quantity
        text lot_number
        date expiration_date "nullable"
        uuid lot_id "nullable, lote creado"
    }
    SUPPLIER_PRICES {
        uuid id PK
        uuid supplier_id
        uuid product_id
        numeric price "12,2"
        text registered_by
        timestamptz registered_at "el más reciente es el vigente"
    }
    LOT_FEED {
        bigint sequence PK "versión para la descarga de lotes"
        uuid lot_id
        uuid product_id
        text lot_number
        date expiration_date
        int quantity
        timestamptz created_at
    }
    SETTINGS {
        text key PK "ExpiryThresholdDays, AlertIntervalMinutes"
        text value
        timestamptz updated_at
        text updated_by
    }

    %% ---------- sales (Business Service) ----------
    SALES {
        uuid id PK
        text receipt_number
        text device_id
        text cashier_name
        uuid cash_session_id
        timestamptz created_at
        numeric subtotal
        numeric discount
        numeric total
        numeric cash_received
        numeric change
        text prescription_number
        text customer_name
        text customer_tax_id
        text status "Completada, Anulada"
        text void_reason
    }
    SALE_LINES {
        uuid id PK
        uuid sale_id FK
        uuid product_id
        text product_name
        uuid lot_id
        text lot_number
        int quantity
        numeric unit_price
    }
    SALES ||--|{ SALE_LINES : "contiene"
    PRODUCTS ||..o{ SALE_LINES : "vendido en"
    LOTS ||..o{ SALE_LINES : "sale del lote (FEFO)"

    %% ---------- cash (Business Service) ----------
    CASH_SESSIONS {
        uuid id PK
        text device_id
        text cashier_name
        timestamptz opened_at
        numeric opening_amount
        text status "Abierta, Cerrada, EntregaPendiente, Entregada"
        numeric sales_total "nullable"
        numeric expenses_total "nullable"
        numeric expected_amount "nullable"
        numeric counted_amount "nullable"
        numeric difference "nullable"
        text justification
        timestamptz closed_at "nullable"
        text handover_to "cajero entrante"
        numeric handover_received_amount "nullable"
        timestamptz handover_confirmed_at "nullable"
    }
    CASH_MOVEMENTS {
        uuid id PK
        uuid cash_session_id
        text type "Venta, Egreso, AnulacionVenta"
        numeric amount
        text reason
        text category
        text user_name
        timestamptz occurred_at
    }
    CASH_SESSIONS ||..o{ CASH_MOVEMENTS : "registra"
    CASH_SESSIONS ||..o{ SALES : "cobra"

    %% ---------- audit (Business Service) ----------
    AUDIT_ENTRIES {
        uuid id PK
        timestamptz occurred_at
        text user_name
        text device_id
        text action
        text detail
        uuid event_id "nullable"
    }

    %% ---------- sync (Sync Service) ----------
    RECEIVED_EVENTS {
        uuid event_id PK "clave de idempotencia"
        text device_id
        text module
        text event_type
        uuid entity_id
        int version
        timestamptz timestamp
        timestamptz received_at
        text payload "JSON"
    }
    MODULE_VERSIONS {
        text device_id PK
        text module PK
        bigint version
        timestamptz updated_at
    }
    RECEIVED_EVENTS }o..|| MODULE_VERSIONS : "avanza la versión"
    RECEIVED_EVENTS |o..o| AUDIT_ENTRIES : "origen del registro"
```

| Schema | Tablas | Requisitos principales |
| --- | --- | --- |
| `identity` | `users`, `devices`, `attendance`, `user_changes` | RF-001 a RF-008, RF-075, RNF-004 |
| `inventory` | `products`, `lots`, `stock_movements`, `suppliers`, `purchases`, `purchase_lines`, `supplier_prices`, `lot_feed`, `settings` | RF-009 a RF-036, RF-095, RF-099, RF-107 a RF-109 |
| `sales` | `sales`, `sale_lines` | RF-037 a RF-048, RF-091, RF-096 |
| `cash` | `sessions`, `movements` | RF-052 a RF-062, RF-106 |
| `audit` | `entries` | RF-075 |
| `sync` | `received_events`, `module_versions` | RF-080, RF-081, RF-102, RF-104 |

## Base local del puesto (SQLite)

La copia local permite vender sin conexión. Repite las tablas de inventario,
ventas y caja con prefijo de dominio y agrega la cola de salida (*Outbox*).

| Tabla | Contenido |
| --- | --- |
| `inventory_products`, `inventory_lots`, `inventory_movements` | Catálogo descargado del servidor y stock local por lote |
| `sales_sales`, `sales_lines` | Ventas del puesto |
| `cash_sessions`, `cash_movements` | Caja del turno |
| `sync_outbox` | Eventos pendientes de enviar al Sync Service (clave `event_id`) |
| `sync_state` | Versiones descargadas del catálogo (`inventory_version`) y de los lotes (`lots_version`), y el umbral de vencimiento recibido (`expiry_threshold_days`) |
| `identity_cached_users` | Credenciales en caché para iniciar sesión sin conexión |
