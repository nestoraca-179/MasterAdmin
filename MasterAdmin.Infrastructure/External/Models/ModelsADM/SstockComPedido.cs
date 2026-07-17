namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SstockComPedido
{
    public string CoArt { get; set; } = null!;

    public string CoAlma { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public decimal? TotalArt { get; set; }

    public string TipoStock { get; set; } = null!;
}
