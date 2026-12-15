# Modelos BPMN

Modelos de procesos de negocio en notación BPMN, elaborados en TikZ.

| Archivo | Código |
| --- | --- |
| `bpmn-proceso.tex` | `LGS-MOD-BPMN-1` |

El documento (v1.0, 04/12/2026) modela los procesos de la farmacéutica a partir del
Documento 1 (entrevistas ENT-001, ENT-002 y VAL-001) y del sistema implementado:

1. **AS-IS — compras, inventario y gastos de preapertura:** cada área lleva su planilla
   Excel y la Contadora consolida a mano (24 a 48 h), con los hallazgos H-01 a H-04
   marcados sobre las tareas.
2. **Hallazgos:** cada problema observado, su consecuencia y cómo lo resuelve el TO-BE.
3. **TO-BE — abastecimiento:** alerta, comparación de precios, compra, recepción con lote,
   vencimiento y dañados, auditoría y publicación del lote a los puestos.
4. **TO-BE — venta en el punto de venta:** inicio de sesión en un puesto autorizado,
   apertura de caja, FEFO, receta, cobro en efectivo y sincronización por el Outbox.
5. **TO-BE — cierre y entrega de caja:** conteo por denominación, justificación de
   diferencias y conformidad del cajero entrante.
6. **Comparación AS-IS / TO-BE** y notación.

Elementos disponibles: `bpmninicio`, `bpmntarea`, `bpmngateway`,
`bpmnintermedio`, `bpmnfin`, `bpmnflujo`, `bpmnmensaje` y carriles
(`bpmncarril`), definidos en `docs/latex/legasoft-diagramas.sty`.

Compilar con `make modelos` desde la raíz del repositorio.
