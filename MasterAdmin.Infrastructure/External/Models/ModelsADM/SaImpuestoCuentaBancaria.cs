namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaImpuestoCuentaBancaria
{
    /// <summary>
    /// Tipo de  Impuesto
    /// </summary>
    public string TipoImp { get; set; } = null!;

    /// <summary>
    /// fecha de registro
    /// </summary>
    public DateTime FechaRegis { get; set; }

    /// <summary>
    /// Valor en Porcentaje del Impuesto
    /// </summary>
    public decimal ValorPorcent { get; set; }

    public decimal? MontoAdic { get; set; }

    public string CodCta { get; set; } = null!;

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

    public virtual SaCuentaBancaria CodCtaNavigation { get; set; } = null!;
}
