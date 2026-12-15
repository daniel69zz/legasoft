# Normalización del modelo de datos (1FN, 2FN y 3FN)

Análisis de normalización de la base central PostgreSQL (`ddl/`) y de su equivalente
SQL Server (`sqlserver/`), que tienen las mismas tablas y columnas. La base local SQLite
de cada puesto replica las mismas entidades (ADR-002), así que el análisis vale también
para ella.

**Resultado:** las 23 tablas cumplen 1FN y 2FN. Todas cumplen 3FN salvo un grupo
pequeño de columnas que se guardan a propósito: totales de documentos cerrados y el
identificador del producto junto al del lote. Esa **desnormalización controlada** está
inventariada y justificada en la sección 4. Ninguna de esas columnas se edita después
de escribirse, así que no pueden quedar inconsistentes por una actualización parcial.

## 1. Criterios

| Forma normal | Condición que se verificó |
| --- | --- |
| 1FN | Cada columna guarda un valor atómico; no hay listas ni grupos repetidos; cada tabla tiene clave primaria. |
| 2FN | 1FN y ningún atributo no clave depende de solo una parte de una clave compuesta. |
| 3FN | 2FN y ningún atributo no clave depende de otro atributo no clave (sin dependencias transitivas). Depender de cualquier clave candidata es válido. |

Notación: `X → Y` es una dependencia funcional (DF). **CC** = clave candidata.

## 2. Primera y segunda forma normal

- **1FN.**
  - Todas las tablas tienen clave primaria.
  - No hay columnas multivaluadas: las líneas de una venta o de una compra están en
    tablas propias (`sales.sale_lines`, `inventory.purchase_lines`) y no en listas.
  - Los únicos `text` largos son `payload` (`sync.received_events`) y `detail`
    (`audit.entries`, `identity.user_changes`). Son el cuerpo del evento o del
    registro tal como llegó, un solo valor que la base no descompone ni consulta por
    partes.
- **2FN.**
  - 22 tablas tienen clave primaria simple (`uuid`, `key` o `sequence`), y con una
    clave de una sola columna no puede haber dependencias parciales.
  - La única clave primaria compuesta es `sync.module_versions (device_id, module)`:
    `version` y `updated_at` dependen del par completo, porque cada puesto lleva una
    versión por módulo.
  - `identity.attendance` tiene además la CC compuesta `(user_name, day, device_id)`
    (índice único), y `first_login_at` depende de la combinación completa.

## 3. Tercera forma normal, tabla por tabla

| Schema | Tabla | Claves candidatas | ¿3FN? | Observación |
| --- | --- | --- | --- | --- |
| identity | `users` | `id`, `user_name` | Sí | `role`, `failed_attempts` y `locked_until` dependen solo del usuario. |
| identity | `devices` | `device_id` | Sí | |
| identity | `attendance` | `id`, `(user_name, day, device_id)` | Sí | |
| identity | `user_changes` | `id` | Sí | Registro inmutable de cambios de usuarios. |
| inventory | `products` | `id`, `code` | Sí | `category`, `laboratory` y `location` son atributos simples: no determinan otras columnas. |
| inventory | `lots` | `id` | Sí | |
| inventory | `stock_movements` | `id` | Parcial | `lot_id → product_id` (ver 4.2). |
| inventory | `suppliers` | `id`, `tax_id` | Sí | |
| inventory | `supplier_prices` | `id` | Sí | Historial: cada fila es un precio en una fecha. |
| inventory | `purchases` | `id`, `number` | Sí | `supplier_name` es una instantánea (ver 4.1). |
| inventory | `purchase_lines` | `id` | Parcial | `lot_id → product_id` cuando hay lote (ver 4.2). |
| inventory | `settings` | `key` | Sí | |
| inventory | `lot_feed` | `sequence` | Sí, como bitácora | Registro de solo inserción que los puestos descargan (ver 4.3). |
| sales | `sales` | `id` | Parcial | Totales derivados (ver 4.4). |
| sales | `sale_lines` | `id` | Parcial | `lot_id → product_id` (ver 4.2). |
| sales | `customers` | `id`, `tax_id` | Sí | |
| sales | `invoices` | `id`, `number`, `sale_id` | Sí | `sale_id` es clave candidata (índice único), así que los datos copiados de la venta dependen de una clave. |
| cash | `sessions` | `id` | Parcial | `expected_amount` y `difference` son derivados (ver 4.4). |
| cash | `movements` | `id` | Sí | |
| cash | `arqueos` | `id` | Parcial | `difference` es derivado (ver 4.4). |
| audit | `entries` | `id` | Sí | Solo admite altas (trigger `entries_append_only`). |
| sync | `module_versions` | `(device_id, module)` | Sí | |
| sync | `received_events` | `event_id` | Sí | |

