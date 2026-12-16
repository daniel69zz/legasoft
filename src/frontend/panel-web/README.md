# Panel web de administración y KPIs

Sitio de consulta para la gerencia, la contadora y operaciones. Va en **su propio contenedor**,
separado del API Gateway y de la app de escritorio (`Pharmacy.Desktop`).

| Archivo | Qué hace |
| --- | --- |
| `public/` | La página: HTML, CSS y JS sin librerías externas |
| `default.conf.template` | nginx: sirve la página y reenvía al Gateway solo `POST /auth/login` y `/api/` |
| `Dockerfile` | Imagen `nginx-unprivileged` (usuario sin privilegios, puerto 8080) |

- **Mismo origen:** el contenedor reenvía la API al Gateway por la red interna de Docker
  (`GATEWAY_UPSTREAM`, por defecto `gateway:8080`), así que no hace falta CORS. Por el panel no
  pasan la sincronización de los puestos (`/sync`) ni Swagger.
- **Seguridad:** política de contenido que solo admite recursos propios, sin incrustar la página
  (`frame-ancestors 'none'`). El panel solo consulta; no guarda datos ni contraseñas, y la sesión
  vive en `sessionStorage` hasta cerrar la pestaña.
- **Acceso:** se entra con los usuarios del sistema como el equipo `WEB-ADMIN`, que no figura entre
  los equipos autorizados. Por eso los cajeros (RF-006) y el Administrador (RF-007) no entran: trabajan
  en su puesto. El panel es para la Gerencia General, la Contadora y el Gerente de Operaciones.

## Uso

```sh
# Local, con el resto del backend: http://localhost:5200
docker compose up -d --build panel

# En el VPS lo levanta deploy/vps/deploy.sh y el nginx del servidor lo publica en
# panel.bell7738.com (deploy/vps/nginx-sitio.conf.template).
```

Para cambiar la página basta con editar `public/` y reconstruir solo este contenedor; el Gateway
y los servicios no se tocan.
