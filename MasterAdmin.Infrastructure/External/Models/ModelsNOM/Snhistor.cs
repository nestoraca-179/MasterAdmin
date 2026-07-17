namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snhistor
{
    /// <summary>
    /// Fecha del histórico. Fecha en que fue almacenado el valor del campo histórico.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del campo de trabajador. Este campo se relaciona a la tabla SNVARIA  a través del campo CO_VAR de la tabla.
    /// </summary>
    public string CoVar { get; set; } = null!;

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Valor del campo histórico si es de tipo numérico.
    /// </summary>
    public decimal? ValN { get; set; }

    /// <summary>
    /// Valor del campo histórico si es de tipo carácter.
    /// </summary>
    public string? ValC { get; set; }

    /// <summary>
    /// Valor del campo histórico si es de tipo fecha.
    /// </summary>
    public DateTime? ValF { get; set; }

    /// <summary>
    /// Comentario del campo histórico.
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Campo calculado (uso interno)
    /// </summary>
    public int? Fechaunica { get; set; }

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual Snvaria CoVarNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
