using Avalonia.Headless.XUnit;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Desktop.Services;
using Pharmacy.Desktop.ViewModels;

namespace Pharmacy.Desktop.UiTests;

/// <summary>
/// SCRUM-27 · HU-17 (RF-067): el punto de venta abre el último PDF guardado (factura o recibo) en el visor del
/// sistema para imprimirlo. La prueba reemplaza el visor para no abrir ventanas.
/// </summary>
public class PrintInvoiceTests : IDisposable
{
    private readonly Action<string> _original = FileOpener.Launch;
    private readonly List<string> _opened = [];
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"factura-{Guid.NewGuid():N}.pdf");

    public PrintInvoiceTests() => FileOpener.Launch = _opened.Add;

    public void Dispose()
    {
        FileOpener.Launch = _original;
        if (File.Exists(_file)) File.Delete(_file);
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-27")]
    [Trait("Requirement", "RF-067")]
    public async Task Abre_el_ultimo_pdf_guardado_para_imprimirlo()
    {
        var pos = App.Services.GetRequiredService<PosViewModel>();
        Assert.False(pos.HasLastFile); // sin archivo guardado, el botón no se muestra

        await File.WriteAllBytesAsync(_file, "%PDF-1.4"u8.ToArray());
        pos.LastFile = _file;
        Assert.True(pos.HasLastFile);

        await pos.OpenLastFileCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(pos.Error), pos.Error);
        Assert.Equal([_file], _opened);
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-27")]
    [Trait("Requirement", "RF-067")]
    public async Task Si_el_pdf_ya_no_existe_avisa_sin_abrir_nada()
    {
        var pos = App.Services.GetRequiredService<PosViewModel>();
        pos.LastFile = _file; // nunca se creó

        await pos.OpenLastFileCommand.ExecuteAsync(null);

        Assert.Contains("ya no está en la carpeta de descargas", pos.Error);
        Assert.Empty(_opened);
    }
}
