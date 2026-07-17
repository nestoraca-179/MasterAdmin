namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaPagoProveedor
{
    public string CobNum { get; set; } = null!;

    public string CoProv { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string? Recibo { get; set; }
}
