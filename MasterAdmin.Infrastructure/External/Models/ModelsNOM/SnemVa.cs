namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnemVa
{
    /// <summary>
    /// Código del campo del trabajador. Este campo se relaciona a la tabla SNVARIA  a través del campo CO_VAR de la tabla.
    /// </summary>
    public string CoVar { get; set; } = null!;

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Valor del campo del trabajador si es de tipo fecha.
    /// </summary>
    public DateTime? ValF { get; set; }

    /// <summary>
    /// Valor del campo del trabajador si es de tipo numérico.
    /// </summary>
    public decimal? ValN { get; set; }

    /// <summary>
    /// Valor del campo del trabajador si es de tipo carácter.
    /// </summary>
    public string? ValC { get; set; }

    /// <summary>
    /// Código del grupo de conceptos. Este campo se relaciona a la tabla SNGRUPO a través del campo CO_GRU de la tabla.
    /// </summary>
    public string? CoGru { get; set; }

    /// <summary>
    /// Comentario del campo del trabajador.
    /// </summary>
    public string? Comentario { get; set; }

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

    public virtual Sngrupo? CoGruNavigation { get; set; }

    public virtual Snvaria CoVarNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
