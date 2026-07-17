namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDistribCosto
{
    /// <summary>
    /// Codigo de la distribucion de costos
    /// </summary>
    public string DistribNum { get; set; } = null!;

    /// <summary>
    /// Indica si el registro se encuentra o no anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Fecha del registro
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Descripcion del registro
    /// </summary>
    public string? Descrip { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public bool Procesado { get; set; }

    public virtual ICollection<SaDistribCostoDestinoReng> SaDistribCostoDestinoReng { get; set; } = new List<SaDistribCostoDestinoReng>();

    public virtual ICollection<SaDistribCostoOrigenReng> SaDistribCostoOrigenReng { get; set; } = new List<SaDistribCostoOrigenReng>();
}
