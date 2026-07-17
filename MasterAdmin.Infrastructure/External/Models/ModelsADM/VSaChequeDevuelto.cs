namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaChequeDevuelto
{
    public string CobNum { get; set; } = null!;

    public string FormaPag { get; set; } = null!;

    public string? CodCta { get; set; }

    public decimal MontDoc { get; set; }

    public DateTime FechaChe { get; set; }

    public string? MovNumB { get; set; }

    public string? NumDoc { get; set; }

    public string CoProv { get; set; } = null!;

    public string ProvDes { get; set; } = null!;

    public string CoTipoDoc { get; set; } = null!;

    public string CoCtaIngrEgr { get; set; } = null!;

    public decimal Tasa { get; set; }

    public string DocNum { get; set; } = null!;

    public string TipoImp { get; set; } = null!;

    public string DesBan { get; set; } = null!;

    public string CoBan { get; set; } = null!;

    public string NumCta { get; set; } = null!;

    public string CoMone { get; set; } = null!;

    public bool Devuelto { get; set; }

    public bool Inactivo { get; set; }

    public bool Anulado { get; set; }
}
