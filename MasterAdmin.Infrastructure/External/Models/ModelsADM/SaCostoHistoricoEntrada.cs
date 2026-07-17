namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCostoHistoricoEntrada
{
    /// <summary>
    /// Identificador unico del registro de entrada de costo
    /// </summary>
    public Guid CodCostoHistoricoEntrada { get; set; }

    /// <summary>
    /// Identificador unico del articulo relacionado (saArticulo.rowguid)
    /// </summary>
    public Guid CodArticuloRowguid { get; set; }

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CodAlmacen { get; set; } = null!;

    /// <summary>
    /// Tipo documento de origen, FACT: Factura de Venta, NENT: Nota de Entrega, DCLI: Devolucion de Cliente, COMP: Factura de Compra, NREC: Nota de Recepcion, DPRO: Devolucion a Proveedor OCOM: Orden de Compra, CPRO: Cotizacion de Compra, PCOM: Plantilla de Compra, PCLI: Pedido de CLiente, CCLI: Cotizacion a Cliente,NDES: Nota de Despacho, PVEN: Plantilla de Venta, AJUE: Ajuste de Entrada, AJUS: Ajuste de Salida, TRAE: Traslado de Entrada, TRAS: Traslado de Salida, GCOM: Generacion de Compuesto, RGEN: Renglones de Compuesto
    /// </summary>
    public string TipoDoc { get; set; } = null!;

    /// <summary>
    /// Identificador unico del registro del cual procede (saNombreTabla.rowguid)
    /// </summary>
    public Guid DocOrig { get; set; }

    public Guid? CodCostoHistoricoSalidaOrig { get; set; }

    /// <summary>
    /// Cantidad de articulos relacionados a la entrada de costo
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Cantidad de ariculos relacionados en historico de salida  (UEPS, PEPS) 
    /// </summary>
    public decimal CantidadUsada { get; set; }

    /// <summary>
    /// Costo del articulo
    /// </summary>
    public decimal Costo { get; set; }

    /// <summary>
    /// Costo promedio
    /// </summary>
    public decimal CostoPro { get; set; }

    /// <summary>
    /// Fecha del documento asociado a la entrada de costo
    /// </summary>
    public DateTime FechaEmision { get; set; }

    /// <summary>
    /// Fecha de registro fisico en la base de datos del registro (Generalmente fe_us_in)
    /// </summary>
    public DateTime FechaRegistro { get; set; }

    /// <summary>
    /// Reservado para implementaciones futuras
    /// </summary>
    public DateTime? FechaRecepcion { get; set; }

    public int RengNum { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual SaAlmacen CodAlmacenNavigation { get; set; } = null!;

    public virtual SaArticulo CodArticuloRow { get; set; } = null!;

    public virtual SaCostoHistoricoSalida? CodCostoHistoricoSalidaOrigNavigation { get; set; }

    public virtual ICollection<SaCostoHistoricoSalida> SaCostoHistoricoSalida { get; set; } = new List<SaCostoHistoricoSalida>();
}
