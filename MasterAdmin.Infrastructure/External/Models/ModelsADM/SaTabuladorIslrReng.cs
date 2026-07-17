namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTabuladorIslrReng
{
    /// <summary>
    /// Código Tabulador del I.S.L.R.
    /// </summary>
    public string CoTab { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Concepto de I.S.L.R.
    /// </summary>
    public string CoIslr { get; set; } = null!;

    /// <summary>
    /// Porcentaje de retención
    /// </summary>
    public decimal PorcRet { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (1) aplicado
    /// </summary>
    public decimal PorcImp { get; set; }

    /// <summary>
    /// Sustraendo en Unidades Tributarias
    /// </summary>
    public decimal Sustraen { get; set; }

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

    public virtual SaConIslr CoIslrNavigation { get; set; } = null!;

    public virtual SaTabuladorIslr CoTabNavigation { get; set; } = null!;
}
