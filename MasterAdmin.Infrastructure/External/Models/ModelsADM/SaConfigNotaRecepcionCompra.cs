namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConfigNotaRecepcionCompra
{
    /// <summary>
    /// Codigo de la configuracion de pantalla
    /// </summary>
    public string CoConfig { get; set; } = null!;

    /// <summary>
    /// Descripcion de la configuracion de pantalla
    /// </summary>
    public string DesConfig { get; set; } = null!;

    /// <summary>
    /// Codigo del usuario al que aplica la configuracion
    /// </summary>
    public string? CoUsuario { get; set; }

    /// <summary>
    /// Codigo del mapa al que aplica la configuracion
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
    /// Almacena reglas de configuracion de reglas de negocio de pantallas (formato XML)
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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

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
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }
}
