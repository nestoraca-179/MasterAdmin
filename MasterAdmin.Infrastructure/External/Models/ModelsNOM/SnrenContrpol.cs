namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenContrpol
{
    /// <summary>
    /// Código del control de póliza
    /// </summary>
    public int NumContrpol { get; set; }

    /// <summary>
    /// Número de renglón
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Fecha inicio
    /// </summary>
    public DateTime Desde { get; set; }

    /// <summary>
    /// Fecha final
    /// </summary>
    public DateTime Hasta { get; set; }

    /// <summary>
    /// Costo total de la póliza
    /// </summary>
    public decimal? CostoTotal { get; set; }

    /// <summary>
    /// Monto total de la póliza
    /// </summary>
    public decimal Cobertura { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la última modificación del registro.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual SncontrPol NumContrpolNavigation { get; set; } = null!;
}
