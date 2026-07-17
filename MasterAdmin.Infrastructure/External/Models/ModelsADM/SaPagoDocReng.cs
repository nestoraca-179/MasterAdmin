namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaPagoDocReng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Número del pago
    /// </summary>
    public string CobNum { get; set; } = null!;

    /// <summary>
    /// Tipo de documento de cobro
    /// </summary>
    public string CoTipoDoc { get; set; } = null!;

    /// <summary>
    /// Número de documento
    /// </summary>
    public string NroDoc { get; set; } = null!;

    public string? NroFact { get; set; }

    /// <summary>
    /// *
    /// </summary>
    public decimal MontCob { get; set; }

    /// <summary>
    /// Indica el Porcentaje de Descuento DxPP
    /// </summary>
    public decimal DppagoPorcDesc { get; set; }

    /// <summary>
    /// Monto del Descuento por pronto pago
    /// </summary>
    public decimal DppagoMonto { get; set; }

    /// <summary>
    /// Monto Descuento Pronto Pago
    /// </summary>
    public decimal MontoRetencionIva { get; set; }

    /// <summary>
    /// *
    /// </summary>
    public decimal MontoRetencion { get; set; }

    /// <summary>
    /// Tipo documento de origen, FACT: Factura de Venta, NENT: Nota de Entrega, DCLI: Devolucion de Cliente, COMP: Factura de Compra, NREC: Nota de Recepcion, DPRO: Devolucion a Proveedor OCOM: Orden de Compra, CPRO: Cotizacion de Compra, PCOM: Plantilla de Compra, PCLI: Pedido de CLiente, CCLI: Cotizacion a Cliente,NDES: Nota de Despacho, PVEN: Plantilla de Venta, AJUE: Ajuste de Entrada, AJUS: Ajuste de Salida, TRAE: Traslado de Entrada, TRAS: Traslado de Salida, GCOM: Generacion de Compuesto, RGEN: Renglones de Compuesto
    /// </summary>
    public string? TipoDoc { get; set; }

    /// <summary>
    /// Numero de documento del cual fue importado (referencia, usar rowguid_doc)
    /// </summary>
    public string? NumDoc { get; set; }

    /// <summary>
    /// Identificador del renglon de pago del que se origino
    /// </summary>
    public Guid? RowguidRengOri { get; set; }

    /// <summary>
    /// Rowguid del Renglon Origen de la Factura que genero la retención de IVA a terceros
    /// </summary>
    public Guid? RetenTerceroRowguidOri { get; set; }

    public int? TipoOrigen { get; set; }

    public string? GenOrigen { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaPago CobNumNavigation { get; set; } = null!;

    public virtual ICollection<SaPagoDocReng> InverseRowguidRengOriNavigation { get; set; } = new List<SaPagoDocReng>();

    public virtual SaProveedor? RetenTerceroRowguidOriNavigation { get; set; }

    public virtual SaPagoDocReng? RowguidRengOriNavigation { get; set; }

    public virtual SaDocumentoCompra SaDocumentoCompra { get; set; } = null!;

    public virtual ICollection<SaPagoRentenReng> SaPagoRentenReng { get; set; } = new List<SaPagoRentenReng>();

    public virtual ICollection<SaPagoRetenIvaReng> SaPagoRetenIvaReng { get; set; } = new List<SaPagoRetenIvaReng>();
}
