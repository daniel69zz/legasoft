#!/usr/bin/env bash
# Prueba de punta a punta del panel web (ADR-009, ADR-010) contra el docker compose levantado:
# la página y sus cabeceras, qué rutas reenvía al Gateway, quién inicia sesión desde la web,
# los permisos de cada rol y las descargas en Excel y PDF.
#
#   docker compose up -d --build
#   .github/scripts/panel-e2e.sh [http://localhost:5200]
#
# Solo consulta: no registra ventas ni cambia datos. Los rechazos por equipo no autorizado no
# suman intentos fallidos, así que se puede repetir sin bloquear cuentas. La clave es la de
# demostración (solo desarrollo); se puede cambiar con DEMO_PASSWORD.
set -uo pipefail

PANEL="${1:-http://localhost:5200}"
CLAVE="${DEMO_PASSWORD:-Farmacia2026!}"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
fallas=0
total=0

ok()   { total=$((total + 1)); printf '  ✓ %s\n' "$1"; }
mal()  { total=$((total + 1)); fallas=$((fallas + 1)); printf '  ✗ %s\n' "$1"; }

# Devuelve el código HTTP; el cuerpo queda en $TMP/cuerpo y las cabeceras en $TMP/cabeceras.
pedir() {
  curl -s -o "$TMP/cuerpo" -D "$TMP/cabeceras" -w '%{http_code}' "$@"
}

espera() {   # espera <descripción> <código esperado> <argumentos de curl…>
  local que="$1" esperado="$2"; shift 2
  local codigo; codigo="$(pedir "$@")"
  if [[ "$codigo" == "$esperado" ]]; then ok "$que ($codigo)"; else mal "$que: se esperaba $esperado y llegó $codigo"; fi
}

iniciar() {   # iniciar <usuario>: deja el token en $TMP/token-<usuario> y devuelve el código HTTP
  local codigo
  codigo="$(pedir -X POST "$PANEL/auth/login" -H 'Content-Type: application/json' \
    --data "{\"userName\":\"$1\",\"password\":\"$CLAVE\",\"deviceId\":\"WEB-ADMIN\"}")"
  if [[ "$codigo" == 200 ]]; then
    python3 -c 'import json,sys; print(json.load(open(sys.argv[1]))["token"])' "$TMP/cuerpo" > "$TMP/token-$1"
  fi
  echo "$codigo"
}

con() {   # con <usuario> <descripción> <código esperado> <ruta>
  espera "$2" "$3" -H "Authorization: Bearer $(cat "$TMP/token-$1")" "$PANEL$4"
}

echo "Panel web en $PANEL"
echo "Esperando a que el panel y el Gateway respondan…"
for _ in $(seq 1 60); do
  [[ "$(pedir "$PANEL/salud")" == 200 ]] && [[ "$(pedir -X POST "$PANEL/auth/login" \
    -H 'Content-Type: application/json' --data '{}')" =~ ^(400|401|422)$ ]] && break
  sleep 3
done

echo "Página y cabeceras"
espera "salud del contenedor" 200 "$PANEL/salud"
espera "página principal" 200 "$PANEL/"
grep -qi "content-security-policy: default-src 'self'" "$TMP/cabeceras" && ok "política de contenido solo propia" || mal "falta la Content-Security-Policy"
grep -qi "x-content-type-options: nosniff" "$TMP/cabeceras" && ok "X-Content-Type-Options" || mal "falta X-Content-Type-Options"
grep -q "logo-farmacia.svg" "$TMP/cuerpo" && ok "la página muestra el logo" || mal "la página no enlaza el logo"
espera "logo" 200 "$PANEL/logo-farmacia.svg"

echo "Solo /auth/login y /api/* llegan al Gateway"
espera "GET /auth/login no se reenvía" 403 "$PANEL/auth/login"
espera "/sync no se reenvía" 404 "$PANEL/sync/pull"
espera "Swagger no se publica" 404 "$PANEL/swagger/index.html"
espera "/api sin token" 401 "$PANEL/api/dashboard"

echo "Inicio de sesión desde la web (equipo WEB-ADMIN, no autorizado)"
for u in gerente contadora operaciones; do
  c="$(iniciar "$u")"; [[ "$c" == 200 ]] && ok "$u entra ($c)" || mal "$u: se esperaba 200 y llegó $c"
done
c="$(iniciar admin)";   [[ "$c" == 403 ]] && ok "el Administrador no entra desde la web ($c, RF-007)" || mal "admin: se esperaba 403 y llegó $c"
c="$(iniciar cajero1)"; [[ "$c" == 403 ]] && ok "un cajero no entra desde la web ($c, RF-006)" || mal "cajero1: se esperaba 403 y llegó $c"
c="$(iniciar usuario-inexistente)"; [[ "$c" == 401 ]] && ok "usuario inexistente rechazado ($c)" || mal "usuario inexistente: se esperaba 401 y llegó $c"

for u in gerente contadora operaciones; do
  [[ -s "$TMP/token-$u" ]] || { echo "Sin token de $u: no se pueden probar los permisos."; exit 1; }
done

echo "Permisos por rol"
con gerente "Gerencia: resumen (RF-073)" 200 /api/dashboard
con gerente "Gerencia: cierres de caja" 200 /api/cash/closures
con gerente "Gerencia: auditoría (RF-075)" 200 /api/audit
con gerente "Gerencia: asistencia (RF-008)" 200 /api/attendance
con contadora "Contadora: auditoría" 200 /api/audit
con contadora "Contadora: sin asistencia" 403 /api/attendance
con operaciones "Operaciones: stock bajo" 200 /api/reports/operations/stock-bajo
con operaciones "Operaciones: sin auditoría" 403 /api/audit

echo "Descargas"
con gerente "Reporte de ventas en Excel" 200 "/api/reports/operations/ventas?format=xlsx"
[[ "$(head -c 2 "$TMP/cuerpo")" == "PK" ]] && ok "el Excel es un .xlsx válido" || mal "el Excel no empieza como .xlsx"
grep -qi "content-disposition: attachment" "$TMP/cabeceras" && ok "el Excel se descarga como archivo" || mal "el Excel no trae Content-Disposition"
con gerente "Reporte de vencimientos en PDF" 200 "/api/reports/operations/vencimientos?format=pdf"
[[ "$(head -c 4 "$TMP/cuerpo")" == "%PDF" ]] && ok "el PDF es válido" || mal "el PDF no empieza con %PDF"

echo
if (( fallas > 0 )); then
  echo "Fallaron $fallas de $total comprobaciones del panel web."
  exit 1
fi
echo "Panel web: $total comprobaciones correctas."
