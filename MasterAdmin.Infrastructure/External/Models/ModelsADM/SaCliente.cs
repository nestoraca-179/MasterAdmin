namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCliente
{
    /// <summary>
    /// Codigo de Cliente
    /// </summary>
    public string CoCli { get; set; } = null!;

    /// <summary>
    /// Tipo de cliente
    /// </summary>
    public string TipCli { get; set; } = null!;

    /// <summary>
    /// Nombre de cliente
    /// </summary>
    public string CliDes { get; set; } = null!;

    /// <summary>
    /// Dirección
    /// </summary>
    public string? Direc1 { get; set; }

    /// <summary>
    /// Dirección de entrega
    /// </summary>
    public string? DirEnt2 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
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
    /// Indicativo de registro inactivo
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Responsable
    /// </summary>
    public string? Respons { get; set; }

    /// <summary>
    /// Fecha en que se registra la información
    /// </summary>
    public DateTime FechaReg { get; set; }

    /// <summary>
    /// Puntaje acumulado
    /// </summary>
    public int Puntaje { get; set; }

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
    /// Porcentaje de descuento por Pronto pago
    /// </summary>
    public decimal DescPpago { get; set; }

    /// <summary>
    /// Codigo de la Zona
    /// </summary>
    public string CoZon { get; set; } = null!;

    /// <summary>
    /// Código del Segmento
    /// </summary>
    public string CoSeg { get; set; } = null!;

    /// <summary>
    /// Codigo de vendedor
    /// </summary>
    public string CoVen { get; set; } = null!;

    /// <summary>
    /// Descuento Global
    /// </summary>
    public decimal DescGlob { get; set; }

    /// <summary>
    /// Horario de Caja
    /// </summary>
    public string? HorarCaja { get; set; }

    /// <summary>
    /// Frecuencia de visita
    /// </summary>
    public string? FrecuVist { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Lunes { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Martes { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Miercoles { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Jueves { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Viernes { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Sabado { get; set; }

    /// <summary>
    /// Indica si este día es de  visita
    /// </summary>
    public bool Domingo { get; set; }

    /// <summary>
    /// Registro de Información Fiscal
    /// </summary>
    public string? Rif { get; set; }

    /// <summary>
    /// Número de Información Tributaria
    /// </summary>
    public string? Nit { get; set; }

    /// <summary>
    /// Contribuyente especial (Sujeto objeto a retencion)
    /// </summary>
    public bool Contrib { get; set; }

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
    /// Correo electronico
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso/egreso asignada
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    /// <summary>
    /// Si es o no cliente jurídico
    /// </summary>
    public bool Juridico { get; set; }

    /// <summary>
    /// Clasificación  1: Normal, 2: Matriz, 3: Sucursal
    /// </summary>
    public int TipoAdi { get; set; }

    /// <summary>
    /// Codigo de cliente casa matriz
    /// </summary>
    public string? Matriz { get; set; }

    /// <summary>
    /// Código Tabulador del I.S.L.R.
    /// </summary>
    public string? CoTab { get; set; }

    /// <summary>
    /// 1: Natural Residente, 2: Natural No Residente, 3: Juridica Domiciliada, 4: Juridica No Domiciliada, 5: Exenta, 6: Tesoreria Nacional, 7: Otros , 8: Otros 2 (fijo=TPE)
    /// </summary>
    public string? TipoPer { get; set; }

    /// <summary>
    /// Valido
    /// </summary>
    public bool Valido { get; set; }

    /// <summary>
    /// Ciudad
    /// </summary>
    public string? Ciudad { get; set; }

    /// <summary>
    /// Código Postal
    /// </summary>
    public string? Zip { get; set; }

    /// <summary>
    /// Login
    /// </summary>
    public string? Login { get; set; }

    /// <summary>
    /// Contrasena
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Indica el web site del cliente
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// Posee credito
    /// </summary>
    public bool Sincredito { get; set; }

    /// <summary>
    /// Contribuyente especial (Sujeto objeto a retencion)
    /// </summary>
    public bool ContribuE { get; set; }

    /// <summary>
    /// Retener al registrar el documento
    /// </summary>
    public bool ReteRegisDoc { get; set; }

    /// <summary>
    /// Porcentaje de retencion
    /// </summary>
    public decimal PorcEsp { get; set; }

    /// <summary>
    /// Codigo de Pais
    /// </summary>
    public string? CoPais { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Serialp { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Salestax { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Estado { get; set; }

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
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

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

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaMoneda? CoMoneNavigation { get; set; }

    public virtual SaPais? CoPaisNavigation { get; set; }

    public virtual SaSegmento CoSegNavigation { get; set; } = null!;

    public virtual SaTabuladorIslr? CoTabNavigation { get; set; }

    public virtual SaVendedor CoVenNavigation { get; set; } = null!;

    public virtual SaZona CoZonNavigation { get; set; } = null!;

    public virtual SaCondicionPago? CondPagNavigation { get; set; }

    public virtual ICollection<SaCliente> InverseMatrizNavigation { get; set; } = new List<SaCliente>();

    public virtual SaCliente? MatrizNavigation { get; set; }

    public virtual ICollection<SaChequeDevueltoVenta> SaChequeDevueltoVenta { get; set; } = new List<SaChequeDevueltoVenta>();

    public virtual ICollection<SaCobro> SaCobro { get; set; } = new List<SaCobro>();

    public virtual ICollection<SaCotizacionCliente> SaCotizacionCliente { get; set; } = new List<SaCotizacionCliente>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDocumentoElectronico> SaDocumentoElectronicoCoCliDesdeNavigation { get; set; } = new List<SaDocumentoElectronico>();

    public virtual ICollection<SaDocumentoElectronico> SaDocumentoElectronicoCoCliHastaNavigation { get; set; } = new List<SaDocumentoElectronico>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVenta { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaFacturaVenta> SaFacturaVenta { get; set; } = new List<SaFacturaVenta>();

    public virtual ICollection<SaNotaDespachoVenta> SaNotaDespachoVenta { get; set; } = new List<SaNotaDespachoVenta>();

    public virtual ICollection<SaNotaEntregaVenta> SaNotaEntregaVenta { get; set; } = new List<SaNotaEntregaVenta>();

    public virtual ICollection<SaPedidoVenta> SaPedidoVenta { get; set; } = new List<SaPedidoVenta>();

    public virtual ICollection<SaPlantillaVenta> SaPlantillaVenta { get; set; } = new List<SaPlantillaVenta>();

    public virtual ICollection<StgFactLoteGen> StgFactLoteGenCoCl { get; set; } = new List<StgFactLoteGen>();

    public virtual ICollection<StgFactLoteGen> StgFactLoteGenCoCliHNavigation { get; set; } = new List<StgFactLoteGen>();

    public virtual SaTipoCliente TipCliNavigation { get; set; } = null!;
}
