namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDocumentoVenta
{
    /// <summary>
    /// Tipo documento de donde fué importado
    /// </summary>
    public string CoTipoDoc { get; set; } = null!;

    /// <summary>
    /// Número del Documento
    /// </summary>
    public string NroDoc { get; set; } = null!;

    /// <summary>
    /// Codigo de Cliente
    /// </summary>
    public string CoCli { get; set; } = null!;

    /// <summary>
    /// Codigo de vendedor
    /// </summary>
    public string CoVen { get; set; } = null!;

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Código de Movimiento creado en Banco
    /// </summary>
    public string? MovBan { get; set; }

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Descripción del Documento
    /// </summary>
    public string? Observa { get; set; }

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime FecReg { get; set; }

    /// <summary>
    /// Fecha de emision
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Fecha de vencimiento
    /// </summary>
    public DateTime FecVenc { get; set; }

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Indica el documento es autómatico o fue creado manualmente
    /// </summary>
    public bool Aut { get; set; }

    /// <summary>
    /// Indica si el documento fue emitido a un contibuyente
    /// </summary>
    public bool Contrib { get; set; }

    /// <summary>
    /// Tipo de documento de origen o asociado
    /// </summary>
    public string? DocOrig { get; set; }

    /// <summary>
    /// 0: No aplica, 1: DXPP, 2: DIFERENCIAL CAMBIARIO, 3: DEVOLUCION
    /// 
    /// </summary>
    public int? TipoOrigen { get; set; }

    /// <summary>
    /// Número de documento de origen
    /// </summary>
    public string? NroOrig { get; set; }

    /// <summary>
    /// Número de Cheque
    /// </summary>
    public string? NroChe { get; set; }

    /// <summary>
    /// Monto del saldo del documento
    /// </summary>
    public decimal Saldo { get; set; }

    /// <summary>
    /// Monto total bruto del documento
    /// </summary>
    public decimal TotalBruto { get; set; }

    /// <summary>
    /// Porcentaje de descuento global
    /// </summary>
    public string? PorcDescGlob { get; set; }

    /// <summary>
    /// Monto de descuento global
    /// </summary>
    public decimal MontoDescGlob { get; set; }

    /// <summary>
    /// Porcentaje de recargo
    /// </summary>
    public string? PorcReca { get; set; }

    /// <summary>
    /// Monto de recargo
    /// </summary>
    public decimal MontoReca { get; set; }

    /// <summary>
    /// Monto total neto del documento
    /// </summary>
    public decimal TotalNeto { get; set; }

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
    /// Tipo de impuesto (1) aplicado
    /// </summary>
    public string? TipoImp { get; set; }

    /// <summary>
    /// Tipo de impuesto (2) aplicado
    /// </summary>
    public string? TipoImp2 { get; set; }

    /// <summary>
    /// Tipo de impuesto (3) aplicado
    /// </summary>
    public string? TipoImp3 { get; set; }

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
    /// Número de comprobante de retención de impuesto
    /// </summary>
    public string? NumComprobante { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Numero de control
    /// </summary>
    public string? NControl { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Campo 1 para el calculo de comisión
    /// </summary>
    public decimal Comis1 { get; set; }

    /// <summary>
    /// Campo 2 para el calculo de comisión
    /// </summary>
    public decimal Comis2 { get; set; }

    /// <summary>
    /// Campo 3 para el calculo de comisión
    /// </summary>
    public decimal Comis3 { get; set; }

    /// <summary>
    /// Campo 4 para el calculo de comisión
    /// </summary>
    public decimal Comis4 { get; set; }

    /// <summary>
    /// Campo 5 para el calculo de comisión
    /// </summary>
    public decimal Comis5 { get; set; }

    /// <summary>
    /// Campo 6 para el calculo de comisión
    /// </summary>
    public decimal Comis6 { get; set; }

    /// <summary>
    /// Monto adicional
    /// </summary>
    public decimal Adicional { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Salestax { get; set; }

    /// <summary>
    /// Venta realizada por un tercero (usado en libro de venta)
    /// </summary>
    public bool VenTer { get; set; }

    /// <summary>
    /// Serial de la impresora por la que se emitio la factura (reservado para futuras imlpementaciones)
    /// </summary>
    public string? Impfis { get; set; }

    /// <summary>
    /// Numero de factura fiscal
    /// </summary>
    public string? Impfisfac { get; set; }

    /// <summary>
    /// Reservado para futuras imlpementaciones
    /// </summary>
    public string? ImpNroZ { get; set; }

    /// <summary>
    /// Monto otro 1
    /// </summary>
    public decimal Otros1 { get; set; }

    /// <summary>
    /// Monto otro 2
    /// </summary>
    public decimal Otros2 { get; set; }

    /// <summary>
    /// Monto otro 3
    /// </summary>
    public decimal Otros3 { get; set; }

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

    public string? CoCtaIngrEgr { get; set; }

    public virtual SaCliente CoCliNavigation { get; set; } = null!;

    public virtual SaCuentaIngEgr? CoCtaIngrEgrNavigation { get; set; }

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual SaTipoDocumento CoTipoDocNavigation { get; set; } = null!;

    public virtual SaVendedor CoVenNavigation { get; set; } = null!;

    public virtual SaTipoDocumento? DocOrigNavigation { get; set; }

    public virtual SaMovimientoBanco? MovBanNavigation { get; set; }

    public virtual ICollection<PvMovimientoCajaDevolucionExt> PvMovimientoCajaDevolucionExt { get; set; } = new List<PvMovimientoCajaDevolucionExt>();

    public virtual ICollection<SaChequeDevueltoVenta> SaChequeDevueltoVenta { get; set; } = new List<SaChequeDevueltoVenta>();

    public virtual ICollection<SaCobroDocReng> SaCobroDocReng { get; set; } = new List<SaCobroDocReng>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual SaDocumentoVentaInfoIgtf? SaDocumentoVentaInfoIgtf { get; set; }

    public virtual ICollection<SaDocumentoVentaReng> SaDocumentoVentaReng { get; set; } = new List<SaDocumentoVentaReng>();

    public virtual ICollection<SaGiroVentaReng> SaGiroVentaReng { get; set; } = new List<SaGiroVentaReng>();

    public virtual SaNcfinfoDocVenta? SaNcfinfoDocVenta { get; set; }

    public virtual SaTax? SalestaxNavigation { get; set; }
}
