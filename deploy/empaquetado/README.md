# Empaquetado de la app de escritorio

Genera los instaladores de los puestos de caja. Los dos son **autocontenidos**: el puesto no necesita
instalar .NET. Cada paquete sale configurado para un puesto (`DeviceId`) y apunta al servidor de
producción por HTTPS.

| Sistema | Script | Resultado | Dónde se ejecuta |
| --- | --- | --- | --- |
| Windows | `empaquetar-windows.sh` | `.zip` con un solo `Pharmacy.Desktop.exe` | macOS, Linux o Windows (Git Bash) |
| macOS | `empaquetar-macos.sh` | `.dmg` con `Farmacia Legasoft PUESTO-n.app` | Solo en una Mac (`codesign`, `hdiutil`) |

Requisito: el SDK de .NET 8 (`global.json`). La salida queda en `artifacts/`, que no se sube al repo.

## Uso

Desde la raíz del repositorio:

```sh
# Windows, caja principal y caja secundaria
deploy/empaquetado/empaquetar-windows.sh --puesto PUESTO-01
deploy/empaquetado/empaquetar-windows.sh --puesto PUESTO-02

# macOS con Apple Silicon (M1 en adelante) o con Intel
deploy/empaquetado/empaquetar-macos.sh --puesto PUESTO-01
deploy/empaquetado/empaquetar-macos.sh --puesto PUESTO-01 --arch x64
```

Opciones comunes:

| Opción | Por defecto | Para qué |
| --- | --- | --- |
| `--puesto` | `PUESTO-01` | Equipo de la caja (RF-006). Debe estar autorizado en el servidor; `PUESTO-01` y `PUESTO-02` ya lo están |
| `--gateway` | `https://farmacia.bell7738.com` | Servidor. Solo acepta `https://` (RNF-003) |
| `--arch` | `x64` en Windows, `arm64` en macOS | Procesador del equipo destino |

## Ícono

El ejecutable de Windows y la ventana usan `src/frontend/Pharmacy.Desktop/Assets/logo-farmacia.ico`, y la app de
macOS `logo-farmacia.icns` de esta carpeta. Ambos salen del logo de la farmacia (`docs/marca/logo-farmacia`).

## Instalación en el puesto

- **Windows:** descomprimir el `.zip` (por ejemplo en `C:\LegasoftFarmacia`) y abrir
  `Pharmacy.Desktop.exe`. La primera vez SmartScreen muestra un aviso porque el ejecutable no está
  firmado: **Más información → Ejecutar de todas formas**. Conviene crear un acceso directo en el
  escritorio.
- **macOS:** abrir el `.dmg`, arrastrar **Farmacia Legasoft PUESTO-n** a **Aplicaciones** (cada puesto tiene su propio nombre, así que se pueden instalar varios en la misma Mac) y la primera vez
  abrirla con **clic derecho → Abrir**, porque la firma es local (ad hoc) y no de Apple Developer.

La base local del puesto (SQLite) no va dentro del paquete: la app la crea en la carpeta de datos del
usuario (`%LOCALAPPDATA%\LegasoftFarmacia` en Windows, `~/Library/Application Support/LegasoftFarmacia` en macOS).
Así una versión nueva se instala encima sin perder las ventas pendientes de sincronizar.

## Cambiar el puesto o el servidor sin volver a empaquetar

Editar `appsettings.json`:

- Windows: junto a `Pharmacy.Desktop.exe`.
- macOS: dentro de la app, en `Farmacia Legasoft PUESTO-n.app/Contents/MacOS/appsettings.json` (clic derecho →
  Mostrar contenido del paquete). Después de editarlo hay que volver a firmar:
  `codesign --force --deep --sign - "/Applications/Farmacia Legasoft PUESTO-n.app"`.

## Si el puesto dice «Sin conexión con el servidor»

La pantalla no muestra la causa; queda en `conexion.log`, en la misma carpeta de datos
(`%LOCALAPPDATA%\LegasoftFarmacia\conexion.log` en Windows). Causas habituales en Windows:

| Lo que dice el log | Causa | Solución |
| --- | --- | --- |
| `No such host is known` | DNS o sin Internet | Revisar la red del puesto |
| `actively refused` / `timed out` | Firewall o proxy de la red | Permitir salida a `farmacia.bell7738.com:443` |
| `UntrustedRoot` / `certificate` | Antivirus que inspecciona HTTPS, o certificados raíz de Windows desactualizados | Excluir la app del escaneo HTTPS o ejecutar Windows Update |
| `NotTimeValid` | Fecha u hora del equipo incorrecta | Corregir la hora de Windows |
| `502` / `503` / `504` | El servidor se está reiniciando (por ejemplo, durante un despliegue) | Esperar uno o dos minutos |
