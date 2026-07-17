namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaSaldoCaja
{
    public string CodCaja { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    /// <summary>
    /// Monto del saldo del documento
    /// </summary>
    public decimal Saldo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual SaCaja CodCajaNavigation { get; set; } = null!;
}
