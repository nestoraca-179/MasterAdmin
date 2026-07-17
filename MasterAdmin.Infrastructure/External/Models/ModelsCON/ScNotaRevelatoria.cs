namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScNotaRevelatoria
{
    public string CoNotarev { get; set; } = null!;

    public string DesNotarev { get; set; } = null!;

    public DateTime FecEmis { get; set; }

    public string NroNota { get; set; } = null!;

    public int? ClasifNota { get; set; }

    public DateTime? FecDesde { get; set; }

    public DateTime? FecHasta { get; set; }

    public byte[]? Archivo { get; set; }

    public string? Encabezado { get; set; }

    public bool ArcAsociado { get; set; }

    public int? TamArchivo { get; set; }

    public string? CoUsIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string? CoUsMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public byte[]? Validador { get; set; }

    public virtual ICollection<ScAsociarNotaCuenta> ScAsociarNotaCuenta { get; set; } = new List<ScAsociarNotaCuenta>();
}
