namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaVendedor
{
    /// <summary>
    /// Codigo de vendedor
    /// </summary>
    public string CoVen { get; set; } = null!;

    /// <summary>
    /// Tipo de proveedor
    /// </summary>
    public string Tipo { get; set; } = null!;

    /// <summary>
    /// Descripción del vendedor
    /// </summary>
    public string? VenDes { get; set; }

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
    /// Cedula
    /// </summary>
    public string? Cedula { get; set; }

    /// <summary>
    /// Dirección
    /// </summary>
    public string? Direc1 { get; set; }

    /// <summary>
    /// No es usado actualmante
    /// </summary>
    public string? Direc2 { get; set; }

    /// <summary>
    /// Información de los numeros telefonicos
    /// </summary>
    public string? Telefonos { get; set; }

    /// <summary>
    /// Fecha en que se registra la información
    /// </summary>
    public DateTime FechaReg { get; set; }

    /// <summary>
    /// Indicativo de registro inactivo
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Porcentaje de comisión
    /// </summary>
    public decimal Comision { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Función de cobrador
    /// </summary>
    public bool FunCob { get; set; }

    /// <summary>
    /// Función de Vendedor
    /// </summary>
    public bool FunVen { get; set; }

    /// <summary>
    /// Porcentaje de comisión por ventas
    /// </summary>
    public decimal? Comisionv { get; set; }

    /// <summary>
    /// Login
    /// </summary>
    public string? Login { get; set; }

    /// <summary>
    /// Contrasena
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Correo electronico
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? PswM { get; set; }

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

    /// <summary>
    /// Código de zona
    /// </summary>
    public string? CoZon { get; set; }

    public virtual SaZona? CoZonNavigation { get; set; }

    public virtual ICollection<ParEmp> ParEmp { get; set; } = new List<ParEmp>();

    public virtual ICollection<SaCliente> SaCliente { get; set; } = new List<SaCliente>();

    public virtual ICollection<SaCobro> SaCobro { get; set; } = new List<SaCobro>();

    public virtual ICollection<SaComisionGeneracion> SaComisionGeneracionCoVenDesdeNavigation { get; set; } = new List<SaComisionGeneracion>();

    public virtual ICollection<SaComisionGeneracion> SaComisionGeneracionCoVenHastaNavigation { get; set; } = new List<SaComisionGeneracion>();

    public virtual ICollection<SaCotizacionCliente> SaCotizacionCliente { get; set; } = new List<SaCotizacionCliente>();

    public virtual ICollection<SaDevolucionCliente> SaDevolucionCliente { get; set; } = new List<SaDevolucionCliente>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVenta { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaFacturaVenta> SaFacturaVenta { get; set; } = new List<SaFacturaVenta>();

    public virtual ICollection<SaNotaDespachoVenta> SaNotaDespachoVenta { get; set; } = new List<SaNotaDespachoVenta>();

    public virtual ICollection<SaNotaEntregaVenta> SaNotaEntregaVenta { get; set; } = new List<SaNotaEntregaVenta>();

    public virtual ICollection<SaPedidoVenta> SaPedidoVenta { get; set; } = new List<SaPedidoVenta>();

    public virtual ICollection<SaPlantillaVenta> SaPlantillaVenta { get; set; } = new List<SaPlantillaVenta>();
}
