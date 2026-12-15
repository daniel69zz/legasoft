using System.Globalization;
using Avalonia.Data.Converters;

namespace Pharmacy.Desktop.Converters;

/// <summary>Rótulo de los botones de cobro rápido: «50» → «Bs 50»; «Exacto» queda igual.</summary>
public sealed class CashLabel : IValueConverter
{
    public static readonly CashLabel Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string s && s.Length > 0 && char.IsDigit(s[0]) ? $"Bs {s}" : value;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
