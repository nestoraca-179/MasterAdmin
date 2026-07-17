namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnreqpersAsp
{
    /// <summary>
    /// Código de la requisicion de personal
    /// </summary>
    public int CoReqpers { get; set; }

    /// <summary>
    /// Número de renglón
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Obtiene o establece el código del responsable
    /// </summary>
    public string CoResp { get; set; } = null!;

    /// <summary>
    /// Obtiene o establece el código del candidato
    /// </summary>
    public string? CoCandi { get; set; }

    /// <summary>
    /// Obtiene o establece el código del trabajador
    /// </summary>
    public string? CodEmp { get; set; }

    /// <summary>
    /// Obtiene o establece la fecha inicial
    /// </summary>
    public DateTime Fecini { get; set; }

    /// <summary>
    /// Obtiene o establece la fecha final
    /// </summary>
    public DateTime Fecfin { get; set; }

    /// <summary>
    /// Describe el resultado de la operación con el aspirante y puede tomar tres valores posibles: ELEJIBLE (ELEG), NO ELEJIBLE (NELE) y SELECCIONADO (SELE)
    /// </summary>
    public string? Result { get; set; }

    /// <summary>
    /// Establece los comentarios
    /// </summary>
    public string? Comenta { get; set; }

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

    public byte[] Validador { get; set; } = null!;

    public virtual Sncandi? CoCandiNavigation { get; set; }

    public virtual Snreqpers CoReqpersNavigation { get; set; } = null!;

    public virtual Snemple CoRespNavigation { get; set; } = null!;

    public virtual Snemple? CodEmpNavigation { get; set; }

    public virtual ICollection<Snentrevista> Snentrevista { get; set; } = new List<Snentrevista>();
}
