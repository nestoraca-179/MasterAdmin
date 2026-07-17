namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SstockActTrasladoDest
{
    public string CoArt { get; set; } = null!;

    public string? CoAlma { get; set; }

    public decimal? TotalArt { get; set; }

    public string TipoStock { get; set; } = null!;

    public DateTime? Fecha { get; set; }
}
