namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvConfigPuntoV
{
    /// <summary>
    /// Código de la configuración de pantalla
    /// </summary>
    public string CoConfig { get; set; } = null!;

    /// <summary>
    /// Descripción de la configuración de pantalla
    /// </summary>
    public string DesConfig { get; set; } = null!;

    /// <summary>
    /// Código del usuario al que aplica la configuración
    /// </summary>
    public string? CoUsuario { get; set; }

    /// <summary>
    /// Código del mapa al que aplica la configuración
    /// </summary>
    public string? CoMapa { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? XmlSquema { get; set; }

    /// <summary>
    /// Almacena reglas de configuracion de controles (formato XML)
    /// </summary>
    public string? XmlData { get; set; }

    /// <summary>
    /// Almacena reglas de configuración de reglas de negocio de pantallas (Formato XML)
    /// </summary>
    public string? XmlReglas { get; set; }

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
    public Guid Rowguid { get; set; }

    public virtual ICollection<PvConfigPuntoVprecio> PvConfigPuntoVprecio { get; set; } = new List<PvConfigPuntoVprecio>();
}
