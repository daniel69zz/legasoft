using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Sales;

/// <summary>Desglose de impuestos de una factura simulada.</summary>
/// <param name="TaxBase">Importe base: el total facturado, que ya incluye el IVA.</param>
/// <param name="Iva">IVA del 13 % incluido en el precio.</param>
/// <param name="NetOfIva">Importe sin IVA (base menos IVA).</param>
/// <param name="It">IT del 3 % sobre el ingreso bruto, a cargo de la farmacia (no se suma al cliente).</param>
public sealed record TaxBreakdown(decimal TaxBase, decimal Iva, decimal NetOfIva, decimal It);

/// <summary>
/// SCRUM-27 · HU-17 (RF-065): impuestos de la factura simulada, calculados como en Bolivia pero sin enviarse a
/// Impuestos Nacionales. El IVA (13 %) está incluido en el precio de venta y el IT (3 %) lo paga la farmacia sobre
/// el ingreso bruto; ninguno cambia el total que paga el cliente.
/// </summary>
public static class SimulatedTaxes
{
    public const decimal IvaRate = 0.13m;
    public const decimal ItRate = 0.03m;

    public static TaxBreakdown Calculate(decimal total)
    {
        if (total < 0) throw new DomainException("El total de la factura no puede ser negativo.");
        var iva = MoneyMath.Round(total * IvaRate);
        return new TaxBreakdown(total, iva, MoneyMath.Round(total - iva), MoneyMath.Round(total * ItRate));
    }
}
