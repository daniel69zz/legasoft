using Pharmacy.Domain.Common;
using Pharmacy.Domain.Sales;

namespace Pharmacy.UnitTests;

/// <summary>SCRUM-27 · HU-17 (RF-065): impuestos simulados de la factura.</summary>
public class SimulatedTaxesTests
{
    [Theory]
    [Trait("JiraIssue", "SCRUM-27")]
    [Trait("Requirement", "RF-065")]
    [InlineData(100, 13, 87, 3)]
    [InlineData(18, 2.34, 15.66, 0.54)]
    [InlineData(22.5, 2.93, 19.57, 0.68)]   // 2,925 y 0,675 se redondean hacia arriba
    [InlineData(0, 0, 0, 0)]
    public void El_IVA_va_incluido_en_el_total_y_el_IT_no_se_suma(decimal total, decimal iva, decimal neto, decimal it)
    {
        var taxes = SimulatedTaxes.Calculate(total);

        Assert.Equal(total, taxes.TaxBase);   // el cliente paga lo mismo: el IVA ya está en el precio
        Assert.Equal(iva, taxes.Iva);
        Assert.Equal(neto, taxes.NetOfIva);
        Assert.Equal(total, taxes.Iva + taxes.NetOfIva);
        Assert.Equal(it, taxes.It);
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-27")]
    [Trait("Requirement", "RF-065")]
    public void Un_total_negativo_se_rechaza() =>
        Assert.Throws<DomainException>(() => SimulatedTaxes.Calculate(-1m));
}
