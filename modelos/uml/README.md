# Modelos UML

Diagramas UML del **Sistema de Gestión para Farmacéutica**, hechos a partir del código
(`src/shared/Pharmacy.Domain`, `Pharmacy.Application`, el Desktop y los servicios).

| Código | Diagrama | Fuente (Mermaid) | Imagen |
| --- | --- | --- | --- |
| `LGS-MOD-UML-2` | Clases del dominio | `uml-clases-dominio.mmd` | `uml-clases-dominio.svg` / `.png` |
| `LGS-MOD-UML-3A` | Secuencia: registrar una venta y sincronizarla (HU-11, HU-07, HU-22) | `uml-secuencia-venta.mmd` | `uml-secuencia-venta.svg` / `.png` |
| `LGS-MOD-UML-3B` | Secuencia: cobro en efectivo, cambio y registro en caja (HU-12, HU-25, HU-27, HU-14) | `uml-secuencia-pago.mmd` | `uml-secuencia-pago.svg` / `.png` |
| `LGS-MOD-UML-3C` | Secuencia: exportar el reporte del período a Excel (HU-18, HU-18.1) | `uml-secuencia-reporte.mmd` | `uml-secuencia-reporte.svg` / `.png` |

## Clases del dominio

Entidades de `Pharmacy.Domain` agrupadas por módulo: catálogo e inventario (`Product`,
`Lot`, `StockMovement`, regla FEFO), ventas (`Sale`, `SaleLine`, `Prescription`,
`DiscountPolicy`), caja (`CashSession`, `CashMovement`, `CashArqueo`) y compras
(`Supplier`, `Purchase`, `PurchaseLine`, `SupplierPrice`). Los miembros subrayados son
estáticos. Las asociaciones entre módulos se guardan por identificador (por ejemplo,
`Lot.ProductId`); el modelo relacional que las persiste está en
[`../bd/`](../bd/README.md).

![Clases del dominio](uml-clases-dominio.svg)

## Secuencia: venta

Desde que el cajero cobra hasta que la venta llega a la nube: verificación de caja
abierta, asignación de lotes por FEFO, una sola transacción local (venta, stock, caja y
Outbox) y el envío posterior del Sync Worker con idempotencia por `eventId`.

![Secuencia de venta](uml-secuencia-venta.svg)

## Secuencia: pago

El cobro en efectivo dentro de la venta: vista previa de cambio o faltante, descuento
autorizado por rol y con máximo configurable, validación de receta (30 días), cálculo
del cambio, registro del ingreso en la caja y recibo interno o PDF.

![Secuencia de pago](uml-secuencia-pago.svg)

## Secuencia: reporte

La contadora exporta a Excel las ventas, los egresos y los cierres de un período: el
Gateway valida el JWT, el Business Service exige el permiso de Reportes, consulta
PostgreSQL y arma el `.xlsx` con `XlsxWriter`.

![Secuencia de reporte](uml-secuencia-reporte.svg)

## Regenerar las imágenes

Después de editar un `.mmd`, desde la raíz del repositorio:

```sh
f=uml-secuencia-venta
docker run --rm -v "$PWD/modelos/uml":/data minlag/mermaid-cli:11.4.2 \
  -i /data/$f.mmd -o /data/$f.svg -b white
docker run --rm -v "$PWD/modelos/uml":/data minlag/mermaid-cli:11.4.2 \
  -i /data/$f.mmd -o /data/$f.png -b white -s 2
```

## Plantillas TikZ

`uml-casos-uso.tex`, `uml-clases.tex` y `uml-secuencia.tex` (con sus PDF) son la
plantilla institucional de Legasoft para la notación UML, igual que las plantillas C4.
Sus clases y mensajes son un ejemplo de la notación; los diagramas vigentes del
proyecto son los de las tablas anteriores. Se compilan con `make modelos`.
