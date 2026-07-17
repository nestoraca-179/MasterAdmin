namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvTurnoExe
{
    /// <summary>
    /// Numero de Turno
    /// </summary>
    public string NumTurno { get; set; } = null!;

    /// <summary>
    /// Código del turno asociado
    /// </summary>
    public string CoTurno { get; set; } = null!;

    /// <summary>
    /// Código de la caja asociada
    /// </summary>
    public string CodCaja { get; set; } = null!;

    /// <summary>
    /// Código usuario Cajero
    /// </summary>
    public string UserCaj { get; set; } = null!;

    /// <summary>
    /// Código usuario Supervisor
    /// </summary>
    public string UserSup { get; set; } = null!;

    /// <summary>
    /// Fecha de inicio 
    /// </summary>
    public DateTime FechaIni { get; set; }

    /// <summary>
    /// Fecha de finalización
    /// </summary>
    public DateTime FechaFin { get; set; }

    /// <summary>
    /// C--&gt;Cerrado / A--&gt;Activo / E--&gt; En espera / N--&gt;No usado
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// Restringir el turno por horario
    /// </summary>
    public bool Restringe { get; set; }

    /// <summary>
    /// Saldo del turno
    /// </summary>
    public decimal Saldo { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que ingresó el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de inserción del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue modificado por última vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación del registro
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
    /// Reservado por el sistema
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador único
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Código de la caja adicional 2 
    /// </summary>
    public string? CodCaja2 { get; set; }

    /// <summary>
    /// Código de la caja adicional 3 
    /// </summary>
    public string? CodCaja3 { get; set; }

    /// <summary>
    /// Saldo inicial de la caja adicional 2 
    /// </summary>
    public decimal Saldo2 { get; set; }

    /// <summary>
    /// Saldo inicia de la caja adicional 3
    /// </summary>
    public decimal Saldo3 { get; set; }

    public virtual PvTurno CoTurnoNavigation { get; set; } = null!;

    public virtual SaCaja? CodCaja2Navigation { get; set; }

    public virtual SaCaja? CodCaja3Navigation { get; set; }

    public virtual SaCaja CodCajaNavigation { get; set; } = null!;

    public virtual ICollection<PvCobroExt> PvCobroExt { get; set; } = new List<PvCobroExt>();

    public virtual ICollection<PvDevolucionClienteExt> PvDevolucionClienteExt { get; set; } = new List<PvDevolucionClienteExt>();

    public virtual ICollection<PvFacturaVentaExt> PvFacturaVentaExt { get; set; } = new List<PvFacturaVentaExt>();

    public virtual ICollection<PvMovimientoCajaExt> PvMovimientoCajaExt { get; set; } = new List<PvMovimientoCajaExt>();
}
