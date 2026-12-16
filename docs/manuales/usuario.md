# Manual de usuario

**Sistema de Gestión para Farmacéutica** · Volumen II de la documentación · Legasoft

Este manual explica, paso a paso y por rol, cómo usar la aplicación de escritorio de la
farmacia: iniciar sesión, vender, manejar la caja, mantener el catálogo y el inventario,
registrar compras, administrar usuarios y obtener reportes. Al final hay una tabla con los
mensajes más comunes y qué hacer en cada caso.

## 1. Antes de empezar

### 1.1 Qué es el sistema

La aplicación se instala en cada **puesto** de la farmacia (cada caja o computadora). Cada
puesto guarda sus datos en su propio equipo y los envía a un servidor central, que los junta
para la gerencia y la contabilidad. Por eso **se puede seguir vendiendo aunque se corte
Internet**: las operaciones quedan guardadas en el puesto y se envían solas cuando vuelve la
conexión.

### 1.2 Roles y pantallas

Cada usuario tiene un rol, y el menú de la izquierda muestra solo las pantallas de su rol.

| Rol | Pantallas |
| --- | --- |
| Cajero | Punto de venta, Caja, Clientes, Sincronización |
| Farmacéutico | Punto de venta, Inventario, Catálogo, Movimientos, Clientes |
| Gerente de Operaciones | Inventario, Catálogo, Movimientos, Compras, Reportes |
| Gerente General | Inventario, Movimientos, Reportes |
| Contadora | Caja, Reportes |
| Encargado de almacén | Inventario, Movimientos |
| Administrador | Todas, incluidas Proveedores, Usuarios y Parámetros |

### 1.3 Indicador de conexión

Arriba a la derecha de cada pantalla aparece el estado del puesto:

- **En línea · todo sincronizado**: el puesto está conectado y no tiene nada pendiente.
- **En línea · N pendientes**: hay operaciones que todavía se están enviando.
- **Sin conexión**: el puesto trabaja solo. Puede vender, abrir y cerrar caja e
  inventariar; lo que hizo se envía al volver la conexión.

### 1.4 Mensajes flotantes y menú compacto

- Cuando una operación sale bien (venta, apertura o cierre de caja, egreso, arqueo,
  descargas), el resultado aparece como un **mensaje flotante** abajo a la izquierda, con
  el dato clave (por ejemplo, «Venta registrada · Bs 66,50» con el recibo y el cambio).
  Algunos traen un botón de acción, como **Recibo** o **Abrir**.
- Los mensajes de éxito se cierran solos a los 5 segundos. Los **avisos** (caja con
  diferencia, compra recibida con diferencias, trabajo sin conexión) quedan hasta que pulse
  **×** o la tecla **Esc**. Se muestran como máximo tres a la vez.
- Los errores de datos (un campo vacío, una receta vencida) siguen apareciendo en la misma
  pantalla, junto al formulario.
- Al perder la conexión aparece «Trabajando sin conexión»; al volver, «Conexión
  recuperada» con lo que queda por enviar.
- **Ctrl+B** (o el botón del panel junto al título) reduce el menú lateral a íconos para
  ganar espacio; el nombre de cada opción aparece al pasar el mouse. Vuelva a pulsarlo
  para ver el menú completo.

![Menú compacto con un aviso abajo a la izquierda](capturas/15-menu-compacto.png)

## 2. Iniciar sesión

![Pantalla de inicio de sesión](capturas/01-inicio-sesion.png)

1. Escriba su **Usuario** y su **Contraseña**.
2. Pulse **Ingresar**.

Debajo del título se ve el puesto (por ejemplo, `PUESTO-01`) y el servidor al que se conecta.

- Los **cajeros** y el **administrador** solo pueden entrar desde equipos autorizados.
- El primer inicio de sesión del día de un cajero registra su **asistencia** automáticamente.
- Después de **5 intentos fallidos** en 15 minutos, la cuenta se bloquea durante 15 minutos.
- **Sin conexión**, solo pueden entrar los usuarios que ya iniciaron sesión antes en ese puesto.

Para salir, pulse **Cerrar sesión**, abajo a la izquierda.

## 3. Cajero

### 3.1 Abrir la caja

Antes de vender hay que abrir la caja del turno.

![Pantalla de caja](capturas/02-caja.png)

