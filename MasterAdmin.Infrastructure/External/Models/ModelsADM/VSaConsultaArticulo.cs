namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaConsultaArticulo
{
    public string? CoArt { get; set; }

    public DateTime FechaReg { get; set; }

    public string? ArtDes { get; set; }

    public string Tipo { get; set; } = null!;

    public bool Anulado { get; set; }

    public DateTime? FechaInac { get; set; }

    public string? CoLin { get; set; }

    public string? CoSubl { get; set; }

    public string? CoCat { get; set; }

    public string? CoColor { get; set; }

    public string? CoUbicacion { get; set; }

    public string? CodProc { get; set; }

    public string? Item { get; set; }

    public string? Modelo { get; set; }

    public string? Ref { get; set; }

    public bool Generico { get; set; }

    public bool ManejaSerial { get; set; }

    public bool ManejaLote { get; set; }

    public bool ManejaLoteVenc { get; set; }

    public decimal MargenMin { get; set; }

    public decimal MargenMax { get; set; }

    public string TipoImp { get; set; } = null!;

    public string? CoReten { get; set; }

    public string? Garantia { get; set; }

    public decimal Volumen { get; set; }

    public decimal Peso { get; set; }

    public decimal StockMin { get; set; }

    public decimal StockMax { get; set; }

    public decimal StockPedido { get; set; }

    public int RelacUnidad { get; set; }

    public decimal PuntVen { get; set; }

    public decimal PuntCli { get; set; }

    public decimal LicMonIlc { get; set; }

    public decimal LicCapacidad { get; set; }

    public decimal LicGradoAl { get; set; }

    public string? LicTipo { get; set; }

    public bool PrecOm { get; set; }

    public Guid Rowguid { get; set; }

    public string? CoUsIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string? CoUsMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? CoUni { get; set; }
}
