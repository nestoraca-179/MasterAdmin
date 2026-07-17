namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaMovimientoBanco1
{
    public string MovNum { get; set; } = null!;

    public string CodCta { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal MontoD { get; set; }

    public decimal MontoH { get; set; }

    public bool Conciliado { get; set; }

    public string DocNum { get; set; } = null!;
}
