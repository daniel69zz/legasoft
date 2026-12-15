using System.Text;

namespace Pharmacy.Desktop.Services;

/// <summary>
/// Registra en un archivo la causa real cuando el puesto pasa a modo sin conexión (DNS, firewall, certificado,
/// TLS, hora del equipo o servidor caído). En pantalla solo se ve «Sin conexión con el servidor»; este archivo
/// permite diagnosticar el puesto sin depurador:
/// Windows: %LOCALAPPDATA%\LegasoftFarmacia\conexion.log · macOS: ~/Library/Application Support/LegasoftFarmacia/conexion.log
/// </summary>
public static class ConnectionLog
{
    private const long MaxBytes = 512 * 1024;
    private static readonly object Gate = new();
    private static string? _lastMessage;

    /// <summary>Carpeta del archivo; las pruebas la cambian por una temporal.</summary>
    public static string Folder { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LegasoftFarmacia");

    public static string FilePath => Path.Combine(Folder, "conexion.log");

    public static void Write(string context, Exception error)
    {
        var detail = Describe(error);
        lock (Gate)
        {
            // El sincronizador reintenta cada pocos segundos: no se repite la misma causa una y otra vez.
            if (detail == _lastMessage) return;
            _lastMessage = detail;
            try
            {
                Directory.CreateDirectory(Folder);
                if (File.Exists(FilePath) && new FileInfo(FilePath).Length > MaxBytes) File.Delete(FilePath);
                File.AppendAllText(FilePath, $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} [{context}] {detail}{Environment.NewLine}");
            }
            catch (IOException) { } // el registro nunca debe impedir trabajar sin conexión
            catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>Al recuperar la conexión, la siguiente falla vuelve a quedar registrada.</summary>
    public static void Reset()
    {
        lock (Gate) _lastMessage = null;
    }

    /// <summary>Tipo y mensaje de la excepción y de sus causas internas (ahí suele estar el motivo real).</summary>
    public static string Describe(Exception error)
    {
        var text = new StringBuilder();
        for (var e = error; e is not null; e = e.InnerException)
        {
            if (text.Length > 0) text.Append(" → ");
            text.Append(e.GetType().Name).Append(": ").Append(e.Message);
        }
        return text.ToString();
    }
}
