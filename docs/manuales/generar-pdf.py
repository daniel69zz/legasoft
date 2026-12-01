"""Genera usuario.pdf a partir de usuario.md con Google Chrome en modo headless.

    python3 docs/manuales/generar-pdf.py
"""
import html, re, subprocess, sys, tempfile
from pathlib import Path

AQUI = Path(__file__).resolve().parent
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"


def en_linea(t: str) -> str:
    t = html.escape(t, quote=False)
    t = re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", t)
    t = re.sub(r"`(.+?)`", r"<code>\1</code>", t)
    return re.sub(r"(?<![\w*])_(.+?)_(?![\w*])", r"<em>\1</em>", t)


def a_html(md: str) -> str:
    out, lineas, i = [], md.splitlines(), 0
    while i < len(lineas):
        l = lineas[i]
        if not l.strip():
            i += 1
        elif m := re.match(r"^(#{1,3}) (.*)", l):
            n = len(m.group(1))
            out.append(f"<h{n}>{en_linea(m.group(2))}</h{n}>")
            i += 1
        elif m := re.match(r"^!\[(.*)\]\((.*)\)", l):
            out.append(f'<figure><img src="{AQUI / m.group(2)}"><figcaption>{en_linea(m.group(1))}</figcaption></figure>')
            i += 1
        elif l.startswith("|"):
            filas = []
            while i < len(lineas) and lineas[i].startswith("|"):
                if not re.match(r"^\|[\s\-|]+\|$", lineas[i]):
                    filas.append([c.strip() for c in lineas[i].strip("|").split("|")])
                i += 1
            cab, *cuerpo = filas
            out.append("<table><thead><tr>" + "".join(f"<th>{en_linea(c)}</th>" for c in cab) + "</tr></thead><tbody>"
                       + "".join("<tr>" + "".join(f"<td>{en_linea(c)}</td>" for c in f) + "</tr>" for f in cuerpo)
                       + "</tbody></table>")
        elif re.match(r"^(\d+\.|-) ", l):
            tag = "ol" if l[0].isdigit() else "ul"
            items = []
            while i < len(lineas) and (re.match(r"^(\d+\.|-) ", lineas[i]) or lineas[i].startswith("  ")):
                if re.match(r"^(\d+\.|-) ", lineas[i]):
                    items.append(re.sub(r"^(\d+\.|-) ", "", lineas[i]))
                else:
                    items[-1] += " " + lineas[i].strip()
                i += 1
            out.append(f"<{tag}>" + "".join(f"<li>{en_linea(x)}</li>" for x in items) + f"</{tag}>")
        else:
            parrafo = []
            while i < len(lineas) and lineas[i].strip() and not re.match(r"^(#|!\[|\||\d+\. |- )", lineas[i]):
                parrafo.append(lineas[i].strip())
                i += 1
            out.append(f"<p>{en_linea(' '.join(parrafo))}</p>")
    return "\n".join(out)


CSS = """
@page { size: Letter; margin: 2cm 1.8cm; @bottom-right { content: counter(page); } }
body { font-family: 'Century Gothic', 'Avenir Next', sans-serif; font-size: 10.5pt; line-height: 1.45; color: #1a1a1a; }
.portada { height: 23cm; display: flex; flex-direction: column; justify-content: center; text-align: center; page-break-after: always; }
.portada h1 { font-size: 30pt; color: #1F4E79; margin: 0 0 .3cm; border: 0; }
.portada .sub { font-size: 15pt; color: #2E74B5; }
.portada .pie { margin-top: 3cm; font-size: 11pt; color: #555; line-height: 1.8; }
h1 { display: none; }
h2 { font-size: 15pt; color: #1F4E79; border-bottom: 2px solid #2E74B5; padding-bottom: 3px; margin-top: 22pt; page-break-after: avoid; }
h3 { font-size: 12pt; color: #2E74B5; margin: 14pt 0 4pt; page-break-after: avoid; }
p { text-align: justify; margin: 5pt 0; }
li { margin: 2pt 0; }
code { font-family: Menlo, monospace; font-size: 9pt; background: #f1f4f8; padding: 0 3px; }
figure { margin: 8pt 0 12pt; text-align: center; page-break-inside: avoid; }
figure img { max-width: 100%; max-height: 11cm; border: 1px solid #c9d6e3; }
figcaption { font-size: 9pt; font-style: italic; color: #555; margin-top: 3pt; }
table { width: 100%; border-collapse: collapse; margin: 8pt 0; font-size: 9pt; page-break-inside: auto; }
th { background: #2E74B5; color: white; text-align: left; padding: 4pt 6pt; }
td { border: 1px solid #BDD7EE; padding: 4pt 6pt; vertical-align: top; }
tr:nth-child(even) td { background: #DEEBF7; }
"""

PORTADA = """<div class="portada"><h1 style="display:block">Manual de usuario</h1>
<div class="sub">Sistema de Gestión para Farmacéutica</div>
<div class="pie">Volumen II de la documentación del proyecto<br>Consultora Legasoft · Ingeniería de Software SIS-213<br>
Universidad Católica Boliviana «San Pablo» · La Paz, 2026</div></div>"""


def main() -> None:
    cuerpo = a_html((AQUI / "usuario.md").read_text(encoding="utf-8"))
    pagina = f"<!doctype html><html lang='es'><head><meta charset='utf-8'><style>{CSS}</style></head><body>{PORTADA}{cuerpo}</body></html>"
    with tempfile.NamedTemporaryFile("w", suffix=".html", delete=False, encoding="utf-8") as f:
        f.write(pagina)
    salida = AQUI / "usuario.pdf"
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--no-pdf-header-footer",
                    f"--print-to-pdf={salida}", f"file://{f.name}"], check=True, capture_output=True)
    print(f"Generado {salida}")


if __name__ == "__main__":
    sys.exit(main())
