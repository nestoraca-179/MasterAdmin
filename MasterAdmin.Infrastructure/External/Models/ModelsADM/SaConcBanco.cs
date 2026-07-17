namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConcBanco
{
    /// <summary>
    /// Codigo de la conciliacion automatica
    /// </summary>
    public string CoAutoCon { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon de conciliacion (FK)
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Numero de movimiento de bancario
    /// </summary>
    public string MovNum { get; set; } = null!;

    /// <summary>
    /// Fecha de la conciliacion bancaria
    /// </summary>
    public DateTime FecConc { get; set; }

    /// <summary>
    /// Indica si fue conciliado de forma automatica
    /// </summary>
    public bool ConAuto { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaMovimientoBanco MovNumNavigation { get; set; } = null!;

    public virtual SaConciliacionDetalle SaConciliacionDetalle { get; set; } = null!;
}
