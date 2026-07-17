namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnemGr
{
    /// <summary>
    /// Código del grupo del trabajador. Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.
    /// </summary>
    public string CoGru { get; set; } = null!;

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.
    /// </summary>
    public string? CoCont { get; set; }

    public virtual Sncont? CoContNavigation { get; set; }

    public virtual Sngrupo CoGruNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
