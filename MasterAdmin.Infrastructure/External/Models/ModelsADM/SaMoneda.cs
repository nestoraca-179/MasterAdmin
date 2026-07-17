namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaMoneda
{
    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Descripción de la moneda
    /// </summary>
    public string MoneDes { get; set; } = null!;

    /// <summary>
    /// Tasa de cambio de la moneda
    /// </summary>
    public decimal Cambio { get; set; }

    public bool Relacion { get; set; }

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

    public virtual ICollection<SaAjPrecioCostoAuto> SaAjPrecioCostoAuto { get; set; } = new List<SaAjPrecioCostoAuto>();

    public virtual ICollection<SaAjPrecioCostoM> SaAjPrecioCostoM { get; set; } = new List<SaAjPrecioCostoM>();

    public virtual ICollection<SaAjuste> SaAjuste { get; set; } = new List<SaAjuste>();

    public virtual ICollection<SaArtCompuestoGen> SaArtCompuestoGen { get; set; } = new List<SaArtCompuestoGen>();

    public virtual ICollection<SaCaja> SaCaja { get; set; } = new List<SaCaja>();

    public virtual ICollection<SaCliente> SaCliente { get; set; } = new List<SaCliente>();

    public virtual ICollection<SaCobro> SaCobro { get; set; } = new List<SaCobro>();

    public virtual ICollection<SaCotizacionCliente> SaCotizacionCliente { get; set; } = new List<SaCotizacionCliente>();

    public virtual ICollection<SaCotizacionProveedor> SaCotizacionProveedor { get; set; } = new List<SaCotizacionProveedor>();

    public virtual ICollection<SaCuentaBancaria> SaCuentaBancaria { get; set; } = new List<SaCuentaBancaria>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompra { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVenta { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaFacturaCompra> SaFacturaCompra { get; set; } = new List<SaFacturaCompra>();

    public virtual ICollection<SaFacturaVenta> SaFacturaVenta { get; set; } = new List<SaFacturaVenta>();

    public virtual ICollection<SaNotaDespachoVenta> SaNotaDespachoVenta { get; set; } = new List<SaNotaDespachoVenta>();

    public virtual ICollection<SaNotaEntregaVenta> SaNotaEntregaVenta { get; set; } = new List<SaNotaEntregaVenta>();

    public virtual ICollection<SaNotaRecepcionCompra> SaNotaRecepcionCompra { get; set; } = new List<SaNotaRecepcionCompra>();

    public virtual ICollection<SaOrdenCompra> SaOrdenCompra { get; set; } = new List<SaOrdenCompra>();

    public virtual ICollection<SaOrdenPago> SaOrdenPago { get; set; } = new List<SaOrdenPago>();

    public virtual ICollection<SaPago> SaPago { get; set; } = new List<SaPago>();

    public virtual ICollection<SaPais> SaPais { get; set; } = new List<SaPais>();

    public virtual ICollection<SaPedidoVenta> SaPedidoVenta { get; set; } = new List<SaPedidoVenta>();

    public virtual ICollection<SaPlantillaCompra> SaPlantillaCompra { get; set; } = new List<SaPlantillaCompra>();

    public virtual ICollection<SaPlantillaVenta> SaPlantillaVenta { get; set; } = new List<SaPlantillaVenta>();

    public virtual ICollection<SaProveedor> SaProveedor { get; set; } = new List<SaProveedor>();

    public virtual ICollection<SaResInventario> SaResInventario { get; set; } = new List<SaResInventario>();

    public virtual ICollection<SaTasa> SaTasa { get; set; } = new List<SaTasa>();

    public virtual ICollection<SaTraslado> SaTraslado { get; set; } = new List<SaTraslado>();
}
