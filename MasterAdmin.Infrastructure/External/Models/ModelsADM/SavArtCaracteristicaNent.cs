namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SavArtCaracteristicaNent
{
    public string TipoDoc { get; set; } = null!;

    public string NumDoc { get; set; } = null!;

    public int RengNum { get; set; }

    public string CoArt { get; set; } = null!;

    public string CoAlma { get; set; } = null!;

    public string CoUni { get; set; } = null!;

    public decimal? Cantidad { get; set; }

    public string CoLin01 { get; set; } = null!;

    public string CoSubl01 { get; set; } = null!;

    public string? CoLin02 { get; set; }

    public string? CoSubl02 { get; set; }

    public string? CoLin03 { get; set; }

    public string? CoSubl03 { get; set; }

    public string? CoLin04 { get; set; }

    public string? CoSubl04 { get; set; }

    public string? CoLin05 { get; set; }

    public string? CoSubl05 { get; set; }

    public Guid Rowguid { get; set; }
}
