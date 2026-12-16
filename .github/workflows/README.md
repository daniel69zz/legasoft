# Workflows de CI/CD

Flujos de integración y entrega continua del repositorio con GitHub Actions:

- **Documentación:** compilación de los documentos LaTeX con `make` (Tectonic).
- **Solución .NET** ([`dotnet.yml`](dotnet.yml)): compilación y ejecución de las pruebas xUnit de
  `tests/` sobre el código de `src/`, cobertura y complejidad; además construye las imágenes Docker
  y prueba el panel web de punta a punta ([`../scripts/panel-e2e.sh`](../scripts/panel-e2e.sh)).
- **Despliegue al VPS** ([`deploy.yml`](deploy.yml)): cuando la CI de `main` termina en verde, entra por
  SSH al servidor y ejecuta `deploy/vps/deploy.sh`.