1. En el menú, entre en **Caja**.
2. En **Monto inicial en efectivo** escriba con cuánto dinero empieza la caja.
3. Pulse **Abrir caja**.

Arriba se ven el monto inicial, las ventas, los egresos y el **esperado en caja**.

**Si aparece "Entrega de caja" en lugar de la apertura:** el cajero anterior le entregó la
caja y debe confirmarla. Escriba el **Monto recibido (Bs)**, marque **Estoy conforme con el
efectivo recibido** y pulse **Confirmar entrega**. La caja queda abierta a su nombre.

### 3.2 Registrar una venta

![Venta en curso](capturas/03-venta-carrito.png)

1. Entre en **Punto de venta**.
2. Busque el producto por nombre, código, principio activo o categoría. Al lado de cada uno
   se ve el precio y el stock disponible ("153 u.").
3. Pulse **Agregar**. Ajuste la cantidad con **−** y **+**, o quite el producto con **Quitar**.
4. Si algún producto dice **Receta**, complete el **N.º de receta**, la fecha en que se
   **emitió**, el **Médico** y el **Paciente**. La receta vale 30 días.
5. Si el cliente quiere factura, escriba su nombre y **NIT / CI** (o búsquelo con **Buscar**).
6. Toque el billete con que paga el cliente (**Bs 10**, **20**, **50**, **100** o **200**) o
   **Exacto**; si es otro monto, escríbalo en el campo de abajo. El sistema muestra en verde el
   **Cambio a entregar**, o cuánto **falta** si el dinero no alcanza.
7. Pulse **Cobrar y emitir recibo**.

![Venta registrada con su recibo](capturas/04-venta-recibo.png)

El recibo aparece a la derecha. El sistema descuenta el stock de los lotes que vencen
primero (regla FEFO) y nunca vende lotes vencidos.

**Descuentos:** solo el farmacéutico, el gerente general y el administrador pueden aplicarlos,
y hasta el máximo configurado (20 % por defecto). Para esos roles aparece el campo
**Descuento autorizado**: escriba el monto antes de cobrar; queda registrado con su usuario.

**En "Últimas ventas del puesto"** puede:
- **Recibo**: descargar el recibo en PDF.
- **Factura**: emitir la factura simulada, con el nombre y el NIT/CI del cliente. Muestra el
  IVA (13 %) incluido y el IT (3 %) de forma simulada; no tiene validez fiscal.
- **Abrir para imprimir**: aparece después de guardar una factura o un recibo. Abre el PDF en
  el visor del equipo, desde donde se imprime.
- **Anular**: escriba primero el **Motivo de anulación** y pulse **Anular**. El stock vuelve
  a su lote y se registra la salida de caja.
- **Descargar los recibos del período (PDF)**: elija las fechas y descargue todos los recibos.

### 3.3 Egresos, arqueo y cierre de caja

En **Caja**, con la caja abierta:

- **Registrar egreso**: escriba el **Monto**, elija la categoría, escriba el **Motivo** y
  pulse **Registrar egreso**. No se permite dejar la caja en negativo.
- **Arqueo durante el turno**: cuente los billetes y monedas en **Cierre con conteo por
  denominación**, escriba una nota si quiere y pulse **Registrar arqueo**. La caja sigue
  abierta.
- **Cerrar caja**: cuente el efectivo por denominación. Si el conteo no coincide con el
  esperado, la **Justificación** es obligatoria. Pulse **Cerrar caja**.
- **Entregar la caja a otro cajero**: después de cerrar, elija el **Cajero entrante** y
  pulse **Entregar**. El otro cajero debe confirmar el monto al iniciar su turno.

### 3.4 Clientes

![Clientes](capturas/05-clientes.png)

En **Clientes** se registra a los clientes frecuentes con su nombre y NIT/CI (solo números,
5 a 15 dígitos) y se consulta su **historial de compras**. Pulse **Nuevo**, complete los
datos y pulse **Guardar**.

### 3.5 Sincronización

![Sincronización](capturas/06-sincronizacion.png)

En **Sincronización** se ve qué envió el puesto al servidor y qué recibió. Normalmente no
hace falta hacer nada: el puesto sincroniza solo cada pocos segundos. Si quiere enviar todo
de inmediato, pulse **Sincronizar ahora**.

## 4. Farmacéutico

### 4.1 Catálogo de medicamentos

![Catálogo](capturas/07-catalogo.png)

