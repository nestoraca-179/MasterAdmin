namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTipoAnulacionVenta
{
    public string CoAnulacion { get; set; } = null!;

    public string DesTipo { get; set; } = null!;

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

    public Guid Rowguid { get; set; }

    public virtual ICollection<SaNcfinfoDocCompra> SaNcfinfoDocCompra { get; set; } = new List<SaNcfinfoDocCompra>();

    public virtual ICollection<SaNcfinfoDocVenta> SaNcfinfoDocVenta { get; set; } = new List<SaNcfinfoDocVenta>();
}
