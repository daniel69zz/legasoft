"""Diagrama detallado de la arquitectura de Legasoft: qué piezas hay y cómo se comunican.

    python3 modelos/c4/arquitectura-detallada.py
    → modelos/c4/arquitectura-detallada.svg y .png (el PNG se genera con Google Chrome en modo headless)
"""
import html
import subprocess
import tempfile
from pathlib import Path

AQUI = Path(__file__).resolve().parent
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
W, H = 2000, 1420

TEAL, OSCURO, AZUL, NARANJA, MORADO, GRIS = "#0f7a6a", "#12242c", "#2E74B5", "#c2621a", "#6b4fa0", "#7a8a8e"
FUENTE = "'Century Gothic','Avenir Next','Segoe UI',sans-serif"

partes: list[str] = []


def t(x, y, texto, tam=13, peso="normal", color=OSCURO, ancla="start", italica=False):
    estilo = "italic" if italica else "normal"
    partes.append(f'<text x="{x}" y="{y}" font-size="{tam}" font-weight="{peso}" fill="{color}" '
                  f'text-anchor="{ancla}" font-style="{estilo}">{html.escape(texto)}</text>')


def zona(x, y, w, h, titulo, fondo, borde, guion=False):
    d = ' stroke-dasharray="8 5"' if guion else ""
    partes.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="14" fill="{fondo}" stroke="{borde}" stroke-width="2"{d}/>')
    t(x + 16, y + 26, titulo, 14, "bold", borde)


def caja(x, y, w, h, titulo, lineas=(), borde=TEAL, fondo="#ffffff", color_titulo=None, tam=12):
    partes.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="9" fill="{fondo}" stroke="{borde}" stroke-width="1.8"/>')
    t(x + w / 2, y + 22, titulo, 14.5, "bold", color_titulo or OSCURO, "middle")
    for i, linea in enumerate(lineas):
        t(x + w / 2, y + 42 + i * (tam + 5), linea, tam, "normal", "#33464d", "middle")


def cilindro(x, y, w, h, titulo, lineas=(), color=TEAL, tam=12):
    e = 14
    partes.append(f'<path d="M{x},{y + e} a{w / 2},{e} 0 0,1 {w},0 v{h - 2 * e} a{w / 2},{e} 0 0,1 {-w},0 z" '
                  f'fill="{color}" stroke="{color}"/>')
    partes.append(f'<ellipse cx="{x + w / 2}" cy="{y + e}" rx="{w / 2}" ry="{e}" fill="#ffffff" fill-opacity=".22" stroke="#ffffff" stroke-opacity=".6"/>')
    t(x + w / 2, y + 2 * e + 22, titulo, 14.5, "bold", "#ffffff", "middle")
    for i, linea in enumerate(lineas):
        t(x + w / 2, y + 2 * e + 42 + i * (tam + 5), linea, tam, "normal", "#eaf5f2", "middle")


def flecha(puntos, color=AZUL, guion=False, grosor=2.2, doble=False):
    d = " ".join(("M" if i == 0 else "L") + f"{px},{py}" for i, (px, py) in enumerate(puntos))
    g = ' stroke-dasharray="7 5"' if guion else ""
    marca = color.strip("#")
    inicio = f' marker-start="url(#i{marca})"' if doble else ""
    partes.append(f'<path d="{d}" fill="none" stroke="{color}" stroke-width="{grosor}"{g} marker-end="url(#f{marca})"{inicio}/>')


def insignia(x, y, n, color=AZUL):
    partes.append(f'<circle cx="{x}" cy="{y}" r="12" fill="{color}"/>')
    t(x, y + 5, str(n), 13, "bold", "#ffffff", "middle")


def chip(x, y, w, h, titulo, sub=None):
    partes.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{h / 2}" fill="{OSCURO}"/>')
    t(x + w / 2, y + (20 if sub else h / 2 + 5), titulo, 13, "bold", "#ffffff", "middle")
    if sub:
        t(x + w / 2, y + 37, sub, 11, "normal", "#c9d6da", "middle")


