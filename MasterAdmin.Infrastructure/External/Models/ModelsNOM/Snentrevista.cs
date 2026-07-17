namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snentrevista
{
    /// <summary>
    /// Código de la Tabla de Valores
    /// </summary>
    public int CoReqpers { get; set; }

    /// <summary>
    /// Número de renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Número de renglon padre
    /// </summary>
    public int RengNumPadre { get; set; }

    /// <summary>
    /// Código del responsable de la entrevista.
    /// </summary>
    public string CoResp { get; set; } = null!;

    /// <summary>
    /// Fecha de la entrevista.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Resultado de la entrevista.
    /// </summary>
    public string Resultado { get; set; } = null!;

    /// <summary>
    /// Comentarios de la entrevista en general
    /// </summary>
    public string? Comentarios { get; set; }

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
    /// Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Revisado { get; set; }

    public virtual Snemple CoRespNavigation { get; set; } = null!;

    public virtual SnreqpersAsp SnreqpersAsp { get; set; } = null!;
}
