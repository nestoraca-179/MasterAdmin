namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaGiroVentaReng
{
    public string CoGiro { get; set; } = null!;

    public int RengNum { get; set; }

    public string CoTipoDoc { get; set; } = null!;

    public string NroDoc { get; set; } = null!;

    public decimal MontoCob { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public Guid Rowguid { get; set; }

    public virtual SaGiroVenta CoGiroNavigation { get; set; } = null!;

    public virtual SaDocumentoVenta SaDocumentoVenta { get; set; } = null!;
}
