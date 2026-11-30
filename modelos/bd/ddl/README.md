# Scripts DDL de la base central (PostgreSQL)

Esquema completo de la base central en SQL: tablas, claves primarias, claves foráneas,
índices y datos iniciales de cada servicio. Los scripts se generan desde las migraciones
EF Core, que son la fuente versionada del esquema.

## Equivalente a un proyecto `.sqlproj`

El proyecto de base de datos de SQL Server (`.sqlproj`, SSDT) solo funciona con SQL Server.
El sistema usa PostgreSQL (ADR-002 y ADR-005), así que el mismo papel lo cumplen las
migraciones EF Core:

| `.sqlproj` (SQL Server) | Este proyecto (PostgreSQL) |
| --- | --- |
| Archivos `.sql` con tablas, PK/FK e índices | Modelo EF Core (`BusinessDb.cs`, `IdentityDb.cs`, `SyncDb.cs`) y las migraciones en `src/backend/*/Migrations/` |
| Compilación del proyecto (valida el esquema) | `dotnet build`: las migraciones se compilan con el servicio |
| Script de publicación (`.dacpac` → `.sql`) | Los scripts de esta carpeta (`generar.sh`) |
| Publicar en la base | Cada servicio aplica sus migraciones pendientes al arrancar (`MigrateAsync`) |
| Historial de versiones del esquema | Tabla `__ef_migrations_history` de cada servicio y el historial de Git |

Además, [`../sqlserver/`](../sqlserver/README.md) tiene el mismo esquema como proyecto
`.sqlproj` de SQL Server 2022, que compila a un `.dacpac`.

## Scripts

Se ejecutan en este orden sobre una base vacía:

| Orden | Script | Schemas | Tablas | Índices | FK |
| --- | --- | --- | --- | --- | --- |
| 0 | [`deploy/postgres/01-schemas.sql`](../../../deploy/postgres/01-schemas.sql) | todos | schemas, usuarios por servicio y permisos | | |
| 1 | [`01-identity.sql`](01-identity.sql) | `identity` | `users`, `devices`, `attendance`, `user_changes` | 2 | 0 |
| 2 | [`02-business.sql`](02-business.sql) | `inventory`, `sales`, `cash`, `audit` | `products`, `lots`, `stock_movements`, `suppliers`, `purchases`, `purchase_lines`, `supplier_prices`, `settings`, `lot_feed`, `sales`, `sale_lines`, `customers`, `invoices`, `sessions`, `movements`, `arqueos`, `entries` | 17 | 2 |
| 3 | [`03-sync.sql`](03-sync.sql) | `sync` | `received_events`, `module_versions` | 1 | 0 |

Cada script crea además la tabla `__ef_migrations_history` de su servicio y se ejecuta
dentro de transacciones, de modo que un error deja la base como estaba.

Las relaciones entre schemas (por ejemplo, `sales.sale_lines.product_id` →
`inventory.products`) son referencias lógicas sin clave foránea, porque cada servicio
es dueño de sus datos (ADR-005). Las dos claves foráneas físicas son
`sale_lines.sale_id` → `sales.id` y `purchase_lines.purchase_id` → `purchases.id`.
El modelo entidad-relación está en [`../README.md`](../README.md).

## Regenerar

Después de agregar una migración, desde la raíz del repo:

```sh
./modelos/bd/ddl/generar.sh
```

Para aplicarlos a mano sobre una base nueva:

```sh
psql -U postgres -d farmacia -f deploy/postgres/01-schemas.sql
psql -U postgres -d farmacia -f modelos/bd/ddl/01-identity.sql
psql -U postgres -d farmacia -f modelos/bd/ddl/02-business.sql
psql -U postgres -d farmacia -f modelos/bd/ddl/03-sync.sql
```
