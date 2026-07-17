namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snempserv
{
    /// <summary>
    /// Código de la empresa de servicio
    /// </summary>
    public string CoEmpserv { get; set; } = null!;

    /// <summary>
    /// Descripción de la empresa de servicio
    /// </summary>
    public string? DesEmpserv { get; set; }

    /// <summary>
    /// Registro de informacion fiscal de la empresa de servicio
    /// </summary>
    public string Rif { get; set; } = null!;

    /// <summary>
    /// Direccion fisica de la empresa de servicio
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Teléfonos de la empresa de servicio
    /// </summary>
    public string? Telefonos { get; set; }

    /// <summary>
    /// Persona Contacto
    /// </summary>
    public string? Contacto { get; set; }

    /// <summary>
    /// Teléfono de Persona y/o Contacto
    /// </summary>
    public string? Contactelf { get; set; }

    /// <summary>
    /// Dirección de Persona y/o Contacto
    /// </summary>
    public string? Contactdirec { get; set; }

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime Fecharegistro { get; set; }

    /// <summary>
    /// Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la última modificación del registro.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual ICollection<Snbensocial> Snbensocial { get; set; } = new List<Snbensocial>();

    public virtual ICollection<SncontrPol> SncontrPol { get; set; } = new List<SncontrPol>();

    public virtual ICollection<SnrenGenbensocial> SnrenGenbensocial { get; set; } = new List<SnrenGenbensocial>();
}
