namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaChequeDevueltoVenta
{
    public string CobNum { get; set; } = null!;

    public string CoVen { get; set; } = null!;

    public string FormaPag { get; set; } = null!;

    public string? CodCaja { get; set; }

    public decimal MontDoc { get; set; }

    public DateTime FechaChe { get; set; }

    public string? NumDoc { get; set; }

    public bool Devuelto { get; set; }

    public string CoMone { get; set; } = null!;

    public string Descrip { get; set; } = null!;

    public string CoBan { get; set; } = null!;

    public string DesBan { get; set; } = null!;

    public string CoCli { get; set; } = null!;

    public string CliDes { get; set; } = null!;

    public string CoTipoDoc { get; set; } = null!;

    public string TipoImp { get; set; } = null!;

    public string CoCtaIngrEgr { get; set; } = null!;

    public decimal Tasa { get; set; }

    public string? DocNum { get; set; }

    public string? MovNumC { get; set; }

    public string CodCta { get; set; } = null!;

    public bool Inactivo { get; set; }
}
