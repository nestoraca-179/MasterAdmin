namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnnovedadHora
{
    /// <summary>
    /// Código que identifica el Reposo o Permiso.
    /// </summary>
    public int CoNovedadHora { get; set; }

    /// <summary>
    /// Descripción que identifica el Reposo o Permiso.
    /// </summary>
    public string? DesNovedadHora { get; set; }

    /// <summary>
    /// Fecha de regisgro del Reposo o Permiso.
    /// </summary>
    public DateTime FechaRegistro { get; set; }

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código del trabajador que autorizó las Vacaciones.
    /// </summary>
    public string? AutorizadoPor { get; set; }

    /// <summary>
    /// Código del tipo de ausencia del trabajador.
    /// </summary>
    public string CoTipoaus { get; set; } = null!;

    /// <summary>
    /// 0-Extra diurna. 1-Extra nocturna. 2-Otros1.3-Otros2. 4-No trabajada diurna. 5-No trabajada nocturna. 6-Otros3. 7-Otros4
    /// </summary>
    public int Causa { get; set; }

    /// <summary>
    /// Fecha de inicio del Reposo o Permiso.
    /// </summary>
    public DateTime Desde { get; set; }

    /// <summary>
    /// Fecha fin del Reposo o Permiso.
    /// </summary>
    public DateTime Hasta { get; set; }

    /// <summary>
    /// Horas de Vacación.
    /// </summary>
    public decimal Horas { get; set; }

    /// <summary>
    /// Comentario con respecto al reposo o permiso.
    /// </summary>
    public string? Comentario { get; set; }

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
    /// Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.6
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

    public virtual Snemple? AutorizadoPorNavigation { get; set; }

    public virtual Sntipoaus CoTipoausNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();
}
