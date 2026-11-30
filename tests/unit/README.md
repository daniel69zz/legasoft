# Pruebas unitarias

Pruebas que verifican de forma aislada componentes o funciones individuales.

**Herramientas:** xUnit y Moq. Cubren principalmente la lógica de dominio compartida
(`Pharmacy.Domain` y `Pharmacy.Application`): cálculo de ventas, regla FEFO,
bloqueo de lotes vencidos, reglas de stock y de caja. Objetivo de cobertura:
al menos 70 % en los servicios de negocio críticos (`RNF-007`).

Las dependencias de los casos de uso (repositorios, Outbox, unidad de trabajo, reloj y
usuario actual) se reemplazan de dos formas:

- **Repositorios en memoria** (`FakeStore`): para verificar el estado final, por ejemplo
  cuánto stock quedó en cada lote.
- **Objetos simulados con Moq** ([`MockedDependenciesTests.cs`](Pharmacy.UnitTests/MockedDependenciesTests.cs)):
  para verificar cómo el caso de uso usa cada dependencia, por ejemplo que una venta
  rechazada no confirma la transacción o que un descuento de un cajero se rechaza sin
  consultar el máximo configurado.

Proyecto: [`Pharmacy.UnitTests`](Pharmacy.UnitTests/).
