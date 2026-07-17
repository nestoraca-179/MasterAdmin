namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArticulo
{
    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Fecha en que se registra la información
    /// </summary>
    public DateTime FechaReg { get; set; }

    /// <summary>
    /// Descripcion del artículo
    /// </summary>
    public string ArtDes { get; set; } = null!;

    /// <summary>
    /// V: Venta, C: Consumo, S: Servicio, F: Fabricacion, M: Materia Prima, N: Material de envase, E: Material de empaque (fijo=ART)
    /// </summary>
    public string Tipo { get; set; } = null!;

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Fecha en la que fue inhabilitado el producto
    /// </summary>
    public DateTime? FechaInac { get; set; }

    /// <summary>
    /// Codigo de Linea
    /// </summary>
    public string CoLin { get; set; } = null!;

    /// <summary>
    /// Codigo de Sub Linea
    /// </summary>
    public string CoSubl { get; set; } = null!;

    /// <summary>
    /// Codigo de Categoria
    /// </summary>
    public string CoCat { get; set; } = null!;

    /// <summary>
    /// Código del color relacionado con el artículo
    /// </summary>
    public string CoColor { get; set; } = null!;

    /// <summary>
    /// Ubicación del Artículo
    /// </summary>
    public string CoUbicacion { get; set; } = null!;

    /// <summary>
    /// Codigo de procedencia
    /// </summary>
    public string? CodProc { get; set; }

    /// <summary>
    /// Item del Artículo, representa un correlativo para la clasificación al cual pertenece el artículo
    /// </summary>
    public string? Item { get; set; }

    /// <summary>
    /// Modelo, aqui  se puede guardar otra codificación para el artículo.
    /// </summary>
    public string? Modelo { get; set; }

    /// <summary>
    /// Referencia, aqui  se puede guardar otra codificación para el artículo.
    /// </summary>
    public string? Ref { get; set; }

    /// <summary>
    /// Indica si el articulo es generico
    /// </summary>
    public bool Generico { get; set; }

    /// <summary>
    /// Indica si maneja Seriales
    /// </summary>
    public bool ManejaSerial { get; set; }

    /// <summary>
    /// Lote
    /// </summary>
    public bool ManejaLote { get; set; }

    /// <summary>
    /// Maneja lotes con vencimiento
    /// </summary>
    public bool ManejaLoteVenc { get; set; }

    /// <summary>
    /// Porcentaje del margen mínimo
    /// </summary>
    public decimal MargenMin { get; set; }

    /// <summary>
    /// Porcentaje del margen máximo
    /// </summary>
    public decimal MargenMax { get; set; }

    /// <summary>
    /// Tipo de impuesto (1) aplicado. 1: Tasa General, 2: Tasa A1, 3: Tasa A2, 4: Tasa A3, 5: Ventas Exentas, 6: Compras Exentas, 7: Exentos (fijo=ISV)
    /// </summary>
    public string TipoImp { get; set; } = null!;

    /// <summary>
    /// Tipo de impuesto (2) aplicado. 1: Tasa General, 2: Tasa A1, 3: Tasa A2, 4: Tasa A3, 5: Ventas Exentas, 6: Compras Exentas, 7: Exentos (fijo=ISV)
    /// </summary>
    public string? TipoImp2 { get; set; }

    /// <summary>
    /// Tipo de impuesto (3) aplicado. 1: Tasa General, 2: Tasa A1, 3: Tasa A2, 4: Tasa A3, 5: Ventas Exentas, 6: Compras Exentas, 7: Exentos (fijo=ISV)
    /// </summary>
    public string? TipoImp3 { get; set; }

    /// <summary>
    /// Codigo de concepto de I.S.L.R.
    /// </summary>
    public string? CoReten { get; set; }

    /// <summary>
    /// Garantia
    /// </summary>
    public string Garantia { get; set; } = null!;

    /// <summary>
    /// Volumen
    /// </summary>
    public decimal Volumen { get; set; }

    /// <summary>
    /// Peso
    /// </summary>
    public decimal Peso { get; set; }

    /// <summary>
    /// Stock mínimo a mantener
    /// </summary>
    public decimal StockMin { get; set; }

    /// <summary>
    /// Stock máximo a mantener
    /// </summary>
    public decimal StockMax { get; set; }

    /// <summary>
    /// Punto del Stock para hacer reposiciones
    /// </summary>
    public decimal StockPedido { get; set; }

    /// <summary>
    /// Indica el tipo de manejo de unidad que tiene el articulo. 0= Maneja una o multiples unidades (con relación); 1= Maneja dos unidades sin relacion
    /// </summary>
    public int RelacUnidad { get; set; }

    /// <summary>
    /// Puntajes para el vendedor
    /// </summary>
    public decimal PuntVen { get; set; }

    /// <summary>
    /// Puntajes para el cliente
    /// </summary>
    public decimal PuntCli { get; set; }

    /// <summary>
    /// Monto del impuesto sobre licores
    /// </summary>
    public decimal LicMonIlc { get; set; }

    /// <summary>
    /// Capacidad del licor
    /// </summary>
    public decimal LicCapacidad { get; set; }

    /// <summary>
    /// Grado alcoholico
    /// </summary>
    public decimal LicGradoAl { get; set; }

    /// <summary>
    /// Tipo de  Licor
    /// </summary>
    public string? LicTipo { get; set; }

    /// <summary>
    /// Indica si los precios se manejan en otra moneda.
    /// </summary>
    public bool PrecOm { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Tipo de costo que se utiliza para calcular el margen con respecto a los precios.  1: Ultimo Costo, 2: Costo Promedio, 3: Ultimo Costo, OM 4: Costo Promedio, OM 5: Reposicion, 6: Proveedor (fijo=TPC) 
    /// </summary>
    public string? TipoCos { get; set; }

    /// <summary>
    /// Monto comisión
    /// </summary>
    public decimal PorcMargenMinimo { get; set; }

    public decimal PorcMargenMaximo { get; set; }

    /// <summary>
    /// Monto comisión
    /// </summary>
    public decimal MontComi { get; set; }

    /// <summary>
    /// Porcentaje de arancel
    /// </summary>
    public decimal PorcArancel { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Codigo del proveedor al cual se le va a aplicar la retencion del iva a terceros
    /// </summary>
    public string? RetenIvaTercero { get; set; }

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

    /// <summary>
    /// Aux usodo en migracion para traer ultimo costo
    /// </summary>
    public decimal? AuxImp01 { get; set; }

    public virtual SaCatArticulo CoCatNavigation { get; set; } = null!;

    public virtual SaColor CoColorNavigation { get; set; } = null!;

    public virtual SaConIslr? CoRetenNavigation { get; set; }

    public virtual SaUbicacion CoUbicacionNavigation { get; set; } = null!;

    public virtual SaProcedencia? CodProcNavigation { get; set; }

    public virtual PvArticuloExt? PvArticuloExt { get; set; }

    public virtual SaProveedor? RetenIvaTerceroNavigation { get; set; }

    public virtual SaArtCaracteristica? SaArtCaracteristica { get; set; }

    public virtual ICollection<SaArtImagen> SaArtImagen { get; set; } = new List<SaArtImagen>();

    public virtual ICollection<SaArtImportacion> SaArtImportacion { get; set; } = new List<SaArtImportacion>();

    public virtual ICollection<SaArtMargen> SaArtMargen { get; set; } = new List<SaArtMargen>();

    public virtual ICollection<SaArtPrecio> SaArtPrecio { get; set; } = new List<SaArtPrecio>();

    public virtual ICollection<SaArtProveedorReng> SaArtProveedorReng { get; set; } = new List<SaArtProveedorReng>();

    public virtual ICollection<SaArtRelacionadoReng> SaArtRelacionadoRengCoArtNavigation { get; set; } = new List<SaArtRelacionadoReng>();

    public virtual ICollection<SaArtRelacionadoReng> SaArtRelacionadoRengCodRelacNavigation { get; set; } = new List<SaArtRelacionadoReng>();

    public virtual ICollection<SaArtUbicacion> SaArtUbicacion { get; set; } = new List<SaArtUbicacion>();

    public virtual ICollection<SaArtUnidad> SaArtUnidad { get; set; } = new List<SaArtUnidad>();

    public virtual ICollection<SaComisionGeneracion> SaComisionGeneracionCoArtDesdeNavigation { get; set; } = new List<SaComisionGeneracion>();

    public virtual ICollection<SaComisionGeneracion> SaComisionGeneracionCoArtHastaNavigation { get; set; } = new List<SaComisionGeneracion>();

    public virtual ICollection<SaComisionPrecioArticulo> SaComisionPrecioArticulo { get; set; } = new List<SaComisionPrecioArticulo>();

    public virtual ICollection<SaComisionRentabArticulo> SaComisionRentabArticulo { get; set; } = new List<SaComisionRentabArticulo>();

    public virtual ICollection<SaCostoHistoricoEntrada> SaCostoHistoricoEntrada { get; set; } = new List<SaCostoHistoricoEntrada>();

    public virtual ICollection<SaCostoHistoricoSalida> SaCostoHistoricoSalida { get; set; } = new List<SaCostoHistoricoSalida>();

    public virtual ICollection<SaDescArticulo> SaDescArticulo { get; set; } = new List<SaDescArticulo>();

    public virtual ICollection<SaLoteEntrada> SaLoteEntrada { get; set; } = new List<SaLoteEntrada>();

    public virtual ICollection<SaLoteSalida> SaLoteSalida { get; set; } = new List<SaLoteSalida>();

    public virtual ICollection<SaSeriales> SaSeriales { get; set; } = new List<SaSeriales>();

    public virtual ICollection<SaStockAlmacen> SaStockAlmacen { get; set; } = new List<SaStockAlmacen>();

    public virtual SaSubLinea SaSubLinea { get; set; } = null!;
}
