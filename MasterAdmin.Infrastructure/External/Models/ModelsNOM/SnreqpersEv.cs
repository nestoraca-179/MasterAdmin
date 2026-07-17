namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnreqpersEv
{
    /// <summary>
    /// Código de la requisicion de personal
    /// </summary>
    public int CoReqpers { get; set; }

    /// <summary>
    /// XML que contiene el resumen de la evaluacion de pre-empleo de la requisición de personal
    /// </summary>
    public string? XmlEval { get; set; }

    public virtual Snreqpers CoReqpersNavigation { get; set; } = null!;
}
