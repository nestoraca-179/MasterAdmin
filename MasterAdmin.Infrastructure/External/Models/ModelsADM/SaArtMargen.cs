namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtMargen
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
    /// Porcentaje minimo
    /// </summary>
    public decimal MontoMin { get; set; }

    /// <summary>
    /// Porcentaje maximo
    /// </summary>
    public decimal MontoMax { get; set; }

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

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;

    public virtual SaTipoPrecio CoPrecioNavigation { get; set; } = null!;
}
