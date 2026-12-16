using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Layout;

namespace Pharmacy.Desktop.Converters;

/// <summary>Centra el letrero del menú lateral cuando está en modo compacto (Ctrl+B).</summary>
public sealed class CompactAlign : IValueConverter
{
    public static readonly CompactAlign Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? HorizontalAlignment.Center : HorizontalAlignment.Left;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
