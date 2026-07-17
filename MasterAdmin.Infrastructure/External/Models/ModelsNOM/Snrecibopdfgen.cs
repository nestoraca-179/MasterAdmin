namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snrecibopdfgen
{
    /// <summary>
    /// Código del proceso.
    /// </summary>
    public string CoReciboPdf { get; set; } = null!;

    /// <summary>
    /// Descripción del proceso.
    /// </summary>
    public string DesReciboPdf { get; set; } = null!;

    public string CoReporte { get; set; } = null!;

    public int? ReciNumDesde { get; set; }

    public int? ReciNumHasta { get; set; }

    public DateTime FecEmisDesde { get; set; }

    public DateTime FecEmisHasta { get; set; }

    public string? CoContDesde { get; set; }

    public string? CoContHasta { get; set; }

    public bool Procesado { get; set; }

    public string? Log { get; set; }

    public bool Enviarcorreo { get; set; }

    public bool Mantenerarchivos { get; set; }

    public string RutaArch { get; set; } = null!;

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

    public DateTime Fecha { get; set; }

    public int TipoDocSalida { get; set; }

    public string? CoDepartDesde { get; set; }

    public string? CoDepartHasta { get; set; }
}
