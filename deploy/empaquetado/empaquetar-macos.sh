#!/usr/bin/env bash
# Empaqueta la app de escritorio para macOS: arma «Farmacia Legasoft.app» autocontenida (no necesita instalar
# .NET), la firma de forma local (ad hoc) y la guarda en un .dmg con el atajo a Aplicaciones.
# Debe ejecutarse en una Mac (usa codesign y hdiutil).
#
# Uso:
#   deploy/empaquetado/empaquetar-macos.sh [--puesto PUESTO-01] [--gateway https://farmacia.bell7738.com] [--arch arm64|x64]
#   arm64 = Mac con Apple Silicon (M1 en adelante); x64 = Mac con Intel.
set -euo pipefail

PUESTO="PUESTO-01"
GATEWAY="https://farmacia.bell7738.com"
ARCH="arm64"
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
SALIDA="$RAIZ/artifacts/macos-$ARCH-$PUESTO"
# Cada puesto tiene su propio nombre e identificador, para instalar varios en la misma Mac sin reemplazarse.
APP_NOMBRE="Farmacia Legasoft $PUESTO"
APP="$SALIDA/$APP_NOMBRE.app"
BUNDLE_ID="com.legasoft.farmacia.$(echo "$PUESTO" | tr '[:upper:]' '[:lower:]')"
NOMBRE="LegasoftFarmacia-$PUESTO-macos-$ARCH"
VERSION="$(git -C "$RAIZ" describe --tags --abbrev=0 2>/dev/null || echo v1.0)"
VERSION="${VERSION#v}"

rm -rf "$SALIDA"
dotnet publish "$PROYECTO" -c Release -r "osx-$ARCH" --self-contained true \
  -p:UseAppHost=true -p:DebugType=none -o "$SALIDA/publicado"

# Estructura del bundle: el ejecutable y sus librerías van en Contents/MacOS.
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources"
cp -R "$SALIDA/publicado/." "$APP/Contents/MacOS/"
chmod +x "$APP/Contents/MacOS/Pharmacy.Desktop"
# Ícono de la app en el Finder y el Dock: logo de la farmacia (docs/marca/logo-farmacia).
cp "$(dirname "$0")/logo-farmacia.icns" "$APP/Contents/Resources/"

source "$(dirname "$0")/configuracion.sh"
escribir_configuracion "$APP/Contents/MacOS/appsettings.json" "$PUESTO" "$GATEWAY"

cat > "$APP/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>$APP_NOMBRE</string>
  <key>CFBundleDisplayName</key><string>$APP_NOMBRE</string>
  <key>CFBundleIdentifier</key><string>$BUNDLE_ID</string>
  <key>CFBundleExecutable</key><string>Pharmacy.Desktop</string>
  <key>CFBundleIconFile</key><string>logo-farmacia</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>$VERSION</string>
  <key>CFBundleVersion</key><string>$VERSION</string>
  <key>LSMinimumSystemVersion</key><string>11.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST

# Firma ad hoc: macOS no ejecuta binarios arm64 sin firma. No es una firma de Apple Developer, así que la
# primera vez hay que abrirla con clic derecho → Abrir.
codesign --force --deep --sign - "$APP"

# Imagen de disco con la app y el atajo a Aplicaciones.
mkdir -p "$SALIDA/dmg"
cp -R "$APP" "$SALIDA/dmg/"
ln -s /Applications "$SALIDA/dmg/Aplicaciones"
hdiutil create -volname "$APP_NOMBRE" -srcfolder "$SALIDA/dmg" -ov -format UDZO "$SALIDA/$NOMBRE.dmg" >/dev/null
rm -rf "$SALIDA/dmg" "$SALIDA/publicado"

echo
echo "Listo: $SALIDA/$NOMBRE.dmg"
echo "En la Mac: abrir el .dmg, arrastrar «${APP_NOMBRE}» a Aplicaciones y la primera vez abrirla con clic derecho → Abrir."
