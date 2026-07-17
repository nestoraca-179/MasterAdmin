namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCostoHistoricoSalida
{
    /// <summary>
    /// Identificador unico del registro de salida de costo
    /// </summary>
    public Guid CodCostoHistoricoSalida { get; set; }

    public Guid? CodCostoHistoricoEntrada { get; set; }

    /// <summary>
    /// Identificador unico del articulo relacionado (saArticulo.rowguid)
    /// </summary>
    public Guid CodArticuloRowguid { get; set; }

    /// <summary>
    /// Identificador unico del registro del cual procede (saNombreTabla.rowguid)
    /// </summary>
    public Guid DocOrig { get; set; }

    /// <summary>
    /// Costo promedio
    /// </summary>
    public decimal CostoPro { get; set; }

    /// <summary>
    /// Cantidad de articulos
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Tipo documento de origen, FACT: Factura de Venta, NENT: Nota de Entrega, DCLI: Devolucion de Cliente, COMP: Factura de Compra, NREC: Nota de Recepcion, DPRO: Devolucion a Proveedor OCOM: Orden de Compra, CPRO: Cotizacion de Compra, PCOM: Plantilla de Compra, PCLI: Pedido de CLiente, CCLI: Cotizacion a Cliente,NDES: Nota de Despacho, PVEN: Plantilla de Venta, AJUE: Ajuste de Entrada, AJUS: Ajuste de Salida, TRAE: Traslado de Entrada, TRAS: Traslado de Salida, GCOM: Generacion de Compuesto, RGEN: Renglones de Compuesto
    /// </summary>
    public string TipoDoc { get; set; } = null!;

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Fecha del documento asociado a la salida
    /// </summary>
    public DateTime FechaEmision { get; set; }

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CodAlmacen { get; set; } = null!;

    public virtual SaAlmacen CodAlmacenNavigation { get; set; } = null!;

    public virtual SaArticulo CodArticuloRow { get; set; } = null!;

    public virtual SaCostoHistoricoEntrada? CodCostoHistoricoEntradaNavigation { get; set; }

    public virtual ICollection<SaCostoHistoricoEntrada> SaCostoHistoricoEntrada { get; set; } = new List<SaCostoHistoricoEntrada>();
}
