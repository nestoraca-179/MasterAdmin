namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtCompuestoGen
{
    /// <summary>
    /// Número de la Generación
    /// </summary>
    public string GeneNum { get; set; } = null!;

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Codigo de la unidad
    /// </summary>
    public string CoUni { get; set; } = null!;

    /// <summary>
    /// Fecha del Movimiento
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Total artículos del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal TotalArt { get; set; }

    /// <summary>
    /// Total artículos (en unidad secundaria) del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal StotalArt { get; set; }

    /// <summary>
    /// Costo total de la operación
    /// </summary>
    public decimal CostoTot { get; set; }

    /// <summary>
    /// Indica si el articulo generico fue generado
    /// </summary>
    public bool GeneArt { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public int? SerialesS { get; set; }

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

    /// <summary>
    /// Codigo de la unidad secundaria
    /// </summary>
    public string? ScoUni { get; set; }

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaArtCompuesto CoArtNavigation { get; set; } = null!;

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual ICollection<SaArtCompuestoGenReng> SaArtCompuestoGenReng { get; set; } = new List<SaArtCompuestoGenReng>();

    public virtual SaArtUnidad SaArtUnidad { get; set; } = null!;
}
