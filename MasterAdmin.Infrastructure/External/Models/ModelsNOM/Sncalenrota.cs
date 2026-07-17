namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncalenrota
{
    /// <summary>
    /// Codigo del Calendario Rotativo
    /// </summary>
    public string CoCalen { get; set; } = null!;

    /// <summary>
    /// Código del departamento. Este campo se relaciona a la tabla SNDEPART  a través del campo CO_DEPART de la tabla.
    /// </summary>
    public string CoDepart { get; set; } = null!;

    /// <summary>
    /// fecha de inicio del calendario rotativo
    /// </summary>
    public DateTime FechaDesde { get; set; }

    /// <summary>
    /// fecha de finalización del calendario rotativo
    /// </summary>
    public DateTime FechaHasta { get; set; }

    /// <summary>
    /// Codigo del Calendario Feriado
    /// </summary>
    public string? CoFeriado { get; set; }

    public virtual Sncalen CoCalenNavigation { get; set; } = null!;

    public virtual Sndepart CoDepartNavigation { get; set; } = null!;

    public virtual Sncalen? CoFeriadoNavigation { get; set; }

    public virtual ICollection<SnrenCr> SnrenCr { get; set; } = new List<SnrenCr>();
}
