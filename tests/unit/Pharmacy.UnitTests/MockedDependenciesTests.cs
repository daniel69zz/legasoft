using Moq;
using Pharmacy.Application.Abstractions;
using Pharmacy.Application.Cash;
using Pharmacy.Application.Contracts;
using Pharmacy.Application.Sales;
using Pharmacy.Application.Sync;
using Pharmacy.Domain.Cash;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Identity;
using Pharmacy.Domain.Inventory;
using Pharmacy.Domain.Sales;
using static Pharmacy.UnitTests.TestData;

namespace Pharmacy.UnitTests;

/// <summary>
/// Casos de uso de venta, anulación y caja probados con dependencias simuladas (Moq). Las demás
/// pruebas usan repositorios en memoria (<see cref="FakeStore"/>); aquí se verifica además cómo el
/// caso de uso usa cada dependencia: qué consulta, qué agrega y cuántas veces confirma la transacción.
/// </summary>
public class MockedDependenciesTests
{
    private readonly Mock<ICatalogRepository> _catalog = new();
    private readonly Mock<ISalesRepository> _sales = new();
    private readonly Mock<ICashRepository> _cash = new();
    private readonly Mock<IOutbox> _outbox = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IOperationalSettings> _settings = new();
    private readonly Mock<IClock> _clock = new();
    private readonly Mock<ICurrentUser> _user = new();

    private readonly Product _product = Product(price: 2.50m);
    private readonly List<Lot> _lots;

    public MockedDependenciesTests()
    {
        _lots = [Lot(_product, "PRONTO", 20, 4), Lot(_product, "TARDE", 300, 100)];

        _clock.SetupGet(c => c.Now).Returns(Now);
        _clock.SetupGet(c => c.Today).Returns(Today);
        ActAs(Roles.Cajero);

        _catalog.Setup(c => c.GetProductsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => [_product]);
        _catalog.Setup(c => c.GetLotsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => _lots);
        _sales.Setup(s => s.CountByDeviceAsync("PUESTO-01", It.IsAny<CancellationToken>())).ReturnsAsync(0);
    }

    private void ActAs(string role)
    {
        _user.SetupGet(u => u.UserName).Returns("usuario1");
        _user.SetupGet(u => u.Role).Returns(role);
        _user.SetupGet(u => u.DeviceId).Returns("PUESTO-01");
    }

