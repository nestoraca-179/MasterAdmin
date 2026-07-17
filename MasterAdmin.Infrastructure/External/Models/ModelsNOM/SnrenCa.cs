namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenCa
{
    /// <summary>
    /// Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.
    /// </summary>
    public string CoCalen { get; set; } = null!;

    /// <summary>
    /// Fecha del renglón del calendario.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Descripción de la fecha del calendario.
    /// </summary>
    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Laboral. Identifica si la fecha seleccionada es laboral.
    /// </summary>
    public bool Laboral { get; set; }

    /// <summary>
    /// Feriado. Identifica si la fecha seleccionada es feriada.
    /// </summary>
    public bool Feriado { get; set; }

    /// <summary>
    /// Identifica si la fecha seleccionada pertenece al primer turno del dia.
    /// </summary>
    public bool Turno1 { get; set; }

    /// <summary>
    /// Identifica si la fecha seleccionada pertenece al segundo turno del dia.
    /// </summary>
    public bool Turno2 { get; set; }

    /// <summary>
    /// Identifica si la fecha seleccionada pertenece al tercer turno del dia.
    /// </summary>
    public bool Turno3 { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public int? Fechaunica { get; set; }

    public virtual Sncalen CoCalenNavigation { get; set; } = null!;
}
