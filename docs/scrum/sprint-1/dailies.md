# Dailies — Sprint 1

**Hora:** 15 min al inicio de la jornada (19:30, por videollamada) · **Facilita:** Oziel Rodman Ramos Torrez (Scrum Master)
**Formato:** cada integrante responde qué terminó desde la última daily, qué hará hasta la próxima y qué le impide avanzar.

| Fecha | Asistentes | Avance (qué se terminó) | Próximo paso | Impedimentos y acuerdos |
| --- | --- | --- | --- | --- |
| vie 02/10 | Oziel, Luis, Pedro | Sprint Planning: objetivo y compromiso de 18 SP. | Luis: solución .NET y docker-compose (SCRUM-70). Pedro: API Gateway (SCRUM-71). Oziel: integración GitHub–Jira (SCRUM-3). | Se acuerda la convención de ramas `feature/SCRUM-n` y commits `tipo(SCRUM-n)`. |
| lun 05/10 | Oziel, Luis, Pedro | Luis: solución .NET 8 con PostgreSQL por schemas. Pedro: rutas del Gateway YARP. Oziel: matriz de permisos de los 7 roles (SCRUM-44). | Luis: POST /auth/login con JWT (SCRUM-42). Pedro: pipeline de GitHub Actions (SCRUM-72). | GitHub for Jira pide permisos de administrador de la organización; Oziel los solicita. |
| mar 06/10 | Oziel, Luis, Pedro | Luis: login con JWT y contraseñas con hash. Pedro: pipeline que compila y ejecuta las pruebas en cada PR. Oziel: semilla de los 7 roles. | Pedro: shell de Avalonia y pantalla de inicio de sesión (SCRUM-43). Oziel: pruebas de CP-RF-001 (SCRUM-4). | Ninguno. |
| mié 07/10 | Oziel, Luis, Pedro | Pedro: pantalla de inicio de sesión conectada a la API. Oziel: pruebas del login. | Luis: API de usuarios (SCRUM-45). Pedro: pantalla de usuarios (SCRUM-46). | Sigue sin acceso de administrador para GitHub for Jira. |
| jue 08/10 | Oziel, Luis, Pedro | Luis: alta y modificación de usuarios con auditoría. Pedro: listado de usuarios. | Luis: activar y desactivar usuarios. Pedro: menú según el rol. Oziel: pruebas de CP-RF-002 a 005 (SCRUM-47). | Ninguno. |
| vie 09/10 | Luis, Pedro | Luis: activar y desactivar usuarios. Pedro: menú que muestra solo las funciones del rol. | Luis: API de catálogo (SCRUM-48). Pedro: pantalla de catálogo (SCRUM-49). | Oziel no asiste; avisa que la integración con Jira no se podrá configurar este sprint. |
| lun 12/10 | Oziel, Luis, Pedro | Luis: registrar y modificar medicamentos con código único. Oziel: pruebas de usuarios con trazabilidad. | Pedro: buscador y formulario del catálogo. Oziel: pruebas del catálogo (SCRUM-50). | SCRUM-3 sale del sprint por falta de permisos (18 → 16 SP). |
| mar 13/10 | Oziel, Luis, Pedro | Luis: búsqueda por nombre, código y principio activo. Pedro: formulario del catálogo. | Luis: migraciones EF Core y modelo entidad-relación (SCRUM-73). Oziel: Swagger y Postman (SCRUM-74). | Se borraron por error SCRUM-1 y sus subtareas; se recrean como SCRUM-69 a 75. |
| mié 14/10 | Oziel, Luis, Pedro | Luis: migraciones iniciales de los tres servicios. Oziel: Swagger UI en el Gateway y colección de Postman. | Oziel: [Trait] JiraIssue y Requirement en todas las pruebas (SCRUM-75). Pedro: activar y desactivar desde la pantalla. | Ninguno. |
| jue 15/10 | Oziel, Luis, Pedro | Oziel: todas las pruebas etiquetadas con su historia y requisito. Pedro: catálogo completo en la pantalla. | Todos: integrar en develop y preparar la demo con el plan de contingencia. | El trabajo quedó en un solo PR grande (#14); se anota para la retrospectiva. |
| vie 16/10 | Oziel, Luis, Pedro | Sprint Review: 16 SP terminados y 48 SP del prototipo incorporados (SCRUM-57 a 68). | Retrospectiva y despliegue en el VPS. | — |

## Evidencia que acompaña a este registro

- Tablero del Sprint 1 en Jira (proyecto `SCRUM`): historial de cada historia y burndown.
- Pull requests de GitHub, con la clave de Jira en el título y la rama.
- Cambios de alcance: sección de cambios posteriores de [`sprint-planning.md`](sprint-planning.md).