1. En **Catálogo**, pulse **Nuevo**.
2. Escriba el código, el nombre comercial, el principio activo (la sustancia que hace efecto,
   por ejemplo «paracetamol») y la concentración. Elija de las listas la **Presentación**, el
   **Laboratorio**, la **Categoría** y la **Ubicación**, y escriba el precio de venta y el stock
   mínimo.
3. Marque **Requiere receta médica** si corresponde.
4. Pulse **Guardar**.

El código no se puede repetir. Un medicamento desactivado deja de aparecer en el punto de
venta, pero conserva su historial.

### 4.2 Inventario

![Inventario](capturas/08-inventario.png)

En **Inventario** se ve el stock de cada producto, su ubicación y su stock mínimo. A la
derecha están las alertas:

- **Vencimientos**: lotes que vencen dentro del umbral configurado (60 días por defecto).
- **Stock mínimo alcanzado**: productos que hay que reponer.

Al elegir un producto se ve su **stock por lote** y su **historial de movimientos**. Para
corregir el stock use **Movimiento manual**: elija el tipo (entrada, salida, ajuste o retiro
de vencidos y dañados), el lote, la **Cantidad** y el **Motivo (obligatorio)**, y pulse
**Registrar movimiento**. Todo queda registrado con su usuario y motivo.

## 5. Gerente de Operaciones

### 5.1 Compras y recepción

![Compras](capturas/09-compras.png)

**Registrar una compra:**
1. En **Compras**, en **Nueva compra**, elija el **Proveedor**.
2. Elija cada **Producto del catálogo**, su cantidad y su costo unitario, y pulse **Agregar**.
3. Pulse **Registrar compra**. Queda como *Pendiente*.

**Recibir la mercadería:** elija la compra pendiente y, por cada línea, escriba el **N.º de
lote**, la fecha de vencimiento, la cantidad recibida en buen estado y la dañada. Pulse
**Confirmar recepción**. Solo lo recibido en buen estado entra al inventario, con su lote.

**Precios por proveedor:** escriba el **Precio (Bs)** de un producto para un proveedor y
pulse **Registrar precio**. El sistema guarda el historial y permite comparar qué proveedor
ofrece el mejor precio.

### 5.2 Movimientos

![Movimientos](capturas/10-movimientos.png)

**Movimientos** muestra el historial general de inventario (ventas, compras, ajustes y
retiros) con fecha, producto, lote, cantidad, motivo y usuario. Filtre por fechas y tipo y
pulse **Consultar**.

## 6. Administrador

### 6.1 Usuarios

![Usuarios](capturas/11-usuarios.png)

- **Registrar usuario**: escriba el **Usuario**, el **Nombre completo**, la **Contraseña
  inicial (mín. 8)**, elija el rol y pulse **Registrar**.
- **Editar**: cambie el nombre o el rol y pulse **Guardar cambios**.
- **Activar / desactivar**: un usuario desactivado no puede iniciar sesión.

Abajo está la **Auditoría de usuarios y permisos**: altas, cambios y accesos rechazados.

### 6.2 Proveedores

![Proveedores](capturas/12-proveedores.png)

Registre proveedores con su NIT, razón social, teléfono, contacto, correo y dirección, y
pulse **Guardar**. Al elegir un proveedor se ven los productos que suministra y su historial
de compras.

### 6.3 Parámetros y respaldos

![Parámetros](capturas/13-parametros.png)

- **Parámetros operativos de inventario**: umbral de alerta de vencimiento, frecuencia de
  las alertas por correo y descuento máximo. Pulse **Guardar parámetros**.
- **Empresa y sucursal**: datos que aparecen en recibos, reportes y facturas. Pulse
  **Guardar datos de la empresa**.
- **Sucursal de cada puesto**: escriba el puesto y la sucursal y pulse **Asignar**.
- **Respaldos**: el servidor genera un respaldo automático cada día. Pulse **Generar
  respaldo ahora** para uno a pedido. Para **recuperar** un respaldo, elíjalo, marque
  **Entiendo que la recuperación reemplaza la información actual** y pulse **Recuperar el
  respaldo elegido**. Antes de recuperar, el sistema guarda el estado actual.

## 7. Gerente General y Contadora: reportes

![Reportes](capturas/14-reportes.png)

En **Reportes**:

