namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaMovimientoCaja
{
    public string MovNum { get; set; } = null!;

    public string CodCaja { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal MontoD { get; set; }

    public decimal MontoH { get; set; }

    public bool Depositado { get; set; }

    public string? DocNum { get; set; }
}
