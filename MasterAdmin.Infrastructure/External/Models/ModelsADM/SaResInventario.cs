namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaResInventario
{
    /// <summary>
    /// Número del resultado de Inventario
    /// </summary>
    public string NumResinv { get; set; } = null!;

    /// <summary>
    /// Descripcion del resultado de Inventario
    /// </summary>
    public string? DesResinv { get; set; }

    /// <summary>
    /// Fecha del resultado de  Inventario
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del inventario fisico
    /// </summary>
    public string CoInvfisico { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo8 { get; set; }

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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaInventarioFisico CoInvfisicoNavigation { get; set; } = null!;

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual ICollection<SaResInventarioReng> SaResInventarioReng { get; set; } = new List<SaResInventarioReng>();
}
