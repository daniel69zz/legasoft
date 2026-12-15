using System.Net.Http;
using System.Security.Authentication;
using Pharmacy.Desktop.Services;

namespace Pharmacy.Desktop.UiTests;

/// <summary>
/// SCRUM-39 · HU-T04 (RNF-006): cuando el puesto pasa a modo sin conexión queda registrada la causa real
/// (certificado, TLS, DNS o firewall), para diagnosticar un puesto que no llega al servidor.
/// </summary>
[Collection("ConnectionLog")]
public class ConnectionLogTests
{
    [Fact]
    [Trait("JiraIssue", "SCRUM-39")]
    [Trait("Requirement", "RNF-006")]
    public void Registra_la_causa_interna_una_sola_vez_hasta_recuperar_la_conexion()
    {
        var original = ConnectionLog.Folder;
        ConnectionLog.Folder = Path.Combine(Path.GetTempPath(), $"farmacia-log-{Guid.NewGuid():N}");
        try
        {
            ConnectionLog.Reset();
            // Marcador propio: otras pruebas de interfaz corren en paralelo y también pueden escribir.
            var mark = Guid.NewGuid().ToString("N");
            var error = new HttpRequestException($"The SSL connection could not be established {mark}.",
                new AuthenticationException("The remote certificate is invalid because of errors in the certificate chain: UntrustedRoot"));

            ConnectionLog.Write("inicio de sesión", error);
            ConnectionLog.Write("sincronización", error); // misma causa: no se repite
            ConnectionLog.Reset();                        // volvió la conexión
            ConnectionLog.Write("sincronización", new HttpRequestException($"No such host is known {mark}."));

            var lines = File.ReadAllLines(ConnectionLog.FilePath).Where(l => l.Contains(mark)).ToArray();
            Assert.Equal(2, lines.Length);
            Assert.Contains("[inicio de sesión] HttpRequestException", lines[0]);
            Assert.Contains("→ AuthenticationException: The remote certificate is invalid", lines[0]);
            Assert.Contains("UntrustedRoot", lines[0]);
            Assert.Contains("No such host is known", lines[1]);
        }
        finally
        {
            if (Directory.Exists(ConnectionLog.Folder)) Directory.Delete(ConnectionLog.Folder, recursive: true);
            ConnectionLog.Folder = original;
            ConnectionLog.Reset();
        }
    }
}
