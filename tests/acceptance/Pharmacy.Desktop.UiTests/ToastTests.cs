using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Pharmacy.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Desktop.Services;
using Pharmacy.Desktop.ViewModels;

namespace Pharmacy.Desktop.UiTests;

/// <summary>
/// Mensajes flotantes y menú compacto (propuesta UX/UI ronda 2): avisan el resultado de una operación sin
/// ocupar espacio en la pantalla. Se apoyan en la retroalimentación de la venta y la caja (RF-044, RF-058).
/// </summary>
public class ToastTests
{
    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-65")]
    [Trait("Requirement", "RF-044")]
    public async Task Exito_se_cierra_solo_y_aviso_queda_visible()
    {
        var toasts = new ToastService(TimeSpan.FromMilliseconds(50));
        var ok = toasts.Success("Venta registrada · Bs 12,00", "Recibo R-0001");
        var warning = toasts.Warning("Caja cerrada con diferencia de Bs -1,50");
        Assert.Equal(2, toasts.Items.Count);

        await Task.Delay(200);
        Dispatcher.UIThread.RunJobs();

        Assert.DoesNotContain(ok, toasts.Items);
        Assert.Contains(warning, toasts.Items);
        warning.CloseCommand.Execute(null);
        Assert.Empty(toasts.Items);
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-65")]
    [Trait("Requirement", "RF-044")]
    public void Muestra_como_maximo_tres_y_el_mas_nuevo_abajo()
    {
        var toasts = new ToastService();
        for (var i = 1; i <= 5; i++) toasts.Warning($"Aviso {i}");

        Assert.Equal(ToastService.MaxVisible, toasts.Items.Count);
        Assert.Equal(["Aviso 3", "Aviso 4", "Aviso 5"], toasts.Items.Select(t => t.Title));
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-35")]
    [Trait("Requirement", "RF-080")]
    public void El_aviso_de_conexion_se_reemplaza_en_lugar_de_acumularse()
    {
        var toasts = new ToastService();
        toasts.Warning("Trabajando sin conexión", key: "conexion");
        toasts.Warning("Trabajando sin conexión", key: "conexion");
        Assert.Single(toasts.Items);

        toasts.DismissKey("conexion");
        Assert.Empty(toasts.Items);
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-65")]
    [Trait("Requirement", "RF-044")]
    public async Task La_accion_del_mensaje_se_ejecuta_y_lo_cierra()
    {
        var toasts = new ToastService();
        var opened = false;
        var toast = toasts.Success("Recibo guardado", "recibo.pdf", "Abrir", () =>
        {
            opened = true;
            return Task.CompletedTask;
        });

        Assert.True(toast.HasAction);
        await toast.RunActionCommand.ExecuteAsync(null);

        Assert.True(opened);
        Assert.Empty(toasts.Items);
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-2")]
    [Trait("Requirement", "RF-001")]
    public async Task Ctrl_B_compacta_el_menu_y_Esc_cierra_el_ultimo_mensaje()
    {
        var main = App.Services.GetRequiredService<MainWindowViewModel>();
        if (main.Current is ShellViewModel open) open.LogoutCommand.Execute(null);   // otra prueba dejó sesión abierta
        var window = new MainWindow { DataContext = main, Width = 1440, Height = 900 };
        window.Show();
        var login = Assert.IsType<LoginViewModel>(main.Current);
        login.UserName = "farmaceutico";
        login.Password = "Farmacia2026!";
        await login.LoginCommand.ExecuteAsync(null);
        var shell = Assert.IsType<ShellViewModel>(main.Current);
        await Settle();
        Assert.NotNull(shell.Page);
        Assert.Same(App.Services.GetRequiredService<ToastService>(), shell.Page!.Toasts);

        var sidebar = window.GetVisualDescendants().OfType<Border>()
            .First(b => b.Parent is Grid g && Grid.GetColumn(b) == 0 && g.Parent is ShellView);
        Assert.Equal(252, sidebar.Bounds.Width);

        window.KeyPressQwerty(PhysicalKey.B, RawInputModifiers.Control);
        await Settle();
        Assert.True(shell.IsCompact);
        Assert.Equal(72, sidebar.Bounds.Width);
        shell.Toasts!.Warning("Aviso de prueba", "Queda hasta que se cierra.");
        await Settle();
        Capture(window, "09-menu-compacto");

        window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        await Settle();
        Assert.DoesNotContain(shell.Toasts.Items, t => t.Title == "Aviso de prueba");

        window.KeyPressQwerty(PhysicalKey.B, RawInputModifiers.Control);
        await Settle();
        Assert.False(shell.IsCompact);
        Assert.Equal(252, sidebar.Bounds.Width);
        shell.LogoutCommand.Execute(null);
        window.Close();
    }

    [AvaloniaFact]
    [Trait("JiraIssue", "SCRUM-35")]
    [Trait("Requirement", "RF-080")]
    public async Task Avisa_sin_conexion_y_la_reconexion_pero_no_el_primer_contacto()
    {
        var session = new Session(new DesktopOptions { DeviceId = "PUESTO-01" });
        session.SignIn("almacen", "Encargado de almacén", "Almacen", null, "x");
        var status = new SyncStatus();
        var toasts = new ToastService();
        var shell = new ShellViewModel(App.Services, session, status, toasts);

        status.Update(online: true);          // primera sincronización: no es una reconexión
        await Settle();
        Assert.Empty(toasts.Items);

        status.Update(online: false, pending: 2);
        await Settle();
        var offline = Assert.Single(toasts.Items);
        Assert.Equal("Trabajando sin conexión", offline.Title);
        Assert.False(offline.AutoClose);

        status.Update(online: true);
        await Settle();
        var back = Assert.Single(toasts.Items);   // el aviso se reemplaza, no se acumula
        Assert.Equal("Conexión recuperada", back.Title);
        Assert.Contains("2 operaciones", back.Detail);
        shell.LogoutCommand.Execute(null);
    }

    private static readonly string? Screenshots = Environment.GetEnvironmentVariable("SCREENSHOTS_DIR");

    private static async Task Settle()
    {
        for (var i = 0; i < 5; i++)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(60);
        }
    }

    private static void Capture(Window window, string name)
    {
        if (Screenshots is null) return;
        Directory.CreateDirectory(Screenshots);
        window.CaptureRenderedFrame()?.Save(Path.Combine(Screenshots, $"{name}.png"));
    }
}
