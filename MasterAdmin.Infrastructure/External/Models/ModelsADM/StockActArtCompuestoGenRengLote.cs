namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class StockActArtCompuestoGenRengLote
{
    public string CoArt { get; set; } = null!;

    public string CoAlma { get; set; } = null!;

    public decimal? TotalArt { get; set; }

    public string TipoStock { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public Guid Rowguid { get; set; }

    public string GeneNum { get; set; } = null!;
}
