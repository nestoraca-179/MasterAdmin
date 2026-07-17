namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaAjPrecioCostoM
{
    /// <summary>
    /// Codigo del ajuste de precio/costo
    /// </summary>
    public string CodAjuste { get; set; } = null!;

    /// <summary>
    /// Descripcion del ajuste de precio/costo
    /// </summary>
    public string? DesAjuste { get; set; }

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string? CoAlma { get; set; }

    /// <summary>
    /// Tipo de Ajuste 0: Precio, 1: Costo
    /// </summary>
    public int TipoAjuste { get; set; }

    public string? TipoAjustePrecio { get; set; }

    public string? TipoAjusteCosto { get; set; }

    public string? MargenSuperior { get; set; }

    public string? MargenInferior { get; set; }

    public string? CoArtDesde { get; set; }

    public string? CoArtHasta { get; set; }

    /// <summary>
    /// Codigo de Linea
    /// </summary>
    public string? CoLin { get; set; }

    /// <summary>
    /// Codigo de Sub Linea
    /// </summary>
    public string? CoSubl { get; set; }

    /// <summary>
    /// Codigo de Categoria
    /// </summary>
    public string? CoCat { get; set; }

    /// <summary>
    /// Codigo de Proveedor
    /// </summary>
    public string? CoProv { get; set; }

    public string? Item { get; set; }

    public bool Procesado { get; set; }

    public DateTime? Fecha { get; set; }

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

    public string? CoMone { get; set; }

    public decimal? Tasa { get; set; }

    public virtual SaMoneda? CoMoneNavigation { get; set; }

    public virtual ICollection<SaAjPrecioCostoReng> SaAjPrecioCostoReng { get; set; } = new List<SaAjPrecioCostoReng>();
}
