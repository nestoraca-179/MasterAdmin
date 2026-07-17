namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaArticuloImagen
{
    public string CoTipoDoc { get; set; } = null!;

    public Guid Rowguid { get; set; }

    public string CoImag { get; set; } = null!;

    public string? DesImag { get; set; }

    public byte[]? Picture { get; set; }

    public string CoUsIn { get; set; } = null!;

    public string? CoSucuIn { get; set; }

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public string? CoSucuMo { get; set; }

    public DateTime FeUsMo { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public byte[]? Validador { get; set; }

    public string CoArt { get; set; } = null!;
}
