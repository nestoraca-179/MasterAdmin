namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snficha
{
    /// <summary>
    /// Código de la ficha del trabajador.
    /// </summary>
    public string CoFicha { get; set; } = null!;

    /// <summary>
    /// Descripción de la ficha del trabajador.
    /// </summary>
    public string DesFicha { get; set; } = null!;

    /// <summary>
    /// Identifica que la ficha poseerá un campo de tipo memo.
    /// </summary>
    public bool TipMemo { get; set; }

    /// <summary>
    /// Nombre de la etiqueta del campo memo. Con este campo será identificado el campo de tipo memo en las fichas del trabajador.
    /// </summary>
    public string? CamMemo { get; set; }

    /// <summary>
    /// Identifica que la ficha poseerá un campo de tipo numérico.
    /// </summary>
    public bool TipNum1 { get; set; }

    /// <summary>
    /// Nombre de la etiqueta del campo numérico 1. Con este campo será identificado el campo de tipo numérico 1 en las fichas del trabajador.
    /// </summary>
    public string? CamNum1 { get; set; }

    /// <summary>
    /// Identifica que la ficha poseerá un campo de tipo numérico.
    /// </summary>
    public bool TipNum2 { get; set; }

    /// <summary>
    /// Nombre de la etiqueta del campo numérico 2. Con este campo será identificado el campo de tipo numérico 2 en las fichas del trabajador.
    /// </summary>
    public string? CamNum2 { get; set; }

    /// <summary>
    /// Identifica que la ficha poseerá un campo de tipo fecha.
    /// </summary>
    public bool TipFec1 { get; set; }

    /// <summary>
    /// Nombre de la etiqueta del campo fecha. Con este campo será identificado el campo de tipo fecha en las fichas del trabajador.
    /// </summary>
    public string? CamFec { get; set; }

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

    public virtual ICollection<SnficEm> SnficEm { get; set; } = new List<SnficEm>();
}
