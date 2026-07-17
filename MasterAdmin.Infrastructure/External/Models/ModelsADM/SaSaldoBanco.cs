namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaSaldoBanco
{
    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string CodCta { get; set; } = null!;

    /// <summary>
    /// TI = Total Disponible Inicial, CI = Conciliado Inicial, TF = Total Disponible, CF =Conciliado
    /// </summary>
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

    public virtual SaCuentaBancaria CodCtaNavigation { get; set; } = null!;
}
