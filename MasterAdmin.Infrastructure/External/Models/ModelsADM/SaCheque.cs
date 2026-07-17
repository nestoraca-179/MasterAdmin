namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaCheque
{
    /// <summary>
    /// Codigo del cheque
    /// </summary>
    public string CoCheq { get; set; } = null!;

    /// <summary>
    /// Codigo de la chequera
    /// </summary>
    public string CoChra { get; set; } = null!;

    /// <summary>
    /// Codigo de movimiento de banco
    /// </summary>
    public string? MovNum { get; set; }

    /// <summary>
    /// Estado del cheque. &apos;DIS&apos;=Disponible; &apos;EMI&apos;=Emitido; &apos;ANU&apos;=Anulado;
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// descripcion
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Fecha de emision
    /// </summary>
    public DateTime? FecEmis { get; set; }

    /// <summary>
    /// Fecha de entrega
    /// </summary>
    public DateTime? FecEnt { get; set; }

    /// <summary>
    /// Indica a quien fue entregado
    /// </summary>
    public string? EntregA { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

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

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual SaChequera CoChraNavigation { get; set; } = null!;

    public virtual SaMovimientoBanco? MovNumNavigation { get; set; }
}
