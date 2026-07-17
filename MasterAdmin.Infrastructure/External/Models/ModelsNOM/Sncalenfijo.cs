namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncalenfijo
{
    /// <summary>
    /// Codigo del calendario fijo
    /// </summary>
    public string CoCalen { get; set; } = null!;

    /// <summary>
    /// Código del calendario feriado
    /// </summary>
    public string? CoFeriado { get; set; }

    public virtual Sncalen CoCalenNavigation { get; set; } = null!;

    public virtual Sncalen? CoFeriadoNavigation { get; set; }

    public virtual ICollection<SnrenCf> SnrenCf { get; set; } = new List<SnrenCf>();
}
