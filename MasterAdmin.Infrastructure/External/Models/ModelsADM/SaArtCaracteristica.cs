namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaArtCaracteristica
{
    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string CoArt { get; set; } = null!;

    /// <summary>
    /// Primera linea adicional de un articulo
    /// </summary>
    public string? CoLin01 { get; set; }

    /// <summary>
    /// Segunda linea adicional de un articulo
    /// </summary>
    public string? CoLin02 { get; set; }

    /// <summary>
    /// Tercera linea adicional de un articulo
    /// </summary>
    public string? CoLin03 { get; set; }

    /// <summary>
    /// Cuarta  linea  adicional de un articulo
    /// </summary>
    public string? CoLin04 { get; set; }

    /// <summary>
    /// Quinta  linea  adicional de un articulo
    /// </summary>
    public string? CoLin05 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo8 { get; set; }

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
    public string? Transfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Sin derecho a credito fiscal
    /// </summary>
    public bool SinDerCreFis { get; set; }

    /// <summary>
    /// Indica el tipo de crédito fiscal para un determinado artículo (0: No Deducible, 1: Totalmente Deducible, 2: Sujeto a Prorrateo, 3: Ninguno de los Anteriores)
    /// </summary>
    public int CreditoFiscal { get; set; }

    public virtual SaArticulo CoArtNavigation { get; set; } = null!;

    public virtual SaLineaArticulo? CoLin01Navigation { get; set; }

    public virtual SaLineaArticulo? CoLin02Navigation { get; set; }

    public virtual SaLineaArticulo? CoLin03Navigation { get; set; }

    public virtual SaLineaArticulo? CoLin04Navigation { get; set; }

    public virtual SaLineaArticulo? CoLin05Navigation { get; set; }
}
