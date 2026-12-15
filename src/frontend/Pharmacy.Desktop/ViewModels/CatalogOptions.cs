namespace Pharmacy.Desktop.ViewModels;

/// <summary>
/// Opciones fijas de los combos del registro de medicamentos (HU-05). Incluyen los valores que ya
/// existen en el catálogo; si un medicamento trae un valor que no está aquí, el formulario lo agrega
/// a la lista al seleccionarlo para no perderlo.
/// </summary>
public static class CatalogOptions
{
    public static readonly string[] Presentations =
    [
        "Tableta", "Comprimido recubierto", "Cápsula", "Jarabe 60 ml", "Jarabe 120 ml", "Suspensión 60 ml",
        "Gotas 15 ml", "Ampolla", "Sobre", "Frasco", "Inhalador", "Crema 15 g", "Crema 20 g", "Gel 30 g",
        "Pomada 20 g", "Óvulo", "Supositorio", "Solución 500 ml",
    ];

    public static readonly string[] Laboratories =
    [
        "Genérico", "Lab. Andino", "Lab. Illimani", "Lab. Sajama", "Lab. Tunari", "Bagó", "INTI", "Vita",
        "Cofar", "Alcos", "Terbol",
    ];

    public static readonly string[] Categories =
    [
        "Analgésicos", "Antialérgicos", "Antibióticos", "Antidiabéticos", "Antihipertensivos", "Antimicóticos",
        "Antiinflamatorios", "Antiparasitarios", "Dermatológicos", "Gastrointestinales", "Hidratación", "Higiene",
        "Respiratorios", "Vitaminas", "Otros",
    ];

    public static readonly string[] Locations =
    [
        "Estante A1", "Estante A2", "Estante A3", "Estante B1", "Estante B2", "Estante B3", "Estante C1",
        "Estante C2", "Estante C3", "Estante D1", "Estante D2", "Góndola 1", "Góndola 2", "Vitrina 1", "Vitrina 2",
        "Refrigerador", "Depósito",
    ];
}
