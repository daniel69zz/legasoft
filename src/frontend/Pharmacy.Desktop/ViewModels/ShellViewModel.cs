using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Desktop.Services;
using Pharmacy.Domain.Identity;

namespace Pharmacy.Desktop.ViewModels;

public sealed record NavItem(string Title, string Subtitle, Permission Permission, Type ViewModel);

/// <summary>Área de trabajo con el menú dinámico según el rol (tarea T-17, RF-002).</summary>
public sealed partial class ShellViewModel : ViewModelBase
{
    private static readonly NavItem[] AllItems =
    [
        new("Punto de venta", "Ventas en efectivo", Permission.Ventas, typeof(PosViewModel)),
        new("Caja", "Apertura, egresos y cierre", Permission.Caja, typeof(CashViewModel)),
        new("Inventario", "Stock, lotes y alertas", Permission.Inventario, typeof(InventoryViewModel)),
        new("Catálogo", "Registro de medicamentos", Permission.Catalogo, typeof(CatalogViewModel)),
        new("Movimientos", "Historial general de inventario", Permission.Inventario, typeof(MovementsViewModel)), // SCRUM-123
        new("Compras", "Compras, recepción y precios", Permission.Compras, typeof(PurchasesViewModel)),          // SCRUM-19, 124, 125
        new("Proveedores", "Registro e historial de compras", Permission.Proveedores, typeof(SuppliersViewModel)), // SCRUM-18
        new("Clientes", "Registro e historial de compras", Permission.Clientes, typeof(CustomersViewModel)),       // SCRUM-28
        new("Reportes", "Dashboard, reportes y cierre diario", Permission.Reportes, typeof(ReportsViewModel)),
        new("Usuarios", "Usuarios y auditoría", Permission.Usuarios, typeof(UsersViewModel)),
        new("Parámetros", "Empresa, alertas y respaldos", Permission.Usuarios, typeof(SettingsViewModel)),                 // SCRUM-130
        new("Sincronización", "Outbox del puesto", Permission.Sincronizacion, typeof(SyncViewModel)),
    ];

    private readonly IServiceProvider _services;

    [ObservableProperty] private NavItem? _selected;
    [ObservableProperty] private ViewModelBase? _page;

    /// <summary>Modo enfoque: el menú lateral se reduce a íconos (Ctrl+B) y el área de trabajo gana espacio.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarWidth), nameof(IsExpanded))]
    private bool _isCompact;

    private bool _wasOnline;
    private bool _warnedOffline;   // «recuperada» solo después de haber avisado «sin conexión»

    public ShellViewModel(IServiceProvider services, Session session, SyncStatus status, ToastService toasts)
    {
        _services = services;
        Session = session;
        Status = status;
        Toasts = toasts;
        _wasOnline = status.IsOnline;
        status.PropertyChanged += OnStatusChanged;
        Items = AllItems.Where(i => RolePermissions.Has(session.Role, i.Permission)).ToList();
        Selected = Items.FirstOrDefault();
    }

    public Session Session { get; }
    public SyncStatus Status { get; }
    public double SidebarWidth => IsCompact ? 72 : 252;
    public bool IsExpanded => !IsCompact;
    public IReadOnlyList<NavItem> Items { get; }
    public string RoleLabel => Session.Role switch
    {
        Roles.GerenteGeneral => "Gerente General",
        Roles.GerenteOperaciones => "Gerente de Operaciones",
        Roles.Farmaceutico => "Farmacéutico",
        Roles.Almacen => "Almacén",
        var r => r,
    };

    public event Action? LoggedOut;

    partial void OnSelectedChanged(NavItem? value)
    {
        Page = value is null ? null : (ViewModelBase)_services.GetRequiredService(value.ViewModel);
        if (Page is not null) Page.Toasts = Toasts;
        if (Page is IActivatable activatable) _ = activatable.ActivateAsync();
    }

    [RelayCommand]
    private void ToggleCompact() => IsCompact = !IsCompact;

    [RelayCommand]
    private void DismissLastToast()
    {
        if (Toasts?.Items.LastOrDefault() is { } last) Toasts.Dismiss(last);
    }

    /// <summary>
    /// Avisa los cambios de conexión con mensajes flotantes: «sin conexión» queda visible mientras dure y, al
    /// volver la red, se reemplaza por «conexión recuperada» con lo que queda por enviar (RF-080, RNF-006).
    /// </summary>
    private void OnStatusChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SyncStatus.IsOnline) || Status.IsOnline == _wasOnline) return;
        _wasOnline = Status.IsOnline;
        if (Toasts is null) return;
        if (!Status.IsOnline)
        {
            Toasts.Warning("Trabajando sin conexión",
                "Las ventas y movimientos se guardan en este puesto y se envían solos al volver la red.", ConnectionKey);
            _warnedOffline = true;
            return;
        }
        // El estado arranca «sin conexión» hasta la primera sincronización: eso no es una reconexión.
        if (!_warnedOffline) return;
        _warnedOffline = false;
        Toasts.DismissKey(ConnectionKey);
        Toasts.Information("Conexión recuperada", Status.Pending == 0
            ? "Todo está sincronizado con el servidor."
            : $"Enviando {Status.Pending} operaciones pendientes del puesto.");
    }

    private const string ConnectionKey = "conexion";

    [RelayCommand]
    private void Logout()
    {
        Status.PropertyChanged -= OnStatusChanged;
        foreach (var toast in Toasts?.Items.ToList() ?? []) Toasts!.Dismiss(toast);
        Session.SignOut();
        LoggedOut?.Invoke();
    }
}

/// <summary>Página que carga sus datos al mostrarse.</summary>
public interface IActivatable
{
    Task ActivateAsync();
}
