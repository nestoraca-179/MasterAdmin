namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaAjPrecioCostoAuto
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

    /// <summary>
    /// 1: incremento, 2: disminucion, 3: reemplazo
    /// </summary>
    public int? Metodo { get; set; }

    /// <summary>
    /// 1: Monto, 2: Porcentaje, 3: Margen ganancia min, 4: Margen ganancia max
    /// </summary>
    public int? TipoCalculo { get; set; }

    public decimal Valor { get; set; }

    public decimal Factor { get; set; }

    public bool Redondeo { get; set; }

    /// <summary>
    /// 1: Equitativo, 2: Superior, 3: Inferior
    /// </summary>
    public int? TipoRedondeo { get; set; }

    public string? ValorRedondeo { get; set; }

    /// <summary>
    /// 1: Tomar el margen de ganancia máximo, 2: No tomar en cuenta el máximo de ganancia, 3: No realizar ajuste
    /// </summary>
    public string? MargenSuperior { get; set; }

    /// <summary>
    /// 1: Tomar el margen de ganancia mínimo, 2: No tomar en cuenta el mínimo de ganancia, 3: No realizar ajuste
    /// </summary>
    public string? MargenInferior { get; set; }

    public string? Condicion1 { get; set; }

    public string? Condicion2 { get; set; }

    public decimal? ValorCondicion1 { get; set; }

    /// <summary>
    /// 1: Y, 0: O
    /// </summary>
    public int? OperadorLogico { get; set; }

    public decimal? ValorCondicion2 { get; set; }

    public string? CoArtDesde { get; set; }

    public string? CoArtHasta { get; set; }

    public string? CoLinDesde { get; set; }

    public string? CoLinHasta { get; set; }

    public string? CoSublDesde { get; set; }

    public string? CoSublHasta { get; set; }

    public string? CoCatDesde { get; set; }

    public string? CoCatHasta { get; set; }

    public string? CoProvDesde { get; set; }

    public string? CoProvHasta { get; set; }

    public string? ItemDesde { get; set; }

    public string? ItemHasta { get; set; }

    public DateTime? VigenciaDesde { get; set; }

    public DateTime? VigenciaHasta { get; set; }

    /// <summary>
    /// Indica si se actualizan los precios del artículo o rango de artículos tomando como base un tipo de costo en específico a determinada fecha y/o en un almacén en particular.
    /// </summary>
    public bool BasadoEn { get; set; }

    /// <summary>
    /// Tipo de costo en el cual se basa el ajuste del precio
    /// </summary>
    public string? BasadoEnCosto { get; set; }

    /// <summary>
    /// Fecha a la cual se realizará el cálculo de costo del artículo o rango de artículos
    /// </summary>
    public DateTime? BasadoEnFecha { get; set; }

    /// <summary>
    /// Almacén a considerar para el cálculo del costo del artículo o rando de artículos
    /// </summary>
    public string? BasadoEnCoAlma { get; set; }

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

    public virtual SaAlmacen? BasadoEnCoAlmaNavigation { get; set; }

    public virtual SaMoneda? CoMoneNavigation { get; set; }
}
