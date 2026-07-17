namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaMovimientoBanco
{
    /// <summary>
    /// Número del movimiento de banco creado
    /// </summary>
    public string MovNum { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string CodCta { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta de egreso
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    /// <summary>
    /// Fecha del Movimiento
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// DP = Deposito, IN = Interes, NC = Nota de Credito, RD = Reversion Debito, TP = Transferencia Positiva, CH = Cheque, ID = Impuesto Debito Bancario o Transacciones financieras, ND = Nota de Debito, RC = Reversion Credito, TR = Transferencia Negativa
    /// </summary>
    public string TipoOp { get; set; } = null!;

    /// <summary>
    /// Numero de documento
    /// </summary>
    public string DocNum { get; set; } = null!;

    /// <summary>
    /// Monto del debe
    /// </summary>
    public decimal MontoD { get; set; }

    /// <summary>
    /// Monto del haber
    /// </summary>
    public decimal MontoH { get; set; }

    /// <summary>
    /// Monto del impuesto al debito bancario
    /// </summary>
    public decimal Idb { get; set; }

    public bool SaldoIni { get; set; }

    /// <summary>
    /// Tipo de documento que origina el movimiento. BAN: Movimiento de banco, PAG: Pago, OPA: Orden de Pago, DEP: Depósito Bancario, COB: Cobro, CHD: Cheque Devuelto 
    /// </summary>
    public string Origen { get; set; } = null!;

    /// <summary>
    /// Número de cobro/pago
    /// </summary>
    public string? CobPag { get; set; }

    /// <summary>
    /// Número del depósito bancario
    /// </summary>
    public string? DepNum { get; set; }

    public bool Conciliado { get; set; }

    /// <summary>
    /// Indica si el origen es depósito
    /// </summary>
    public bool OriDep { get; set; }

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Indica si esta depositado y/o conciliado
    /// </summary>
    public int DepCon { get; set; }

    /// <summary>
    /// Fecha de Conciliación
    /// </summary>
    public DateTime? FecCon { get; set; }

    /// <summary>
    /// Código del Beneficiario
    /// </summary>
    public string? CodIngben { get; set; }

    /// <summary>
    /// Fecha del cheque
    /// </summary>
    public DateTime FechaChe { get; set; }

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
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public int? NroTransfNomi { get; set; }

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaCuentaBancaria CodCtaNavigation { get; set; } = null!;

    public virtual PvMovimientoBancoExt? PvMovimientoBancoExt { get; set; }

    public virtual ICollection<SaCheque> SaCheque { get; set; } = new List<SaCheque>();

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();

    public virtual ICollection<SaConcBanco> SaConcBanco { get; set; } = new List<SaConcBanco>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompra { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVenta { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaOrdenPago> SaOrdenPago { get; set; } = new List<SaOrdenPago>();

    public virtual ICollection<SaPagoTpreng> SaPagoTpreng { get; set; } = new List<SaPagoTpreng>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasMovBanComisionNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasMovBanDestinoNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasMovBanOrigenNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();
}
