using CommunityToolkit.Mvvm.ComponentModel;
using FluentValidation;
using Pharmacy.Desktop.Services;
using Pharmacy.Domain.Common;

namespace Pharmacy.Desktop.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty] private string _error = "";
    [ObservableProperty] private string _info = "";
    [ObservableProperty] private bool _isBusy;

    /// <summary>
    /// Mensajes flotantes del área de trabajo. Los asigna el Shell al abrir la pantalla; sin él (pruebas o
    /// pantalla de inicio de sesión) los avisos se muestran en línea con <see cref="Info"/>.
    /// </summary>
    public ToastService? Toasts { get; set; }

    /// <summary>
    /// Avisa que una acción salió bien: como mensaje flotante si hay Shell, o en línea si no. Los errores de
    /// negocio y de validación siguen en línea (<see cref="Error"/>) para que no se pierdan de vista.
    /// </summary>
    protected void Notify(string title, string detail = "", ToastTone tone = ToastTone.Exito,
        string? actionText = null, Func<Task>? action = null)
    {
        if (Toasts is null)
        {
            Info = detail.Length == 0 ? title : $"{title} {detail}";
            return;
        }
        Info = "";
        Toasts.Show(tone, title, detail, actionText, action);
    }

    /// <summary>Ejecuta una acción mostrando los errores de negocio, validación o conexión en pantalla.</summary>
    protected async Task RunAsync(Func<Task> action, string? success = null)
    {
        Error = "";
        Info = "";
        IsBusy = true;
        try
        {
            await action();
            if (success is not null) Notify(success);
        }
        catch (DomainException e) { Error = e.Message; }
        catch (ValidationException e) { Error = string.Join(" ", e.Errors.Select(x => x.ErrorMessage).Distinct()); }
        catch (ApiException e) { Error = e.Message; }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            Error = "Esta función necesita conexión con el servidor.";
        }
        finally { IsBusy = false; }
    }
}
