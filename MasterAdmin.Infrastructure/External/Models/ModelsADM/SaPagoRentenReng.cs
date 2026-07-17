namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaPagoRentenReng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    public Guid RowguidRengCob { get; set; }

    public string CoIslr { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal MontoReten { get; set; }

    public decimal MontoObj { get; set; }

    public decimal Sustraendo { get; set; }

    public decimal PorcRetn { get; set; }

    /// <summary>
    /// Indica si la retención es automatica o manual
    /// </summary>
    public bool Automatica { get; set; }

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

    /// <summary>
    /// Cuando la retencion es global indica el rowguid de la primera factura del grupo. Este campo se utiliza para consultas posteriores, reportes y el xml de ISLR
    /// </summary>
    public Guid? RowguidFact { get; set; }

    public virtual SaConIslr CoIslrNavigation { get; set; } = null!;

    public virtual SaPagoDocReng RowguidRengCobNavigation { get; set; } = null!;
}
