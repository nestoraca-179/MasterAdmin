namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaLoteEntrada
{
    /// <summary>
    /// Identificador unico del documento de origen
    /// </summary>
    public Guid RowguidReng { get; set; }

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Tipo documento de origen, FACT: Factura de Venta, NENT: Nota de Entrega, DCLI: Devolucion de Cliente, COMP: Factura de Compra, NREC: Nota de Recepcion, DPRO: Devolucion a Proveedor OCOM: Orden de Compra, CPRO: Cotizacion de Compra, PCOM: Plantilla de Compra, PCLI: Pedido de CLiente, CCLI: Cotizacion a Cliente,NDES: Nota de Despacho, PVEN: Plantilla de Venta, AJUE: Ajuste de Entrada, AJUS: Ajuste de Salida, TRAE: Traslado de Entrada, TRAS: Traslado de Salida, GCOM: Generacion de Compuesto, RGEN: Renglones de Compuesto
    /// </summary>
    public string TipoDoc { get; set; } = null!;

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Identificador del lote
    /// </summary>
    public string NumeroLote { get; set; } = null!;

    /// <summary>
    /// Fecha de elaboracion/inicio del lote
    /// </summary>
    public DateTime? FechaInicio { get; set; }

    /// <summary>
    /// Fecha de expiracion del lote
    /// </summary>
    public DateTime? FechaExpiracion { get; set; }

    /// <summary>
    /// Cantidad del lote
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Stock disponible para el lote
    /// </summary>
    public decimal StockActual { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal Precio { get; set; }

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

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;

    public virtual ICollection<SaLoteSalida> SaLoteSalida { get; set; } = new List<SaLoteSalida>();
}
