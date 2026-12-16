# Legasoft · Notas de la versión 3.2

| Campo | Detalle |
| --- | --- |
| Versión | v3.2 |
| Fecha | diciembre de 2026 |
| Anterior | v3.1 (30 de noviembre de 2026) |
| Cambios incluidos | PR #61 a #72 y la rama `docs/cierre-v3.2` |
| En producción | https://farmacia.bell7738.com (API) y https://panel.bell7738.com (panel web) |

## Novedades

### Panel web de administración y KPIs

- Sitio web para la Gerencia General, la Contadora y el Gerente de Operaciones, en
  https://panel.bell7738.com.
- Muestra resumen, cierres de caja, inventario, reportes, facturas, sucursales, asistencia y
  auditoría. Solo consulta.
- Corre en un contenedor propio (nginx sin privilegios), separado del API Gateway y de la aplicación
  de escritorio. Solo reenvía `/auth/login` y `/api/*` ([ADR-009](../arquitectura/adr/adr-009-panel-web-contenedor-propio.md)).
- El Administrador y los cajeros siguen entrando solo desde su puesto autorizado
  ([ADR-010](../arquitectura/adr/adr-010-administrador-solo-equipos-autorizados.md), RF-006, RF-007).

### Aplicación de escritorio

- **Mensajes flotantes** de confirmación con el dato clave (venta, caja, egresos, descargas). Los
  avisos importantes quedan hasta cerrarlos.
- **Menú compacto** (Ctrl+B).
- **Cobro rápido** en el punto de venta: Exacto y Bs 10, 20, 50, 100 y 200.
- Logo de la farmacia en el inicio de sesión, la barra lateral, la ventana y los instaladores.
- La pantalla de inicio ya no muestra los usuarios de demostración fuera de un servidor local.
- Instaladores por puesto: `.zip` con `.exe` para Windows y `.dmg` para macOS, sin instalar .NET.

### Facturas y caja

- Cálculo simulado de IVA (13 %) e IT (3 %) en la factura (RF-101).
- Listado de facturas emitidas y abrir el PDF para imprimir (RF-065 a RF-067).
- Los turnos entregados al cajero entrante ya aparecen en el listado de cierres.
- La asistencia del cajero usa el día de La Paz y queda una sola fila por día (RF-008).

### Servidor

- Un 502, 503 o 504 del proxy cuenta como sin conexión en el puesto, que sigue vendiendo.
- Logs diarios de cada servicio en `/var/log/farmacia` del servidor (14 días).

### Calidad y CI

- 199 pruebas xUnit: 97 unitarias, 64 de integración y 38 de interfaz.
- Pruebas nuevas de stock mínimo (RF-017) y ubicación física (RF-109) del producto. Con ellas, los
  109 requisitos del SRS (101 RF y 8 RNF) quedan trazados a su implementación.
- La CI construye las imágenes Docker y prueba el panel web de punta a punta: inicio de sesión
  por rol, rutas reenviadas, permisos y descargas. El despliegue espera a que pase.
- Prueba de carga de solo lectura contra producción: 555 operaciones sin errores, todas en 2 s o
  menos (RNF-001).

### Documentación

- Manual de usuario por rol, con capturas nuevas y su PDF.
- C4 de contenedores y arquitectura detallada con el panel web.
- ADR-009 y ADR-010.
- Análisis de 3FN y Clean Architecture.
- UML ampliado y BPMN.

## Cómo actualizar

- **Servidor:** se despliega solo al fusionar en `main`, con la CI en verde. Durante unos 2
  minutos los puestos trabajan sin conexión.
- **Panel web:** necesita, una sola vez, el sitio de nginx del servidor
  (`deploy/vps/nginx-sitio.conf.template`) con su certificado.
- **Puestos:** instale el paquete nuevo de cada puesto. La base local y el Outbox se conservan.

## Pendientes conocidos

- El `.exe` y el `.dmg` no están firmados: Windows y macOS muestran un aviso al abrirlos.
- Los PDF que genera el sistema (recibos, reportes, facturas) todavía no llevan el logo.
- El constructor de `Product` no recorta los espacios de la ubicación; `UpdateDetails` sí.
