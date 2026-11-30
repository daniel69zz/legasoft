using System.Net;
using Avalonia.Headless.XUnit;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Desktop.Services;

namespace Pharmacy.Desktop.UiTests;

/// <summary>
/// SCRUM-39 · HU-T04 (RNF-006): en el VPS el Gateway está detrás de nginx y Cloudflare. Si el Gateway se cae,
/// el proxy responde 502/503/504 (o 520 a 524 en Cloudflare) en lugar de cortar la conexión, y el puesto
/// debe tratarlo como un corte: seguir sin conexión y no mostrar un error del servidor.
/// </summary>
public class ServerUnavailableTests
{
    /// <summary>Simula el nginx del VPS con el Gateway detenido: responde siempre el mismo código, en HTML.</summary>
    private sealed class ProxyHandler(HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent("<html><body><h1>502 Bad Gateway</h1>nginx</body></html>"),
            });
    }

    private sealed class Factory(HttpStatusCode status) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) =>
            new(new ProxyHandler(status)) { BaseAddress = new Uri("https://farmacia.example") };
    }

    [Theory]
    [Trait("JiraIssue", "SCRUM-39")]
    [Trait("Requirement", "RNF-006")]
    [InlineData(502)]
    [InlineData(503)]
    [InlineData(504)]
    [InlineData(522)]
    public async Task Un_502_del_proxy_cuenta_como_sin_conexion(int codigo)
    {
        var session = new Session(new DesktopOptions());
        session.SetToken("token");
        var api = new ApiClient(new Factory((HttpStatusCode)codigo), session);

        var error = await Assert.ThrowsAsync<ApiException>(() => api.GetDashboardAsync());

        Assert.True(error.IsServerUnavailable);
        Assert.StartsWith("Sin conexión con el servidor", error.Message);
    }

    [Theory]
    [Trait("JiraIssue", "SCRUM-39")]
    [Trait("Requirement", "RNF-006")]
    [InlineData(400)]
    [InlineData(403)]
    [InlineData(422)]
    [InlineData(500)]
    public void Los_errores_de_los_servicios_no_cuentan_como_sin_conexion(int codigo) =>
        Assert.False(new ApiException(codigo, "error").IsServerUnavailable);

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-39")]
    [Trait("Requirement", "RNF-006")]
    public async Task Con_el_gateway_caido_el_login_pasa_al_ingreso_local()
    {
        var session = new Session(new DesktopOptions());
        var status = new SyncStatus();
        status.Update(online: true);
        var auth = new AuthService(new ApiClient(new Factory(HttpStatusCode.BadGateway), session), session, status,
            App.Services.GetRequiredService<IServiceScopeFactory>());

        var error = await auth.LoginAsync("usuario-que-nunca-entro", "clave");

        // Sin el arreglo, el 502 se mostraba como error del servidor y el puesto seguía «en línea».
        Assert.False(status.IsOnline);
        Assert.Contains("Sin conexión con el servidor", error);
    }
}
