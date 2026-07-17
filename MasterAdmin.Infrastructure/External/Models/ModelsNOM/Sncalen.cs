namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncalen
{
    /// <summary>
    /// Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.
    /// </summary>
    public string CoCalen { get; set; } = null!;

    /// <summary>
    /// Descripción del calendario.
    /// </summary>
    public string DesCalen { get; set; } = null!;

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// 0- Laboral, 1-Feriado
    /// </summary>
    public int TipoCalen { get; set; }

    /// <summary>
    /// Indicia si el Calendario es rotativo
    /// </summary>
    public bool Rotativo { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 1
    /// </summary>
    public DateTime? T1InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 1
    /// </summary>
    public DateTime? T1FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 1
    /// </summary>
    public DateTime? T1InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 1
    /// </summary>
    public DateTime? T1FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 2
    /// </summary>
    public DateTime? T2InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 2
    /// </summary>
    public DateTime? T2FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 2
    /// </summary>
    public DateTime? T2InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 2
    /// </summary>
    public DateTime? T2FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 3
    /// </summary>
    public DateTime? T3InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 3
    /// </summary>
    public DateTime? T3FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 3
    /// </summary>
    public DateTime? T3InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 3
    /// </summary>
    public DateTime? T3FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 4
    /// </summary>
    public DateTime? T4InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 4
    /// </summary>
    public DateTime? T4FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 4
    /// </summary>
    public DateTime? T4InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 4
    /// </summary>
    public DateTime? T4FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 5
    /// </summary>
    public DateTime? T5InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 5
    /// </summary>
    public DateTime? T5FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 5
    /// </summary>
    public DateTime? T5InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 5
    /// </summary>
    public DateTime? T5FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 6
    /// </summary>
    public DateTime? T6InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 6
    /// </summary>
    public DateTime? T6FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 6
    /// </summary>
    public DateTime? T6InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 6
    /// </summary>
    public DateTime? T6FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 7
    /// </summary>
    public DateTime? T7InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 7
    /// </summary>
    public DateTime? T7FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 7
    /// </summary>
    public DateTime? T7InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 7
    /// </summary>
    public DateTime? T7FinalB { get; set; }

    /// <summary>
    /// Hora de inicio del bloque A del turno 8
    /// </summary>
    public DateTime? T8InicialA { get; set; }

    /// <summary>
    /// Hora fin del bloque A del turno 8
    /// </summary>
    public DateTime? T8FinalA { get; set; }

    /// <summary>
    /// Hora de inicio del bloque B del turno 8
    /// </summary>
    public DateTime? T8InicialB { get; set; }

    /// <summary>
    /// Hora fin del bloque B del turno 8
    /// </summary>
    public DateTime? T8FinalB { get; set; }

    /// <summary>
    /// Registro para el turno 1 (actualmente no esta en uso)
    /// </summary>
    public string? T1Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 1 (actualmente no esta en uso)
    /// </summary>
    public string? T1Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 2 (actualmente no esta en uso)
    /// </summary>
    public string? T2Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 2 (actualmente no esta en uso)
    /// </summary>
    public string? T2Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 3 (actualmente no esta en uso)
    /// </summary>
    public string? T3Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 3 (actualmente no esta en uso)
    /// </summary>
    public string? T3Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 4 (actualmente no esta en uso)
    /// </summary>
    public string? T4Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 4 (actualmente no esta en uso)
    /// </summary>
    public string? T4Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 5 (actualmente no esta en uso)
    /// </summary>
    public string? T5Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 5 (actualmente no esta en uso)
    /// </summary>
    public string? T5Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 6 (actualmente no esta en uso)
    /// </summary>
    public string? T6Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 6 (actualmente no esta en uso)
    /// </summary>
    public string? T6Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 7 (actualmente no esta en uso)
    /// </summary>
    public string? T7Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 7 (actualmente no esta en uso)
    /// </summary>
    public string? T7Otros2 { get; set; }

    /// <summary>
    /// Registro para el turno 8 (actualmente no esta en uso)
    /// </summary>
    public string? T8Otros1 { get; set; }

    /// <summary>
    /// Registro para el turno 8 (actualmente no esta en uso)
    /// </summary>
    public string? T8Otros2 { get; set; }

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
    /// Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Sncalenfijo? SncalenfijoCoCalenNavigation { get; set; }

    public virtual ICollection<Sncalenfijo> SncalenfijoCoFeriadoNavigation { get; set; } = new List<Sncalenfijo>();

    public virtual Sncalenrota? SncalenrotaCoCalenNavigation { get; set; }

    public virtual ICollection<Sncalenrota> SncalenrotaCoFeriadoNavigation { get; set; } = new List<Sncalenrota>();

    public virtual ICollection<Sncont> Sncont { get; set; } = new List<Sncont>();

    public virtual ICollection<Sndepart> Sndepart { get; set; } = new List<Sndepart>();

    public virtual ICollection<Snferiado> Snferiado { get; set; } = new List<Snferiado>();

    public virtual ICollection<SnrenCa> SnrenCa { get; set; } = new List<SnrenCa>();

    public virtual ICollection<Snvacaci> Snvacaci { get; set; } = new List<Snvacaci>();
}
