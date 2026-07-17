namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SncandiPos
{
    /// <summary>
    /// Codigo del candidato
    /// </summary>
    public string CoCandi { get; set; } = null!;

    /// <summary>
    /// Número de renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Fecha de la postulación para el cargo
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Cargo para el que se postula el candidato
    /// </summary>
    public string Cargo { get; set; } = null!;

    /// <summary>
    /// Resultado de la evaluación o entrevista del participante
    /// </summary>
    public string Resultado { get; set; } = null!;

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string? CoUsIn { get; set; }

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime? FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string? CoUsMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime? FeUsMo { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    public virtual Sncandi CoCandiNavigation { get; set; } = null!;
}
