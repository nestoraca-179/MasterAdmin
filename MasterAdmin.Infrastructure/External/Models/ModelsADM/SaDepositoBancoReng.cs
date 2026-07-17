namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDepositoBancoReng
{
    /// <summary>
    /// Número del depósito bancario
    /// </summary>
    public string DepNum { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Código del Banco asociado al movimiento
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Movimiento que afecta
    /// </summary>
    public string MovAfecC { get; set; } = null!;

    /// <summary>
    /// Numero de movimiento de caja generado en el deposito
    /// </summary>
    public string? MovGeneC { get; set; }

    /// <summary>
    /// Monto de la operación
    /// </summary>
    public decimal Monto { get; set; }

    /// <summary>
    /// Comisión total de las tarjetas que se están depositando
    /// </summary>
    public decimal Comision { get; set; }

    public decimal PorcComision { get; set; }

    public decimal PorcImpuesto { get; set; }

    /// <summary>
    /// Impuesto total de las tarjetas que se están depositando
    /// </summary>
    public decimal Impuesto { get; set; }

    /// <summary>
    /// 1 = Mismo Banco, Misma Plaza, 2 = Mismo Banco, Diferente Plaza, 3 = Diferente Banco, Misma Plaza, 4 = Diferente Banco, Diferente Plaza
    /// </summary>
    public string? TipoPlazo { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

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

    public virtual SaCaja CodigoNavigation { get; set; } = null!;

    public virtual SaDepositoBanco DepNumNavigation { get; set; } = null!;

    public virtual SaMovimientoCaja MovAfecCNavigation { get; set; } = null!;

    public virtual SaMovimientoCaja? MovGeneCNavigation { get; set; }
}
