# Clean Architecture en el Sistema de Gestión para Farmacéutica

Este documento explica cómo se organiza el código en capas según Clean Architecture
(regla de dependencias, puertos y adaptadores) y dónde se aplica cada parte. Amplía el
[ADR-004](adr/adr-004-logica-dominio-compartida.md), que decidió compartir
`Pharmacy.Domain` y `Pharmacy.Application` entre el puesto de caja y la nube.

## 1. Capas

```text
          ┌────────────────────────────────────────────────────────────┐
          │  Frameworks e infraestructura                              │
          │  Avalonia · EF Core (SQLite / PostgreSQL) · ASP.NET Core   │
          │  ┌──────────────────────────────────────────────────────┐  │
          │  │  Adaptadores                                         │  │
          │  │  ViewModels · LocalStore · ApiClient · SyncWorker ·  │  │
          │  │  endpoints minimal API · EventApplier                │  │
          │  │  ┌────────────────────────────────────────────────┐  │  │
          │  │  │  Aplicación (Pharmacy.Application)             │  │  │
          │  │  │  casos de uso, puertos, contratos y validación │  │  │
          │  │  │  ┌──────────────────────────────────────────┐  │  │  │
          │  │  │  │  Dominio (Pharmacy.Domain)               │  │  │  │
          │  │  │  │  entidades y reglas de negocio           │  │  │  │
          │  │  │  └──────────────────────────────────────────┘  │  │  │
          │  │  └────────────────────────────────────────────────┘  │  │
          │  └──────────────────────────────────────────────────────┘  │
          └────────────────────────────────────────────────────────────┘
             Las dependencias apuntan siempre hacia adentro.
```

| Capa | Proyecto | Contenido | Depende de |
| --- | --- | --- | --- |
| Dominio | `src/shared/Pharmacy.Domain` | Entidades y reglas: `Product`, `Lot`, `FefoAllocator`, `Sale`, `DiscountPolicy`, `SimulatedTaxes`, `CashSession`, `CashArqueo`, `Purchase`, `RolePermissions`… | Nada (ni paquetes NuGet ni otros proyectos) |
| Aplicación | `src/shared/Pharmacy.Application` | Casos de uso (`RegisterSaleHandler`, `VoidSaleHandler`, `AdjustStockHandler`, `CashHandlers`), puertos (`Abstractions/Interfaces.cs`), contratos (DTO) y validación | Solo `Pharmacy.Domain` y FluentValidation |
| Adaptadores e infraestructura del puesto | `src/frontend/Pharmacy.Desktop` | Vistas y ViewModels (MVVM), `LocalStore` (EF Core + SQLite), `ApiClient`, `SyncWorker`, `Session`; la composición está en `DesktopHost.cs` | Aplicación y Dominio |
| Adaptadores e infraestructura de la nube | `src/backend/*` | Endpoints minimal API, `BusinessDb` (EF Core + PostgreSQL), `EventApplier`, YARP, Serilog, JWT | Aplicación y Dominio |

## 2. Regla de dependencias

- `Pharmacy.Domain.csproj` no tiene referencias: no conoce EF Core, ASP.NET, Avalonia, HTTP
  ni la base de datos.
- `Pharmacy.Application.csproj` solo referencia a `Pharmacy.Domain` y a FluentValidation, que es
  una biblioteca de validación sin infraestructura.
- Las capas externas referencian a las internas y nunca al revés.

La regla **se verifica en la CI**. La prueba `ArchitectureTests`
(`tests/unit/Pharmacy.UnitTests`) falla si `Pharmacy.Domain` o `Pharmacy.Application`
llegan a referenciar EF Core, ASP.NET Core, Npgsql, SQLite, Avalonia, YARP o
`System.Net.Http`, o si el dominio referencia a la capa de aplicación.

## 3. Puertos y adaptadores

La capa de aplicación declara lo que necesita del exterior como interfaces (puertos), y
cada entorno las implementa (adaptadores):

| Puerto (`Pharmacy.Application.Abstractions`) | Para qué lo usa un caso de uso | Adaptador en el puesto |
| --- | --- | --- |
| `ICatalogRepository` | Leer productos y lotes para vender o ajustar stock | `LocalStore` (SQLite) |
| `ISalesRepository` | Guardar y anular ventas | `LocalStore` |
| `ICashRepository` | Sesión de caja abierta, egresos y cierre | `LocalStore` |
| `IOperationalSettings` | Parámetros (descuento máximo, umbral de vencimiento) | `LocalStore` |
| `IOutbox` | Registrar el evento que se sincronizará | `LocalStore` (tabla Outbox) |
| `IUnitOfWork` | Confirmar todo en una sola transacción | `LocalStore` |
| `ICurrentUser` | Usuario y puesto de la sesión | `Session` |
| `IClock` | Hora actual (se reemplaza en las pruebas) | `SystemClock` |

Por eso las pruebas unitarias de los casos de uso (`RegisterSaleHandlerTests`,
`AdjustStockHandlerTests`, `MockedDependenciesTests`) reemplazan los puertos con mocks
de Moq y no necesitan base de datos ni interfaz.

## 4. Flujo de una venta a través de las capas

1. **Vista → ViewModel** (`PosView` → `PosViewModel`): el cajero confirma el cobro.
2. **Caso de uso** (`RegisterSaleHandler`, capa de aplicación): valida el pedido, pide los
   lotes por `ICatalogRepository`, aplica las reglas del dominio y registra la venta y el
   evento por los puertos.
3. **Dominio** (`Sale`, `FefoAllocator`, `DiscountPolicy`): asigna lotes por FEFO,
   bloquea los vencidos, limita el descuento y calcula el total y el cambio.
4. **Adaptador** (`LocalStore`): guarda la venta y el evento del Outbox en SQLite dentro
   de una transacción (`IUnitOfWork`).
5. **Sincronización** (`SyncWorker` → Gateway → Sync Service → `EventApplier`): la nube
   aplica el mismo evento con las mismas entidades del dominio.

## 5. Alcance y decisiones pragmáticas

- **El núcleo compartido sigue Clean Architecture completa.** Dominio y aplicación no
  dependen de infraestructura, y el puesto de caja usa los casos de uso a través de los
  puertos.
- **Los servicios cloud son adaptadores delgados.** Los endpoints minimal API de
  `Business.Api` usan directamente las entidades y reglas de `Pharmacy.Domain`
  (`FefoAllocator`, `DiscountPolicy`, `Purchase`…) con un `DbContext` de EF Core, sin
  repositorios intermedios. Es una decisión consciente: cada servicio es pequeño, dueño
  de su schema (ADR-005 y ADR-006), y EF Core ya cumple el papel de repositorio y unidad
  de trabajo. Las reglas siguen estando en el dominio, no en los endpoints.
- **No hay un proyecto `Infrastructure` separado.** La infraestructura de cada entorno
  vive en su proyecto ejecutable (`Pharmacy.Desktop/Data`, `Business.Api/BusinessDb.cs`).
  Lo que se separa es el núcleo, que es lo que comparten ambos entornos.
