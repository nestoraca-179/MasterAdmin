namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaConfigDistCosto
{
    public string CoConfig { get; set; } = null!;

    public string DesConfig { get; set; } = null!;

    public string? CoUsuario { get; set; }

    public string? CoMapa { get; set; }

    public string? XmlSquema { get; set; }

    public string? XmlData { get; set; }

    public string? XmlReglas { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public byte[] Validador { get; set; } = null!;

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public Guid Rowguid { get; set; }
}
