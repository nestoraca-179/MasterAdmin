namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtUnidad
{
    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Codigo de la unidad
    /// </summary>
    public string CoUni { get; set; } = null!;

    /// <summary>
    /// True: relacion directa entre base y alterna, False: la relacion de quivalencia es inversa (divide)
    /// </summary>
    public bool Relacion { get; set; }

    /// <summary>
    /// factor de equivalencia entre unidad alterna y base
    /// </summary>
    public decimal Equivalencia { get; set; }

    /// <summary>
    /// Unidad empleada en venta
    /// </summary>
    public bool UsoVenta { get; set; }

    /// <summary>
    /// Unidad empleada en compra
    /// </summary>
    public bool UsoCompra { get; set; }

    /// <summary>
    /// Unidad principal base
    /// </summary>
    public bool UniPrincipal { get; set; }

    /// <summary>
    /// Unidad principal alterna
    /// </summary>
    public bool UsoPrincipal { get; set; }

    /// <summary>
    /// Unidad secundaria base
    /// </summary>
    public bool UniSecundaria { get; set; }

    /// <summary>
    /// Unidad secundaria alterna
    /// </summary>
    public bool UsoSecundaria { get; set; }

    public bool UsoNumDecimales { get; set; }

    public int NumDecimales { get; set; }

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

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;

    public virtual SaUnidad CoUniNavigation { get; set; } = null!;

    public virtual ICollection<SaAjusteReng> SaAjusteRengSaArtUnidad { get; set; } = new List<SaAjusteReng>();

    public virtual ICollection<SaAjusteReng> SaAjusteRengSaArtUnidadNavigation { get; set; } = new List<SaAjusteReng>();

    public virtual ICollection<SaArtCompuesto> SaArtCompuesto { get; set; } = new List<SaArtCompuesto>();

    public virtual ICollection<SaArtCompuestoGen> SaArtCompuestoGen { get; set; } = new List<SaArtCompuestoGen>();

    public virtual ICollection<SaArtCompuestoGenReng> SaArtCompuestoGenReng { get; set; } = new List<SaArtCompuestoGenReng>();

    public virtual ICollection<SaArtCompuestoReng> SaArtCompuestoReng { get; set; } = new List<SaArtCompuestoReng>();

    public virtual ICollection<SaArtIdentificadorReng> SaArtIdentificadorReng { get; set; } = new List<SaArtIdentificadorReng>();

    public virtual ICollection<SaCotizacionClienteReng> SaCotizacionClienteRengSaArtUnidad { get; set; } = new List<SaCotizacionClienteReng>();

    public virtual ICollection<SaCotizacionClienteReng> SaCotizacionClienteRengSaArtUnidadNavigation { get; set; } = new List<SaCotizacionClienteReng>();

    public virtual ICollection<SaCotizacionProveedorReng> SaCotizacionProveedorRengSaArtUnidad { get; set; } = new List<SaCotizacionProveedorReng>();

    public virtual ICollection<SaCotizacionProveedorReng> SaCotizacionProveedorRengSaArtUnidadNavigation { get; set; } = new List<SaCotizacionProveedorReng>();

    public virtual ICollection<SaDevolucionClienteReng> SaDevolucionClienteRengSaArtUnidad { get; set; } = new List<SaDevolucionClienteReng>();

    public virtual ICollection<SaDevolucionClienteReng> SaDevolucionClienteRengSaArtUnidadNavigation { get; set; } = new List<SaDevolucionClienteReng>();

    public virtual ICollection<SaDevolucionProveedorReng> SaDevolucionProveedorRengSaArtUnidad { get; set; } = new List<SaDevolucionProveedorReng>();

    public virtual ICollection<SaDevolucionProveedorReng> SaDevolucionProveedorRengSaArtUnidadNavigation { get; set; } = new List<SaDevolucionProveedorReng>();

    public virtual ICollection<SaDocumentoCompraReng> SaDocumentoCompraReng { get; set; } = new List<SaDocumentoCompraReng>();

    public virtual ICollection<SaDocumentoVentaReng> SaDocumentoVentaReng { get; set; } = new List<SaDocumentoVentaReng>();

    public virtual ICollection<SaFacturaCompraReng> SaFacturaCompraRengSaArtUnidad { get; set; } = new List<SaFacturaCompraReng>();

    public virtual ICollection<SaFacturaCompraReng> SaFacturaCompraRengSaArtUnidadNavigation { get; set; } = new List<SaFacturaCompraReng>();

    public virtual ICollection<SaFacturaVentaReng> SaFacturaVentaRengSaArtUnidad { get; set; } = new List<SaFacturaVentaReng>();

    public virtual ICollection<SaFacturaVentaReng> SaFacturaVentaRengSaArtUnidadNavigation { get; set; } = new List<SaFacturaVentaReng>();

    public virtual ICollection<SaNotaDespachoVentaReng> SaNotaDespachoVentaRengSaArtUnidad { get; set; } = new List<SaNotaDespachoVentaReng>();

    public virtual ICollection<SaNotaDespachoVentaReng> SaNotaDespachoVentaRengSaArtUnidadNavigation { get; set; } = new List<SaNotaDespachoVentaReng>();

    public virtual ICollection<SaNotaEntregaVentaReng> SaNotaEntregaVentaRengSaArtUnidad { get; set; } = new List<SaNotaEntregaVentaReng>();

    public virtual ICollection<SaNotaEntregaVentaReng> SaNotaEntregaVentaRengSaArtUnidadNavigation { get; set; } = new List<SaNotaEntregaVentaReng>();

    public virtual ICollection<SaNotaRecepcionCompraReng> SaNotaRecepcionCompraRengSaArtUnidad { get; set; } = new List<SaNotaRecepcionCompraReng>();

    public virtual ICollection<SaNotaRecepcionCompraReng> SaNotaRecepcionCompraRengSaArtUnidadNavigation { get; set; } = new List<SaNotaRecepcionCompraReng>();

    public virtual ICollection<SaOrdenCompraReng> SaOrdenCompraRengSaArtUnidad { get; set; } = new List<SaOrdenCompraReng>();

    public virtual ICollection<SaOrdenCompraReng> SaOrdenCompraRengSaArtUnidadNavigation { get; set; } = new List<SaOrdenCompraReng>();

    public virtual ICollection<SaPedidoVentaReng> SaPedidoVentaRengSaArtUnidad { get; set; } = new List<SaPedidoVentaReng>();

    public virtual ICollection<SaPedidoVentaReng> SaPedidoVentaRengSaArtUnidadNavigation { get; set; } = new List<SaPedidoVentaReng>();

    public virtual ICollection<SaPlantillaCompraReng> SaPlantillaCompraRengSaArtUnidad { get; set; } = new List<SaPlantillaCompraReng>();

    public virtual ICollection<SaPlantillaCompraReng> SaPlantillaCompraRengSaArtUnidadNavigation { get; set; } = new List<SaPlantillaCompraReng>();

    public virtual ICollection<SaPlantillaVentaReng> SaPlantillaVentaRengSaArtUnidad { get; set; } = new List<SaPlantillaVentaReng>();

    public virtual ICollection<SaPlantillaVentaReng> SaPlantillaVentaRengSaArtUnidadNavigation { get; set; } = new List<SaPlantillaVentaReng>();

    public virtual ICollection<SaResInventarioReng> SaResInventarioRengSaArtUnidad { get; set; } = new List<SaResInventarioReng>();

    public virtual ICollection<SaResInventarioReng> SaResInventarioRengSaArtUnidadNavigation { get; set; } = new List<SaResInventarioReng>();

    public virtual ICollection<SaTrasladoReng> SaTrasladoRengSaArtUnidad { get; set; } = new List<SaTrasladoReng>();

    public virtual ICollection<SaTrasladoReng> SaTrasladoRengSaArtUnidadNavigation { get; set; } = new List<SaTrasladoReng>();
}
