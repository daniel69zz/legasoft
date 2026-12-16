# Modelos C4

Diagramas del modelo C4 del **Sistema de Gestión para Farmacéutica**, niveles 1
al 3. Corresponden a las Figuras 1 a 4 del Documento 3
([`docs/arquitectura/`](../../docs/arquitectura/)).

| Nivel | Diagrama | Fuente editable | Imagen | Código |
| --- | --- | --- | --- | --- |
| 1 — Contexto | Sistema, personas y sistemas externos | `c4-1-contexto.drawio` | `c4-1-contexto.png` | `LGS-MOD-C4-1` |
| 2 — Contenedores | Entorno local y entorno cloud | `c4-2-contenedores.drawio` | `c4-2-contenedores.png` | `LGS-MOD-C4-2` |
| 3 — Componentes | Aplicación Desktop | `c4-3a-componentes-desktop.drawio` | `c4-3a-componentes-desktop.png` | `LGS-MOD-C4-3A` |
| 3 — Componentes | Backend Cloud | `c4-3b-componentes-backend.drawio` | `c4-3b-componentes-backend.png` | `LGS-MOD-C4-3B` |
| Implementada | Arquitectura en ejecución del Sprint 1 (puertos, contenedores, protocolos) | `arquitectura-implementada.mmd` | `arquitectura-implementada.svg` / `.png` | `LGS-MOD-ARQ-1` |

## Contexto (nivel 1)

![Diagrama de contexto](c4-1-contexto.png)

## Contenedores (nivel 2)

![Diagrama de contenedores](c4-2-contenedores.png)

Desde la versión 3.2 incluye el **Panel web** de administración y KPIs: un contenedor propio (nginx)
que la gerencia usa desde el navegador y que solo reenvía `/auth/login` y `/api/*` al API Gateway.
La imagen se exporta con el visor de draw.io a partir de `c4-2-contenedores.drawio`.

## Componentes — Aplicación Desktop (nivel 3)

![Componentes de la Aplicación Desktop](c4-3a-componentes-desktop.png)

## Componentes — Backend Cloud (nivel 3)

![Componentes del Backend Cloud](c4-3b-componentes-backend.png)

## Notación

- Personas en azul oscuro; personas externas (cliente) en gris oscuro.
- Sistema y contenedores en azul; componentes en azul claro; lógica
  compartida (`Pharmacy.Domain`, `Pharmacy.Application`) en verde.
- Sistemas externos en gris. La única dependencia externa es el servicio de
  correo: todos los pagos son en efectivo y no hay pasarela de pagos.
- Cada relación indica su propósito y, entre corchetes, la tecnología o
  protocolo.

## Edición

Los `.drawio` se abren con [draw.io / diagrams.net](https://app.diagrams.net).
Después de editar uno, exporte la imagen con **Archivo → Exportar como → PNG**
(escala 200 %) y reemplace el `.png` del mismo nombre.

Las plantillas TikZ (`c4-contexto.tex`, `c4-contenedores.tex`,
`c4-componentes.tex`) se conservan como plantilla institucional de Legasoft; los
diagramas vigentes del proyecto son los `.drawio`.

## Arquitectura implementada (Sprint 1)

Los diagramas C4 describen el diseño completo del Documento 3. Este diagrama
muestra lo que hoy está construido y en ejecución: los contenedores de Docker
Compose con sus puertos, las rutas del Gateway, las llamadas internas protegidas
con `X-Internal-Key` y los schemas de PostgreSQL de cada servicio. Del diseño
todavía no están implementados el servidor de actualizaciones (Velopack), TLS en
el Gateway ni la renovación de tokens.

![Arquitectura implementada](arquitectura-implementada.svg)

## Arquitectura detallada

`arquitectura-detallada.png` / `.svg`: todas las piezas del sistema en producción y cómo se comunican (puestos, Cloudflare, nginx, panel web, Gateway, servicios, PostgreSQL, correo, respaldos, logs y despliegue). Se genera con `python3 modelos/c4/arquitectura-detallada.py`.
