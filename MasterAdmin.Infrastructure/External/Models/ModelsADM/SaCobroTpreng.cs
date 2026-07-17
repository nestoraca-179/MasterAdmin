namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCobroTpreng
{
    public int RengNum { get; set; }

    public string CobNum { get; set; } = null!;

    public string? CoTar { get; set; }

    public string? CoBan { get; set; }

    public string FormaPag { get; set; } = null!;

    public string? CodCta { get; set; }

    public string? CodCaja { get; set; }

    /// <summary>
    /// Codigo del vale alimentacion
    /// </summary>
    public string? CoVale { get; set; }

    public string? MovNumC { get; set; }

    public string? MovNumB { get; set; }

    public string? NumDoc { get; set; }

    public bool Devuelto { get; set; }

    public decimal MontDoc { get; set; }

    public DateTime FechaChe { get; set; }

    public string? CoSucuIn { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string? CoSucuMo { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public Guid Rowguid { get; set; }

    public virtual SaBanco? CoBanNavigation { get; set; }

    public virtual SaTarjetaCredito? CoTarNavigation { get; set; }

    public virtual PvValeAlimentacion? CoValeNavigation { get; set; }

    public virtual SaCobro CobNumNavigation { get; set; } = null!;

    public virtual SaCaja? CodCajaNavigation { get; set; }

    public virtual SaCuentaBancaria? CodCtaNavigation { get; set; }

    public virtual SaMovimientoBanco? MovNumBNavigation { get; set; }

    public virtual SaMovimientoCaja? MovNumCNavigation { get; set; }

    public virtual PvCobroTprengExt? PvCobroTprengExt { get; set; }

    public virtual ICollection<PvRenglonTicket> PvRenglonTicket { get; set; } = new List<PvRenglonTicket>();
}
