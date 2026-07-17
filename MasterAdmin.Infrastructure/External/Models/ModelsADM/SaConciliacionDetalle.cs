namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConciliacionDetalle
{
    /// <summary>
    /// Codigo de la conciliacion automatica
    /// </summary>
    public string CoAutoCon { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Fecha en que se realizo el movimiento
    /// </summary>
    public DateTime FecMov { get; set; }

    /// <summary>
    /// Numero de documento
    /// </summary>
    public string DocNum { get; set; } = null!;

    /// <summary>
    /// tipo de operacion
    /// </summary>
    public string? TipoOp { get; set; }

    /// <summary>
    /// Descripcion de la operacion
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Monto del debe
    /// </summary>
    public decimal MontoD { get; set; }

    /// <summary>
    /// Monto del  Haber
    /// </summary>
    public decimal MontoH { get; set; }

    /// <summary>
    /// Impuesto al debito bancario
    /// </summary>
    public decimal Idb { get; set; }

    /// <summary>
    /// *
    /// </summary>
    public string? Origen { get; set; }

    /// <summary>
    /// indica si esta conciliado
    /// </summary>
    public bool DepCon { get; set; }

    /// <summary>
    /// Indica si el movimiento esta repetido (cargado mas de una vez desde el banco)
    /// </summary>
    public bool Repetido { get; set; }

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

    public virtual SaConciliacionAutoReng CoAutoConNavigation { get; set; } = null!;

    public virtual ICollection<SaConcBanco> SaConcBanco { get; set; } = new List<SaConcBanco>();
}
