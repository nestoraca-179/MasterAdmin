namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaSubLinea
{
    /// <summary>
    /// Codigo de Linea
    /// </summary>
    public string CoLin { get; set; } = null!;

    /// <summary>
    /// Codigo de Sub Linea
    /// </summary>
    public string CoSubl { get; set; } = null!;

    /// <summary>
    /// Descripción de la línea
    /// </summary>
    public string SublDes { get; set; } = null!;

    /// <summary>
    /// Código Impuesto Municipal
    /// </summary>
    public string? CoImun { get; set; }

    /// <summary>
    /// Codigo de concepto de I.S.L.R.
    /// </summary>
    public string? CoReten { get; set; }

    /// <summary>
    /// Descripción otro idioma
    /// </summary>
    public string? ISublDes { get; set; }

    /// <summary>
    /// Registro proveniente de Profit Móvil
    /// </summary>
    public bool Movil { get; set; }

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

    public virtual SaLineaArticulo CoLinNavigation { get; set; } = null!;

    public virtual SaConIslr? CoRetenNavigation { get; set; }

    public virtual ICollection<SaArtCaracteristicaMov> SaArtCaracteristicaMovSaSubLinea { get; set; } = new List<SaArtCaracteristicaMov>();

    public virtual ICollection<SaArtCaracteristicaMov> SaArtCaracteristicaMovSaSubLinea1 { get; set; } = new List<SaArtCaracteristicaMov>();

    public virtual ICollection<SaArtCaracteristicaMov> SaArtCaracteristicaMovSaSubLinea2 { get; set; } = new List<SaArtCaracteristicaMov>();

    public virtual ICollection<SaArtCaracteristicaMov> SaArtCaracteristicaMovSaSubLinea3 { get; set; } = new List<SaArtCaracteristicaMov>();

    public virtual ICollection<SaArtCaracteristicaMov> SaArtCaracteristicaMovSaSubLineaNavigation { get; set; } = new List<SaArtCaracteristicaMov>();

    public virtual ICollection<SaArticulo> SaArticulo { get; set; } = new List<SaArticulo>();
}
