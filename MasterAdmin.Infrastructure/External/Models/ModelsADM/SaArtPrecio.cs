namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtPrecio
{
    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Codigo del tipo de precio
    /// </summary>
    public string CoPrecio { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen o TODOS cuando aplica a todos los almacenes (Campo calculado)
    /// </summary>
    public string CoAlmaCalculado { get; set; } = null!;

    /// <summary>
    /// Fecha inicial de vigencia del precio
    /// </summary>
    public DateTime Desde { get; set; }

    /// <summary>
    /// Fecha final de vigencia de precio
    /// </summary>
    public DateTime? Hasta { get; set; }

    /// <summary>
    /// Codigo del almacen (null equivale a todos los almacenes)
    /// </summary>
    public string? CoAlma { get; set; }

    /// <summary>
    /// Monto del precio
    /// </summary>
    public decimal Monto { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Montoadi1 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Montoadi2 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Montoadi3 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Montoadi4 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Montoadi5 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public bool PrecioOm { get; set; }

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

    public string? CoMone { get; set; }

    public bool Inactivo { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaAlmacen? CoAlmaNavigation { get; set; }

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;

    public virtual SaTipoPrecio CoPrecioNavigation { get; set; } = null!;
}
