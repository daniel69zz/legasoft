#!/usr/bin/env bash
# Regenera los scripts DDL de esta carpeta a partir de las migraciones EF Core de cada servicio.
# Ejecutar desde la raíz del repo después de agregar una migración:
#
#   ./modelos/bd/ddl/generar.sh
#
# Requiere dotnet-ef 8.0.11 (dotnet tool install -g dotnet-ef --version 8.0.11).
# No se conecta a ninguna base: las cadenas de conexión solo permiten construir el host.
set -euo pipefail

cd "$(dirname "$0")/../../.."
destino=modelos/bd/ddl
conexion="Host=localhost;Database=farmacia"
export ConnectionStrings__Identity="$conexion" ConnectionStrings__Business="$conexion" ConnectionStrings__Sync="$conexion"

n=1
for servicio in Identity Business Sync; do
  archivo="$destino/0$n-$(echo "$servicio" | tr '[:upper:]' '[:lower:]').sql"
  temporal="$(mktemp)"
  dotnet ef migrations script -p "src/backend/$servicio.Api" -o "$temporal"
  {
    echo "-- DDL del $servicio Service, generado desde sus migraciones EF Core."
    echo "-- No se edita a mano: se regenera con modelos/bd/ddl/generar.sh."
    echo "-- Requiere antes deploy/postgres/01-schemas.sql (schemas y usuarios por servicio, ADR-005)."
    echo
    # dotnet ef escribe el archivo con BOM; se quita para que psql no lo lea como texto.
    sed '1s/^\xEF\xBB\xBF//' "$temporal"
  } > "$archivo"
  rm -f "$temporal"
  echo "Generado $archivo"
  n=$((n + 1))
done
