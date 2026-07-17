namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class ParEmp
{
    /// <summary>
    /// Código de la empresa
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public int TabNum { get; set; }

    /// <summary>
    /// Logo
    /// </summary>
    public byte[]? Logo { get; set; }

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public DateTime FechaRes { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 1
    /// </summary>
    public string? TempChar1 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 2
    /// </summary>
    public string? TempChar2 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor3
    /// </summary>
    public string? TempChar3 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 4
    /// </summary>
    public string? TempChar4 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 5
    /// </summary>
    public string? TempChar5 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 6
    /// </summary>
    public string? TempChar6 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 7
    /// </summary>
    public string? TempChar7 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 8
    /// </summary>
    public string? TempChar8 { get; set; }

    /// <summary>
    /// Parametros Especiales Fecha
    /// </summary>
    public DateTime TempFech { get; set; }

    /// <summary>
    /// Parametros Especiales Correlativo
    /// </summary>
    public int TempNum { get; set; }

    /// <summary>
    /// Camino de la empresa, Integracion Administrativo
    /// </summary>
    public string? EmpAdm { get; set; }

    /// <summary>
    /// Camino de la empresa, Integracion Contabilidad
    /// </summary>
    public string? EmpCont { get; set; }

    /// <summary>
    /// Camino de la empresa, Integracion Nomina
    /// </summary>
    public string? EmpNom { get; set; }

    /// <summary>
    /// Dirección URL de Sistema Administrativo al cual se va a integrar
    /// </summary>
    public string? UrlservidorwebAdmin { get; set; }

    /// <summary>
    /// Dirección URL de Sistema de Contabilidad al cual se va a integrar
    /// </summary>
    public string? UrlservidorwebCont { get; set; }

    /// <summary>
    /// Dirección URL de Sistema de Nomina al cual se va a integrar
    /// </summary>
    public string? UrlservidorwebNom { get; set; }

    /// <summary>
    /// Proveedor Extranjero (Tipo de I.V.A.)
    /// </summary>
    public string? TipoImpProvExt { get; set; }

    /// <summary>
    /// Indica si el producto administrativo usa el protocolo nettcp para la transmisión de mensajes con el servidor
    /// </summary>
    public bool NetTcpAdmin { get; set; }

    /// <summary>
    /// Indica si el producto contabilidad usa el protocolo nettcp para la transmisión de mensajes con el servidor
    /// </summary>
    public bool NetTcpCont { get; set; }

    /// <summary>
    /// Indica si el producto nómina usa el protocolo nettcp para la transmisión de mensajes con el servidor
    /// </summary>
    public bool NetTcpNom { get; set; }

    /// <summary>
    /// Usuario del WebService para la integración con Administrativo
    /// </summary>
    public string? LoginAdmin { get; set; }

    /// <summary>
    /// Contraseña del WebService para la integración con Administrativo
    /// </summary>
    public string? PasswordAdmin { get; set; }

    /// <summary>
    /// Usuario del WebService para la integración con Contabilidad
    /// </summary>
    public string? LoginCont { get; set; }

    /// <summary>
    /// Contraseña del WebService para la integración con Contabilidad
    /// </summary>
    public string? PasswordCont { get; set; }

    /// <summary>
    /// Usuario del WebService para la integración con Nomina
    /// </summary>
    public string? LoginNom { get; set; }

    /// <summary>
    /// Contraseña del WebService para la integración con Nomina
    /// </summary>
    public string? PasswordNom { get; set; }

    /// <summary>
    /// Fecha de la última contabilización
    /// </summary>
    public DateTime FecCont { get; set; }

    /// <summary>
    /// Código de la cuenta de ajuste por diferencia
    /// </summary>
    public string? CoCueAju { get; set; }

    /// <summary>
    /// *
    /// </summary>
    public int Tempor1 { get; set; }

    /// <summary>
    /// Moneda Base del Sistema. Antíguo moneda
    /// </summary>
    public string GMoneda { get; set; } = null!;

    /// <summary>
    /// Indica si se va mostrar el campo modelo en los artículos y reportes. (False No mostrar, True Si mostrar). Antíguo p_para1 (obsoleto no se usa)
    /// </summary>
    public bool GMostrarModelo { get; set; }

    /// <summary>
    /// Declaración de Planilla fiscal (Permitir = 0, mostrar mensaje de advertencia = 1, no permitir = 2)
    /// </summary>
    public int GAlertaF { get; set; }

    public bool PDescArt { get; set; }

    public bool PDescCat { get; set; }

    public bool PDescGlo { get; set; }

    public bool PDescLin { get; set; }

    /// <summary>
    /// Permite redondeo en las ventas
    /// </summary>
    public bool VRedondeo { get; set; }

    /// <summary>
    /// Tiop de redondeo en ventas (Equitativo = 0, Superior = 1, Inferior = 2)
    /// </summary>
    public int VTipoRedondeo { get; set; }

    public string? VValorRedondeo { get; set; }

    /// <summary>
    /// Permite redondeo en las compras
    /// </summary>
    public bool CRedondeo { get; set; }

    /// <summary>
    /// Tipo de redondeo en compras(Equitativo = 0, Superior = 1, Inferior = 2)
    /// </summary>
    public int CTipoRedondeo { get; set; }

    public string? CValorRedondeo { get; set; }

    /// <summary>
    /// Indica si la empresa maneja sucursales  (False No maneja, True Si maneja). Antíguo p_sucursal
    /// </summary>
    public bool VManejaSucursales { get; set; }

    public bool VConceptoDespacho { get; set; }

    public bool VManejoDireccionEntrega { get; set; }

    /// <summary>
    /// Tipo de Cliente por defecto para cliente generico
    /// </summary>
    public string? VTipCli { get; set; }

    /// <summary>
    /// Codigo del Vendedor por defecto para cliente generico
    /// </summary>
    public string? VCoVen { get; set; }

    /// <summary>
    /// Codigo de la condicion de pago por defecto para cliente generico
    /// </summary>
    public string? VCondPago { get; set; }

    /// <summary>
    /// Cuenta de ingreso egreso por defecto para cliente generico
    /// </summary>
    public string? VCtaIngEgr { get; set; }

    /// <summary>
    /// Codigo del segmento por defecto para cliente generico
    /// </summary>
    public string? VCoSeg { get; set; }

    /// <summary>
    /// codigo de la Zona por defecto para cliente generico
    /// </summary>
    public string? VCoZon { get; set; }

    /// <summary>
    /// Tipo de persona por defecto para cliente generico
    /// </summary>
    public string? VTipoPer { get; set; }

    public bool IStockNegativoAdvertencia { get; set; }

    /// <summary>
    /// Indica si la empresa maneja stock negativo. (False No maneja, True Si maneja). Antíguo p_stock_neg
    /// </summary>
    public bool IStockNegativo { get; set; }

    /// <summary>
    /// Cantidad de Décimales en existencia. Antíguo cant_art
    /// </summary>
    public int IDecStock { get; set; }

    /// <summary>
    /// Cantidad de Décimales en Costos. Antíguo dec_cost
    /// </summary>
    public int IDecCosto { get; set; }

    /// <summary>
    /// Cantidad de Décimales en Precios. Antíguo dec_prec
    /// </summary>
    public int IDecPrecio { get; set; }

    /// <summary>
    /// Indica si maneja múltiples monedas. (False No maneja, True Si maneja). Antíguo p_cyf_dol
    /// </summary>
    public bool IMultipleMoneda { get; set; }

    /// <summary>
    /// Moneda adicional para costos/precios. Antíguo mone_art
    /// </summary>
    public string? IMonedaArticulo { get; set; }

    /// <summary>
    /// No permitir el mismo serial en diferentes artículos. (False No lo permite, True Si lo permite). Antíguo p_ser_art
    /// </summary>
    public bool ISerialesArticulo { get; set; }

    /// <summary>
    /// Indica si maneja impuesto a licores. (False No manjea, True Si maneja). Antíguo p_licores
    /// </summary>
    public bool ILicores { get; set; }

    /// <summary>
    /// Tipo de costo para devoluciones. (0.Tradicional, 1.Afecta Promedio). Antíguo tipcosdev
    /// </summary>
    public int ITipoCostDev { get; set; }

    /// <summary>
    /// Indica si maneja lote vencido. (False No maneja, True Si maneja). p_lotefec
    /// </summary>
    public bool IManejaLotesVencidos { get; set; }

    /// <summary>
    /// Determina el tipo de costo para inventario. 3-UEPS, 2-PEPS, 1-Costo Promedio y Ultimo Costo
    /// </summary>
    public int ICostoInventario { get; set; }

    public bool IPermitirFecMenorUltInv { get; set; }

    /// <summary>
    /// Permiso para modificar definiciones de artículos compuestos con movimientos (0: Permitir, 1: Advertir, 2: Denegar)
    /// </summary>
    public int? IManejoArtComp { get; set; }

    /// <summary>
    /// Indica si el margen de ganancia se calcula de costo a precio
    /// </summary>
    public bool CMargenCostoPrecio { get; set; }

    /// <summary>
    /// Tipo de Proveedor por defecto para proveedor genérico
    /// </summary>
    public string? CTipPro { get; set; }

    /// <summary>
    /// Condicion de pago por defecto para proveedor genérico
    /// </summary>
    public string? CCondPago { get; set; }

    /// <summary>
    /// Cuenta de Ingreso y Egreso por defecto para proveedor genérico
    /// </summary>
    public string? CCtaIngEgr { get; set; }

    /// <summary>
    /// Codigo de Segmento por defecto para proveedor genérico
    /// </summary>
    public string? CCoSeg { get; set; }

    /// <summary>
    /// Codigo de Zona por defecto para proveedor genérico
    /// </summary>
    public string? CCoZon { get; set; }

    /// <summary>
    /// Tipo de persona por defecto para proveedor genérico
    /// </summary>
    public string? CTipoPer { get; set; }

    /// <summary>
    /// Pertenece al modulo Caja y Banco. Indica si se permite cancelar sólo compras y órdenes de pago programadas.
    /// </summary>
    public bool CbCancCompOrdPag { get; set; }

    /// <summary>
    /// Pertenece al modulo Caja y Banco. Indica si se realiza el manejo del impuesto a las transacciones financieras (I.T.F.)(Obsoleto)
    /// </summary>
    public bool CbManejImpTran { get; set; }

    /// <summary>
    /// Pertenece al modulo Caja y Banco. Indica si se activa el manejo de impresoras fiscales.
    /// </summary>
    public bool CbImpreFis { get; set; }

    /// <summary>
    /// Cantidad de renglones por factura
    /// </summary>
    public int VMaxReng { get; set; }

    /// <summary>
    /// Verificar para todos los documentos cantidad de renglones por factura
    /// </summary>
    public bool VMaxRengTodos { get; set; }

    public bool LotesDespacho { get; set; }

    public bool SerialesDespacho { get; set; }

    /// <summary>
    /// Campos Adicionales...................
    /// </summary>
    public string? Format1 { get; set; }

    /// <summary>
    /// Campos Adicionales.
    /// </summary>
    public string? Format2 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Format3 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Format4 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Format5 { get; set; }

    public string? CoSucur { get; set; }

    /// <summary>
    /// Campo Adicional.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional.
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
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string? CoUsIn { get; set; }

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
    public string? CoUsMo { get; set; }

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
    /// Identificador Unico
    /// </summary>
    public Guid? Rowguid { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public bool? ImpVend { get; set; }

    public bool? ImpTurno { get; set; }

    public bool? ImpNumfac { get; set; }

    public bool? ImpCaja { get; set; }

    public bool? ImpSuc { get; set; }

    public bool? ImpCajero { get; set; }

    public string? CCoPais { get; set; }

    public string? VCoPais { get; set; }

    public bool CbSujtReten { get; set; }

    public decimal CbReten { get; set; }

    public string? TipoImagen { get; set; }

    public int? TamañoImagen { get; set; }

    public string? CoUniPeso { get; set; }

    public string? CoUniVolumen { get; set; }

    /// <summary>
    /// 0: No realiza retención automáticamente, 1: Advierte por medio de un mensaje sobre si se realizara retención automáticamente, 2: Realiza la retención automáticamente
    /// </summary>
    public int? CRetenAuto { get; set; }

    public string? Correoservidor { get; set; }

    public string? Correodir { get; set; }

    public bool Correossl { get; set; }

    public int Correopuerto { get; set; }

    public short CorreometodoEnt { get; set; }

    public short CorreotiempoExp { get; set; }

    public bool CorreocredencialDef { get; set; }

    public string? Correousuario { get; set; }

    public string? Correopass { get; set; }

    /// <summary>
    /// 0: No realiza retención automáticamente, 1: Advierte por medio de un mensaje sobre si se realizara retención automáticamente, 2: Realiza la retención automáticamente
    /// </summary>
    public int? CRetenIslrAuto { get; set; }

    public bool VReconv { get; set; }

    /// <summary>
    /// (0)No maneja IGTF, (1) Maneja IGTF global, (2) Maneja IGTF por cuenta 
    /// </summary>
    public int CbManejImpCuenta { get; set; }

    /// <summary>
    /// (0) No ejecuta el proceso de percepción IGTF
    /// </summary>
    public int PercepcionIgtf { get; set; }

    /// <summary>
    /// Validar Nro de Control duplicados ( ventas) 
    /// </summary>
    public bool VValidarNroControl { get; set; }

    /// <summary>
    /// Validar Nro de Control duplicados ( compras) 
    /// </summary>
    public bool CValidarNroControl { get; set; }

    public bool VManejaNcf { get; set; }

    public string? PtoEmision { get; set; }

    public string? AreaImp { get; set; }

    public int? ImpCodDes { get; set; }

    public virtual SaSegmento? CCoSegNavigation { get; set; }

    public virtual SaZona? CCoZonNavigation { get; set; }

    public virtual SaCondicionPago? CCondPagoNavigation { get; set; }

    public virtual SaCuentaIngEgr? CCtaIngEgrNavigation { get; set; }

    public virtual SaTipoProveedor? CTipProNavigation { get; set; }

    public virtual SaUnidad? CoUniPesoNavigation { get; set; }

    public virtual SaUnidad? CoUniVolumenNavigation { get; set; }

    public virtual ICollection<SaConsecutivo> SaConsecutivo { get; set; } = new List<SaConsecutivo>();

    public virtual SaSegmento? VCoSegNavigation { get; set; }

    public virtual SaVendedor? VCoVenNavigation { get; set; }

    public virtual SaZona? VCoZonNavigation { get; set; }

    public virtual SaCondicionPago? VCondPagoNavigation { get; set; }

    public virtual SaCuentaIngEgr? VCtaIngEgrNavigation { get; set; }

    public virtual SaTipoCliente? VTipCliNavigation { get; set; }
}
