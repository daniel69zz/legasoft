using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pharmacy.Application.Cash;
using Pharmacy.Application.Contracts;
using Pharmacy.Desktop.Services;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Cash;
using Pharmacy.Domain.Identity;

namespace Pharmacy.Desktop.ViewModels;

public sealed partial class DenominationEntry(decimal value, Action changed) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    private decimal? _count;

    public decimal Value { get; } = value;
    public string Label => CashDenominations.IsBill(Value) ? $"Billete Bs {Value:0}" : $"Moneda Bs {Value:0.##}";
    public decimal Subtotal => Value * (Count ?? 0);

    partial void OnCountChanged(decimal? value) => changed();
}

public sealed record MovementRow(DateTimeOffset OccurredAt, string Type, string Detail, decimal SignedAmount);

/// <summary>SCRUM-25 · HU-15 (RF-056): arqueo hecho en el turno.</summary>
public sealed record ArqueoRow(DateTimeOffset OccurredAt, decimal Expected, decimal Counted, decimal Difference,
    string Note);

/// <summary>Caja del puesto (RF-052 a RF-060, RF-106): apertura, egresos y cierre por denominación.</summary>
public sealed partial class CashViewModel : ViewModelBase, IActivatable
{
    public static readonly string[] ExpenseCategories = ["Insumos", "Servicios básicos", "Transporte", "Limpieza", "Otros"];

    private readonly Operations _operations;

