namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConciliacionAutoReng
{
    /// <summary>
    /// Codigo de la conciliacion automatica
    /// </summary>
    public string CoAutoCon { get; set; } = null!;

    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string CodCta { get; set; } = null!;

    /// <summary>
    /// Mes de la conciliacion
    /// </summary>
    public int MesArchivo { get; set; }

    /// <summary>
    /// Ano de la conciliacion
    /// </summary>
    public int AnoArchivo { get; set; }

    /// <summary>
    /// Fecha de importacion del archivo
    /// </summary>
    public DateTime FecImpor { get; set; }

    public string Status { get; set; } = null!;

    /// <summary>
    /// Binario del archivo importado
    /// </summary>
    public byte[]? Archivo { get; set; }

    public decimal SaldoEc { get; set; }

    public int TamanoPaquete { get; set; }

    /// <summary>
    /// Total de Movimientos Cargados
    /// </summary>
    public int TotalMov { get; set; }

    /// <summary>
    /// Total de movimientos vonciliados
    /// </summary>
    public int TotalCon { get; set; }

    /// <summary>
    /// Total de movimientos repetidos
    /// </summary>
    public int TotalRep { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaCuentaBancaria CodCtaNavigation { get; set; } = null!;

    public virtual ICollection<SaConciliacionDetalle> SaConciliacionDetalle { get; set; } = new List<SaConciliacionDetalle>();
}
