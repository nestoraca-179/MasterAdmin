namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaStockAlmacen
{
    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    /// <summary>
    /// Stock Actual del Artículo
    /// </summary>
    public decimal Stock { get; set; }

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

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;
}
