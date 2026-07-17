namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaOrdenPago
{
    public string OrdNum { get; set; } = null!;

    public string? StatusText { get; set; }

    public DateTime Fecha { get; set; }

    public string CodBen { get; set; } = null!;

    public decimal TotalMonto { get; set; }

    public string Status { get; set; } = null!;

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }
}
