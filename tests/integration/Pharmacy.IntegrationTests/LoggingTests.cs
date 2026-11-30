using System.Net;
using Business.Api;
using Microsoft.AspNetCore.Hosting;
using Pharmacy.Domain.Identity;

namespace Pharmacy.IntegrationTests;

/// <summary>
/// Logs del servicio: un rechazo por regla de negocio queda como advertencia (no como error con traza) y,
/// con <c>Logs:Directorio</c> configurado, los logs se escriben además en un archivo por servicio y por día.
/// </summary>
public class LoggingTests : IDisposable
{
    private readonly string _directorio = Path.Combine(Path.GetTempPath(), "farmacia-logs-" + Guid.NewGuid());

    private sealed class FactoryConLogs(string directorio) : ServiceFactory<BusinessDb, BusinessDb>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("Logs:Directorio", directorio);
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(_directorio)) Directory.Delete(_directorio, recursive: true);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-31")]
    [Trait("Requirement", "RF-068")]
    public async Task Un_rango_invertido_queda_como_advertencia_en_el_archivo_de_log()
    {
        using (var factory = new FactoryConLogs(_directorio))
        {
            var respuesta = await factory.ClientFor(Roles.Administrador, "admin")
                .GetAsync("/api/reports/operations/ventas?from=2026-12-01&to=2026-11-01");
            Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
            Assert.Contains("posterior", await respuesta.Content.ReadAsStringAsync());
        } // al cerrar el servicio, Serilog vacía y cierra el archivo

        var archivo = Assert.Single(Directory.GetFiles(_directorio, "business.api-*.log"));
        var log = await File.ReadAllTextAsync(archivo);
        Assert.Contains("WRN] ", log);
        Assert.Contains("/api/reports/operations/ventas rechazada (422)", log);
        Assert.DoesNotContain("ERR] ", log);
        Assert.DoesNotContain("responded 500", log);
    }
}
