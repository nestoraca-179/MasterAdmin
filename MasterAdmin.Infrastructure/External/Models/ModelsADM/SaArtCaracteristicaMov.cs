namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtCaracteristicaMov
{
    /// <summary>
    /// Rowguid del documento que origina el movimiento
    /// </summary>
    public Guid RowguidDoc { get; set; }

    /// <summary>
    /// Tipo de documento que origina el movimiento
    /// </summary>
    public string TipoDoc { get; set; } = null!;

    /// <summary>
    /// Primera linea adicional de un articulo
    /// </summary>
    public string CoLin01 { get; set; } = null!;

    /// <summary>
    /// Primera sublinea adicional de un articulo
    /// </summary>
    public string CoSubl01 { get; set; } = null!;

    /// <summary>
    /// Segunda  linea  adicional de un articulo
    /// </summary>
    public string? CoLin02 { get; set; }

    /// <summary>
    /// Segunda sublinea adicional de un articulo
    /// </summary>
    public string? CoSubl02 { get; set; }

    /// <summary>
    /// Tercera  linea  adicional de un articulo
    /// </summary>
    public string? CoLin03 { get; set; }

    /// <summary>
    /// Tercera  sublinea adicional de un articulo
    /// </summary>
    public string? CoSubl03 { get; set; }

    /// <summary>
    /// Cuarta   linea  adicional de un articulo
    /// </summary>
    public string? CoLin04 { get; set; }

    /// <summary>
    /// Ciuarta sublinea adicional de un articulo
    /// </summary>
    public string? CoSubl04 { get; set; }

    /// <summary>
    /// Quinta  linea  adicional de un articulo
    /// </summary>
    public string? CoLin05 { get; set; }

    /// <summary>
    /// Quinta sublinea adicional de un articulo
    /// </summary>
    public string? CoSubl05 { get; set; }

    /// <summary>
    /// cantidad de articulos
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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico 
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaSubLinea SaSubLinea { get; set; } = null!;

    public virtual SaSubLinea? SaSubLinea1 { get; set; }

    public virtual SaSubLinea? SaSubLinea2 { get; set; }

    public virtual SaSubLinea? SaSubLinea3 { get; set; }

    public virtual SaSubLinea? SaSubLineaNavigation { get; set; }
}
