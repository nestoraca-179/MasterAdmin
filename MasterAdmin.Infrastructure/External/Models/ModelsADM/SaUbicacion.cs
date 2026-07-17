namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaUbicacion
{
    /// <summary>
    /// Código del Ubicacion
    /// </summary>
    public string CoUbicacion { get; set; } = null!;

    /// <summary>
    /// Descripción del Ubicacion
    /// </summary>
    public string DesUbicacion { get; set; } = null!;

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

    public virtual ICollection<SaArtUbicacion> SaArtUbicacionCoUbicacion2Navigation { get; set; } = new List<SaArtUbicacion>();

    public virtual ICollection<SaArtUbicacion> SaArtUbicacionCoUbicacion3Navigation { get; set; } = new List<SaArtUbicacion>();

    public virtual ICollection<SaArtUbicacion> SaArtUbicacionCoUbicacionNavigation { get; set; } = new List<SaArtUbicacion>();

    public virtual ICollection<SaArticulo> SaArticulo { get; set; } = new List<SaArticulo>();

    public virtual ICollection<SaPlantillaCompraReq> SaPlantillaCompraReq { get; set; } = new List<SaPlantillaCompraReq>();
}
