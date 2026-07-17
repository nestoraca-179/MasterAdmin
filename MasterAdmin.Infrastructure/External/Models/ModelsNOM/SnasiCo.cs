namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

/// <summary>
/// Asignación de conceptos
/// </summary>
public partial class SnasiCo
{
    /// <summary>
    /// Código del concepto genérico. Código que  identifica a los conceptos parametrizados para ser utilizados en los reportes y procesos.
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Descripción del concepto genérico.
    /// </summary>
    public string DesConce { get; set; } = null!;

    /// <summary>
    /// Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.
    /// </summary>
    public string? CoConce { get; set; }

    /// <summary>
    /// Código del campo. Este campo se relaciona a la tabla SNVARIA a través del campo CO_VAR de la tabla.
    /// </summary>
    public string? CoVar { get; set; }

    /// <summary>
    /// Indica si la asignacion del concepto pertenece al sistema, es decir, no es modificable
    /// </summary>
    public bool Sistema { get; set; }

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
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Snconcep? CoConceNavigation { get; set; }

    public virtual Snvaria? CoVarNavigation { get; set; }
}