# ── Título ──────────────────────────────────────────────────────────────────────────────────────
t(30, 50, "Legasoft · Arquitectura detallada del sistema", 26, "bold", OSCURO)
t(30, 74, "Qué piezas hay, dónde corren y cómo se comunican (versión en producción, diciembre de 2026)", 14, "normal", GRIS)

# ── Farmacia: puestos de caja ───────────────────────────────────────────────────────────────────
zona(20, 95, 540, 905, "FARMACIA · PUESTOS DE CAJA (Windows o Mac)", "#f3f8f7", TEAL)
chip(40, 135, 150, 48, "Cajero", "solo en puestos autorizados")
chip(205, 135, 140, 48, "Farmacéutico", "catálogo e inventario")
chip(360, 135, 180, 48, "Admin · Gerencia", "contadora · almacén")
flecha([(290, 183), (290, 222)], OSCURO, grosor=1.8)
t(300, 207, "cada uno ve las pantallas de su rol", 11, "normal", GRIS, italica=True)

zona(40, 225, 500, 410, "PUESTO-01", "#ffffff", TEAL)
caja(60, 262, 460, 118, "Aplicación de escritorio", [
    "C# .NET 8 · Avalonia UI · MVVM",
    "Pharmacy.Domain + Pharmacy.Application (mismas reglas que el servidor)",
    "venta con FEFO · caja · catálogo · inventario · compras",
    "reportes · usuarios · auditoría"], fondo="#e3f1ee")
cilindro(60, 420, 225, 200, "SQLite local", ["puesto-01.db", "catálogo · lotes · stock", "ventas · caja", "Outbox (pendientes de enviar)", "credenciales en caché"])
caja(325, 420, 195, 170, "Sync Worker", ["en el mismo proceso", "cada 15 s; sin red reintenta", "con espera creciente (≤ 5 min)", "envía el Outbox en orden", "descarga catálogo, lotes", "y cambios de stock"], fondo="#e3f1ee", tam=11)
flecha([(172, 380), (172, 420)], TEAL, doble=True)
t(182, 404, "EF Core: venta + stock + caja + Outbox en una transacción", 10.5, "normal", TEAL)
flecha([(325, 520), (285, 520)], TEAL, doble=True)

zona(40, 660, 500, 320, "PUESTO-02", "#ffffff", TEAL)
caja(60, 697, 460, 74, "Aplicación de escritorio", ["la misma aplicación, con DeviceId = PUESTO-02"], fondo="#e3f1ee")
cilindro(60, 800, 225, 160, "SQLite local", ["puesto-02.db", "su propia base y su Outbox"])
caja(325, 800, 195, 120, "Sync Worker", ["igual que en PUESTO-01", "recibe las ventas del otro", "puesto como cambio de stock"], fondo="#e3f1ee", tam=11)
flecha([(172, 771), (172, 800)], TEAL, doble=True)
flecha([(325, 870), (285, 870)], TEAL, doble=True)

# ── Internet ────────────────────────────────────────────────────────────────────────────────────
zona(590, 95, 250, 905, "INTERNET", "#fbfcfc", GRIS, guion=True)
caja(608, 450, 214, 230, "Cloudflare", [
    "farmacia.bell7738.com", "panel.bell7738.com", "DNS + proxy", "HTTPS obligatorio",
    "TLS 1.2 / 1.3", "(TLS 1.0 y 1.1 rechazados)", "HTTP → redirige a HTTPS",
    "oculta la IP del servidor"], borde=NARANJA, color_titulo=NARANJA)

