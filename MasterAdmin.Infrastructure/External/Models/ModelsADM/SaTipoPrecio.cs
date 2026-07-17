namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTipoPrecio
{
    /// <summary>
    /// Codigo del tipo de precio
    /// </summary>
    public string CoPrecio { get; set; } = null!;

    public string DesPrecio { get; set; } = null!;

    public bool IncluyeImp { get; set; }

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
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual ICollection<PvConfigPuntoVprecio> PvConfigPuntoVprecio { get; set; } = new List<PvConfigPuntoVprecio>();

    public virtual ICollection<SaArtMargen> SaArtMargen { get; set; } = new List<SaArtMargen>();

    public virtual ICollection<SaArtPrecio> SaArtPrecio { get; set; } = new List<SaArtPrecio>();

    public virtual ICollection<SaComisionPrecioArticulo> SaComisionPrecioArticulo { get; set; } = new List<SaComisionPrecioArticulo>();

    public virtual ICollection<SaComisionPrecioCategoria> SaComisionPrecioCategoria { get; set; } = new List<SaComisionPrecioCategoria>();

    public virtual ICollection<SaComisionPrecioLinea> SaComisionPrecioLinea { get; set; } = new List<SaComisionPrecioLinea>();

    public virtual ICollection<SaTipoCliente> SaTipoCliente { get; set; } = new List<SaTipoCliente>();
}