- **Indicadores**: ventas del día y de los últimos 7 días, productos en stock mínimo, lotes
  por vencer y cierres con diferencia.
- **Ventas por cajero**: comparativo por día, semana o mes.
- **Reportes operativos**: elija el tipo (ventas, compras, inventario, stock bajo,
  vencimientos o cierre diario), las fechas y, si quiere, la sucursal, y pulse **Ver
  reporte**. Se puede descargar en **Excel** o **PDF**.
- **Exportar a Excel**: ventas, egresos y cierres de caja del período en un solo archivo.
- **Facturas simuladas emitidas**: elija las fechas y, si quiere, busque por cliente, NIT/CI
  o número de venta. **Abrir para imprimir** descarga la factura y la abre en el visor.
- **Auditoría de operaciones críticas**: filtre por fechas, usuario u operación y pulse
  **Filtrar**.

Los reportes necesitan conexión, porque se arman con los datos de todos los puestos.

### 7.1 Panel web de administración y KPIs

La gerencia, la contadora y el gerente de operaciones también pueden consultar los
indicadores desde cualquier navegador, sin instalar nada, en
**https://panel.bell7738.com** (en una instalación local, `http://localhost:5200`).
Se entra con el mismo usuario y contraseña del sistema.

| Página | Qué muestra | Roles |
| --- | --- | --- |
| Resumen | Ventas de hoy, ticket promedio, ventas de 7 días, stock bajo, lotes por vencer y vencidos, cierres con diferencia; gráfico de ventas por día, semana o mes y ranking por cajero | Gerencia, Contadora, Operaciones |
| Cierres de caja | Últimos 100 cierres con diferencia, justificación y entrega; faltantes y sobrantes del mes | Gerencia, Contadora, Operaciones |
| Alertas de inventario | Stock bajo y vencimientos, con descarga en Excel | Gerencia, Contadora, Operaciones |
| Reportes | Los mismos reportes operativos del puesto, en pantalla, Excel o PDF | Gerencia, Contadora, Operaciones |
| Facturas | Facturas simuladas del período, con descarga en PDF | Gerencia, Contadora, Operaciones |
| Sucursales | Puestos de cada sucursal y su resumen del período | Gerencia, Contadora, Operaciones |
| Asistencia | Primer ingreso del día de cada cajero | Gerente General |
| Auditoría | Bitácora de operaciones críticas | Gerente General, Contadora |

- El panel solo **consulta**: las ventas, la caja, los usuarios y los parámetros se siguen
  manejando desde el puesto.
- Los cajeros y el **Administrador** no entran al panel: trabajan desde su puesto
  autorizado, en la app de escritorio (RF-006 y RF-007). Los usuarios, los equipos y los
  parámetros se administran desde el puesto del Administrador.
- La sesión dura lo mismo que en el puesto y se cierra al cerrar la pestaña.

## 8. Mensajes comunes

| Mensaje | Qué significa | Qué hacer |
| --- | --- | --- |
| Abra la caja antes de registrar ventas | No hay caja abierta en el puesto | Entre en **Caja** y ábrala (sección 3.1) |
| Hay una entrega de caja pendiente | El cajero anterior entregó la caja y nadie la confirmó | El cajero que la recibe confirma el monto (sección 3.1) |
| Sin conexión con el servidor | No hay Internet o el servidor no responde | Siga trabajando; se sincroniza solo al volver la conexión |
| Cuenta bloqueada temporalmente | 5 contraseñas incorrectas en 15 minutos | Espere 15 minutos o pida ayuda al administrador |
| Equipo no autorizado | El puesto no está habilitado para ese usuario | El administrador debe autorizar el equipo |
| La venta incluye medicamentos que requieren receta | Falta completar la receta | Complete número, fecha, médico y paciente |
| La receta venció | La receta tiene más de 30 días | Pida una receta vigente |
| El efectivo recibido no cubre el total | El dinero no alcanza | Cobre lo que indica "faltan Bs …" |
| No tiene permiso para aplicar descuentos | El rol no autoriza descuentos | Pida al farmacéutico o a la gerencia que aplique el descuento |
| La fecha inicial es posterior a la fecha final | Las fechas del reporte están al revés | Corrija el rango de fechas |
| La venta todavía no llegó al servidor | Se pidió la factura de una venta no sincronizada | Pulse **Sincronizar ahora** e intente de nuevo |
