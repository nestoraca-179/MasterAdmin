namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvTurno
{
    /// <summary>
    /// Código del turno
    /// </summary>
    public string CoTurno { get; set; } = null!;

    /// <summary>
    /// Descripción del turno
    /// </summary>
    public string DesTurno { get; set; } = null!;

    /// <summary>
    /// Hora de inicio
    /// </summary>
    public int HoraIni { get; set; }

    /// <summary>
    /// Minuto de inicio
    /// </summary>
    public int MinuIni { get; set; }

    /// <summary>
    /// AM/PM inicio
    /// </summary>
    public string AmpmIni { get; set; } = null!;

    /// <summary>
    /// Hora de finalización
    /// </summary>
    public int HoraFin { get; set; }

    /// <summary>
    /// Minuto de finalización
    /// </summary>
    public int MinuFin { get; set; }

    /// <summary>
    /// AM/PM finalización
    /// </summary>
    public string AmpmFin { get; set; } = null!;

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

    public virtual ICollection<PvTurnoExe> PvTurnoExe { get; set; } = new List<PvTurnoExe>();
}
