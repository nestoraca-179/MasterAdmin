namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtIdentificadorReng
{
    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Codigo identificador auxiliar de articulo
    /// </summary>
    public string CoIden { get; set; } = null!;

    /// <summary>
    /// Unidad equivalente del identificador auxiliar con respecto al articulo
    /// </summary>
    public string CoUni { get; set; } = null!;

    /// <summary>
    /// Descripcion identificador auxiliar de articulo
    /// </summary>
    public string DesIden { get; set; } = null!;

    /// <summary>
    /// Cantidad equivalente del identificador auxiliar con respecto al articulo
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaArtUnidad SaArtUnidad { get; set; } = null!;
}
