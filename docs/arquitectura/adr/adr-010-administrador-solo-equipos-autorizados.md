# ADR-010: El Administrador solo inicia sesión desde equipos autorizados, también con el panel web

| Campo | Detalle |
| --- | --- |
| Estado | Aceptado |
| Fecha | 16 de diciembre de 2026 |
| Documento | Posterior al Documento 3 v3; aplica RF-006 y RF-007 (SCRUM-127 · HU-03.2) |

## Contexto

El Identity Service solo acepta el inicio de sesión de los cajeros desde equipos registrados en
`identity.devices` (RF-006) y el del Administrador desde equipos marcados con `allows_administrator`
(RF-007). El panel web (ADR-009) inicia sesión como el equipo `WEB-ADMIN`, que no está registrado. Con la
llegada del panel se planteó si el Administrador debía poder entrar también desde el navegador.

## Alternativas evaluadas

- **A1.** Registrar `WEB-ADMIN` como equipo autorizado para el Administrador. Es un cambio de datos, pero
  la regla de los cajeros solo exige que el equipo esté activo: cualquier cajero podría entrar desde la
  web en cualquier lugar y registrar su asistencia del día (RF-008) sin estar en la caja.
- **A2.** A1 más un cambio en el Identity Service para rechazar siempre a los cajeros en el equipo web.
  Cierra la puerta de los cajeros, pero el Administrador quedaría disponible desde cualquier computadora
  con solo usuario y contraseña.
- **A3.** Mantener la regla: el Administrador y los cajeros solo entran desde su puesto autorizado. El
  panel web es para la Gerencia General, la Contadora y el Gerente de Operaciones.

## Decisión

Se adopta la alternativa A3. `WEB-ADMIN` no se registra en `identity.devices` y el Identity Service no
cambia. El panel web no ofrece páginas al Administrador y, si intenta entrar, le indica que trabaja desde
su puesto autorizado en la aplicación de escritorio.

## Consecuencias positivas

- Una contraseña filtrada del Administrador (alta de usuarios, cambio de roles, parámetros, respaldos)
  no sirve desde una computadora cualquiera.
- La asistencia de los cajeros solo se registra en la caja.
- Cada intento rechazado queda en la auditoría como «Acceso rechazado».

## Trade-offs y riesgos

- La administración de usuarios y equipos solo se hace desde el puesto autorizado del Administrador.
- Si en el futuro se necesitara administrar desde la web, convendría un segundo factor de autenticación
  antes de reabrir esta decisión con un ADR nuevo.
