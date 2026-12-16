# ADR-009: Panel web de administración y KPIs en un contenedor propio

| Campo | Detalle |
| --- | --- |
| Estado | Aceptado |
| Fecha | 16 de diciembre de 2026 |
| Documento | Posterior al Documento 3 v3 (versión 3.2 del sistema) |

## Contexto

La gerencia, la contadora y el gerente de operaciones necesitan consultar indicadores, cierres de caja,
reportes y la auditoría sin estar frente a un puesto de caja ni instalar la aplicación de escritorio. Los
datos ya existen en la API del Business Service y del Identity Service, detrás del API Gateway. Hacía
falta decidir dónde vive el sitio web y cómo llega a esa API sin abrir nuevas superficies de ataque.

## Alternativas evaluadas

- **A1.** Servir el sitio desde el propio API Gateway (`wwwroot`): una sola pieza que desplegar, pero
  mezcla la interfaz con el punto de entrada de la API y obliga a redesplegar el Gateway por cada cambio
  visual.
- **A2.** Contenedor propio con un servidor estático que llama a la API en otro dominio: separa las
  piezas, pero exige habilitar CORS en el Gateway y expone toda la API al origen del sitio.
- **A3.** Contenedor propio (nginx sin privilegios) que sirve la página y **reenvía al Gateway solo
  `POST /auth/login` y `/api/*`** por la red interna de Docker: página y API comparten origen.

## Decisión

Se adopta la alternativa A3. El panel vive en `src/frontend/panel-web`, se construye como imagen
independiente (servicio `panel` de `docker-compose.yml`) y en el VPS escucha solo en `127.0.0.1:5200`;
el nginx del servidor lo publica en `panel.bell7738.com` con la plantilla
`deploy/vps/nginx-sitio.conf.template`. El sitio no usa librerías externas y su política de contenido
solo admite recursos propios.

## Consecuencias positivas

- El Gateway queda solo como API y el panel se actualiza sin tocar los servicios.
- No hace falta CORS: el navegador ve un único origen.
- Por el dominio del panel no pasan la sincronización de los puestos (`/sync`) ni Swagger.
- El panel consume la misma API y los mismos permisos por rol que la aplicación de escritorio, así que
  las reglas siguen en un solo lugar (ADR-004).

## Trade-offs y riesgos

- Es un contenedor más que desplegar y vigilar; `deploy.sh` espera a que responda `/salud` junto al
  Gateway.
- Si se agrega una ruta nueva de la API fuera de `/api/*`, hay que habilitarla también en la
  configuración de nginx del panel.
- El panel solo consulta: cualquier escritura (ventas, caja, usuarios) sigue en el puesto.
