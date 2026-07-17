namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCaja
{
    /// <summary>
    /// Código de la Caja
    /// </summary>
    public string CodCaja { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string Descrip { get; set; } = null!;

    /// <summary>
    /// Fecha de inicio
    /// </summary>
    public DateTime MesIni { get; set; }

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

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
    /// Indicativo de registro inactivo
    /// </summary>
    public bool Inactivo { get; set; }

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

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual PvCaja? PvCaja { get; set; }

    public virtual ICollection<PvParEmp> PvParEmpCodCajaMoneda2Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCodCajaMoneda3Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCodCajaNavigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvTurnoExe> PvTurnoExeCodCaja2Navigation { get; set; } = new List<PvTurnoExe>();

    public virtual ICollection<PvTurnoExe> PvTurnoExeCodCaja3Navigation { get; set; } = new List<PvTurnoExe>();

    public virtual ICollection<PvTurnoExe> PvTurnoExeCodCajaNavigation { get; set; } = new List<PvTurnoExe>();

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();

    public virtual ICollection<SaDepositoBanco> SaDepositoBanco { get; set; } = new List<SaDepositoBanco>();

    public virtual ICollection<SaDepositoBancoReng> SaDepositoBancoReng { get; set; } = new List<SaDepositoBancoReng>();

    public virtual ICollection<SaMovimientoCaja> SaMovimientoCaja { get; set; } = new List<SaMovimientoCaja>();

    public virtual ICollection<SaOrdenPago> SaOrdenPago { get; set; } = new List<SaOrdenPago>();

    public virtual ICollection<SaPagoTpreng> SaPagoTpreng { get; set; } = new List<SaPagoTpreng>();

    public virtual ICollection<SaSaldoCaja> SaSaldoCaja { get; set; } = new List<SaSaldoCaja>();
}
