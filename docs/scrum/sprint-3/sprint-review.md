# Sprint Review — Sprint 3

**Sprint:** 16 al 27 de noviembre de 2026 · **Revisión:** 27/11/2026
**Objetivo:** que la farmacia pueda operar con más de una caja y sin miedo a perder datos: el stock coincide entre los puestos, la información se respalda y se puede recuperar, la contadora obtiene sus reportes del período y del cierre diario, y se cierran los huecos de seguridad y auditoría que quedaron de los sprints anteriores.

**Resultado:** objetivo cumplido. Las 28 historias del sprint están en *Finalizado*:
7 cubiertas por sprints anteriores, las 10 comprometidas (30 SP) y las 11 adicionales
(44 SP). Dos de ellas tienen una parte que depende de acciones fuera del código
(ver [Pendientes](#pendientes)).

## Incremento

### Historias ya cubiertas (0 SP)

Verificadas con las pruebas existentes y cerradas: SCRUM-12 (HU-04), SCRUM-16
(HU-06), SCRUM-17 (HU-07), SCRUM-20 (HU-10), SCRUM-21 (HU-11), SCRUM-23 (HU-13) y
SCRUM-26 (HU-16).

### Compromiso del planning (30 SP)

| Clave | Historia | Responsable | SP | Evidencia |
| --- | --- | --- | --- | --- |
| SCRUM-35 | HU-22 Stock compartido entre puestos | Luis | 5 | `Sprint3ApiTests`, `SyncApiTests` · prueba con dos Desktop reales (repetida en producción el 30/11): 168 → venta de 15 en PUESTO-01 → 153 en ambos → venta de 5 sin conexión en PUESTO-02 → 148 en ambos al volver |
| SCRUM-36 | HU-23 Respaldo y recuperación | Luis | 5 | `Sprint3ApiTests` · respaldo y recuperación probados sobre PostgreSQL; otros roles reciben 403 |
| SCRUM-13 | HU-20 Bitácora inalterable | Luis | 2 | Trigger en `audit.entries` que rechaza `UPDATE` y `DELETE` |
| SCRUM-14 | HU-T02 TLS y bloqueo | Luis | 1 | Bloqueo tras 5 intentos (`IdentityApiTests`) · TLS mínimo 1.2 en Cloudflare: ver pendientes |
| SCRUM-31 | HU-18 Reportes y cierre diario | Pedro | 8 | Reportes por rango, cierre diario consolidado, Excel y PDF; rango inválido rechazado |
| SCRUM-25 | HU-15 Arqueo durante el turno | Pedro | 2 | `CashSessionTests` (RF-056) |
| SCRUM-22 | HU-12 Faltante en el cobro | Pedro | 1 | `SaleTests` · el punto de venta muestra «faltan Bs X» |
| SCRUM-41 | HU-T06 Respaldo diario | Oziel | 3 | `pg_dump` diario en el VPS con retención; primer respaldo programado el 27/11; los del 27, 28 y 29/11 se verificaron el 30/11 |
| SCRUM-39 | HU-T04 Continuidad sin conexión | Oziel | 2 | `ContinuityTests` · venta, caja e inventario sin conexión y sincronización al volver |
| SCRUM-11 | HU-03 Intento desde equipo no autorizado | Oziel | 1 | `AdministratorDeviceTests`, `IdentityApiTests` · el intento del cajero queda en auditoría |

### Adicionales (44 SP)

| Clave | Historia | Responsable | SP |
| --- | --- | --- | --- |
| SCRUM-32 | HU-19 Comparativo por semana y por mes | Oziel | 2 |
| SCRUM-33 | HU-28 Datos de la empresa y la sucursal en los recibos | Oziel | 3 |
| SCRUM-24 | HU-14 Recibo en PDF y descarga por período | Pedro | 5 |
| SCRUM-29 | HU-25 Receta completa (médico, paciente, fecha, 30 días) | Pedro | 3 |
| SCRUM-30 | HU-27 Descuentos con permiso y tope configurable | Pedro | 3 |
| SCRUM-28 | HU-24 Clientes e historial de compras | Pedro | 5 |
| SCRUM-27 | HU-17 Factura simulada | Luis | 8 |
| SCRUM-37 | HU-T01 Rendimiento: 20 usuarios, 100 % bajo 2 s; reporte de 12 meses en 0,11 s | Luis | 3 |
| SCRUM-38 | HU-T03 Usabilidad del flujo de venta | Pedro | 2 |
| SCRUM-40 | HU-T05 Complejidad ciclomática en la CI | Oziel | 2 |
| SCRUM-34 | HU-29 Múltiples sucursales | Luis | 8 |

El código del sprint se integró en el PR #53 (un commit por historia), con las
correcciones de interfaz de los PR #49, #50, #51 y #54. Después de la revisión se
agregaron los scripts DDL de la base y las pruebas con Moq (PR #56).

**Pruebas automatizadas:** 87 unitarias (8 con dependencias simuladas con Moq), 57
de integración y 17 de interfaz, todas en verde en GitHub Actions. Cada una lleva
`[Trait("JiraIssue")]`, así que `dotnet test --filter "JiraIssue=SCRUM-35"` ejecuta
solo las de esa historia.

## Métricas

| Métrica | Valor |
| --- | --- |
| Capacidad | 30 SP |
| Compromiso del planning | 30 SP (100 %) |
| Adicionales terminadas | 44 SP de 44 |
| Finalizado en Jira | **74 SP** (más 7 historias cubiertas, 0 SP) |
| Velocidad (compromiso cumplido) | 30 SP |
| Burndown | Informe *Burndown Chart* del Sprint 3 en Jira |

## Demo

Seguir la guía de demostración del Sprint 3 (una página por historia, con los
pasos, los endpoints y el resultado esperado). Orden sugerido: dos puestos con el
mismo stock (SCRUM-35), corte de conexión (SCRUM-39), venta con receta, descuento y
factura (SCRUM-29, 30, 27), arqueo y cierre (SCRUM-25), reportes y exportación
(SCRUM-31), respaldo y recuperación (SCRUM-36, 41), bitácora inalterable (SCRUM-13).

## Pendientes

| Historia | Pendiente | Responsable |
| --- | --- | --- |
| SCRUM-14 | Fijar *Minimum TLS Version 1.2* en Cloudflare y repetir CP-RNF-003 con evidencia | Luis |
| SCRUM-38 | Prueba de usabilidad con un cajero real (venta estándar en ≤ 3 min) y registro de fricciones | Pedro |

## Retroalimentación del cliente

| Comentario | Acción en el Product Backlog |
| --- | --- |
| _a registrar con el cliente_ | |
