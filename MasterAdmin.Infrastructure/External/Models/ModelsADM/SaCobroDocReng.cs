namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCobroDocReng
{
    public int RengNum { get; set; }

    public string CobNum { get; set; } = null!;

    public string CoTipoDoc { get; set; } = null!;

    public string NroDoc { get; set; } = null!;

    public decimal MontCob { get; set; }

    public decimal DpcobroPorcDesc { get; set; }

    public decimal DpcobroMonto { get; set; }

    public decimal MontoRetencionIva { get; set; }

    public decimal MontoRetencion { get; set; }

    public Guid? RetenTerceroRowguidOri { get; set; }

    public string? TipoDoc { get; set; }

    public string? NumDoc { get; set; }

    public Guid? RowguidRengOri { get; set; }

    public int? TipoOrigen { get; set; }

    public string? GenOrigen { get; set; }

    public string? CoSucuIn { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string? CoSucuMo { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public Guid Rowguid { get; set; }

    public virtual SaCobro CobNumNavigation { get; set; } = null!;

    public virtual ICollection<SaCobroDocReng> InverseRowguidRengOriNavigation { get; set; } = new List<SaCobroDocReng>();

    public virtual SaFacturaVentaReng? RetenTerceroRowguidOriNavigation { get; set; }

    public virtual SaCobroDocReng? RowguidRengOriNavigation { get; set; }

    public virtual ICollection<SaCobroRentenReng> SaCobroRentenReng { get; set; } = new List<SaCobroRentenReng>();

    public virtual ICollection<SaCobroRetenIvaReng> SaCobroRetenIvaReng { get; set; } = new List<SaCobroRetenIvaReng>();

    public virtual SaDocumentoVenta SaDocumentoVenta { get; set; } = null!;
}
