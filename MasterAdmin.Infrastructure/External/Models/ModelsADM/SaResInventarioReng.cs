namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaResInventarioReng
{
    /// <summary>
    /// Número del resultado de inventario
    /// </summary>
    public string NumResinv { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Codigo de la unidad
    /// </summary>
    public string CoUni { get; set; } = null!;

    /// <summary>
    /// Codigo de la unidad secundaria
    /// </summary>
    public string? ScoUni { get; set; }

    public decimal TotalArtTeo { get; set; }

    /// <summary>
    /// Total artículos del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal TotalArt { get; set; }

    public decimal StotalArtTeo { get; set; }

    /// <summary>
    /// Total artículos (en unidad secundaria) del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal StotalArt { get; set; }

    /// <summary>
    /// Costo unitario
    /// </summary>
    public decimal CostUnit { get; set; }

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

    public virtual SaResInventario NumResinvNavigation { get; set; } = null!;

    public virtual SaArtUnidad SaArtUnidad { get; set; } = null!;

    public virtual SaArtUnidad? SaArtUnidadNavigation { get; set; }
}
