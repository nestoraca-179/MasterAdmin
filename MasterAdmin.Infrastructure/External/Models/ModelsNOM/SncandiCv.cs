namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SncandiCv
{
    /// <summary>
    /// Codigo del candidato
    /// </summary>
    public string CoCandi { get; set; } = null!;

    /// <summary>
    /// XML que contiene el curriculum vitae del candidato
    /// </summary>
    public string? XmlCv { get; set; }

    public virtual Sncandi CoCandiNavigation { get; set; } = null!;
}