    private void WithOpenCash() =>
        _cash.Setup(c => c.GetOpenAsync("PUESTO-01", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CashSession.Open(Guid.NewGuid(), "PUESTO-01", "usuario1", 100m, Now));

    private RegisterSaleHandler SaleHandler() => new(_catalog.Object, _sales.Object, _cash.Object, _outbox.Object,
        _unitOfWork.Object, _clock.Object, _user.Object, _settings.Object);

    private CashHandlers CashHandler() =>
        new(_cash.Object, _outbox.Object, _unitOfWork.Object, _clock.Object, _user.Object);

    [Fact]
    [Trait("JiraIssue", "SCRUM-62")]
    [Trait("Requirement", "RF-052")]
    public async Task Venta_sin_caja_abierta_no_consulta_el_catalogo_ni_confirma_nada()
    {
        _cash.Setup(c => c.GetOpenAsync("PUESTO-01", It.IsAny<CancellationToken>()))
            .ReturnsAsync((CashSession?)null);

        await Assert.ThrowsAsync<DomainException>(() =>
            SaleHandler().HandleAsync(new RegisterSaleCommand([new(_product.Id, 1)], 10m)));

        _catalog.Verify(c => c.GetProductsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _sales.Verify(s => s.Add(It.IsAny<Sale>()), Times.Never);
        _outbox.Verify(o => o.Add(It.IsAny<OutboxMessage>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-62")]
    [Trait("Requirement", "RF-046")]
    public async Task Venta_registra_un_movimiento_por_lote_un_evento_de_sincronizacion_y_una_sola_transaccion()
    {
        WithOpenCash();

        // 6 unidades: 4 del lote que vence primero (FEFO) y 2 del siguiente.
        var receipt = await SaleHandler().HandleAsync(new RegisterSaleCommand([new(_product.Id, 6)], 20m));

        Assert.Equal("PUESTO-01-000001", receipt.ReceiptNumber);
        Assert.Equal(15m, receipt.Total);
        _sales.Verify(s => s.Add(It.Is<Sale>(v => v.Total == 15m && v.Lines.Count == 2)), Times.Once);
        _catalog.Verify(c => c.AddMovement(It.Is<StockMovement>(m =>
            m.Type == StockMovementType.Venta && m.Quantity < 0)), Times.Exactly(2));
        _outbox.Verify(o => o.Add(It.Is<OutboxMessage>(m =>
            m.EventType == EventTypes.SaleCreated && m.DeviceId == "PUESTO-01")), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-30")]
    [Trait("Requirement", "RF-096")]
    public async Task Descuento_de_un_cajero_se_rechaza_sin_consultar_el_maximo_configurado()
    {
        WithOpenCash();

        await Assert.ThrowsAsync<DomainException>(() =>
            SaleHandler().HandleAsync(new RegisterSaleCommand([new(_product.Id, 4)], 20m, Discount: 1m)));

        _settings.Verify(s => s.GetMaxDiscountPercentAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-30")]
    [Trait("Requirement", "RF-096")]
    public async Task Descuento_mayor_al_maximo_que_configuro_el_administrador_se_rechaza()
    {
        ActAs(Roles.Farmaceutico);
        WithOpenCash();
        _settings.Setup(s => s.GetMaxDiscountPercentAsync(It.IsAny<CancellationToken>())).ReturnsAsync(10);

        // Subtotal 10 × 2,50 = Bs 25; el 10 % permite hasta Bs 2,50.
        var error = await Assert.ThrowsAsync<DomainException>(() =>
            SaleHandler().HandleAsync(new RegisterSaleCommand([new(_product.Id, 10)], 30m, Discount: 3m)));

        Assert.Contains("10 %", error.Message);
        _settings.Verify(s => s.GetMaxDiscountPercentAsync(It.IsAny<CancellationToken>()), Times.Once);
        _sales.Verify(s => s.Add(It.IsAny<Sale>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-30")]
    [Trait("Requirement", "RF-096")]
    public async Task Descuento_dentro_del_maximo_queda_aplicado_y_autorizado_por_el_farmaceutico()
    {
        ActAs(Roles.Farmaceutico);
        WithOpenCash();
        _settings.Setup(s => s.GetMaxDiscountPercentAsync(It.IsAny<CancellationToken>())).ReturnsAsync(10);

        var receipt = await SaleHandler().HandleAsync(
            new RegisterSaleCommand([new(_product.Id, 10)], 30m, Discount: 2.50m));

        Assert.Equal(22.50m, receipt.Total);
        _sales.Verify(s => s.Add(It.Is<Sale>(v => v.Discount == 2.50m && v.DiscountAuthorizedBy == "usuario1")),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-64")]
    [Trait("Requirement", "RF-048")]
    public async Task Anular_una_venta_inexistente_no_toca_la_caja_ni_el_stock()
    {
        _sales.Setup(s => s.GetAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Sale?)null);
        var handler = new VoidSaleHandler(_catalog.Object, _sales.Object, _cash.Object, _outbox.Object,
            _unitOfWork.Object, _clock.Object, _user.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new VoidSaleCommand(Guid.NewGuid(), "Error de cobro")));

        _cash.Verify(c => c.GetOpenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _catalog.Verify(c => c.AddMovement(It.IsAny<StockMovement>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-65")]
    [Trait("Requirement", "RF-052")]
    public async Task No_se_abre_una_segunda_caja_en_el_mismo_puesto()
    {
        WithOpenCash();

        await Assert.ThrowsAsync<DomainException>(() => CashHandler().OpenAsync(50m));

        _cash.Verify(c => c.Add(It.IsAny<CashSession>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-65")]
    [Trait("Requirement", "RF-052")]
    public async Task Abrir_caja_guarda_el_turno_y_lo_publica_para_sincronizar()
    {
        _cash.Setup(c => c.GetOpenAsync("PUESTO-01", It.IsAny<CancellationToken>()))
            .ReturnsAsync((CashSession?)null);
        _cash.Setup(c => c.GetLatestAsync("PUESTO-01", It.IsAny<CancellationToken>()))
            .ReturnsAsync((CashSession?)null);

        var session = await CashHandler().OpenAsync(150m);

        Assert.Equal(150m, session.OpeningAmount);
        _cash.Verify(c => c.Add(It.Is<CashSession>(s => s.DeviceId == "PUESTO-01" && s.OpeningAmount == 150m)),
            Times.Once);
        _outbox.Verify(o => o.Add(It.Is<OutboxMessage>(m => m.EventType == EventTypes.CashSessionOpened)),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
