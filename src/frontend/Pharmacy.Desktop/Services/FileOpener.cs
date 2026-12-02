using System.Diagnostics;
using Pharmacy.Domain.Common;

namespace Pharmacy.Desktop.Services;

/// <summary>
/// SCRUM-27 · HU-17 (RF-067): abre un archivo generado por el puesto (factura, recibo o reporte) con la aplicación
/// predeterminada del sistema, desde donde se imprime. En Windows usa el visor asociado al PDF; en macOS, «open»;
/// en Linux, «xdg-open».
/// </summary>
public static class FileOpener
{
    /// <summary>Acción que abre el archivo; las pruebas la reemplazan para no lanzar el visor.</summary>
    public static Action<string> Launch { get; set; } = Default;

    public static void Open(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            throw new DomainException("El archivo ya no está en la carpeta de descargas. Vuelva a generarlo.");
        Launch(path);
    }

    private static void Default(string path)
    {
        var start = OperatingSystem.IsMacOS() ? new ProcessStartInfo("open", [path])
            : OperatingSystem.IsLinux() ? new ProcessStartInfo("xdg-open", [path])
            : new ProcessStartInfo(path) { UseShellExecute = true };
        using var _ = Process.Start(start);
    }
}
