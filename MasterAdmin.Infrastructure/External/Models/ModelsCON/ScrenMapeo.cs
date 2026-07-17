namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScrenMapeo
{
    /// <summary>
    /// Código del mapeo
    /// </summary>
    public string CoMapeo { get; set; } = null!;

    /// <summary>
    /// Código de la clasificación
    /// </summary>
    public string CoClasif { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta asociada
    /// </summary>
    public string CoCue { get; set; } = null!;

    /// <summary>
    /// Número del renglon
    /// </summary>
    public int RengNum { get; set; }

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
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    public virtual Sccuenta CoCueNavigation { get; set; } = null!;

    public virtual Scmapeo Scmapeo { get; set; } = null!;
}