## 4. Desnormalización controlada

### 4.1 Instantáneas históricas (no rompen 3FN)

`sale_lines.product_name`, `sale_lines.lot_number`, `sales.cashier_name`,
`sales.customer_name`, `sales.customer_tax_id` y `purchases.supplier_name` guardan
**el valor que tenía el dato en el momento de la operación**: lo que se imprimió en el
recibo o en la orden de compra.

No son dependencias transitivas. Dentro de la tabla no se cumple
`product_id → product_name`, porque si el producto se renombra, las ventas anteriores
conservan el nombre viejo y las nuevas llevan el nuevo. Pasa lo mismo con el cliente: la
venta puede no tener NIT, o el cliente puede actualizar su nombre después. Son atributos
propios de la operación, no copias del maestro.

### 4.2 `product_id` junto a `lot_id`

En `inventory.stock_movements`, `sales.sale_lines` e `inventory.purchase_lines` se
cumple `lot_id → product_id`, porque un lote pertenece a un solo producto. Por eso
`product_id` es redundante y estas tres tablas no están en 3FN estricta.

Se mantiene por cuatro motivos:

- Un puesto puede enviar un movimiento de un lote que el servidor todavía no recibió.
  En ese caso `EventApplier` registra el movimiento igual ("lote desconocido en el
  servidor") y el producto solo se conoce por `product_id`.
- Los eventos del Outbox que envían los puestos llevan los dos identificadores, y el
  servidor los guarda tal como llegan (ADR-003).
- Los reportes de ventas, compras e inventario por producto se resuelven sin unir con
  `lots`.
- Las filas no se modifican después de escribirse. Un movimiento, una línea vendida o
  una línea recibida es un hecho histórico, así que no hay anomalía de actualización.

### 4.3 `inventory.lot_feed`

Repite datos de `lots` (`product_id`, `lot_number`, `expiration_date`) porque no es una
entidad: es una **bitácora de solo inserción** ordenada por `sequence`. Los puestos la
descargan para enterarse de los lotes nuevos o modificados (`/sync/pull-lots`). Cada fila
describe el estado del lote en un instante, igual que un evento.

### 4.4 Totales de documentos cerrados

| Tabla | Columna derivada | Se calcula como |
| --- | --- | --- |
| `sales.sales` | `total` | `subtotal − discount` |
| `sales.sales` | `change` | `cash_received − total` |
| `cash.sessions` | `expected_amount` | `opening_amount + sales_total − expenses_total` |
| `cash.sessions` | `difference` | `counted_amount − expected_amount` |
| `cash.arqueos` | `difference` | `counted_amount − expected_amount` |

Formalmente rompen 3FN: `{subtotal, discount} → total`. Se guardan porque:

- Son los importes de un **documento cerrado** que el cajero y la contadora firmaron:
  recibo, cierre o arqueo. Deben quedar tal como se emitieron, aunque después cambie la
  regla de cálculo, por ejemplo el máximo de descuento o los impuestos simulados.
- El dominio los calcula en un solo lugar (`Pharmacy.Domain`: `Sale`, `CashSession` y
  `CashArqueo`), y las pruebas unitarias verifican el cálculo (`SaleTests`, `CashSessionTests`).
- La fila no se edita después de cerrarse. Una anulación cambia `status` y
  `void_reason`, no los importes.

### 4.5 Relaciones entre schemas sin clave foránea

Las referencias entre schemas son lógicas y no tienen clave foránea física. Por ejemplo,
`sales.sale_lines.product_id` apunta a `inventory.products`. Esto no afecta a la forma
normal; viene de que cada servicio es dueño de su schema (ADR-005 y ADR-006). Se
explica en el [README](README.md).

## 5. Cómo llevarlo a 3FN estricta si se necesitara

1. Quitar `product_id` de `stock_movements`, `sale_lines` y `purchase_lines`, y obtenerlo
   uniendo con `inventory.lots`.
2. Calcular los totales de 4.4 en una vista (`sales.v_sales`, `cash.v_sessions`) en
   lugar de guardarlos.

No se hizo porque obligaría a cambiar el formato de los eventos de sincronización y a
recalcular documentos ya emitidos. Además, no corrige ninguna anomalía real, porque esas
filas no se actualizan.
