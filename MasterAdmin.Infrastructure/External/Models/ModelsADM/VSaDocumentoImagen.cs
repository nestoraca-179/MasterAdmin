namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaDocumentoImagen
{
    public string CoTipoDoc { get; set; } = null!;

    public Guid RowguidDoc { get; set; }

    public string CoImag { get; set; } = null!;

    public string? DesImag { get; set; }

    public string? CoTipoImag { get; set; }

    public byte[]? Picture { get; set; }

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
}
