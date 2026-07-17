namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncampadi
{
    /// <summary>
    /// Código del grupo adicional
    /// </summary>
    public string CoGrupadi { get; set; } = null!;

    /// <summary>
    /// Código del campo adicional
    /// </summary>
    public string CoCampadi { get; set; } = null!;

    /// <summary>
    /// Descripción del campo adicional
    /// </summary>
    public string? DesCampadi { get; set; }

    /// <summary>
    /// Identifica si el campo es de tipo: Numérico (1), Carácter (2), Fecha (3) o Entero (4)
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Valor del campo adicional
    /// </summary>
    public string? ValCampoadi { get; set; }

    /// <summary>
    /// Especifica registro del sistema que tiene capacidad edición limitada al usuario final
    /// </summary>
    public bool Fijo { get; set; }

    /// <summary>
    /// Observaciones sobre los campos adicionales
    /// </summary>
    public string? Observacion { get; set; }

    /// <summary>
    /// Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string? CoUsIn { get; set; }

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime? FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string? CoUsMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime? FeUsMo { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[]? Validador { get; set; }

    public virtual Sngrupadi CoGrupadiNavigation { get; set; } = null!;
}
