namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class StgFactLoteGen
{
    /// <summary>
    /// Código del proceso de facturación por lotes.
    /// </summary>
    public string CoFactLoteGen { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string? Descrip { get; set; }

    public DateTime Fecha { get; set; }

    /// <summary>
    /// Indica si el registro fue procesado.
    /// </summary>
    public bool Procesado { get; set; }

    /// <summary>
    /// código de cliente que servirá como filtro del rango de clientes que se seleccionará.
    /// </summary>
    public string? CoCliD { get; set; }

    /// <summary>
    /// código de cliente que servirá como filtro del rango de clientes que se seleccionará.
    /// </summary>
    public string? CoCliH { get; set; }

    /// <summary>
    /// Código de la serie que se utilizará para asignar el nro de factura
    /// </summary>
    public string CoSerieFact { get; set; } = null!;

    /// <summary>
    /// Código de la serie que se utilizará para asignar el nro de control de factura
    /// </summary>
    public string CoSerieNctrl { get; set; } = null!;

    /// <summary>
    /// Indica si se le asignará código de vendedor a todos los documentos generados.
    /// </summary>
    public bool ManVenPl { get; set; }

    /// <summary>
    /// Indica si se le asignará código de condición de pago a todos los documentos generados.
    /// </summary>
    public bool ManCondPl { get; set; }

    /// <summary>
    /// Fecha de emision
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Fecha de vencimiento
    /// </summary>
    public DateTime FecVenc { get; set; }

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime FecReg { get; set; }

    /// <summary>
    /// Indica si se le asignará fecha de emisión a todos los documentos generados.
    /// </summary>
    public bool ManFecEmis { get; set; }

    /// <summary>
    /// Indica si se le asignará fecha de vencimiento a todos los documentos generados.
    /// </summary>
    public bool ManFecVenc { get; set; }

    /// <summary>
    /// Indica si se le asignará fecha de registro a todos los documentos generados.
    /// </summary>
    public bool ManFecReg { get; set; }

    /// <summary>
    /// Indica si se asignará a los renglones el precio de venta actual o el que tiene la plantilla.
    /// </summary>
    public bool PrecVtaAct { get; set; }

    /// <summary>
    /// Código de usuario con el que crearán las facturas.
    /// </summary>
    public string CoUsuario { get; set; } = null!;

    /// <summary>
    /// Código de sucursal en la que se crearán las facturas.
    /// </summary>
    public string? CoSucu { get; set; }

    /// <summary>
    /// Código de la plantilla de venta en la que se basará el proceso para crear las facturas.
    /// </summary>
    public string? CoPlanVta { get; set; }

    /// <summary>
    /// Nombre del store procedure que se utilizará para conseguir el rango de clientes.
    /// </summary>
    public string? SpUsuario { get; set; }

    /// <summary>
    /// Ruta del archivo de código que se compilará durante la ejecuación del proceso para manipular los objetos de factura.
    /// </summary>
    public string? ArchCod { get; set; }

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

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaCliente? CoCl { get; set; }

    public virtual SaCliente? CoCliHNavigation { get; set; }

    public virtual SaPlantillaVenta? CoPlanVtaNavigation { get; set; }

    public virtual SaSerie CoSerieFactNavigation { get; set; } = null!;

    public virtual SaSerie CoSerieNctrlNavigation { get; set; } = null!;

    public virtual ICollection<StgFacturaVentaExt> StgFacturaVentaExt { get; set; } = new List<StgFacturaVentaExt>();
}
