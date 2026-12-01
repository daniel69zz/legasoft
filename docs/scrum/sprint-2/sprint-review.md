# Sprint Review — Sprint 2

**Sprint:** 2 al 13 de noviembre de 2026 · **Revisión:** 13/11/2026
**Objetivo:** que la farmacia se abastezca dentro del sistema: el administrador registra proveedores, el gerente de operaciones registra compras y su recepción con lote y vencimiento, y el inventario sube solo con lo que llegó en buen estado; las correcciones manuales quedan registradas con su motivo y las comunicaciones con la nube van cifradas.

**Resultado:** objetivo cumplido. Las 15 historias del sprint (40 SP) quedaron en *Finalizado*.

## Incremento

### Compromiso del planning (16 SP)

| Clave | Historia | Responsable | SP | Evidencia |
| --- | --- | --- | --- | --- |
| SCRUM-100 | HU-T02.2 TLS 1.2 o superior entre los puestos y la nube | Luis | 2 | PR #26 y #44 · Gateway detrás del nginx del VPS con certificado |
| SCRUM-18 | HU-08 Gestión de proveedores | Luis | 3 | PR #28 y #51 · `PurchaseTests`, `PurchasingApiTests` |
| SCRUM-19 | HU-09 Registro de compras y recepción de productos | Luis | 8 | PR #29 y #45 · `PurchaseTests`, `PurchasingApiTests`, `LotSyncTests` |
| SCRUM-101 | HU-06.3 Entradas, salidas y ajustes manuales con motivo | Pedro | 3 | PR #27 · `AdjustStockHandlerTests` |

### Historias incorporadas después del planning (24 SP)

| Clave | Historia | Responsable | SP | Evidencia |
| --- | --- | --- | --- | --- |
| SCRUM-121 | HU-07.2 Retiro de vencidos o dañados | Pedro | 2 | PR #30 |
| SCRUM-122 | HU-07.3 Stock disponible por lote | Pedro | 1 | PR #32 |
| SCRUM-123 | HU-06.4 Historial de movimientos con filtros | Luis | 2 | PR #33 |
| SCRUM-124 | HU-10.1 Precio de compra por proveedor e historial | Luis | 3 | PR #34 |
| SCRUM-125 | HU-10.2 Comparación de precios de proveedores | Pedro | 2 | PR #35 |
| SCRUM-126 | HU-16.2 Entrega de caja entre cajeros | Pedro | 3 | PR #37 |
| SCRUM-127 | HU-03.2 Administrador solo en equipos autorizados | Luis | 2 | PR #38 |
| SCRUM-128 | HU-20.1 Auditoría con filtros | Oziel | 2 | PR #36 |
| SCRUM-129 | HU-18.1 Exportación a Excel | Oziel | 3 | PR #39 |
| SCRUM-130 | HU-28.1 Parámetros operativos configurables | Oziel | 2 | PR #31 |
| SCRUM-131 | HU-T05.1 Cobertura en la CI con umbral del 70 % | Oziel | 2 | PR #40 · paso de cobertura en GitHub Actions |

Además: prueba de aceptación en la interfaz (PR #41), documentación del prototipo
(PR #42), trazabilidad y modelo entidad-relación (PR #43), anotaciones SCRUM en el
código, Swagger y colección de Postman (PR #48) y guía para Windows (PR #47).

Cada prueba lleva `[Trait("JiraIssue")]` y `[Trait("Requirement")]`, así que cada
historia se verifica por separado con `dotnet test --filter "JiraIssue=SCRUM-19"`.

## Métricas

| Métrica | Valor |
| --- | --- |
| Capacidad | 20 SP · 96 h |
| Compromiso del planning | 16 SP (80 %) |
| Incorporado después del planning | 24 SP (SCRUM-121 a 131) |
| Finalizado en Jira | **40 SP** (15 historias) |
| Velocidad (compromiso cumplido) | 16 SP |
| Burndown | Informe *Burndown Chart* del Sprint 2 en Jira |

## Demo

Con el backend en `https://farmacia.bell7738.com` y la guía de demostración del
sprint: alta de proveedor, compra con dos productos, recepción parcial con lote y
vencimiento, stock por lote en el puesto, ajuste manual con motivo, retiro de un
lote vencido, comparación de precios y exportación a Excel.

## Hallazgos de la revisión

| Hallazgo | Acción |
| --- | --- |
| SCRUM-18 mostraba en el historial del proveedor la *cantidad* de productos de cada compra, no los productos | Corregido al inicio del Sprint 3 (PR #51); se agregó la revisión escenario por escenario contra la pantalla a la DoD del Sprint 3 |
| SCRUM-100 pasaba contra el VPS pero Cloudflare aceptaba TLS 1.1 en el borde | Pasó al Sprint 3 dentro de SCRUM-14 (*Minimum TLS Version 1.2* en Cloudflare) |
| La prueba de interfaz en línea dependía de datos recién sembrados | Cada corrida en línea usa datos propios (DoD del Sprint 3) |
| La tarjeta de precios de Compras se solapaba en ventanas angostas | Corregido en el Sprint 3 (PR #49) |

## Retroalimentación del cliente

| Comentario | Acción en el Product Backlog |
| --- | --- |
| _a registrar con el cliente_ | |

## Pendiente para el Sprint 3

Las historias originales del SRS que estas divisiones avanzaron (HU-06, HU-07,
HU-10, HU-16) se revisan contra el código en el planning del Sprint 3. Siguen fuera:
recetas como entidad, descuentos, factura simulada, clientes, reportes del período y
cierre diario, respaldo y recuperación, y stock compartido entre puestos.
