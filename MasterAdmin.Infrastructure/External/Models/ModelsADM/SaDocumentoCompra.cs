namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDocumentoCompra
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
    /// Siguiente número de factura a generar en esa sucursal
    /// </summary>
    public string? NroFact { get; set; }

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Codigo de Proveedor
    /// </summary>
    public string CoProv { get; set; } = null!;

    /// <summary>
    /// Tipo de documento de origen o asociado
    /// </summary>
    public string? DocOrig { get; set; }

    /// <summary>
    /// Código de Movimiento creado en Banco
    /// </summary>
    public string? MovBan { get; set; }

    /// <summary>
    /// Número de documento de origen
    /// </summary>
    public string? NroOrig { get; set; }

    /// <summary>
    /// Número de Cheque
    /// </summary>
    public string? NroChe { get; set; }

    /// <summary>
    /// Porcentaje de recargo
    /// </summary>
    public string? PorcReca { get; set; }

    /// <summary>
    /// Monto de recargo
    /// </summary>
    public decimal MontoReca { get; set; }

    /// <summary>
    /// Porcentaje de descuento global
    /// </summary>
    public string? PorcDescGlob { get; set; }

    /// <summary>
    /// Monto de descuento global
    /// </summary>
    public decimal MontoDescGlob { get; set; }

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Indica el documento es autómatico o fue creado manualmente
    /// </summary>
    public bool Aut { get; set; }

    /// <summary>
    /// Autorización de pago: 0 No autorizado pagp, 1: Autorizado pago
    /// </summary>
    public int Pagar { get; set; }

    /// <summary>
    /// Descripción del Documento
    /// </summary>
    public string? Observa { get; set; }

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
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Monto total bruto del documento
    /// </summary>
    public decimal TotalBruto { get; set; }

    /// <summary>
    /// Monto total neto del documento
    /// </summary>
    public decimal TotalNeto { get; set; }

    /// <summary>
    /// Monto del saldo del documento
    /// </summary>
    public decimal Saldo { get; set; }

    /// <summary>
    /// Monto adicional
    /// </summary>
    public decimal Adicional { get; set; }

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
    /// Programación de Pago
    /// </summary>
    public string? ProPago { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Salestax { get; set; }

    /// <summary>
    /// Retención de IVA a tercero
    /// </summary>
    public string? ProvTer { get; set; }

    /// <summary>
    /// Renglo de la factura a la que se le aplica la retención
    /// </summary>
    public int? RengTer { get; set; }

    /// <summary>
    /// 0: No aplica, 1: DXPP, 2: DIFERENCIAL CAMBIARIO, 3: DEVOLUCION
    /// </summary>
    public int? TipoOrigen { get; set; }

    /// <summary>
    /// Numero del comprobante para la retención de iva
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
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Numero de control
    /// </summary>
    public string? NControl { get; set; }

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
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public bool? Nac { get; set; }

    /// <summary>
    /// Código de la Cuenta de Ingreso/Egreso asociado al documento
    /// </summary>
    public string? CoCtaIngrEgr { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrNavigation { get; set; }

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual SaProveedor CoProvNavigation { get; set; } = null!;

    public virtual SaTipoDocumento CoTipoDocNavigation { get; set; } = null!;

    public virtual SaTipoDocumento? DocOrigNavigation { get; set; }

    public virtual SaMovimientoBanco? MovBanNavigation { get; set; }

    public virtual SaProveedor? ProvTerNavigation { get; set; }

    public virtual ICollection<SaChequeDevueltoCompra> SaChequeDevueltoCompra { get; set; } = new List<SaChequeDevueltoCompra>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual SaDocumentoCompraInfoIgtf? SaDocumentoCompraInfoIgtf { get; set; }

    public virtual ICollection<SaDocumentoCompraReng> SaDocumentoCompraReng { get; set; } = new List<SaDocumentoCompraReng>();

    public virtual ICollection<SaGiroCompraReng> SaGiroCompraReng { get; set; } = new List<SaGiroCompraReng>();

    public virtual SaNcfinfoDocCompra? SaNcfinfoDocCompra { get; set; }

    public virtual ICollection<SaPagoDocReng> SaPagoDocReng { get; set; } = new List<SaPagoDocReng>();
}
