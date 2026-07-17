namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Scmapeo
{
    /// <summary>
    /// Código de Mapeo
    /// </summary>
    public string CoMapeo { get; set; } = null!;

    /// <summary>
    /// Código de la clasificación a la cual pertenece el mapeo 
    /// &lt;FK scclasif.co_clasif&gt;
    /// </summary>
    public string CoClasif { get; set; } = null!;

    /// <summary>
    /// Código en el nuevo plan de cuenta
    /// </summary>
    public string? CoCueMapeo { get; set; }

    /// <summary>
    /// Descripción en el nuevo plan de cuenta
    /// </summary>
    public string? DesMapeo { get; set; }

    /// <summary>
    /// Código del mapeo padre del registro (Dependencia)
    /// </summary>
    public string? DepCoMapeo { get; set; }

    /// <summary>
    /// Código de clasificación padre del registro
    /// </summary>
    public string? DepCoClasif { get; set; }

    /// <summary>
    /// Especifica registro del sistema que tiene capacidad edición limitada al usuario fiscal
    /// </summary>
    public bool Fijo { get; set; }

    /// <summary>
    /// Identificar mnemonico del mapeo
    /// </summary>
    public string? Identificador { get; set; }

    /// <summary>
    /// La cuenta de mapeo representa una cuenta de detalle
    /// </summary>
    public bool Detalle { get; set; }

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
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime FeUsMo { get; set; }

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
    public byte[] Validador { get; set; } = null!;

    public virtual Scclasif CoClasifNavigation { get; set; } = null!;

    public virtual ICollection<Scmapeo> InverseScmapeoNavigation { get; set; } = new List<Scmapeo>();

    public virtual Scmapeo? ScmapeoNavigation { get; set; }

    public virtual ICollection<ScrenMapeo> ScrenMapeo { get; set; } = new List<ScrenMapeo>();
}
