# Panel web de administración y KPIs: nginx sin privilegios (usuario nginx, puerto 8080) con la página
# estática. Imagen independiente del Gateway y de la app de escritorio.
#   docker build -t farmacia-panel src/frontend/panel-web
FROM nginxinc/nginx-unprivileged:1.27-alpine

# Dirección del API Gateway dentro de la red de Docker (servicio «gateway» de docker-compose.yml).
ENV GATEWAY_UPSTREAM=gateway:8080

COPY default.conf.template /etc/nginx/templates/default.conf.template
COPY public/ /usr/share/nginx/html/

EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s CMD wget -q -O /dev/null http://127.0.0.1:8080/salud || exit 1
