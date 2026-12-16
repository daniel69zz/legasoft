using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Contracts;
using Pharmacy.Desktop.Services;
using Pharmacy.Domain.Inventory;

namespace Pharmacy.Desktop.UiTests;

/// <summary>
/// Repone en el backend LOCAL los lotes de demostración que consume la prueba del cajero. Cada corrida vende
/// 130 tabletas de paracetamol y las sincroniza, así que sin reposición el stock del servidor se agota y la
/// prueba falla con «Stock insuficiente». La reposición es un ajuste de inventario con motivo enviado por
/// sincronización (SCRUM-101 · HU-06.3, RF-014): queda en movimientos, auditoría y feed de lotes.
/// Nunca escribe en otro servidor que localhost (no se registran datos de prueba en producción).
/// </summary>
internal static class LocalStock
{
    /// <summary>Puesto con el que se envía la reposición; no altera la cola del puesto de la prueba.</summary>
    private const string Device = "PUESTO-02";
    private const string Reason = "Reposición automática del backend local para la prueba del cajero";

    /// <summary>Cantidades del catálogo de demostración (DemoCatalog).</summary>
    public static readonly IReadOnlyDictionary<string, int> CashierFlowLots = new Dictionary<string, int>
    {
        // La venta FEFO toma primero PCM-2401, que vence antes, y el resto de PCM-2409. El vencimiento de
        // PCM-2401 es 25 días después de creada la base: pasado ese plazo, la venta sale entera de PCM-2409.
        ["PCM-2401"] = 120,
        ["PCM-2409"] = 500,
        ["LOR-2402"] = 35,
    };

    /// <summary>Devuelve los lotes repuestos; vacío si no hay backend local o no hacía falta.</summary>
    public static async Task<IReadOnlyList<string>> EnsureAsync(IReadOnlyDictionary<string, int> targets)
    {
        var options = App.Services.GetRequiredService<DesktopOptions>();
        var gateway = new Uri(options.GatewayUrl);
        if (!gateway.IsLoopback) return [];

        using var http = new HttpClient { BaseAddress = gateway, Timeout = TimeSpan.FromSeconds(5) };
        LoginResponse? login;
        try
        {
            var response = await http.PostAsJsonAsync("/auth/login",
                new LoginRequest("farmaceutico", options.DemoPassword, Device));
            if (!response.IsSuccessStatusCode) return [];
            login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return [];   // sin backend local: la prueba corre sin conexión con el stock de demostración
        }
        http.DefaultRequestHeaders.Authorization = new("Bearer", login!.Token);

        var snapshot = await http.GetFromJsonAsync<LotPullResponse>("/sync/pull-lots?since=0&snapshot=true");
        var now = DateTimeOffset.UtcNow;
        var messages = snapshot!.Lots
            .GroupBy(l => l.LotId).Select(g => g.MaxBy(l => l.Sequence)!)
            .Where(l => targets.TryGetValue(l.LotNumber, out var target) && l.Quantity < target)
            .Select(l =>
            {
                var payload = new StockMovementPayload(Guid.NewGuid(), l.ProductId, l.LotId, l.LotNumber,
                    nameof(StockMovementType.Ajuste), targets[l.LotNumber] - l.Quantity, Reason, "farmaceutico", now);
                return new SyncEnvelope(Guid.NewGuid(), Device, SyncModules.Inventory,
                    EventTypes.StockMovementCreated, payload.MovementId, 1, now,
                    System.Text.Json.JsonSerializer.Serialize(payload, Pharmacy.Application.Sync.OutboxMessage.Json));
            })
            .ToList();
        if (messages.Count == 0) return [];

        var push = await http.PostAsJsonAsync("/sync/push", new PushRequest(Device, messages));
        push.EnsureSuccessStatusCode();
        var result = await push.Content.ReadFromJsonAsync<PushResponse>();
        var rejected = result!.Results.Where(r => r.Status != PushStatus.Accepted).ToList();
        if (rejected.Count > 0)
            throw new InvalidOperationException("El backend local rechazó la reposición: " +
                string.Join("; ", rejected.Select(r => r.Error)));
        return messages.Select(m => m.Payload).ToList();
    }
}
