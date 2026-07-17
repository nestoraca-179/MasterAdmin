namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaTransferenciaEntreCuentas
{
    public string CoTransBan { get; set; } = null!;

    public string? DesTransBan { get; set; }

    public DateTime Fecha { get; set; }

    public bool Procesado { get; set; }

    public decimal Monto { get; set; }

    public decimal? Comision { get; set; }

    public string CtaOrigen { get; set; } = null!;

    public string CtaIngrEgrOrigen { get; set; } = null!;

    public DateTime FechaOrigen { get; set; }

    public string? MovBanOrigen { get; set; }

    public string? ReferenciaOrigen { get; set; }

    public string? CtaComision { get; set; }

    public string? CtaIngrEgrComision { get; set; }

    public string? MovBanComision { get; set; }

    public string CtaDestino { get; set; } = null!;

    public string CtaIngrEgrDestino { get; set; } = null!;

    public DateTime FechaDestino { get; set; }

    public string? MovBanDestino { get; set; }

    public string? ReferenciaDestino { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public byte[] Validador { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