    [ObservableProperty] private bool _isOpen;
    [ObservableProperty] private decimal? _openingAmount = 200;
    [ObservableProperty] private decimal _openingShown;
    [ObservableProperty] private decimal _salesTotal;
    [ObservableProperty] private decimal _expensesTotal;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(Difference))] private decimal _expected;
    [ObservableProperty] private decimal? _expenseAmount;
    [ObservableProperty] private string _expenseReason = "";
    [ObservableProperty] private string _expenseCategory = ExpenseCategories[0];
    [ObservableProperty] private string _justification = "";
    [ObservableProperty] private string _closingReport = "";
    [ObservableProperty] private string _arqueoNote = "";

    // SCRUM-126 · HU-16.2 (RF-061, RF-062): entrega de caja al cajero entrante.
    [ObservableProperty] private bool _canHandover;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(CanOpen))] private bool _isHandoverPending;
    [ObservableProperty] private bool _canConfirmHandover;
    [ObservableProperty] private string _handoverStatus = "";
    [ObservableProperty] private string? _incomingCashier;
    [ObservableProperty] private decimal? _receivedAmount;
    [ObservableProperty] private bool _agrees = true;

    public ObservableCollection<string> Cashiers { get; } = [];

    /// <summary>Con una entrega pendiente (RF-062) no se ofrece abrir caja.</summary>
    public bool CanOpen => !IsOpen && !IsHandoverPending;

    partial void OnIsOpenChanged(bool value) => OnPropertyChanged(nameof(CanOpen));

    private readonly Session _session;

    public CashViewModel(Operations operations, Session session)
    {
        _operations = operations;
        _session = session;
        foreach (var d in CashDenominations.All) Denominations.Add(new DenominationEntry(d, CountChanged));
    }

    public string[] Categories => ExpenseCategories;
    public ObservableCollection<DenominationEntry> Denominations { get; } = [];
    public ObservableCollection<MovementRow> Movements { get; } = [];
    public ObservableCollection<ArqueoRow> Arqueos { get; } = [];
    public decimal Counted => Denominations.Sum(d => d.Subtotal);
    public decimal Difference => Counted - Expected;

    public Task ActivateAsync() => RunAsync(LoadAsync);

    private async Task LoadAsync()
    {
        var session = await _operations.RunAsync<CashHandlers, CashSession?>(h => h.GetOpenAsync());
        IsOpen = session is not null;
        Movements.Clear();
        Arqueos.Clear();
        await LoadHandoverAsync(session is null);
        if (session is null) return;

        OpeningShown = session.OpeningAmount;
        SalesTotal = session.SalesTotal;
        ExpensesTotal = session.ExpensesTotal;
        Expected = session.ExpectedAmount;
        foreach (var m in session.Movements.OrderByDescending(m => m.OccurredAt))
            Movements.Add(new MovementRow(m.OccurredAt, m.Type.ToString(),
                m.Type == CashMovementType.Egreso ? $"{m.Category}: {m.Reason}" : m.Reason, m.SignedAmount));
        foreach (var a in session.Arqueos.OrderByDescending(a => a.OccurredAt))
            Arqueos.Add(new ArqueoRow(a.OccurredAt, a.ExpectedAmount, a.CountedAmount, a.Difference, a.Note));
    }

    /// <summary>Estado de la entrega según el último turno del puesto y el usuario conectado.</summary>
    private async Task LoadHandoverAsync(bool closed)
    {
        var me = _session.UserName;
        var latest = closed ? await _operations.RunAsync<CashHandlers, CashSession?>(h => h.GetLatestAsync()) : null;
        CanHandover = latest is { Status: CashSessionStatus.Cerrada } && latest.CashierName == me;
        IsHandoverPending = latest is { Status: CashSessionStatus.EntregaPendiente };
        CanConfirmHandover = IsHandoverPending && latest!.HandoverTo == me;
        HandoverStatus = latest switch
        {
            { Status: CashSessionStatus.EntregaPendiente } p when p.HandoverTo == me =>
                $"{p.CashierName} le entrega la caja con Bs {p.CountedAmount:N2} contados. Cuente el efectivo y confirme.",
            { Status: CashSessionStatus.EntregaPendiente } p =>
                $"Entrega pendiente: {p.HandoverTo} debe confirmar Bs {p.CountedAmount:N2} antes de abrir caja (RF-062).",
            { Status: CashSessionStatus.Entregada } p =>
                $"Último turno entregado por {p.CashierName} a {p.HandoverTo} (Bs {p.HandoverReceivedAmount:N2}).",
            _ => "",
        };

        if (!CanHandover) return;
        var cashiers = await _operations.QueryAsync(db => db.Users.Where(u => u.Role == Roles.Cajero)
            .Select(u => u.UserName).ToListAsync());
        Cashiers.Clear();
        foreach (var c in cashiers.Where(c => c != me).Order()) Cashiers.Add(c);
        IncomingCashier ??= Cashiers.FirstOrDefault();
    }

    [RelayCommand]
    private Task RequestHandoverAsync() => RunAsync(async () =>
    {
        var incoming = IncomingCashier ?? "";
        await _operations.RunAsync<CashHandlers, CashSession>(h => h.RequestHandoverAsync(incoming), changesData: true);
        await LoadAsync();
    }, $"Caja entregada a {IncomingCashier}. Queda pendiente hasta que confirme el monto (RF-062).");

    [RelayCommand]
    private Task ConfirmHandoverAsync() => RunAsync(async () =>
    {
        var confirmed = await _operations.RunAsync<CashHandlers, bool>(
            h => h.ConfirmHandoverAsync(ReceivedAmount ?? 0, Agrees), changesData: true);
        ReceivedAmount = null;
        await LoadAsync();
        if (confirmed) Notify("Entrega confirmada", "Su turno se abrió con el monto recibido.");
        else Notify("Entrega observada", "El monto o la conformidad no coinciden. Sigue pendiente y quedó registrada.",
            ToastTone.Aviso);
    });

    [RelayCommand]
    private Task OpenAsync() => RunAsync(async () =>
    {
        var opened = await _operations.RunAsync<CashHandlers, CashSession>(h => h.OpenAsync(OpeningAmount ?? 0),
            changesData: true);
        ClosingReport = "";
        await LoadAsync();
        Notify("Caja abierta", $"Monto inicial Bs {opened.OpeningAmount:N2}.");
    });

    [RelayCommand]
    private Task RegisterExpenseAsync() => RunAsync(async () =>
    {
        var expense = await _operations.RunAsync<CashHandlers, CashMovement>(
            h => h.RegisterExpenseAsync(ExpenseAmount ?? 0, ExpenseReason, ExpenseCategory), changesData: true);
        ExpenseAmount = null;
        ExpenseReason = "";
        await LoadAsync();
        Notify($"Egreso de Bs {expense.Amount:N2} registrado", expense.Reason);
    });

    [RelayCommand]
    private Task CloseAsync() => RunAsync(async () =>
    {
        var units = Denominations.Where(d => d.Count > 0).ToDictionary(d => d.Value, d => (int)d.Count!.Value);
        var report = await _operations.RunAsync<CashHandlers, CashSessionClosedPayload>(
            h => h.CloseAsync(units, Justification), changesData: true);
        ClosingReport = Format(report);
        foreach (var d in Denominations) d.Count = null;
        Justification = "";
        await LoadAsync();
        // Diferencia = contado − esperado: con diferencia el aviso queda hasta que el cajero lo cierra.
        if (report.Difference == 0)
            Notify("Caja cerrada · cuadra", $"Contado Bs {report.CountedAmount:N2}. El reporte se sincronizará con el servidor.");
        else
            Notify($"Caja cerrada con diferencia de Bs {report.Difference:N2}",
                "La justificación quedó registrada y el reporte se sincronizará con el servidor.", ToastTone.Aviso);
    });

    /// <summary>
    /// SCRUM-25 · HU-15 (RF-056): arqueo durante el turno con el conteo por denominación, sin cerrar la caja.
    /// </summary>
    [RelayCommand]
    private Task RegisterArqueoAsync() => RunAsync(async () =>
    {
        var units = Denominations.Where(d => d.Count > 0).ToDictionary(d => d.Value, d => (int)d.Count!.Value);
        var arqueo = await _operations.RunAsync<CashHandlers, CashArqueo>(
            h => h.RegisterArqueoAsync(units, ArqueoNote), changesData: true);
        foreach (var d in Denominations) d.Count = null;
        ArqueoNote = "";
        await LoadAsync();
        if (arqueo.Difference == 0) Notify("Arqueo registrado · la caja cuadra", $"Contado Bs {arqueo.CountedAmount:N2}.");
        else Notify($"Arqueo con diferencia de Bs {arqueo.Difference:N2}",
            $"Contado Bs {arqueo.CountedAmount:N2}, esperado Bs {arqueo.ExpectedAmount:N2}.", ToastTone.Aviso);
    });

    private void CountChanged()
    {
        OnPropertyChanged(nameof(Counted));
        OnPropertyChanged(nameof(Difference));
    }

    /// <summary>Reporte de cierre de caja (RF-060).</summary>
    private static string Format(CashSessionClosedPayload r) => $"""
        REPORTE DE CIERRE DE CAJA · {r.DeviceId}
        Cajero: {r.CashierName}
        Turno: {r.OpenedAt.LocalDateTime:dd/MM HH:mm} – {r.ClosedAt.LocalDateTime:HH:mm}
        ────────────────────────────────────
        Monto inicial      Bs {r.OpeningAmount,10:N2}
        Ventas           + Bs {r.SalesTotal,10:N2}
        Egresos          − Bs {r.ExpensesTotal,10:N2}
        Esperado           Bs {r.ExpectedAmount,10:N2}
        Contado            Bs {r.CountedAmount,10:N2}
        Diferencia         Bs {r.Difference,10:N2}
        {(string.IsNullOrEmpty(r.Justification) ? "" : $"Justificación: {r.Justification}")}
        """;
}
