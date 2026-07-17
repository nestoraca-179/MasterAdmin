namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaTraslado
{
    public string TrasNum { get; set; } = null!;

    public string MotivoGlo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string AlmOrig { get; set; } = null!;

    public string? AlmDest { get; set; }

    public string? Expr1 { get; set; }

    public decimal Tasa { get; set; }

    public string CoMone { get; set; } = null!;

    public string AlmTmp { get; set; } = null!;

    public decimal? MontoDist { get; set; }

    public bool Confirma { get; set; }

    public bool Anulado { get; set; }

    public int? SerialesS { get; set; }

    public int? SerialesE { get; set; }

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
}