# Puestos → Cloudflare
flecha([(520, 320), (565, 320), (565, 500), (608, 500)], AZUL)
insignia(548, 320, 1, AZUL)
flecha([(520, 470), (578, 470), (578, 560), (608, 560)], TEAL)
insignia(548, 470, 2, TEAL)
flecha([(520, 734), (565, 734), (565, 615), (608, 615)], AZUL)
insignia(548, 734, 1, AZUL)
flecha([(520, 850), (578, 850), (578, 650), (608, 650)], TEAL)
insignia(548, 850, 2, TEAL)
t(715, 158, "Lo que viaja por Internet", 13, "bold", OSCURO, "middle")
# Panel web: la gerencia lo usa desde cualquier navegador
chip(608, 760, 214, 48, "Navegador", "gerencia · contadora · operaciones")
flecha([(715, 760), (715, 680)], AZUL)
insignia(715, 722, 5, AZUL)
t(733, 719, "panel web", 11, "bold", AZUL)
t(733, 734, "HTTPS + JWT", 11, "normal", AZUL)
for i, linea in enumerate([
        ("①", "App → servidor", AZUL), ("", "HTTPS + token JWT", AZUL), ("", "login, usuarios, reportes,", AZUL),
        ("", "compras, consultas en línea", AZUL), ("", "", AZUL),
        ("②", "Sync Worker → servidor", TEAL), ("", "POST /sync/push (Outbox)", TEAL), ("", "GET /sync/pull (catálogo)", TEAL),
        ("", "GET /sync/pull-lots", TEAL), ("", "(lotes y stock de los demás)", TEAL), ("", "", AZUL),
        ("⑤", "Navegador → panel web", AZUL)]):
    n, texto, color = linea
    t(612, 190 + i * 22, f"{n} {texto}".strip(), 12.5, "bold" if n else "normal", color)

# ── VPS ─────────────────────────────────────────────────────────────────────────────────────────
zona(870, 95, 1110, 905, "SERVIDOR VPS (Ubuntu)", "#fafbfc", OSCURO)
t(886, 142, "desde Internet solo se llega", 12, "normal", GRIS, italica=True)
t(886, 158, "a nginx por el puerto 443", 12, "normal", GRIS, italica=True)
caja(890, 470, 222, 210, "nginx", ["puertos 80 y 443", "certificado Let's Encrypt", "(certbot, se renueva solo)", "TLS 1.2 / 1.3", "farmacia → 127.0.0.1:5100", "panel → 127.0.0.1:5200", "logs en /var/log/nginx"], borde=OSCURO)
flecha([(822, 565), (890, 565)], NARANJA, grosor=2.6)
insignia(856, 545, 3, NARANJA)
caja(890, 760, 222, 190, "cron del servidor", ["todos los días a las 03:30", "respaldo-completo.sh", "pg_dump de toda la base", "→ /var/backups/farmacia", "se guardan 14 días", "si falla, avisa por correo"], borde=GRIS)

zona(1140, 120, 820, 860, "DOCKER COMPOSE · red interna", "#f1f5f7", "#3d5a66")
caja(1160, 420, 222, 290, "API Gateway", [
    "ASP.NET Core + YARP", "127.0.0.1:5100", "límite de peticiones por puesto", "X-Correlation-Id · Swagger", "",
    "/auth, /api/users,", "/api/devices, /api/attendance", "→ Identity", "/sync/* → Sync", "resto de /api/* → Business"],
    borde=OSCURO, fondo="#ffffff", tam=11.5)
flecha([(1112, 565), (1160, 565)], OSCURO, grosor=2.6)
insignia(1136, 545, 4, OSCURO)

# Panel web: contenedor propio, separado del Gateway y de la aplicación de escritorio
caja(1160, 150, 222, 230, "Panel web", [
    "nginx sin privilegios", "127.0.0.1:5200", "KPIs, cierres, reportes,", "auditoría (solo consulta)", "",
    "reenvía solo /auth/login", "y /api/* al Gateway", "(red interna, sin CORS)"], borde=OSCURO, fondo="#ffffff", tam=11.5)
flecha([(1060, 470), (1060, 265), (1160, 265)], OSCURO, grosor=2.2)
flecha([(1271, 380), (1271, 420)], OSCURO)
t(1281, 404, "/auth/login · /api/*", 10.5, "normal", "#4d5f64")

# Bus del Gateway hacia los servicios
partes.append(f'<path d="M1382,565 L1410,565 M1410,215 L1410,640" stroke="{OSCURO}" stroke-width="2.4" fill="none"/>')
flecha([(1410, 215), (1440, 215)], OSCURO)
flecha([(1410, 405), (1440, 405)], OSCURO)
flecha([(1410, 640), (1440, 640)], OSCURO)

