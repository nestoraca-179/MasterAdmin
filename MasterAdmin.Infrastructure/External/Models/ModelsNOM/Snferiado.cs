namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snferiado
{
    /// <summary>
    /// Código de la fecha feriado
    /// </summary>
    public int CoFecha { get; set; }

    /// <summary>
    /// Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.
    /// </summary>
    public string CoCalen { get; set; } = null!;

    /// <summary>
    /// Fecha del feriado a registrar
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Descripcion del día feriado
    /// </summary>
    public string? Descripcion { get; set; }

    public virtual Sncalen CoCalenNavigation { get; set; } = null!;
}
