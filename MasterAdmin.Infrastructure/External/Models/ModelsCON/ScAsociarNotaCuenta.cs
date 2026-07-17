namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScAsociarNotaCuenta
{
    public string CoNotarev { get; set; } = null!;

    public string CoCue { get; set; } = null!;

    public string? DesCueNota { get; set; }

    public bool Esnota { get; set; }

    public bool Escuenta { get; set; }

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

    public virtual Sccuenta CoCueNavigation { get; set; } = null!;

    public virtual ScNotaRevelatoria CoNotarevNavigation { get; set; } = null!;
}
