namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaFacturaVenta
{
    public string DocNum { get; set; } = null!;

    public string CoCli { get; set; } = null!;

    public DateTime FecEmis { get; set; }

    public decimal TotalNeto { get; set; }

    public decimal Saldo { get; set; }

    public string CoTran { get; set; } = null!;

    public string CliDes { get; set; } = null!;

    public string? Descrip { get; set; }

    public string CoMone { get; set; } = null!;

    public string CoVen { get; set; } = null!;

    public string? CoCond { get; set; }

    public string? NControl { get; set; }

    public string? Impfis { get; set; }

    public string? Impfisfac { get; set; }

    public string? ImpNroZ { get; set; }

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

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public decimal TotalBruto { get; set; }
}
