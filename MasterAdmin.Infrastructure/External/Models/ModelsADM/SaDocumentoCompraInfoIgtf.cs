namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDocumentoCompraInfoIgtf
{
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Base imponible sobre la que se aplica el impuesto
    /// </summary>
    public decimal BaseImponible { get; set; }

    /// <summary>
    /// Valor en Porcentaje del Impuesto
    /// </summary>
    public decimal PorcAplic { get; set; }

    public virtual SaDocumentoCompra Row { get; set; } = null!;
}
