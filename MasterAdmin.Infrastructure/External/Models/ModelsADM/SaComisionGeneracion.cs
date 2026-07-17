namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaComisionGeneracion
{
    /// <summary>
    /// Identificador de la generacion de comision
    /// </summary>
    public string CoGeneracion { get; set; } = null!;

    /// <summary>
    /// Fecha de la ejecucion de la generacion de comision
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Codigo del tipo de comision relacionada a la generacion
    /// </summary>
    public string CoComi { get; set; } = null!;

    /// <summary>
    /// Comentarios
    /// </summary>
    public string? Comentario { get; set; }

    public DateTime FechaDesde { get; set; }

    public DateTime FechaHasta { get; set; }

    public string? CoVenDesde { get; set; }

    public string? CoVenHasta { get; set; }

    public string? TipoVenDesde { get; set; }

    public string? TipoVenHasta { get; set; }

    public string? CoArtDesde { get; set; }

    public string? CoArtHasta { get; set; }

    public string? CoCatDesde { get; set; }

    public string? CoCatHasta { get; set; }

    public string? CoLinDesde { get; set; }

    public string? CoLinHasta { get; set; }

    /// <summary>
    /// Parametro adicional. Comunmente empleado para anotar los filtros adicionales emlpeados en el calculo
    /// </summary>
    public string? PAdicional { get; set; }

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

    public virtual SaArticulo? CoArtDesdeNavigation { get; set; }

    public virtual SaArticulo? CoArtHastaNavigation { get; set; }

    public virtual SaCatArticulo? CoCatDesdeNavigation { get; set; }

    public virtual SaCatArticulo? CoCatHastaNavigation { get; set; }

    public virtual SaComisionTipo CoComiNavigation { get; set; } = null!;

    public virtual SaLineaArticulo? CoLinDesdeNavigation { get; set; }

    public virtual SaLineaArticulo? CoLinHastaNavigation { get; set; }

    public virtual SaVendedor? CoVenDesdeNavigation { get; set; }

    public virtual SaVendedor? CoVenHastaNavigation { get; set; }

    public virtual ICollection<SaComisionResultado> SaComisionResultado { get; set; } = new List<SaComisionResultado>();
}
