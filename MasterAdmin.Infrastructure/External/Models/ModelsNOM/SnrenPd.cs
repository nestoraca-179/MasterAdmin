namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenPd
{
    /// <summary>
    /// Número de prestamo detallado
    /// </summary>
    public int CoPresdet { get; set; }

    /// <summary>
    /// Numero del renglon del prestamo detallado
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Fecha del renglon
    /// </summary>
    public DateTime Fechavenc { get; set; }

    /// <summary>
    /// Monto abonado al prestamo
    /// </summary>
    public decimal Capital { get; set; }

    /// <summary>
    /// Monto total del prestamo
    /// </summary>
    public decimal Valorcuota { get; set; }

    public decimal Amortizacion { get; set; }

    public decimal Montointeres { get; set; }

    /// <summary>
    /// Estatus del renglon, indica si el renglon fue cancelado o no
    /// </summary>
    public bool Pagado { get; set; }

    /// <summary>
    /// Numero del recibo asociado al renglon detallado del prestamo
    /// </summary>
    public string? Numerorecibo { get; set; }

    /// <summary>
    /// Tipo de renglon: Cuota (1), Abono (2)
    /// </summary>
    public int Tipo { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public byte[] Validador { get; set; } = null!;

    public Guid Rowguid { get; set; }

    public virtual Snpresdet CoPresdetNavigation { get; set; } = null!;
}
