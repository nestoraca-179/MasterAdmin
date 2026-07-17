namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaNcfinfoDocCompra
{
    public string TipoDoc { get; set; } = null!;

    public string NroDoc { get; set; } = null!;

    public string? CoSerie { get; set; }

    public string? Ncf { get; set; }

    public string? TipoDocOri { get; set; }

    public string? NroDocOri { get; set; }

    public string? CoGasto { get; set; }

    public bool Anulado { get; set; }

    public string? CoAnulacion { get; set; }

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

    public virtual SaTipoAnulacionVenta? CoAnulacionNavigation { get; set; }

    public virtual SaTipoGasto? CoGastoNavigation { get; set; }

    public virtual SaSerie? CoSerieNavigation { get; set; }

    public virtual SaDocumentoCompra SaDocumentoCompra { get; set; } = null!;
}
