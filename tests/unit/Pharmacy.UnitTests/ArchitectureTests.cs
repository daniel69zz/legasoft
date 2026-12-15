using System.Reflection;

namespace Pharmacy.UnitTests;

/// <summary>
/// SCRUM-131 · RNF-007 (mantenibilidad), ADR-004: regla de dependencias de Clean Architecture.
/// El dominio y la aplicación no deben depender de infraestructura (ver docs/arquitectura/clean-architecture.md).
/// </summary>
public class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(Pharmacy.Domain.Catalog.Product).Assembly;
    private static readonly Assembly Application = typeof(Pharmacy.Application.Sales.RegisterSaleHandler).Assembly;

    // Prefijos de ensamblados de infraestructura que el núcleo no puede referenciar.
    private static readonly string[] Infraestructura =
    [
        "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql", "Microsoft.Data.Sqlite",
        "SQLitePCLRaw", "Avalonia", "Yarp", "System.Net.Http", "Serilog",
    ];

    private static string[] Referencias(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name ?? "").ToArray();

    [Fact]
    [Trait("JiraIssue", "SCRUM-131")]
    [Trait("Requirement", "RNF-007")]
    public void El_dominio_no_depende_de_infraestructura_ni_de_la_aplicacion()
    {
        var refs = Referencias(Domain);

        Assert.DoesNotContain(refs, r => Infraestructura.Any(p => r.StartsWith(p, StringComparison.Ordinal)));
        Assert.DoesNotContain(refs, r => r.StartsWith("Pharmacy.", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-131")]
    [Trait("Requirement", "RNF-007")]
    public void La_aplicacion_solo_depende_del_dominio_y_no_de_infraestructura()
    {
        var refs = Referencias(Application);

        Assert.DoesNotContain(refs, r => Infraestructura.Any(p => r.StartsWith(p, StringComparison.Ordinal)));
        Assert.Equal(["Pharmacy.Domain"], refs.Where(r => r.StartsWith("Pharmacy.", StringComparison.Ordinal)).ToArray());
    }

    [Fact]
    [Trait("JiraIssue", "SCRUM-131")]
    [Trait("Requirement", "RNF-007")]
    public void Los_puertos_de_la_aplicacion_son_interfaces()
    {
        var puertos = Application.GetTypes()
            .Where(t => t.Namespace == "Pharmacy.Application.Abstractions" && t.IsInterface)
            .Select(t => t.Name)
            .ToArray();

        Assert.Contains("ICatalogRepository", puertos);
        Assert.Contains("ISalesRepository", puertos);
        Assert.Contains("ICashRepository", puertos);
        Assert.Contains("IOutbox", puertos);
        Assert.Contains("IUnitOfWork", puertos);
    }
}
