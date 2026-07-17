namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaCobroCliente
{
    public string CobNum { get; set; } = null!;

    public string CoCli { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal Monto { get; set; }

    public string? Recibo { get; set; }
}
