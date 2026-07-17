namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCuentaBancaria
{
    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string CodCta { get; set; } = null!;

    /// <summary>
    /// Código del banco asociado
    /// </summary>
    public string CoBan { get; set; } = null!;

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Número de la cuenta
    /// </summary>
    public string NumCta { get; set; } = null!;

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
    /// Información sobre telefonos
    /// </summary>
    public string? Telefonos { get; set; }

    /// <summary>
    /// Nombre de la agencia al cual pertenece la cuenta
    /// </summary>
    public string? Sucursal { get; set; }

    /// <summary>
    /// Fecha de inicio
    /// </summary>
    public DateTime MesIni { get; set; }

    /// <summary>
    /// Indicativo de registro inactivo
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Cuenta maneja chequera
    /// </summary>
    public bool UsaChra { get; set; }

    /// <summary>
    /// Ejecutivo de la cuenta
    /// </summary>
    public string? EjecCu { get; set; }

    /// <summary>
    /// Dirección
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Correo electronico
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Tipo de Cuenta (fijo= CTA). A: AHORRO, C: CORRIENTE
    /// </summary>
    public string TipoCu { get; set; } = null!;

    /// <summary>
    /// Fecha de la ultima conciliacion
    /// </summary>
    public DateTime Fecini { get; set; }

    /// <summary>
    /// Fecha de inicia de uso de la chequera
    /// </summary>
    public DateTime FecChra { get; set; }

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

    public decimal? AuxImp01 { get; set; }

    public decimal? AuxImp02 { get; set; }

    public virtual SaBanco CoBanNavigation { get; set; } = null!;

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual ICollection<SaChequera> SaChequera { get; set; } = new List<SaChequera>();

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();

    public virtual ICollection<SaConciliacionAutoReng> SaConciliacionAutoReng { get; set; } = new List<SaConciliacionAutoReng>();

    public virtual ICollection<SaDepositoBanco> SaDepositoBanco { get; set; } = new List<SaDepositoBanco>();

    public virtual ICollection<SaImpuestoCuentaBancaria> SaImpuestoCuentaBancaria { get; set; } = new List<SaImpuestoCuentaBancaria>();

    public virtual ICollection<SaMovimientoBanco> SaMovimientoBanco { get; set; } = new List<SaMovimientoBanco>();

    public virtual ICollection<SaOrdenPago> SaOrdenPago { get; set; } = new List<SaOrdenPago>();

    public virtual ICollection<SaPagoTpreng> SaPagoTpreng { get; set; } = new List<SaPagoTpreng>();

    public virtual ICollection<SaSaldoBanco> SaSaldoBanco { get; set; } = new List<SaSaldoBanco>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasCtaComisionNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasCtaDestinoNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasCtaOrigenNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();
}
