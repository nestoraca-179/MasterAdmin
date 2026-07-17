namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCobro
{
    public string CobNum { get; set; } = null!;

    public string? Recibo { get; set; }

    public string? Descrip { get; set; }

    public string CoCli { get; set; } = null!;

    public string CoVen { get; set; } = null!;

    public string CoMone { get; set; } = null!;

    public decimal Tasa { get; set; }

    public DateTime Fecha { get; set; }

    public bool Anulado { get; set; }

    public decimal Monto { get; set; }

    public string? DisCen { get; set; }

    public DateTime? Feccom { get; set; }

    public int? Numcom { get; set; }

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

    public virtual SaCliente CoCliNavigation { get; set; } = null!;

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual SaVendedor CoVenNavigation { get; set; } = null!;

    public virtual PvCobroExt? PvCobroExt { get; set; }

    public virtual ICollection<SaCobroDocReng> SaCobroDocReng { get; set; } = new List<SaCobroDocReng>();

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();
}
