namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SncontrPol
{
    /// <summary>
    /// Número del control de póliza
    /// </summary>
    public int NumContrpol { get; set; }

    /// <summary>
    /// Descripción del control de la póliza
    /// </summary>
    public string DesPoliza { get; set; } = null!;

    /// <summary>
    /// Fecha de registro del control de la póliza
    /// </summary>
    public DateTime? FecRegistro { get; set; }

    /// <summary>
    /// Código de la Empresa de Servicios
    /// </summary>
    public string CoEmpserv { get; set; } = null!;

    /// <summary>
    /// Tipo de Póliza
    /// </summary>
    public string? TipoPoliza { get; set; }

    /// <summary>
    /// Indica si esta Inactivo o no
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Porcentraje del Trabajador a cancelar
    /// </summary>
    public int? PorcentTrab { get; set; }

    /// <summary>
    /// Porcentraje del Patrono a cancelar
    /// </summary>
    public int? PorcentPatr { get; set; }

    /// <summary>
    /// Código del campo (para la deduccion de la poliza del trabajador)
    /// </summary>
    public string? CoCampotrab { get; set; }

    /// <summary>
    /// Código del campo (para la deduccion de la poliza del Familiar)
    /// </summary>
    public string? CoCampofam { get; set; }

    /// <summary>
    /// Comentarios
    /// </summary>
    public string? Comentarios { get; set; }

    /// <summary>
    /// Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la última modificación del registro.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia.
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Snvaria? CoCampofamNavigation { get; set; }

    public virtual Snvaria? CoCampotrabNavigation { get; set; }

    public virtual Snempserv CoEmpservNavigation { get; set; } = null!;

    public virtual ICollection<Snpolifam> Snpolifam { get; set; } = new List<Snpolifam>();

    public virtual ICollection<Snpolitrab> Snpolitrab { get; set; } = new List<Snpolitrab>();

    public virtual ICollection<SnrenContrpol> SnrenContrpol { get; set; } = new List<SnrenContrpol>();
}
