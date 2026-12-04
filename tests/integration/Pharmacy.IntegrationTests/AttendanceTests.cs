using System.Net;
using System.Net.Http.Json;
using Identity.Api;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Contracts;
using Pharmacy.Domain.Identity;

namespace Pharmacy.IntegrationTests;

/// <summary>CP-RF-008: asistencia automática del cajero (SCRUM-12 · HU-04 y SCRUM-57 · HU-03.1).</summary>
public class AttendanceTests : IDisposable
{
    private const string Password = "Farmacia2026!";

    // 03/12/2026 09:15 en La Paz (13:15 UTC).
    private readonly AdjustableTime _time = new(new DateTimeOffset(2026, 12, 3, 9, 15, 0, AuthEndpoints.LaPaz));
    private readonly ServiceFactory<IdentityDb, IdentityDb> _factory;

    public AttendanceTests() =>
        _factory = new(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(_time);
        });

    public void Dispose() => _factory.Dispose();

    private Task<HttpResponseMessage> LoginAsync(string user, string password = Password, string device = "PUESTO-01") =>
        _factory.CreateClient().PostAsJsonAsync("/auth/login", new LoginRequest(user, password, device));

    private async Task<List<Attendance>> AttendanceAsync(DateOnly? day = null)
    {
        var query = day is null ? "" : $"?day={day:yyyy-MM-dd}";
        return (await _factory.ClientFor(Roles.Administrador, "admin")
            .GetFromJsonAsync<List<Attendance>>($"/api/attendance{query}"))!;
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-12")]
    [Trait("Requirement", "RF-008")]
    public async Task Login_correcto_registra_fecha_hora_y_equipo()
    {
        (await LoginAsync("cajero1")).EnsureSuccessStatusCode();

        var row = Assert.Single(await AttendanceAsync());
        Assert.Equal("cajero1", row.UserName);
        Assert.Equal("PUESTO-01", row.DeviceId);
        Assert.Equal(new DateOnly(2026, 12, 3), row.Day);
        Assert.Equal(_time.GetUtcNow(), row.FirstLoginAt);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-12")]
    [Trait("Requirement", "RF-008")]
    public async Task Login_rechazado_no_registra_asistencia()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync("cajero1", "otra-clave")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await LoginAsync("cajero1", device: "PUESTO-99")).StatusCode);

        Assert.Empty(await AttendanceAsync());
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-57")]
    [Trait("Requirement", "RF-008")]
    public async Task Los_siguientes_ingresos_del_dia_no_duplican_aunque_cambie_de_equipo()
    {
        var first = _time.GetUtcNow();
        (await LoginAsync("cajero1")).EnsureSuccessStatusCode();
        _time.Advance(TimeSpan.FromHours(3));
        (await LoginAsync("cajero1")).EnsureSuccessStatusCode();
        (await LoginAsync("cajero1", device: "PUESTO-02")).EnsureSuccessStatusCode();

        var row = Assert.Single(await AttendanceAsync());
        Assert.Equal(first, row.FirstLoginAt);
        Assert.Equal("PUESTO-01", row.DeviceId);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-12")]
    [Trait("JiraIssue", "SCRUM-57")]
    [Trait("Requirement", "RF-008")]
    public async Task El_dia_se_cuenta_con_la_hora_de_La_Paz()
    {
        // 03/12/2026 21:30 en La Paz ya es 04/12/2026 01:30 en UTC.
        _time.Set(new DateTimeOffset(2026, 12, 3, 21, 30, 0, AuthEndpoints.LaPaz));
        (await LoginAsync("cajero1")).EnsureSuccessStatusCode();

        // Por defecto el listado muestra el día actual de La Paz.
        Assert.Equal(new DateOnly(2026, 12, 3), Assert.Single(await AttendanceAsync()).Day);
        Assert.Empty(await AttendanceAsync(new DateOnly(2026, 12, 4)));

        // A la mañana siguiente es un día nuevo y se registra otra asistencia.
        _time.Set(new DateTimeOffset(2026, 12, 4, 8, 0, 0, AuthEndpoints.LaPaz));
        (await LoginAsync("cajero1")).EnsureSuccessStatusCode();
        Assert.Single(await AttendanceAsync(new DateOnly(2026, 12, 4)));
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-57")]
    [Trait("Requirement", "RF-006")]
    public async Task Otros_roles_entran_desde_cualquier_equipo_sin_asistencia_de_cajero()
    {
        (await LoginAsync("farmaceutico", device: "LAPTOP-PERSONAL")).EnsureSuccessStatusCode();

        Assert.Empty(await AttendanceAsync());
    }

    /// <summary>Reloj controlable para las pruebas.</summary>
    private sealed class AdjustableTime(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _now = start;
        public override DateTimeOffset GetUtcNow() => _now.ToUniversalTime();
        public void Set(DateTimeOffset value) => _now = value;
        public void Advance(TimeSpan delta) => _now += delta;
    }
}
