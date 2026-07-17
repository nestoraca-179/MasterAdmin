namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnempleCv
{
    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// XML que contiene el curriculum vitae del empleado
    /// </summary>
    public string? XmlCv { get; set; }

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
