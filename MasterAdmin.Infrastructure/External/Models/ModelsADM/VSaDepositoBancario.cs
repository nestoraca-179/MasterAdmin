namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaDepositoBancario
{
    public string DepNum { get; set; } = null!;

    public string CodCta { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Deposito { get; set; } = null!;
}
