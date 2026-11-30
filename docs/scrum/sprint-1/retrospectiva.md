# Retrospectiva — Sprint 1

**Facilita:** Oziel Rodman Ramos Torrez (Scrum Master) · **Duración:** 45 min
**Formato:** ¿Qué salió bien? / ¿Qué se puede mejorar? / Acciones

> Los puntos salen de los datos del sprint (Jira, GitHub y la Sprint Review). Cada
> integrante marca su conformidad al final.

## Datos del sprint

| Dato | Valor |
| --- | --- |
| Compromiso | 16 SP, terminado |
| Incorporado al cierre | 48 SP ya implementados en el prototipo (SCRUM-57 a 68) |
| Retirado | SCRUM-3, integración GitHub–Jira (2 SP) |
| Pruebas automatizadas | 62 (40 unitarias, 21 de integración y 1 de interfaz) |

## ¿Qué salió bien?

- Se terminó el compromiso de 16 SP y el incremento quedó desplegado en el VPS con
  CI/CD en GitHub Actions.
- El prototipo ya cubría historias de los sprints siguientes (venta, caja, inventario,
  sincronización), lo que adelantó 48 SP.
- Cada prueba lleva la clave de Jira y el requisito, así que la Review se pudo mostrar
  historia por historia.
- La arquitectura local-first (SQLite en el puesto, Outbox y Sync Service) funcionó
  desde el primer sprint.

## ¿Qué se puede mejorar?

- Los commits del prototipo se hicieron desde una sola cuenta.
- El trabajo se integró al final del sprint en un solo PR grande (#14), así que el
  burndown no bajó de forma gradual.
- SCRUM-1 y sus subtareas se borraron por error en Jira y hubo que recrearlas como
  SCRUM-69 a 75.
- La integración GitHub for Jira (SCRUM-3) no se configuró y salió del sprint.

## Acciones para el Sprint 2

| Acción | Responsable | Cómo se verifica |
| --- | --- | --- |
| Cada integrante trabaja sus tickets en su propia rama `feature/SCRUM-n-…` y abre su propio PR | Equipo | Autor de los PR en GitHub |
| Un PR por historia, fusionado apenas pasa la revisión | Equipo | Fechas de fusión de los PR |
| Lo que entra a mitad del sprint se acuerda en la daily y se registra en el planning | Oziel | Sección 9 del planning del Sprint 2 |
| Revisar antes de borrar en Jira; las claves ya usadas en commits no se eliminan | Oziel | Sin claves recreadas en el Sprint 2 |

## Conformidad

| Integrante | Conformidad |
| --- | --- |
| Oziel Rodman Ramos Torrez | ☐ |
| Luis Daniel Rojas Cáceres | ☐ |
| Pedro Andrez Condorena Apaza | ☐ |
