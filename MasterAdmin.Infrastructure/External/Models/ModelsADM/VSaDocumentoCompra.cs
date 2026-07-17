namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaDocumentoCompra
{
    public string NroFact { get; set; } = null!;

    public string DocOrig { get; set; } = null!;

    public string MovBan { get; set; } = null!;

    public string NroOrig { get; set; } = null!;

    public string NroChe { get; set; } = null!;

    public string Observa { get; set; } = null!;

    public string NroDoc { get; set; } = null!;

    public string CoProv { get; set; } = null!;

    public DateTime FecEmis { get; set; }

    public decimal TotalNeto { get; set; }

    public decimal Saldo { get; set; }

    public string CoTipoDoc { get; set; } = null!;

    public string ProvDes { get; set; } = null!;

    public string? Expr1 { get; set; }

    public string CoMone { get; set; } = null!;

    public string? Expr2 { get; set; }

    public string? Expr3 { get; set; }

    public string? Expr4 { get; set; }

    public decimal TotalBruto { get; set; }

    public string? NumComprobante { get; set; }

    public string? NControl { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }
}
