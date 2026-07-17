namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaFactCompRengPesoVolumen
{
    public Guid RowguidDoc { get; set; }

    public decimal PesoComp { get; set; }

    public decimal VolumenComp { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public byte[] Validador { get; set; } = null!;

    public virtual SaFacturaCompraReng RowguidDocNavigation { get; set; } = null!;
}
