namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaSeriales
{
    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string CoAlma { get; set; } = null!;

    /// <summary>
    /// Serial
    /// </summary>
    public string Serial { get; set; } = null!;

    /// <summary>
    /// Tipo de Documento de Entrada
    /// </summary>
    public string? DocTipE { get; set; }

    /// <summary>
    /// Identificador del documento de entrada (a nivel de renglon)
    /// </summary>
    public Guid? DocNumE { get; set; }

    /// <summary>
    /// Tipo de Documento de Salida
    /// </summary>
    public string? DocTipS { get; set; }

    /// <summary>
    /// Identificador del documento de entrada (a nivel de renglon)
    /// </summary>
    public Guid? DocNumS { get; set; }

    /// <summary>
    /// Reservado para implementaciones futuras
    /// </summary>
    public int? NumGara { get; set; }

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

    public virtual SaAlmacen CoAlmaNavigation { get; set; } = null!;

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;
}
