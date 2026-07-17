namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCuentaIngEgr
{
    /// <summary>
    /// Código de la cuenta de ingreso/egreso
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string Descrip { get; set; } = null!;

    /// <summary>
    /// Concepto de I.S.L.R.
    /// </summary>
    public string? CoIslr { get; set; }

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

    public virtual SaConIslr? CoIslrNavigation { get; set; }

    public virtual ICollection<ParEmp> ParEmpCCtaIngEgrNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpVCtaIngEgrNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrBancoMoneda2Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrBancoMoneda3Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrFacDevNavigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrFacdevMoneda2Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrFacdevMoneda3Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrMoneda2Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrMoneda3Navigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<PvParEmp> PvParEmpCoCtaIngrEgrNavigation { get; set; } = new List<PvParEmp>();

    public virtual ICollection<SaCliente> SaCliente { get; set; } = new List<SaCliente>();

    public virtual ICollection<SaCotizacionCliente> SaCotizacionCliente { get; set; } = new List<SaCotizacionCliente>();

    public virtual ICollection<SaDepositoBanco> SaDepositoBanco { get; set; } = new List<SaDepositoBanco>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompra { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVenta { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaFacturaCompra> SaFacturaCompra { get; set; } = new List<SaFacturaCompra>();

    public virtual ICollection<SaFacturaVenta> SaFacturaVenta { get; set; } = new List<SaFacturaVenta>();

    public virtual ICollection<SaMovimientoBanco> SaMovimientoBanco { get; set; } = new List<SaMovimientoBanco>();

    public virtual ICollection<SaMovimientoCaja> SaMovimientoCaja { get; set; } = new List<SaMovimientoCaja>();

    public virtual ICollection<SaNotaDespachoVenta> SaNotaDespachoVenta { get; set; } = new List<SaNotaDespachoVenta>();

    public virtual ICollection<SaNotaEntregaVenta> SaNotaEntregaVenta { get; set; } = new List<SaNotaEntregaVenta>();

    public virtual ICollection<SaNotaRecepcionCompra> SaNotaRecepcionCompra { get; set; } = new List<SaNotaRecepcionCompra>();

    public virtual ICollection<SaOrdenCompra> SaOrdenCompra { get; set; } = new List<SaOrdenCompra>();

    public virtual ICollection<SaOrdenPagoReng> SaOrdenPagoReng { get; set; } = new List<SaOrdenPagoReng>();

    public virtual ICollection<SaPedidoVenta> SaPedidoVenta { get; set; } = new List<SaPedidoVenta>();

    public virtual ICollection<SaPlantillaVenta> SaPlantillaVenta { get; set; } = new List<SaPlantillaVenta>();

    public virtual ICollection<SaProveedor> SaProveedor { get; set; } = new List<SaProveedor>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasCtaIngrEgrComisionNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasCtaIngrEgrDestinoNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();

    public virtual ICollection<SaTransferenciaEntreCuentas> SaTransferenciaEntreCuentasCtaIngrEgrOrigenNavigation { get; set; } = new List<SaTransferenciaEntreCuentas>();
}
