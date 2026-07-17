namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snconsecutivo
{
    /// <summary>
    /// Nombre del campo de la tabla del cual se va a almacenar el ultimo valor cosecutivo almacenado para ese campo
    /// </summary>
    public string Campo { get; set; } = null!;

    /// <summary>
    /// Valor del último cosecutivo almacenado para un campo
    /// </summary>
    public int Valor { get; set; }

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
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;
}
