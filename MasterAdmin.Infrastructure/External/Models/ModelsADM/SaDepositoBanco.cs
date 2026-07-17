namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDepositoBanco
{
    /// <summary>
    /// Número del depósito bancario
    /// </summary>
    public string DepNum { get; set; } = null!;

    /// <summary>
    /// Número de la Planilla del banco
    /// </summary>
    public string Deposito { get; set; } = null!;

    /// <summary>
    /// Fecha del Movimiento
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string CodCta { get; set; } = null!;

    /// <summary>
    /// Código de la Caja del efectivo
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de Movimiento creado en Banco
    /// </summary>
    public string? MovNumB { get; set; }

    /// <summary>
    /// Código de Movimiento creado en caja asociado al efectivo depositado
    /// </summary>
    public string? MovNumC { get; set; }

    /// <summary>
    /// Monto total en Efectivo
    /// </summary>
    public decimal TotalEfec { get; set; }

    /// <summary>
    /// Marca que indica si este deposito posee un cheque devuelto.
    /// </summary>
    public int CheDev { get; set; }

    /// <summary>
    /// Código de la cuenta de egreso
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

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
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Aux01 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Aux02 { get; set; }

    /// <summary>
    /// Indica si el deposito esta procesado
    /// </summary>
    public bool Activado { get; set; }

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

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaCaja? CodCajaNavigation { get; set; }

    public virtual SaCuentaBancaria CodCtaNavigation { get; set; } = null!;

    public virtual ICollection<SaDepositoBancoReng> SaDepositoBancoReng { get; set; } = new List<SaDepositoBancoReng>();
}
