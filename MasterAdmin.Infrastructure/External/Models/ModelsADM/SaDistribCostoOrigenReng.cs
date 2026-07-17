namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDistribCostoOrigenReng
{
    /// <summary>
    /// Codigo de la distribucion de costos
    /// </summary>
    public string DistribNum { get; set; } = null!;

    /// <summary>
    /// Numero de renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Rowguid del renglon de Factura de Compra origen
    /// </summary>
    public Guid? RowguidComp { get; set; }

    /// <summary>
    /// Rowguid del renglon de Plantilla de Compra origen
    /// </summary>
    public Guid? RowguidPcom { get; set; }

    public decimal? MontoAp { get; set; }

    public string? CoIncoterm { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public Guid RowguidCalculado { get; set; }

    public virtual SaIncoterm? CoIncotermNavigation { get; set; }

    public virtual SaDistribCosto DistribNumNavigation { get; set; } = null!;

    public virtual SaFacturaCompraReng? RowguidCompNavigation { get; set; }

    public virtual SaPlantillaCompraReng? RowguidPcomNavigation { get; set; }

    public virtual ICollection<SaDistribCostoRelaReng> SaDistribCostoRelaReng { get; set; } = new List<SaDistribCostoRelaReng>();
}
