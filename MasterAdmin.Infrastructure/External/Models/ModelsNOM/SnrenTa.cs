namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenTa
{
    /// <summary>
    /// Código de la tabla de valores.
    /// </summary>
    public int CoTabla { get; set; }

    /// <summary>
    /// Número de renglón.
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Número final para el Rango Numérico
    /// </summary>
    public decimal? HastaN { get; set; }

    /// <summary>
    /// Fecha inicial para el Rango Fecha
    /// </summary>
    public DateTime? DesdeF { get; set; }

    /// <summary>
    /// Fecha final para el Rango Fecha
    /// </summary>
    public DateTime? HastaF { get; set; }

    /// <summary>
    /// Determina el valor tipo numérico del registro
    /// </summary>
    public decimal? ValorN { get; set; }

    /// <summary>
    /// Determina el valor tipo numérico del registro
    /// </summary>
    public string? ValorC { get; set; }

    /// <summary>
    /// Determina el valor tipo fecha del registro
    /// </summary>
    public DateTime? ValorF { get; set; }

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
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    public virtual Sntabla CoTablaNavigation { get; set; } = null!;
}