caja(1440, 140, 240, 160, "Identity Service", ["inicio de sesión → token JWT", "usuarios y roles", "equipos autorizados", "bloqueo: 5 intentos / 15 min", "asistencia del cajero (La Paz)"], tam=11.5)
caja(1440, 335, 240, 140, "Sync Service", ["recibe el Outbox de los puestos", "descarta repetidos (eventId)", "versión por puesto y módulo", "reenvía al Business Service"], tam=11.5)
caja(1440, 545, 240, 250, "Business Service", [
    "catálogo · inventario · lotes FEFO", "compras · proveedores", "ventas · clientes · recetas", "caja · descuentos · factura",
    "reportes Excel y PDF", "dashboard", "auditoría inalterable", "respaldo y recuperación", "feed de lotes y stock"], tam=11.5)
caja(1440, 840, 240, 120, "Notification Worker", ["revisa vencimientos,", "stock bajo y fallas", "de respaldo", "envía las alertas por correo"], tam=11.5)

flecha([(1560, 475), (1560, 545)], GRIS, guion=True)
t(1570, 500, "POST /internal/events", 10.5, "normal", "#4d5f64")
t(1570, 514, "GET /internal/lots, /catalog", 10.5, "normal", "#4d5f64")
t(1570, 528, "(clave interna X-Internal-Key)", 10, "normal", GRIS, italica=True)
flecha([(1560, 840), (1560, 795)], GRIS, guion=True)
t(1570, 816, "GET /internal/alerts", 10.5, "normal", "#4d5f64")
t(1570, 830, "y /internal/settings", 10.5, "normal", "#4d5f64")

cilindro(1720, 140, 220, 600, "PostgreSQL 16", ["sin puertos publicados", "un usuario por servicio"])
esquemas = [("identity", "usuarios · equipos · asistencia", "← Identity"),
            ("sync", "versiones · eventos recibidos", "← Sync"),
            ("inventory", "productos · lotes · feed · compras", "← Business"),
            ("sales", "ventas · clientes · recetas", "← Business"),
            ("cash", "sesiones · egresos · cierres", "← Business"),
            ("audit", "bitácora (trigger: no se edita)", "← Business")]
for i, (nombre, desc, quien) in enumerate(esquemas):
    y = 260 + i * 75
    partes.append(f'<rect x="1735" y="{y}" width="190" height="62" rx="7" fill="#ffffff" fill-opacity=".95"/>')
    t(1745, y + 20, nombre, 13, "bold", MORADO)
    t(1915, y + 20, quien, 10.5, "normal", GRIS, "end")
    t(1745, y + 42, desc, 10.5, "normal", "#33464d")
flecha([(1680, 215), (1720, 215)], MORADO)
flecha([(1680, 405), (1720, 405)], MORADO)
flecha([(1680, 640), (1720, 640)], MORADO)
caja(1720, 840, 220, 120, "Mailpit (SMTP)", ["buzón de correo del sistema", "web solo en 127.0.0.1:8025"], borde=NARANJA, color_titulo=NARANJA, tam=11.5)
flecha([(1680, 900), (1720, 900)], NARANJA)
t(1700, 892, "SMTP", 10, "bold", NARANJA, "middle")

caja(1160, 740, 222, 220, "Volúmenes y logs", ["farmacia_backups", "respaldos a pedido", "datos de PostgreSQL", "",
    "logs: /var/log/farmacia", "(carpeta del servidor)", "un .log por servicio y día,", "14 días"], borde=GRIS, fondo="#ffffff", tam=11.5)

