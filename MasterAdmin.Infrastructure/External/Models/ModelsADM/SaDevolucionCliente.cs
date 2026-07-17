namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDevolucionCliente
{
    /// <summary>
    /// Numero de documento
    /// </summary>
    public string DocNum { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Codigo de Cliente
    /// </summary>
    public string CoCli { get; set; } = null!;

    /// <summary>
    /// Codigo de transporte
    /// </summary>
    public string CoTran { get; set; } = null!;

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Codigo de vendedor
    /// </summary>
    public string CoVen { get; set; } = null!;

    /// <summary>
    /// Codigo de Condicion de Pago
    /// </summary>
    public string? CoCond { get; set; }

    /// <summary>
    /// Fecha de emision
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Fecha de vencimiento
    /// </summary>
    public DateTime FecVenc { get; set; }

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime FecReg { get; set; }

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// 0: no procesada, 1: parcialmente procesada: 2: procesada totalmente
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Numero de control
    /// </summary>
    public string? NControl { get; set; }

    /// <summary>
    /// Venta realizada por un tercero (usado en libro de venta)
    /// </summary>
    public bool VenTer { get; set; }

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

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
    /// Monto total bruto del documento
    /// </summary>
    public decimal TotalBruto { get; set; }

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
    /// Monto total neto del documento
    /// </summary>
    public decimal TotalNeto { get; set; }

    /// <summary>
    /// Monto del saldo del documento
    /// </summary>
    public decimal Saldo { get; set; }

    /// <summary>
    /// Direccion de entrega
    /// </summary>
    public string? DirEnt { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Indica si el documento fue emitido a un contibuyente
    /// </summary>
    public bool Contrib { get; set; }

    /// <summary>
    /// Marca que identifica si el documento fue impreso
    /// </summary>
    public bool Impresa { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public int? SerialesE { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Salestax { get; set; }

    /// <summary>
    /// Serial de la impresora por la que se emitio la factura (reservado para futuras imlpementaciones)
    /// </summary>
    public string? Impfis { get; set; }

    /// <summary>
    /// Numero de factura fiscal
    /// </summary>
    public string? Impfisfac { get; set; }

    public string? CoTipoDoc { get; set; }

    public string? NroDoc { get; set; }

    public string? MovNumB { get; set; }

    public string? MovNumC { get; set; }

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

    public virtual SaCondicionPago? CoCondNavigation { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrNavigation { get; set; }

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual SaTransporte CoTranNavigation { get; set; } = null!;

    public virtual SaVendedor CoVenNavigation { get; set; } = null!;

    public virtual SaMovimientoBanco? MovNumBNavigation { get; set; }

    public virtual SaMovimientoCaja? MovNumCNavigation { get; set; }

    public virtual PvDevolucionClienteExt? PvDevolucionClienteExt { get; set; }

    public virtual ICollection<SaDevolucionClienteReng> SaDevolucionClienteReng { get; set; } = new List<SaDevolucionClienteReng>();

    public virtual SaDocumentoVenta? SaDocumentoVenta { get; set; }

    public virtual SaTax? SalestaxNavigation { get; set; }
}
