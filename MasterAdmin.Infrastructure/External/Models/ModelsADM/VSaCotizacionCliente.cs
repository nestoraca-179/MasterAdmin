namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaCotizacionCliente
{
    public string DocNum { get; set; } = null!;

    public string CoCli { get; set; } = null!;

    public DateTime FecEmis { get; set; }

    public string? Status { get; set; }

    public decimal TotalNeto { get; set; }

    public string CliDes { get; set; } = null!;

    public string? Descrip { get; set; }

    public string CoTran { get; set; } = null!;

    public string CoMone { get; set; } = null!;

    public string CoVen { get; set; } = null!;

    public string? CoCond { get; set; }

    public string? NControl { get; set; }

    public decimal Saldo { get; set; }

    public string? Impfis { get; set; }

    public string? Impfisfac { get; set; }
}
