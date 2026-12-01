# Dailies — Sprint 2

**Hora:** 15 min al inicio de la jornada (19:30, por videollamada) · **Facilita:** Oziel Rodman Ramos Torrez (Scrum Master)
**Formato:** cada integrante responde qué terminó desde la última daily, qué hará hasta la próxima y qué le impide avanzar.

| Fecha | Asistentes | Avance (qué se terminó) | Próximo paso | Impedimentos y acuerdos |
| --- | --- | --- | --- | --- |
| lun 02/11 | Oziel, Luis, Pedro | Sprint Planning: objetivo y compromiso de 16 SP. Se incorporan SCRUM-121 a 131 (24 SP). | Luis: TLS en el VPS (SCRUM-103). Pedro: API de ajustes (SCRUM-116). Oziel: auditoría con filtros (SCRUM-128). | Se acuerda que lo que entre a mitad de sprint se registra en la sección 9 del planning. |
| mar 03/11 | Oziel, Luis, Pedro | Luis: certificado y HTTPS en el VPS. Pedro: movimientos manuales con motivo. Oziel: filtros de auditoría por fecha y usuario. | Luis: entidad Supplier y API de proveedores (SCRUM-106). Pedro: pantalla de ajustes y retiro de vencidos (SCRUM-121). Oziel: exportación a Excel (SCRUM-129). | Falta definir con el Gerente de Operaciones si la recepción puede ser parcial. Oziel lo consulta. |
| mié 04/11 | Oziel, Luis, Pedro | Luis: API y pantalla de proveedores. Pedro: retiro de lotes vencidos o dañados. Oziel: hojas de ventas y egresos del Excel. | Luis: dominio de compras (SCRUM-110). Pedro: stock por lote (SCRUM-122). Oziel: parámetros operativos (SCRUM-130). | El cliente confirma: una sola recepción por compra, con cantidades dañadas registradas aparte. |
| jue 05/11 | Oziel, Luis, Pedro | Luis: dominio de compras con recepción y diferencias. Pedro: consulta de stock por lote. Oziel: días de alerta de vencimiento configurables. | Luis: API de compras y recepción (SCRUM-111). Pedro: comparación de precios (SCRUM-125). | SCRUM-110 está en el camino crítico; si se atrasa dos días se corta la bajada de lotes (SCRUM-112). |
| vie 06/11 | Luis, Pedro | Luis: API de compras y recepción con lote y vencimiento. Pedro: comparación de precios por producto. | Luis: bajada de lotes a los puestos (SCRUM-112). Pedro: entrega de caja entre cajeros (SCRUM-126). | Oziel no asiste (examen); envía su avance por el grupo: medición de cobertura en la CI (SCRUM-131) en curso. |
| lun 09/11 | Oziel, Luis, Pedro | Luis: bajada de lotes y corrección de los lotes existentes del puesto. Pedro: entrega de caja con confirmación del entrante. Oziel: cobertura con umbral del 70 % en la CI. | Luis: precios por proveedor (SCRUM-124). Pedro: pantallas de compra y recepción (SCRUM-113, 114). | Los lotes creados en la nube no aparecían en los puestos que ya tenían stock; resuelto en SCRUM-112. |
| mar 10/11 | Oziel, Luis, Pedro | Luis: precios por proveedor con historial. Pedro: pantalla de compra. Oziel: trazabilidad y modelo entidad-relación (SCRUM-120). | Luis: administrador en equipos autorizados (SCRUM-127). Pedro: pantalla de recepción con diferencias. | Ninguno. |
| mié 11/11 | Oziel, Luis, Pedro | Luis: administrador solo en equipos autorizados. Pedro: pantalla de recepción. | Luis: historial de movimientos con filtros (SCRUM-123). Pedro: pruebas de interfaz del sprint. Oziel: guion de la demo. | La prueba de interfaz en línea falla si la base no tiene datos recién sembrados. Se usa una base nueva por corrida. |
| jue 12/11 | Oziel, Luis, Pedro | Luis: historial de movimientos con filtros. Pedro: prueba de aceptación en la interfaz. Oziel: guion de la demo. | Todos: revisar cada historia escenario por escenario e integrar en main. | Cloudflare acepta TLS 1.1 en el borde aunque el VPS exige 1.2. Pasa al Sprint 3 (SCRUM-14). |
| vie 13/11 | Oziel, Luis, Pedro | Se integran las 15 historias (PR #24 a #48). Sprint Review: 40 SP terminados. | Retrospectiva y Sprint Planning del Sprint 3. | Hallazgos de la revisión (productos del historial del proveedor y solapamiento de la tarjeta de precios) quedan para el Sprint 3. |

## Evidencia que acompaña a este registro

- Tablero del Sprint 2 en Jira (proyecto `SCRUM`): historial de cada historia y burndown.
- Pull requests de GitHub, con la clave de Jira en el título y la rama.
- Cambios de alcance acordados en la daily: sección de cambios posteriores de [`sprint-planning.md`](sprint-planning.md).
