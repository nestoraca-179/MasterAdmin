namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncurso
{
    /// <summary>
    /// Código del Curso
    /// </summary>
    public string CoCurso { get; set; } = null!;

    /// <summary>
    /// Descripción del Curso
    /// </summary>
    public string? DesCurso { get; set; }

    /// <summary>
    /// Código del Adiestramiento
    /// </summary>
    public string CoTipocurso { get; set; } = null!;

    /// <summary>
    /// Hora de Inicio del Curso
    /// </summary>
    public int Modalidad { get; set; }

    /// <summary>
    /// Contenido del curso
    /// </summary>
    public string? Contenido { get; set; }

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

    /// <summary>
    /// Duración de curso
    /// </summary>
    public decimal? Duracion { get; set; }

    /// <summary>
    /// Costo x hora del curso
    /// </summary>
    public decimal? Costoxhora { get; set; }

    /// <summary>
    /// Indicará si el costo es por persona o por grupo de persona. (0) Por asistente. (1) Por grupo
    /// </summary>
    public int? Asistentegrupo { get; set; }

    public virtual Sntipocurso CoTipocursoNavigation { get; set; } = null!;

    public virtual ICollection<Snplanifcurso> Snplanifcurso { get; set; } = new List<Snplanifcurso>();
}
