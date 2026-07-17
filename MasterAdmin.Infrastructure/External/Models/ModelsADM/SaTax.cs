namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTax
{
    /// <summary>
    /// Código identificador del impuesto del condado o estado
    /// </summary>
    public string TaxId { get; set; } = null!;

    /// <summary>
    /// Descripción de la tasa de impuesto
    /// </summary>
    public string TaxDes { get; set; } = null!;

    /// <summary>
    /// Descripción de la entidad a la cual se paga ese impuesto
    /// </summary>
    public string Entidad { get; set; } = null!;

    /// <summary>
    /// Corresponde al porcentaje que se asignará para la tasa 1 del impuesto dentro del grupo que se está agregando
    /// </summary>
    public decimal Tasa1 { get; set; }

    /// <summary>
    /// Corresponde al porcentaje que se asignará para la tasa 2 del impuesto dentro del grupo que se está agregando
    /// </summary>
    public decimal Tasa2 { get; set; }

    /// <summary>
    /// Corresponde al porcentaje que se asignará para la tasa 3 del impuesto dentro del grupo que se está agregando
    /// </summary>
    public decimal Tasa3 { get; set; }

    /// <summary>
    /// Campo que indica si el cálculo de ese impuesto se realizará por fórmula o no. Si es verdadero indica que el cálculo se realizará por fórmula, en caso contrario el cálculo será simple (se aplicará una de las tres tasas disponibles)
    /// </summary>
    public bool Formula { get; set; }

    /// <summary>
    /// Este campo aplica en el caso de que se haya activado el campo fórmula e indica el límite que se considerará para el cálculo de impuesto por fórmula
    /// </summary>
    public decimal Limite { get; set; }

    /// <summary>
    /// Este campo aplica en el caso de que se haya activado el campo fórmula e indica el porcentaje que se aplicará si el monto base para el cálculo es igual o inferior al campo límite
    /// </summary>
    public decimal Porc1 { get; set; }

    /// <summary>
    /// Este campo aplica en el caso de que se haya activado el campo fórmula e indica el porcentaje que se aplicará si el monto base para el cálculo es igual o inferior al campo límite
    /// </summary>
    public decimal Porc2 { get; set; }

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
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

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
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    public virtual ICollection<SaCotizacionCliente> SaCotizacionCliente { get; set; } = new List<SaCotizacionCliente>();

    public virtual ICollection<SaCotizacionProveedor> SaCotizacionProveedor { get; set; } = new List<SaCotizacionProveedor>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDevolucionProveedor> SaDevolucionProveedor { get; set; } = new List<SaDevolucionProveedor>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVenta { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaFacturaCompra> SaFacturaCompra { get; set; } = new List<SaFacturaCompra>();

    public virtual ICollection<SaFacturaVenta> SaFacturaVenta { get; set; } = new List<SaFacturaVenta>();

    public virtual ICollection<SaNotaDespachoVenta> SaNotaDespachoVenta { get; set; } = new List<SaNotaDespachoVenta>();

    public virtual ICollection<SaNotaEntregaVenta> SaNotaEntregaVenta { get; set; } = new List<SaNotaEntregaVenta>();

    public virtual ICollection<SaNotaRecepcionCompra> SaNotaRecepcionCompra { get; set; } = new List<SaNotaRecepcionCompra>();

    public virtual ICollection<SaOrdenCompra> SaOrdenCompra { get; set; } = new List<SaOrdenCompra>();

    public virtual ICollection<SaPedidoVenta> SaPedidoVenta { get; set; } = new List<SaPedidoVenta>();

    public virtual ICollection<SaPlantillaCompra> SaPlantillaCompra { get; set; } = new List<SaPlantillaCompra>();

    public virtual ICollection<SaPlantillaVenta> SaPlantillaVenta { get; set; } = new List<SaPlantillaVenta>();
}
