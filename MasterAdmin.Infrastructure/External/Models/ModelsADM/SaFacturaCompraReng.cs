namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaFacturaCompraReng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Numero de documento
    /// </summary>
    public string DocNum { get; set; } = null!;

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Descripcion adicional del articulo
    /// </summary>
    public string? DesArt { get; set; }

    /// <summary>
    /// Codigo de la unidad
    /// </summary>
    public string CoUni { get; set; } = null!;

    /// <summary>
    /// Codigo de la unidad secundaria
    /// </summary>
    public string? ScoUni { get; set; }

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Tipo de impuesto (1) aplicado
    /// </summary>
    public string TipoImp { get; set; } = null!;

    /// <summary>
    /// Tipo de impuesto (2) aplicado
    /// </summary>
    public string? TipoImp2 { get; set; }

    /// <summary>
    /// Tipo de impuesto (3) aplicado
    /// </summary>
    public string? TipoImp3 { get; set; }

    /// <summary>
    /// Tipo documento de origen, FACT: Factura de Venta, NENT: Nota de Entrega, DCLI: Devolucion de Cliente, COMP: Factura de Compra, NREC: Nota de Recepcion, DPRO: Devolucion a Proveedor OCOM: Orden de Compra, CPRO: Cotizacion de Compra, PCOM: Plantilla de Compra, PCLI: Pedido de CLiente, CCLI: Cotizacion a Cliente,NDES: Nota de Despacho, PVEN: Plantilla de Venta, AJUE: Ajuste de Entrada, AJUS: Ajuste de Salida, TRAE: Traslado de Entrada, TRAS: Traslado de Salida, GCOM: Generacion de Compuesto, RGEN: Renglones de Compuesto
    /// </summary>
    public string? TipoDoc { get; set; }

    /// <summary>
    /// Porcentaje de descuento
    /// </summary>
    public string? PorcDesc { get; set; }

    /// <summary>
    /// Numero de documento del cual fue importado (referencia, usar rowguid_doc)
    /// </summary>
    public string? NumDoc { get; set; }

    public Guid? RowguidDoc { get; set; }

    /// <summary>
    /// Monto neto del renglon
    /// </summary>
    public decimal RengNeto { get; set; }

    /// <summary>
    /// Costo unitario
    /// </summary>
    public decimal CostUnit { get; set; }

    /// <summary>
    /// Costo unitario en otra moneda (reservado para futuras implementaciones)
    /// </summary>
    public decimal CostUnitOm { get; set; }

    /// <summary>
    /// Total artículos del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal TotalArt { get; set; }

    /// <summary>
    /// Total artículos (en unidad secundaria) del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal StotalArt { get; set; }

    /// <summary>
    /// Monto correspondiente a otros
    /// </summary>
    public decimal Otros { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (1) aplicado
    /// </summary>
    public decimal PorcImp { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (2) aplicado
    /// </summary>
    public decimal PorcImp2 { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (3) aplicado
    /// </summary>
    public decimal PorcImp3 { get; set; }

    /// <summary>
    /// Monto de impuesto (1) aplicado
    /// </summary>
    public decimal MontoImp { get; set; }

    /// <summary>
    /// Monto de impuesto (2) aplicado
    /// </summary>
    public decimal MontoImp2 { get; set; }

    /// <summary>
    /// Monto de impuesto (3) aplicado
    /// </summary>
    public decimal MontoImp3 { get; set; }

    /// <summary>
    /// Porcentaje de arancel
    /// </summary>
    public decimal PorcGas { get; set; }

    /// <summary>
    /// Cantidad devuelta
    /// </summary>
    public decimal TotalDev { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal MontoDev { get; set; }

    /// <summary>
    /// Posee asignado informacion de lotes
    /// </summary>
    public bool LoteAsignado { get; set; }

    /// <summary>
    /// Monto de descuento global
    /// </summary>
    public decimal MontoDescGlob { get; set; }

    public decimal MontoRecaGlob { get; set; }

    public decimal Otros1Glob { get; set; }

    public decimal Otros2Glob { get; set; }

    public decimal Otros3Glob { get; set; }

    public decimal MontoImpAfecGlob { get; set; }

    public decimal MontoImp2AfecGlob { get; set; }

    public decimal MontoImp3AfecGlob { get; set; }

    /// <summary>
    /// Monto del descuento aplicado
    /// </summary>
    public decimal MontoDesc { get; set; }

    /// <summary>
    /// Cantidad pendiente por exportar a otros documentos
    /// </summary>
    public decimal Pendiente { get; set; }

    /// <summary>
    /// Reservado para futruras implementaciones
    /// </summary>
    public decimal Pendiente2 { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Costo promedio unitario
    /// </summary>
    public decimal CostoAdi1 { get; set; }

    /// <summary>
    /// Ultimo costo Otra moneda
    /// </summary>
    public decimal CostoAdi2 { get; set; }

    /// <summary>
    /// Costo Promedio Otra Moneda
    /// </summary>
    public decimal CostoAdi3 { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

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
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaFacturaCompra DocNumNavigation { get; set; } = null!;

    public virtual SaArtUnidad SaArtUnidad { get; set; } = null!;

    public virtual SaArtUnidad? SaArtUnidadNavigation { get; set; }

    public virtual SaDatosDeImportacion? SaDatosDeImportacion { get; set; }

    public virtual ICollection<SaDistribCostoDestinoReng> SaDistribCostoDestinoReng { get; set; } = new List<SaDistribCostoDestinoReng>();

    public virtual ICollection<SaDistribCostoOrigenReng> SaDistribCostoOrigenReng { get; set; } = new List<SaDistribCostoOrigenReng>();

    public virtual SaFactCompRengCaracteristicasAdic? SaFactCompRengCaracteristicasAdic { get; set; }

    public virtual SaFactCompRengPesoVolumen? SaFactCompRengPesoVolumen { get; set; }

    public virtual SaFacturaCompraRengExt? SaFacturaCompraRengExt { get; set; }
}
