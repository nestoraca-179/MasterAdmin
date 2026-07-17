namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaProveedor
{
    /// <summary>
    /// Codigo de Proveedor
    /// </summary>
    public string CoProv { get; set; } = null!;

    /// <summary>
    /// Noimbre del proveedor
    /// </summary>
    public string ProvDes { get; set; } = null!;

    /// <summary>
    /// Código del Segmento
    /// </summary>
    public string CoSeg { get; set; } = null!;

    /// <summary>
    /// Codigo de la Zona
    /// </summary>
    public string CoZon { get; set; } = null!;

    /// <summary>
    /// Tipo de proveedor
    /// </summary>
    public string TipPro { get; set; } = null!;

    /// <summary>
    /// Indicativo de registro inactivo
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Dirección
    /// </summary>
    public string? Direc1 { get; set; }

    /// <summary>
    /// Para futuras implementaciones
    /// </summary>
    public string? Direc2 { get; set; }

    /// <summary>
    /// Información de los numeros telefonicos
    /// </summary>
    public string? Telefonos { get; set; }

    /// <summary>
    /// Información sobre el fax
    /// </summary>
    public string? Fax { get; set; }

    /// <summary>
    /// Responsable
    /// </summary>
    public string? Respons { get; set; }

    /// <summary>
    /// Fecha en que se registra la información
    /// </summary>
    public DateTime FechaReg { get; set; }

    /// <summary>
    /// Limite de Credito
    /// </summary>
    public decimal MontCre { get; set; }

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string? CoMone { get; set; }

    /// <summary>
    /// Codigo de condicion de pago
    /// </summary>
    public string? CondPag { get; set; }

    /// <summary>
    /// Días de credito
    /// </summary>
    public int PlazPag { get; set; }

    /// <summary>
    /// % de descuento por Pronto pago
    /// </summary>
    public decimal DescPpago { get; set; }

    /// <summary>
    /// Descuento Global
    /// </summary>
    public decimal DescGlob { get; set; }

    /// <summary>
    /// Registro de Información Fiscal
    /// </summary>
    public string? Rif { get; set; }

    /// <summary>
    /// Marca que identifica si es nacional o extranjero
    /// </summary>
    public bool Nacional { get; set; }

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
    /// Número de Información Tributaria
    /// </summary>
    public string? Nit { get; set; }

    /// <summary>
    /// Correo electronico
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso/egreso asignada
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Clasificación del Proveedor (Normal=1; Casa matriz=2; Sucursal=3)
    /// </summary>
    public int TipoAdi { get; set; }

    /// <summary>
    /// Casa Matriz
    /// </summary>
    public string? Matriz { get; set; }

    /// <summary>
    /// Código Tabulador del I.S.L.R.
    /// </summary>
    public string? CoTab { get; set; }

    /// <summary>
    /// Tipo de persona
    /// </summary>
    public string? TipoPer { get; set; }

    /// <summary>
    /// Codigo de Pais
    /// </summary>
    public string? CoPais { get; set; }

    /// <summary>
    /// Ciudad
    /// </summary>
    public string? Ciudad { get; set; }

    /// <summary>
    /// Código Postal
    /// </summary>
    public string? Zip { get; set; }

    /// <summary>
    /// Indica el web site del prov
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// Usado para impuesto solo en usa
    /// </summary>
    public string? Formtype { get; set; }

    /// <summary>
    /// Usado para impuesto solo en usa
    /// </summary>
    public string? Taxid { get; set; }

    /// <summary>
    /// Contribuyente especial
    /// </summary>
    public bool ContribuE { get; set; }

    /// <summary>
    /// Retener al registrar el documento
    /// </summary>
    public bool ReteRegisDoc { get; set; }

    /// <summary>
    /// *
    /// </summary>
    public decimal PorcEsp { get; set; }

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
    /// Email alterno para documentos electrónicos
    /// </summary>
    public string? EmailAlterno { get; set; }

    /// <summary>
    /// Indica si se le podrá hacer retención ISLR automática al proveedor.
    /// </summary>
    public bool SujetoObjRetenIslrAuto { get; set; }

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaMoneda? CoMoneNavigation { get; set; }

    public virtual SaPais? CoPaisNavigation { get; set; }

    public virtual SaSegmento CoSegNavigation { get; set; } = null!;

    public virtual SaTabuladorIslr? CoTabNavigation { get; set; }

    public virtual SaZona CoZonNavigation { get; set; } = null!;

    public virtual SaCondicionPago? CondPagNavigation { get; set; }

    public virtual ICollection<SaProveedor> InverseMatrizNavigation { get; set; } = new List<SaProveedor>();

    public virtual SaProveedor? MatrizNavigation { get; set; }

    public virtual ICollection<SaArtProveedorReng> SaArtProveedorReng { get; set; } = new List<SaArtProveedorReng>();

    public virtual ICollection<SaArticulo> SaArticulo { get; set; } = new List<SaArticulo>();

    public virtual ICollection<SaChequeDevueltoCompra> SaChequeDevueltoCompra { get; set; } = new List<SaChequeDevueltoCompra>();

    public virtual ICollection<SaCotizacionProveedor> SaCotizacionProveedor { get; set; } = new List<SaCotizacionProveedor>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompraCoProvNavigation { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompraProvTerNavigation { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoElectronico> SaDocumentoElectronicoCoProvDesdeNavigation { get; set; } = new List<SaDocumentoElectronico>();

    public virtual ICollection<SaDocumentoElectronico> SaDocumentoElectronicoCoProvHastaNavigation { get; set; } = new List<SaDocumentoElectronico>();

    public virtual ICollection<SaFacturaCompra> SaFacturaCompra { get; set; } = new List<SaFacturaCompra>();

    public virtual ICollection<SaNotaRecepcionCompra> SaNotaRecepcionCompra { get; set; } = new List<SaNotaRecepcionCompra>();

    public virtual ICollection<SaOrdenCompra> SaOrdenCompra { get; set; } = new List<SaOrdenCompra>();

    public virtual ICollection<SaPago> SaPago { get; set; } = new List<SaPago>();

    public virtual ICollection<SaPagoDocReng> SaPagoDocReng { get; set; } = new List<SaPagoDocReng>();

    public virtual ICollection<SaPlantillaCompra> SaPlantillaCompra { get; set; } = new List<SaPlantillaCompra>();

    public virtual SaTipoProveedor TipProNavigation { get; set; } = null!;
}
