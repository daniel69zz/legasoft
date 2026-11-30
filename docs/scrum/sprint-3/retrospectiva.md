# Retrospectiva — Sprint 3

**Facilita:** Oziel Rodman Ramos Torrez (Scrum Master) · **Duración:** 45 min
**Formato:** ¿Qué salió bien? / ¿Qué se puede mejorar? / Acciones

> Los datos de abajo salen de Jira, GitHub y la revisión del sprint. Completar en la
> reunión con los aportes de los tres integrantes y marcar la conformidad.

## Datos del sprint

| Dato | Valor |
| --- | --- |
| Compromiso | 30 SP, terminado |
| Adicionales | 44 SP de 44, terminadas |
| Historias cubiertas cerradas | 7 |
| Pendientes fuera del código | 2 (SCRUM-14 en Cloudflare, SCRUM-38 con un cajero real) |
| Pruebas automatizadas | 87 unitarias, 57 de integración, 17 de interfaz |

## Seguimiento de las acciones del Sprint 2

| Acción | ¿Se cumplió? |
| --- | --- |
| Revisar cada escenario contra la pantalla real | _a completar_ |
| Probar contra producción las historias del servidor | En parte: SCRUM-41 se verificó en el VPS (respaldos del 27 al 29/11); SCRUM-35 y 36 se probaron con el backend en Docker local |
| Integrar cada historia apenas pasa la revisión | No: el código del sprint entró en un solo PR (#53), aunque con un commit por historia |
| Cada integrante abre los PR de sus historias | No: los PR se abrieron desde una sola cuenta |

## ¿Qué salió bien?

Puntos sugeridos a partir de los datos:

- Se terminaron el compromiso y todas las adicionales, incluida HU-29 (*Could Have*).
- El stock compartido entre puestos, la parte más riesgosa, se probó con dos
  Desktop reales, con y sin conexión.
- Los respaldos diarios funcionan en el VPS y la recuperación se probó de punta a punta.
- La prueba de carga cumplió el RNF con holgura (20 usuarios, 100 % bajo 2 s).

Aportes del equipo:

-

## ¿Qué se puede mejorar?

Puntos sugeridos a partir de los datos:

- La integración volvió a concentrarse al final (PR #53), así que el tablero y el
  burndown no reflejan el avance día a día.
- Las dailies no dejaron registro escrito; queda como evidencia solo el tablero de Jira.
- El disco del VPS llegó al 93 % por la caché de compilación de Docker; se liberó a mano.
- Dos historias quedaron en *Finalizado* con una parte pendiente fuera del código.

Aportes del equipo:

-

## Acciones para el Sprint 4

| Acción | Responsable | Cómo se verifica |
| --- | --- | --- |
| Registrar cada daily en `dailies.md` del sprint (avance, próximo paso, impedimentos) | Oziel | Una fila por día hábil |
| Un PR por historia, fusionado apenas pasa la revisión, desde la cuenta de quien la hizo | Equipo | Autor y fecha de los PR |
| Una historia con trabajo pendiente fuera del código no pasa a *Finalizado* | Oziel | Estado de SCRUM-14 y SCRUM-38 en Jira |
| Limpieza semanal de la caché de Docker en el VPS | Luis | Uso de disco por debajo del 70 % |

## Conformidad

| Integrante | Conformidad |
| --- | --- |
| Oziel Rodman Ramos Torrez | ☐ |
| Luis Daniel Rojas Cáceres | ☐ |
| Pedro Andrez Condorena Apaza | ☐ |
