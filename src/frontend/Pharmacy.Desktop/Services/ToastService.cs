using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Pharmacy.Desktop.Services;

/// <summary>Tono del mensaje flotante: define el ícono, el color y si se cierra solo.</summary>
public enum ToastTone { Exito, Info, Aviso, Error }

/// <summary>
/// Mensaje flotante (toast) que se muestra abajo a la izquierda del área de trabajo. Éxito e Info se cierran
/// solos; Aviso y Error quedan hasta que el usuario los cierra (guía de mensajes, propuesta UX/UI ronda 2).
/// </summary>
public sealed partial class ToastMessage : ObservableObject
{
    private readonly ToastService _owner;
    private readonly Func<Task>? _action;

    internal ToastMessage(ToastService owner, ToastTone tone, string title, string detail, string? actionText,
        Func<Task>? action, string? key)
    {
        _owner = owner;
        Tone = tone;
        Title = title;
        Detail = detail;
        ActionText = actionText ?? "";
        _action = action;
        Key = key;
    }

    public ToastTone Tone { get; }
    public string Title { get; }
    public string Detail { get; }
    public string ActionText { get; }

    /// <summary>Identifica mensajes de estado (por ejemplo, «sin conexión») para reemplazarlos o quitarlos.</summary>
    public string? Key { get; }

    public bool HasDetail => Detail.Length > 0;
    public bool HasAction => ActionText.Length > 0 && _action is not null;
    public bool IsSuccess => Tone == ToastTone.Exito;
    public bool IsInfo => Tone == ToastTone.Info;
    public bool IsWarning => Tone == ToastTone.Aviso;
    public bool IsError => Tone == ToastTone.Error;

    /// <summary>Éxito e Info se cierran solos; los avisos y errores esperan a que el usuario los lea.</summary>
    public bool AutoClose => Tone is ToastTone.Exito or ToastTone.Info;

    [RelayCommand]
    private void Close() => _owner.Dismiss(this);

    [RelayCommand]
    private async Task RunActionAsync()
    {
        _owner.Dismiss(this);
        if (_action is not null) await _action();
    }
}

/// <summary>Cola de mensajes flotantes del puesto (máximo 3 a la vez; el más nuevo abajo).</summary>
public sealed class ToastService
{
    public const int MaxVisible = 3;
    public static readonly TimeSpan DefaultDuration = TimeSpan.FromSeconds(5);

    private readonly TimeSpan _duration;

    public ToastService() : this(DefaultDuration) { }

    /// <summary>Permite acortar la duración en las pruebas.</summary>
    public ToastService(TimeSpan duration) => _duration = duration;

    public ObservableCollection<ToastMessage> Items { get; } = [];

    public ToastMessage Show(ToastTone tone, string title, string detail = "", string? actionText = null,
        Func<Task>? action = null, string? key = null)
    {
        var toast = new ToastMessage(this, tone, title, detail, actionText, action, key);
        OnUi(() =>
        {
            if (key is not null)
                foreach (var old in Items.Where(t => t.Key == key).ToList()) Items.Remove(old);
            Items.Add(toast);
            while (Items.Count > MaxVisible) Items.RemoveAt(0);
        });
        if (toast.AutoClose) _ = CloseLaterAsync(toast);
        return toast;
    }

    public ToastMessage Success(string title, string detail = "", string? actionText = null, Func<Task>? action = null) =>
        Show(ToastTone.Exito, title, detail, actionText, action);

    public ToastMessage Information(string title, string detail = "") => Show(ToastTone.Info, title, detail);

    public ToastMessage Warning(string title, string detail = "", string? key = null) =>
        Show(ToastTone.Aviso, title, detail, key: key);

    public ToastMessage Failure(string title, string detail = "") => Show(ToastTone.Error, title, detail);

    public void Dismiss(ToastMessage toast) => OnUi(() => Items.Remove(toast));

    /// <summary>Quita los mensajes de estado con esa clave (por ejemplo, el aviso de sin conexión al reconectar).</summary>
    public void DismissKey(string key) => OnUi(() =>
    {
        foreach (var old in Items.Where(t => t.Key == key).ToList()) Items.Remove(old);
    });

    private async Task CloseLaterAsync(ToastMessage toast)
    {
        await Task.Delay(_duration);
        Dismiss(toast);
    }

    private static void OnUi(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess()) action();
        else Dispatcher.UIThread.Post(action);
    }
}
