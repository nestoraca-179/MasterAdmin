namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConIslr
{
    /// <summary>
    /// Código del concepto de ISLR
    /// </summary>
    public string CoIslr { get; set; } = null!;

    /// <summary>
    /// Descripción del concepto de ISLR
    /// </summary>
    public string IslrDes { get; set; } = null!;

    /// <summary>
    /// Descripción larga del concepto de ISLR
    /// </summary>
    public string? IslrDeslarga { get; set; }

    /// <summary>
    /// Numeral de la Ley del Impuesto Sobre La renta
    /// </summary>
    public string? Numeral { get; set; }

    /// <summary>
    /// Literal de la Ley del Impuesto Sobre La renta
    /// </summary>
    public string? Literal { get; set; }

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

    public virtual ICollection<SaArticulo> SaArticulo { get; set; } = new List<SaArticulo>();

    public virtual ICollection<SaCatArticulo> SaCatArticulo { get; set; } = new List<SaCatArticulo>();

    public virtual ICollection<SaCobroRentenReng> SaCobroRentenReng { get; set; } = new List<SaCobroRentenReng>();

    public virtual ICollection<SaCuentaIngEgr> SaCuentaIngEgr { get; set; } = new List<SaCuentaIngEgr>();

    public virtual ICollection<SaLineaArticulo> SaLineaArticulo { get; set; } = new List<SaLineaArticulo>();

    public virtual ICollection<SaOrdenPagoReng> SaOrdenPagoReng { get; set; } = new List<SaOrdenPagoReng>();

    public virtual ICollection<SaPagoRentenReng> SaPagoRentenReng { get; set; } = new List<SaPagoRentenReng>();

    public virtual ICollection<SaSubLinea> SaSubLinea { get; set; } = new List<SaSubLinea>();

    public virtual ICollection<SaTabuladorIslrReng> SaTabuladorIslrReng { get; set; } = new List<SaTabuladorIslrReng>();
}
