namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenCr
{
    /// <summary>
    /// Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.
    /// </summary>
    public string CoCalen { get; set; } = null!;

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código de la fecha
    /// </summary>
    public int CoFecha { get; set; }

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string? CodEmp { get; set; }

    /// <summary>
    /// Código del departamento. Este campo se relaciona a la tabla SNDEPART  a través del campo CO_DEPART de la tabla.
    /// </summary>
    public string? CoDepart { get; set; }

    /// <summary>
    /// Descripción
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Indica si es Feriado o no
    /// </summary>
    public bool Feriado { get; set; }

    /// <summary>
    /// Indica si es Descanso o no
    /// </summary>
    public bool Descanso { get; set; }

    /// <summary>
    /// Indica si es turno 1
    /// </summary>
    public bool Turno1 { get; set; }

    /// <summary>
    /// Indica si es turno 2
    /// </summary>
    public bool Turno2 { get; set; }

    /// <summary>
    /// Indica si es turno 3
    /// </summary>
    public bool Turno3 { get; set; }

    /// <summary>
    /// Indica si es turno 4
    /// </summary>
    public bool Turno4 { get; set; }

    /// <summary>
    /// Indica si es turno 5
    /// </summary>
    public bool Turno5 { get; set; }

    /// <summary>
    /// Indica si es turno 6
    /// </summary>
    public bool Turno6 { get; set; }

    /// <summary>
    /// Indica si es turno 7
    /// </summary>
    public bool Turno7 { get; set; }

    /// <summary>
    /// Indica si es turno 8
    /// </summary>
    public bool Turno8 { get; set; }

    /// <summary>
    /// Indica si el feriado fue agregado manualmente o proviene de calendario feriado
    /// </summary>
    public bool FeriadoManual { get; set; }

    public virtual Sncalenrota CoCalenNavigation { get; set; } = null!;
}
