namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnreqpersCo
{
    /// <summary>
    /// Código de la requisición de personal
    /// </summary>
    public int CoReqpers { get; set; }

    /// <summary>
    /// XML que contiene el resumen de las condiciones de la requisición de personal
    /// </summary>
    public string? XmlCond { get; set; }

    public virtual Snreqpers CoReqpersNavigation { get; set; } = null!;
}
