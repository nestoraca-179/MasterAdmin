namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaAlmacen
{
    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Descripción del Almacén
    /// </summary>
    public string DesAlma { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal a la que pertenece
    /// </summary>
    public string CoSucur { get; set; } = null!;

    /// <summary>
    /// Restringir para modulo de ventas
    /// </summary>
    public bool Noventa { get; set; }

    /// <summary>
    /// Restringir para modulo de compras
    /// </summary>
    public bool Nocompra { get; set; }

    /// <summary>
    /// Reservado par futuras implementaciones
    /// </summary>
    public bool Materiales { get; set; }

    /// <summary>
    /// Reservado par futuras implementaciones
    /// </summary>
    public bool Produccion { get; set; }

    /// <summary>
    /// Seleccionable en almacenes temporales de traslado
    /// </summary>
    public bool AlmTemp { get; set; }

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

    public virtual SaSucursal CoSucurNavigation { get; set; } = null!;

    public virtual ICollection<SaAjPrecioCostoAuto> SaAjPrecioCostoAuto { get; set; } = new List<SaAjPrecioCostoAuto>();

    public virtual ICollection<SaAjusteReng> SaAjusteReng { get; set; } = new List<SaAjusteReng>();

    public virtual ICollection<SaArtCompuestoGen> SaArtCompuestoGen { get; set; } = new List<SaArtCompuestoGen>();

    public virtual ICollection<SaArtCompuestoGenReng> SaArtCompuestoGenReng { get; set; } = new List<SaArtCompuestoGenReng>();

    public virtual ICollection<SaArtPrecio> SaArtPrecio { get; set; } = new List<SaArtPrecio>();

    public virtual ICollection<SaArtUbicacion> SaArtUbicacion { get; set; } = new List<SaArtUbicacion>();

    public virtual ICollection<SaCostoHistoricoEntrada> SaCostoHistoricoEntrada { get; set; } = new List<SaCostoHistoricoEntrada>();

    public virtual ICollection<SaCostoHistoricoSalida> SaCostoHistoricoSalida { get; set; } = new List<SaCostoHistoricoSalida>();

    public virtual ICollection<SaCotizacionClienteReng> SaCotizacionClienteReng { get; set; } = new List<SaCotizacionClienteReng>();

    public virtual ICollection<SaCotizacionProveedorReng> SaCotizacionProveedorReng { get; set; } = new List<SaCotizacionProveedorReng>();

    public virtual ICollection<SaDevolucionClienteReng> SaDevolucionClienteReng { get; set; } = new List<SaDevolucionClienteReng>();

    public virtual ICollection<SaDevolucionProveedorReng> SaDevolucionProveedorReng { get; set; } = new List<SaDevolucionProveedorReng>();

    public virtual ICollection<SaFacturaCompraReng> SaFacturaCompraReng { get; set; } = new List<SaFacturaCompraReng>();

    public virtual ICollection<SaFacturaVentaReng> SaFacturaVentaReng { get; set; } = new List<SaFacturaVentaReng>();

    public virtual ICollection<SaInventarioFisico> SaInventarioFisico { get; set; } = new List<SaInventarioFisico>();

    public virtual ICollection<SaLoteEntrada> SaLoteEntrada { get; set; } = new List<SaLoteEntrada>();

    public virtual ICollection<SaLoteSalida> SaLoteSalida { get; set; } = new List<SaLoteSalida>();

    public virtual ICollection<SaNotaDespachoVentaReng> SaNotaDespachoVentaReng { get; set; } = new List<SaNotaDespachoVentaReng>();

    public virtual ICollection<SaNotaEntregaVentaReng> SaNotaEntregaVentaReng { get; set; } = new List<SaNotaEntregaVentaReng>();

    public virtual ICollection<SaNotaRecepcionCompraReng> SaNotaRecepcionCompraReng { get; set; } = new List<SaNotaRecepcionCompraReng>();

    public virtual ICollection<SaOrdenCompraReng> SaOrdenCompraReng { get; set; } = new List<SaOrdenCompraReng>();

    public virtual ICollection<SaPedidoVentaReng> SaPedidoVentaReng { get; set; } = new List<SaPedidoVentaReng>();

    public virtual ICollection<SaPlantillaCompraReng> SaPlantillaCompraReng { get; set; } = new List<SaPlantillaCompraReng>();

    public virtual ICollection<SaPlantillaVentaReng> SaPlantillaVentaReng { get; set; } = new List<SaPlantillaVentaReng>();

    public virtual ICollection<SaResInventario> SaResInventario { get; set; } = new List<SaResInventario>();

    public virtual ICollection<SaSeriales> SaSeriales { get; set; } = new List<SaSeriales>();

    public virtual ICollection<SaStockAlmacen> SaStockAlmacen { get; set; } = new List<SaStockAlmacen>();

    public virtual ICollection<SaTraslado> SaTrasladoAlmDestNavigation { get; set; } = new List<SaTraslado>();

    public virtual ICollection<SaTraslado> SaTrasladoAlmOrigNavigation { get; set; } = new List<SaTraslado>();

    public virtual ICollection<SaTraslado> SaTrasladoAlmTmpNavigation { get; set; } = new List<SaTraslado>();
}
