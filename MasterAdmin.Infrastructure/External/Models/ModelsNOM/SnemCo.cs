namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnemCo
{
    /// <summary>
    /// Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.
    /// </summary>
    public string CoConce { get; set; } = null!;

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código del grupo de conceptos. Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.
    /// </summary>
    public string? CoGru { get; set; }

    public virtual Snconcep CoConceNavigation { get; set; } = null!;

    public virtual Sngrupo? CoGruNavigation { get; set; }

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
