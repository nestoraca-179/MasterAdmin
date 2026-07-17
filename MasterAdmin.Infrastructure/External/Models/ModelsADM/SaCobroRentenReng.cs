namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCobroRentenReng
{
    public int RengNum { get; set; }

    public Guid RowguidRengCob { get; set; }

    public string CoIslr { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal MontoReten { get; set; }

    public decimal MontoObj { get; set; }

    public decimal Sustraendo { get; set; }

    public decimal PorcRetn { get; set; }

    public bool Automatica { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public Guid Rowguid { get; set; }

    /// <summary>
    /// Cuando la retencion es global indica el rowguid de la primera factura del grupo. Este campo se utiliza para consultas posteriores, reportes y el xml de ISLR
    /// </summary>
    public Guid? RowguidFact { get; set; }

    public virtual SaConIslr CoIslrNavigation { get; set; } = null!;

    public virtual SaCobroDocReng RowguidRengCobNavigation { get; set; } = null!;
}
