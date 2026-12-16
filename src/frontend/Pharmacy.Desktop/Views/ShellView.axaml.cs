using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Pharmacy.Desktop.ViewModels;

namespace Pharmacy.Desktop.Views;

public partial class ShellView : UserControl
{
    private TopLevel? _top;

    public ShellView() => InitializeComponent();

    /// <summary>
    /// Los atajos se escuchan en la ventana y no en esta vista: así funcionan aunque el foco no esté dentro
    /// del Shell (por ejemplo, justo después de iniciar sesión).
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _top = TopLevel.GetTopLevel(this);
        // Ctrl/Cmd+B antes que cualquier control; Esc solo si ningún control lo usó (p. ej. cerrar una lista).
        _top?.AddHandler(KeyDownEvent, OnShortcut, RoutingStrategies.Tunnel);
        _top?.AddHandler(KeyDownEvent, OnEscape, RoutingStrategies.Bubble);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _top?.RemoveHandler(KeyDownEvent, OnShortcut);
        _top?.RemoveHandler(KeyDownEvent, OnEscape);
        _top = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnShortcut(object? sender, KeyEventArgs e)
    {
        var modifier = e.KeyModifiers is KeyModifiers.Control or KeyModifiers.Meta;
        if (e.Key != Key.B || !modifier || DataContext is not ShellViewModel shell) return;
        shell.ToggleCompactCommand.Execute(null);
        e.Handled = true;
    }

    private void OnEscape(object? sender, KeyEventArgs e)
    {
        if (e.Handled || e.Key != Key.Escape || DataContext is not ShellViewModel shell) return;
        if (shell.Toasts is not { Items.Count: > 0 }) return;
        shell.DismissLastToastCommand.Execute(null);
        e.Handled = true;
    }
}
