namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDistribCostoRelaReng
{
    /// <summary>
    /// Codigo del costo distribuido destino
    /// </summary>
    public string DistribNumDestino { get; set; } = null!;

    /// <summary>
    /// Renglon del costo distribuido destino
    /// </summary>
    public int RengNumDestino { get; set; }

    /// <summary>
    /// Codigo del costo distribuido origen
    /// </summary>
    public string DistribNumOrigen { get; set; } = null!;

    /// <summary>
    /// Renglon del costo distribuido origen
    /// </summary>
    public int RengNumOrigen { get; set; }

    public string TipoDistrib { get; set; } = null!;

    public decimal Monto { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaDistribCostoDestinoReng SaDistribCostoDestinoReng { get; set; } = null!;

    public virtual SaDistribCostoOrigenReng SaDistribCostoOrigenReng { get; set; } = null!;
}
