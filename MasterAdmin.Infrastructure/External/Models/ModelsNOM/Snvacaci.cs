namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snvacaci
{
    /// <summary>
    /// Número de la vacación, reposo o permiso.
    /// </summary>
    public int CoVacaci { get; set; }

    /// <summary>
    /// Fecha de registro de la vacación, reposo o permiso.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.
    /// </summary>
    public string? CodEmp { get; set; }

    /// <summary>
    /// Indica si la vacacion es colectiva
    /// </summary>
    public bool Colectiva { get; set; }

    /// <summary>
    /// Código del trabajador que autorizó las Vacaciones.
    /// </summary>
    public string? AutorizadoPor { get; set; }

    /// <summary>
    /// Fecha de inicio de la vacación, reposo o permiso a registrar.
    /// </summary>
    public DateTime Desde { get; set; }

    /// <summary>
    /// Cantidad de días de la vacación,  reposo o permiso.
    /// </summary>
    public int Dias { get; set; }

    /// <summary>
    /// Fecha final de la vacación, reposo o permiso a registrar.
    /// </summary>
    public DateTime Hasta { get; set; }

    /// <summary>
    /// Motivo de la vacación, reposo o permiso.
    /// </summary>
    public string? Motivo { get; set; }

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.
    /// </summary>
    public string? CoCont { get; set; }

    /// <summary>
    /// Código del departamento (rango inicial)
    /// </summary>
    public string? CoDepartDesde { get; set; }

    /// <summary>
    /// Código del departamento (rango final)
    /// </summary>
    public string? CoDepartHasta { get; set; }

    /// <summary>
    /// Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.
    /// </summary>
    public string? CoCalen { get; set; }

    /// <summary>
    /// True: cuando el criterio de los días calculados es en base a dias laborables / False: cuando el criterio de los días calculados es en base a días contínuos
    /// </summary>
    public bool DiaLaborable { get; set; }

    /// <summary>
    ///  Lista de trabajadores a los cuales se les definen las Vacaciones colectivas.
    /// </summary>
    public string? Trabajadores { get; set; }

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

    public virtual Snemple? AutorizadoPorNavigation { get; set; }

    public virtual Sncalen? CoCalenNavigation { get; set; }

    public virtual Sncont? CoContNavigation { get; set; }

    public virtual Snemple? CodEmpNavigation { get; set; }

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();
}
