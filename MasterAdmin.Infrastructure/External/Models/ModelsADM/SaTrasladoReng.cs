namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTrasladoReng
{
    /// <summary>
    /// Codigo de Traslado
    /// </summary>
    public string TrasNum { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Total artículos del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal TotalArt { get; set; }

    /// <summary>
    /// Total artículos (en unidad secundaria) del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal StotalArt { get; set; }

    /// <summary>
    /// Codigo de la unidad
    /// </summary>
    public string CoUni { get; set; } = null!;

    /// <summary>
    /// Codigo de la unidad secundaria
    /// </summary>
    public string? ScoUni { get; set; }

    /// <summary>
    /// Costo unitario
    /// </summary>
    public decimal CostUnit { get; set; }

    /// <summary>
    /// Posee asignado informacion de lotes
    /// </summary>
    public bool LoteAsignado { get; set; }

    /// <summary>
    /// Costo Adicional 1 del renglon, por articulo (prorateo del campo monto_dist del encabezado)
    /// </summary>
    public decimal CostoAdi1 { get; set; }

    /// <summary>
    /// Costo Adicional 2 del renglon, por articulo (reservado para futuras implementaciones)
    /// </summary>
    public decimal CostoAdi2 { get; set; }

    /// <summary>
    /// Costo Adicional 3 del renglon, por articulo (reservado para futuras implementaciones)
    /// </summary>
    public decimal CostoAdi3 { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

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

    public virtual SaArtUnidad SaArtUnidad { get; set; } = null!;

    public virtual SaArtUnidad? SaArtUnidadNavigation { get; set; }

    public virtual SaTraslado TrasNumNavigation { get; set; } = null!;
}
