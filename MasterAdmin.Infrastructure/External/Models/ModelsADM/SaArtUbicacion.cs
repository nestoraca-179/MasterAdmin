namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtUbicacion
{
    /// <summary>
    /// Código del artículo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Código del almacén
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Código de la ubicación principal
    /// </summary>
    public string CoUbicacion { get; set; } = null!;

    /// <summary>
    /// Codigo de ubicación2 o NOTAPPLY cuando no aplica para ninguna ubicación (Campo calculado)
    /// </summary>
    public string CoUbicacion2Calculado { get; set; } = null!;

    /// <summary>
    /// Codigo de ubicación3 o NOTAPPLY cuando no aplica para ninguna ubicación (Campo calculado)
    /// </summary>
    public string CoUbicacion3Calculado { get; set; } = null!;

    /// <summary>
    /// Orden del artículo en referencia a la ubicación dentro de almacén
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Código de la ubicación respecto a la ubicación principal
    /// </summary>
    public string? CoUbicacion2 { get; set; }

    /// <summary>
    /// Código de la ubicación respecto a co_ubicacion2
    /// </summary>
    public string? CoUbicacion3 { get; set; }

    /// <summary>
    /// Descripción de la ubicación del artículo
    /// </summary>
    public string? DesUbicacion { get; set; }

    /// <summary>
    /// Código del usuario que ingresó el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de inserción del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue modificado por última vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación del registro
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
    /// Identificador Único
    /// </summary>
    public Guid? Rowguid { get; set; }

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;

    public virtual SaUbicacion? CoUbicacion2Navigation { get; set; }

    public virtual SaUbicacion? CoUbicacion3Navigation { get; set; }

    public virtual SaUbicacion CoUbicacionNavigation { get; set; } = null!;
}
