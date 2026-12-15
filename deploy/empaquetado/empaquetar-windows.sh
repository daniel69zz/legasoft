#!/usr/bin/env bash
# Empaqueta la app de escritorio para Windows: un solo Pharmacy.Desktop.exe autocontenido (no necesita
# instalar .NET) con su appsettings.json, comprimido en un .zip listo para copiar al puesto.
# Se puede ejecutar en macOS, Linux o Windows (Git Bash); .NET compila para Windows desde cualquiera.
#
# Uso:
#   deploy/empaquetado/empaquetar-windows.sh [--puesto PUESTO-01] [--gateway https://farmacia.bell7738.com] [--arch x64|arm64]
set -euo pipefail

PUESTO="PUESTO-01"
GATEWAY="https://farmacia.bell7738.com"
ARCH="x64"
while [[ $# -gt 0 ]]; do
  case "$1" in
    --puesto) PUESTO="$2"; shift 2 ;;
    --gateway) GATEWAY="$2"; shift 2 ;;
    --arch) ARCH="$2"; shift 2 ;;
    *) echo "Opción desconocida: $1" >&2; exit 2 ;;
  esac
done

RAIZ="$(cd "$(dirname "$0")/../.." && pwd)"
PROYECTO="$RAIZ/src/frontend/Pharmacy.Desktop/Pharmacy.Desktop.csproj"
SALIDA="$RAIZ/artifacts/windows-$ARCH-$PUESTO"
NOMBRE="LegasoftFarmacia-$PUESTO-win-$ARCH"

rm -rf "$SALIDA"
dotnet publish "$PROYECTO" -c Release -r "win-$ARCH" --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:DebugType=none -o "$SALIDA/$NOMBRE"

source "$(dirname "$0")/configuracion.sh"
escribir_configuracion "$SALIDA/$NOMBRE/appsettings.json" "$PUESTO" "$GATEWAY"

(cd "$SALIDA" && rm -f "$NOMBRE.zip" && zip -qr "$NOMBRE.zip" "$NOMBRE")
echo
echo "Listo: $SALIDA/$NOMBRE.zip"
echo "En el puesto: descomprimir y abrir Pharmacy.Desktop.exe (la primera vez Windows SmartScreen pide «Más información → Ejecutar de todas formas»)."
