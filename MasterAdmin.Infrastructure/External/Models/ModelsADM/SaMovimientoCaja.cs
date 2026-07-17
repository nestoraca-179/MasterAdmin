namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaMovimientoCaja
{
    /// <summary>
    /// Número del movimiento de caja creado
    /// </summary>
    public string MovNum { get; set; } = null!;

    /// <summary>
    /// Fecha del Movimiento
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Código de caja asociado al movimiento
    /// </summary>
    public string CodCaja { get; set; } = null!;

    /// <summary>
    /// Entidad bancaria a la cual pertenece la forma de pago
    /// </summary>
    public string? CoBan { get; set; }

    /// <summary>
    /// Código de la tarjeta asociada al movimiento
    /// </summary>
    public string? CoTar { get; set; }

    /// <summary>
    /// Codigo de vale alimentacion
    /// </summary>
    public string? CoVale { get; set; }

    /// <summary>
    /// Código de la cuenta bajo la cual se clasiifica el movimiento
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Indica el tipo de movimiento. I = Ingreso, E = Egreso
    /// </summary>
    public string TipoMov { get; set; } = null!;

    /// <summary>
    /// Forma de pago
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Identificador de forma de pago
    /// </summary>
    public string? NumPago { get; set; }

    /// <summary>
    /// Indica si el registro es el saldo inicial de la caja seleccionada
    /// </summary>
    public bool SaldoIni { get; set; }

    /// <summary>
    /// Monto del movimiento
    /// </summary>
    public decimal MontoD { get; set; }

    public decimal MontoH { get; set; }

    /// <summary>
    /// Identificador del documento de depósito
    /// </summary>
    public string? DepNum { get; set; }

    /// <summary>
    /// Tipo de documento que origina el movimiento
    /// </summary>
    public string? Origen { get; set; }

    /// <summary>
    /// Numero de documento
    /// </summary>
    public string? DocNum { get; set; }

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Indica si el estado del movimiento es depositado
    /// </summary>
    public bool Depositado { get; set; }

    /// <summary>
    /// Indica si el estado del movimiento es &apos;transferido&apos;
    /// </summary>
    public bool Transferido { get; set; }

    /// <summary>
    /// Número de registro del movimiento de transferencia
    /// </summary>
    public string? MovNro { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Aux01 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Aux02 { get; set; }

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

    public DateTime FechaChe { get; set; }

    public virtual SaBanco? CoBanNavigation { get; set; }

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaTarjetaCredito? CoTarNavigation { get; set; }

    public virtual PvValeAlimentacion? CoValeNavigation { get; set; }

    public virtual SaCaja CodCajaNavigation { get; set; } = null!;

    public virtual ICollection<SaMovimientoCaja> InverseMovNroNavigation { get; set; } = new List<SaMovimientoCaja>();

    public virtual SaMovimientoCaja? MovNroNavigation { get; set; }

    public virtual ICollection<PvMovimientoCajaDevolucionExt> PvMovimientoCajaDevolucionExt { get; set; } = new List<PvMovimientoCajaDevolucionExt>();

    public virtual PvMovimientoCajaExt? PvMovimientoCajaExt { get; set; }

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();

    public virtual ICollection<SaDepositoBancoReng> SaDepositoBancoRengMovAfecCNavigation { get; set; } = new List<SaDepositoBancoReng>();

    public virtual ICollection<SaDepositoBancoReng> SaDepositoBancoRengMovGeneCNavigation { get; set; } = new List<SaDepositoBancoReng>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual ICollection<SaOrdenPago> SaOrdenPago { get; set; } = new List<SaOrdenPago>();

    public virtual ICollection<SaPagoTpreng> SaPagoTpreng { get; set; } = new List<SaPagoTpreng>();
}
