namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenTar
{
    /// <summary>
    /// Código de la tarifa ISRL
    /// </summary>
    public string CoTar { get; set; } = null!;

    /// <summary>
    /// Número del renglón
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Descripción del renglón
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Rango desde el cual se toma la unidad tributaria
    /// </summary>
    public int RanDesde { get; set; }

    /// <summary>
    /// Rango hasta lal cual se toma la unidad tributaria
    /// </summary>
    public int RanHasta { get; set; }

    /// <summary>
    /// Porcentaje calculado del ISRL segun el rango dado
    /// </summary>
    public decimal PorcImp { get; set; }

    /// <summary>
    /// Cantidad de unidades tributarias a deducir del calculo del ISRL
    /// </summary>
    public decimal Sustraendo { get; set; }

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

    public virtual SntarIslr CoTarNavigation { get; set; } = null!;
}
