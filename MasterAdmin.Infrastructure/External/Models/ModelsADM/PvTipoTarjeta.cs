namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvTipoTarjeta
{
    /// <summary>
    /// Codigo del Tipo de Tarjeta para Vpos
    /// </summary>
    public string TipoTarjeta { get; set; } = null!;

    /// <summary>
    /// Descripcion del Tipo de Tarjeta para Vpos
    /// </summary>
    public string DescripcionTipo { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual ICollection<PvTarjetaCreditoExt> PvTarjetaCreditoExt { get; set; } = new List<PvTarjetaCreditoExt>();
}
