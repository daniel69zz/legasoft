# Dailies — Sprint 2

**Hora:** 15 min al inicio de la jornada (19:30, por videollamada) · **Facilita:** Oziel Rodman Ramos Torrez (Scrum Master)
**Formato:** cada integrante responde qué terminó desde la última daily, qué hará hasta la próxima y qué le impide avanzar.

| Fecha | Asistentes | Avance (qué se terminó) | Próximo paso | Impedimentos y acuerdos |
| --- | --- | --- | --- | --- |
| vie 13/11 | Oziel, Luis, Pedro | Sprint Planning: objetivo y compromiso de 16 SP. Se incorporan SCRUM-121 a 131 (24 SP). | Luis: TLS en el VPS (SCRUM-103). Pedro: API de ajustes (SCRUM-116). Oziel: auditoría con filtros (SCRUM-128). | Se acuerda que lo que entre a mitad de sprint se registra en la sección 9 del planning. |
| lun 16/11 | Oziel, Luis, Pedro | Luis: certificado y HTTPS en el VPS. Pedro: entidad de movimientos manuales con motivo. Oziel: filtros de auditoría por fecha y usuario. | Luis: Desktop con https:// (SCRUM-104). Pedro: pantalla de ajustes. Oziel: exportación a Excel (SCRUM-129). | Falta definir con el Gerente de Operaciones si la recepción puede ser parcial. Oziel lo consulta. |
| mar 17/11 | Oziel, Luis, Pedro | Luis: Desktop valida el certificado del Gateway. Pedro: API de ajustes con pruebas. Oziel: hoja de ventas del Excel. | Luis: entidad Supplier y API de proveedores (SCRUM-106). Pedro: retiro de vencidos (SCRUM-121). | El cliente confirma: una sola recepción por compra, con cantidades dañadas registradas aparte. |
| mié 18/11 | Oziel, Luis, Pedro | Luis: API de proveedores. Pedro: retiro de lotes vencidos o dañados. Oziel: hojas de egresos y cierres del Excel. | Luis: pantalla de proveedores (SCRUM-107). Pedro: stock por lote (SCRUM-122). Oziel: parámetros operativos (SCRUM-130). | Ninguno. |
| jue 19/11 | Oziel, Luis, Pedro | Luis: pantalla de proveedores. Pedro: consulta de stock por lote. Oziel: días de alerta de vencimiento configurables. | Luis: dominio de compras (SCRUM-110). Pedro: comparación de precios (SCRUM-125). | SCRUM-110 está en el camino crítico; si se atrasa dos días se corta la bajada de lotes (SCRUM-112). |
| vie 20/11 | Luis, Pedro | Luis: dominio de compras con recepción y diferencias. Pedro: comparación de precios por producto. | Luis: API de compras y recepción (SCRUM-111). Pedro: entrega de caja entre cajeros (SCRUM-126). | Oziel no asiste (examen); envía su avance por el grupo: medición de cobertura en la CI (SCRUM-131) en curso. |
| lun 23/11 | Oziel, Luis, Pedro | Luis: API de compras y recepción con lote y vencimiento. Pedro: entrega de caja con confirmación del entrante. Oziel: cobertura con umbral del 70 % en la CI. | Luis: bajada de lotes a los puestos (SCRUM-112). Pedro: pantallas de compra y recepción (SCRUM-113, 114). | Los lotes creados en la nube no aparecen en los puestos que ya tenían stock. Luis lo revisa en SCRUM-112. |
| mar 24/11 | Oziel, Luis, Pedro | Luis: bajada de lotes y corrección de los lotes existentes del puesto. Pedro: pantalla de compra. Oziel: historial de precios por proveedor revisado con el cliente. | Luis: precios por proveedor (SCRUM-124) y administrador en equipos autorizados (SCRUM-127). Pedro: pantalla de recepción. | Ninguno. |
| mié 25/11 | Oziel, Luis, Pedro | Luis: precios por proveedor con historial. Pedro: pantalla de recepción con diferencias. Oziel: trazabilidad y modelo entidad-relación (SCRUM-120). | Luis: historial de movimientos con filtros (SCRUM-123). Pedro: pruebas de interfaz del sprint. Oziel: preparar la demo. | La prueba de interfaz en línea falla si la base no tiene datos recién sembrados. Se usa una base nueva por corrida. |
| jue 26/11 | Oziel, Luis, Pedro | Luis: historial de movimientos y administrador solo en equipos autorizados. Pedro: prueba de aceptación en la interfaz. Oziel: guion de la demo. | Todos: revisar cada historia escenario por escenario antes de la Review. | Cloudflare acepta TLS 1.1 en el borde aunque el VPS exige 1.2. Pasa al Sprint 3 (SCRUM-14). |
| vie 27/11 | Oziel, Luis, Pedro | Sprint Review: 40 SP terminados. Se corrigen los productos del historial del proveedor (PR #51) y el solapamiento de la tarjeta de precios (PR #49). | Retrospectiva y Sprint Planning del Sprint 3. | Sprint cerrado en Jira. |

## Evidencia que acompaña a este registro

- Tablero del Sprint 2 en Jira (proyecto `SCRUM`): historial de cada historia y burndown.
- Pull requests de GitHub, con la clave de Jira en el título y la rama.
- Cambios de alcance acordados en la daily: sección 9 de [`sprint-planning.md`](sprint-planning.md).