# ── Desarrollo y despliegue ─────────────────────────────────────────────────────────────────────
zona(20, 1030, 1960, 370, "DESARROLLO Y DESPLIEGUE", "#f7f7fb", "#4b4f8a")
caja(40, 1075, 240, 110, "Equipo Legasoft", ["rama feature/SCRUM-n", "commits tipo(SCRUM-n)", "pull request revisado"], borde="#4b4f8a")
caja(330, 1075, 270, 110, "GitHub", ["repositorio daniel69zz/legasoft", "pull requests y tags v1.0 – v3.2"], borde="#4b4f8a")
caja(650, 1075, 300, 110, "GitHub Actions · Solución .NET", ["compila y corre 200 pruebas xUnit", "cobertura ≥ 70 % · complejidad ≤ 10", "imágenes Docker y prueba del panel"], borde="#4b4f8a")
caja(1000, 1075, 300, 110, "GitHub Actions · Despliegue", ["al fusionar en main con la CI en verde", "SSH con clave limitada", "→ deploy/vps/deploy.sh"], borde="#4b4f8a")
caja(330, 1230, 270, 130, "Jira · proyecto SCRUM", ["épicas e historias con Gherkin", "la clave va en ramas, commits,", "PR y pruebas (trazabilidad)"], borde="#4b4f8a")
caja(650, 1230, 300, 130, "Empaquetado", ["empaquetar-windows.sh → .zip", "empaquetar-macos.sh → .dmg", "uno por puesto, sin instalar .NET", "→ se instalan en los puestos"], borde="#4b4f8a")
flecha([(280, 1130), (330, 1130)], "#4b4f8a")
flecha([(600, 1130), (650, 1130)], "#4b4f8a")
flecha([(950, 1130), (1000, 1130)], "#4b4f8a")
flecha([(1150, 1075), (1150, 1000)], "#4b4f8a", grosor=2.6)
t(1160, 1050, "docker compose up -d (reconstruye los servicios)", 11, "bold", "#4b4f8a")
flecha([(465, 1185), (465, 1230)], "#4b4f8a", guion=True)

# Leyenda
partes.append('<rect x="1340" y="1075" width="620" height="300" rx="10" fill="#ffffff" stroke="#c9ced6"/>')
t(1360, 1102, "Cómo leer el diagrama", 14, "bold", OSCURO)
leyenda = [(AZUL, False, "Petición en línea desde la aplicación (HTTPS + JWT)"),
           (TEAL, False, "Sincronización: Outbox hacia el servidor y cambios hacia los puestos"),
           (GRIS, True, "Llamada interna entre servicios con clave X-Internal-Key"),
           (MORADO, False, "Acceso a la base: cada servicio solo a sus schemas"),
           (NARANJA, False, "Borde de Internet (Cloudflare) y correo (SMTP)")]
for i, (color, guion, texto) in enumerate(leyenda):
    y = 1130 + i * 30
    flecha([(1360, y), (1420, y)], color, guion=guion)
    t(1435, y + 5, texto, 12.5)
pasos = ["① ② salen de cada puesto  ③ Cloudflare → nginx (HTTPS)  ④ nginx → Gateway (solo dentro del servidor)",
         "Sin Internet el puesto sigue vendiendo con su SQLite; al volver, el Sync Worker envía el Outbox",
         "y nada se pierde ni se duplica (cada operación tiene un eventId único)."]
for i, texto in enumerate(pasos):
    t(1360, 1295 + i * 22, texto, 11.5, "normal", "#33464d")

# ── Salida ──────────────────────────────────────────────────────────────────────────────────────
marcadores = "".join(
    f'<marker id="f{c.strip("#")}" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">'
    f'<path d="M0,0 L10,5 L0,10 z" fill="{c}"/></marker>'
    f'<marker id="i{c.strip("#")}" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">'
    f'<path d="M0,0 L10,5 L0,10 z" fill="{c}"/></marker>'
    for c in {TEAL, OSCURO, AZUL, NARANJA, MORADO, GRIS, "#4b4f8a"})
svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" font-family="{FUENTE}">'
       f'<defs>{marcadores}</defs><rect width="{W}" height="{H}" fill="#ffffff"/>{"".join(partes)}</svg>')
(AQUI / "arquitectura-detallada.svg").write_text(svg, encoding="utf-8")

with tempfile.TemporaryDirectory() as tmp:
    pagina = Path(tmp) / "d.html"
    pagina.write_text(f"<html><body style='margin:0'>{svg}</body></html>", encoding="utf-8")
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", f"--window-size={W},{H}",
                    "--force-device-scale-factor=2", f"--screenshot={AQUI / 'arquitectura-detallada.png'}",
                    f"--user-data-dir={Path(tmp) / 'perfil'}", f"file://{pagina}"], check=True, capture_output=True)
print("Generado", AQUI / "arquitectura-detallada.png")
