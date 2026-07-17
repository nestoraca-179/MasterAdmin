namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnconfvaUbic
{
    /// <summary>
    /// Código de la configuración del campo
    /// </summary>
    public string CoConfva { get; set; } = null!;

    /// <summary>
    /// Número de renglón
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Código del valor de la configuracion de la ubicación.
    /// </summary>
    public string Codigo { get; set; } = null!;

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

    public virtual Snconfva CoConfvaNavigation { get; set; } = null!;

    public virtual Snubicacion CodigoNavigation { get; set; } = null!;
}
