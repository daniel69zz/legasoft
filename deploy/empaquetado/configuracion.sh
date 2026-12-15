#!/usr/bin/env bash
# Escribe el appsettings.json del paquete: servidor de producción y puesto de la caja.
# La base SQLite del puesto no va en el paquete: la app la crea en la carpeta de datos del usuario
# (LegasoftFarmacia), así sobrevive a las actualizaciones.

escribir_configuracion() {
  local archivo="$1" puesto="$2" gateway="$3"
  case "$gateway" in
    https://*) ;;
    *) echo "El servidor debe usar https (RNF-003): $gateway" >&2; exit 2 ;;
  esac
  cat > "$archivo" <<JSON
{
  "Desktop": {
    "GatewayUrl": "$gateway",
    "DeviceId": "$puesto",
    "DatabasePath": "",
    "SyncIntervalSeconds": 15,
    "DemoPassword": "Farmacia2026!"
  },
  "Logging": { "LogLevel": { "Default": "Information", "Microsoft": "Warning", "System.Net.Http": "Warning" } }
}
JSON
}
