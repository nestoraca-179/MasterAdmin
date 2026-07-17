namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncernomi
{
    /// <summary>
    /// Código de contabilizacion
    /// </summary>
    public int CoCernomi { get; set; }

    /// <summary>
    /// Descripción del contabilizacion
    /// </summary>
    public string? DesCernomi { get; set; }

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Fecha de finalizacion de la nomina a generar
    /// </summary>
    public DateTime FecFin { get; set; }

    /// <summary>
    /// Indica si la nomina ha sido generada o esta cerrada
    /// </summary>
    public bool Estado { get; set; }

    /// <summary>
    /// Indica si el proceso a ejecutar se recuperara campos fijos
    /// </summary>
    public bool Recupfijo { get; set; }

    /// <summary>
    /// Indica si el proceso a ejecutar se recuperara campos no fijos
    /// </summary>
    public bool Recupnofijo { get; set; }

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
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia.
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual ICollection<Sngennomi> Sngennomi { get; set; } = new List<Sngennomi>();
}
