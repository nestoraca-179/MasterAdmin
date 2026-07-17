namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaLoteEntrada
{
    public Guid RowguidReng { get; set; }

    public int RengNum { get; set; }

    public string TipoDoc { get; set; } = null!;

    public string CoArt { get; set; } = null!;

    public string CoAlma { get; set; } = null!;

    public string NumeroLote { get; set; } = null!;

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaExpiracion { get; set; }

    public decimal Cantidad { get; set; }

    public decimal StockActual { get; set; }

    public decimal Precio { get; set; }

    public Guid Rowguid { get; set; }
}
