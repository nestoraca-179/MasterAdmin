namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snplanifcurso
{
    /// <summary>
    /// Código del Adiestramiento
    /// </summary>
    public string CoPlanifcurso { get; set; } = null!;

    /// <summary>
    /// Descripción del Adiestramiento
    /// </summary>
    public string DesPlanifcurso { get; set; } = null!;

    /// <summary>
    /// Tipo del Adiestramiento: Interno (1) y Externo (2)
    /// </summary>
    public string CoCurso { get; set; } = null!;

    /// <summary>
    /// Contenido del Adiestramiento
    /// </summary>
    public string? Instructor { get; set; }

    public string? UbicFis { get; set; }

    public DateTime? FecInic { get; set; }

    public string? HorInic { get; set; }

    public DateTime? FecFin { get; set; }

    public string? HorFin { get; set; }

    public bool? TodoDia { get; set; }

    public string? Comentarios { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public byte[] Validador { get; set; } = null!;

    public string? EstCur { get; set; }

    public int MinPar { get; set; }

    public int MaxPar { get; set; }

    /// <summary>
    /// Tiempo de duración en horas que tendrá el curso
    /// </summary>
    public decimal? Duracion { get; set; }

    /// <summary>
    /// Tiempo de duración en horas que tendrá el curso
    /// </summary>
    public decimal? Costoxhora { get; set; }

    /// <summary>
    /// Indicará si el costo es por persona o por grupo de persona. (0) Por asistente. (1) Por grupo
    /// </summary>
    public int? Asistentegrupo { get; set; }

    public virtual Sncurso CoCursoNavigation { get; set; } = null!;

    public virtual ICollection<SnempleCur> SnempleCur { get; set; } = new List<SnempleCur>();
}
