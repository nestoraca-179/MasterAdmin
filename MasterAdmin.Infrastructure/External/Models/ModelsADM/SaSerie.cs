namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaSerie
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    public string CoTipoSerie { get; set; } = null!;

    public string CoSerie { get; set; } = null!;

    public string? DesdeA { get; set; }

    public long? DesdeN { get; set; }

    public string? HastaA { get; set; }

    public long? HastaN { get; set; }

    public string? ProxA { get; set; }

    public long? ProxN { get; set; }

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

    public virtual SaSerieTipo CoTipoSerieNavigation { get; set; } = null!;

    public virtual ICollection<SaConsecutivo> SaConsecutivo { get; set; } = new List<SaConsecutivo>();

    public virtual ICollection<SaNcfinfoDocCompra> SaNcfinfoDocCompra { get; set; } = new List<SaNcfinfoDocCompra>();

    public virtual ICollection<SaNcfinfoDocVenta> SaNcfinfoDocVenta { get; set; } = new List<SaNcfinfoDocVenta>();

    public virtual ICollection<StgFactLoteGen> StgFactLoteGenCoSerieFactNavigation { get; set; } = new List<StgFactLoteGen>();

    public virtual ICollection<StgFactLoteGen> StgFactLoteGenCoSerieNctrlNavigation { get; set; } = new List<StgFactLoteGen>();
}
