using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Desktop.Services;
using Pharmacy.Desktop.ViewModels;

namespace Pharmacy.Desktop.UiTests;

/// <summary>
/// HU-01 (RF-001): la pantalla de inicio de sesión muestra el puesto y el servidor sin detalles técnicos, y solo
/// con el backend de desarrollo (localhost) muestra los usuarios de demostración.
/// </summary>
public class LoginScreenTests
{
    [AvaloniaFact]
    [Trait("Requirement", "RF-001")]
    public void En_produccion_muestra_el_sitio_y_oculta_los_usuarios_de_demostracion()
    {
        var login = Login(new DesktopOptions { GatewayUrl = "https://farmacia.bell7738.com", DeviceId = "PUESTO-02" });

        Assert.Equal("PUESTO-02", login.DeviceId);
        Assert.Equal("farmacia.bell7738.com", login.Server);
        Assert.False(login.IsDevelopment);
    }

    [AvaloniaFact]
    [Trait("Requirement", "RF-001")]
    public void Con_el_backend_local_avisa_que_es_desarrollo()
    {
        var login = Login(new DesktopOptions { GatewayUrl = "http://localhost:5100" });

        Assert.Equal("servidor local de desarrollo", login.Server);
        Assert.True(login.IsDevelopment);
    }

    /// <summary>
    /// Con SCREENSHOTS_DIR definido guarda la pantalla tal como la ve un puesto de producción (captura
    /// 01-inicio-sesion del manual de usuario). No inicia sesión: no toca el servidor.
    /// </summary>
    [AvaloniaFact]
    [Trait("Requirement", "RF-001")]
    public async Task La_pantalla_de_produccion_se_dibuja_sin_el_recuadro_de_demostracion()
    {
        var login = Login(new DesktopOptions { GatewayUrl = "https://farmacia.bell7738.com", DeviceId = "PUESTO-01" });
        var window = new Window
        {
            Width = 1440, Height = 900, Content = new Views.LoginView { DataContext = login },
            Background = (Avalonia.Media.IBrush)Avalonia.Application.Current!.FindResource("Canvas")!, // como MainWindow
        };
        window.Show();
        for (var i = 0; i < 5; i++)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(60);
        }

        var texts = window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text ?? "");
        Assert.DoesNotContain(texts, t => t.Contains("demostración"));

        var folder = Environment.GetEnvironmentVariable("SCREENSHOTS_DIR");
        if (folder is null) return;
        Directory.CreateDirectory(folder);
        window.CaptureRenderedFrame()?.Save(Path.Combine(folder, "01-inicio-sesion.png"));
    }

    private static LoginViewModel Login(DesktopOptions options) =>
        new(App.Services.GetRequiredService<AuthService>(), options);
}
