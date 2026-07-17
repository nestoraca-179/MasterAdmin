namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnempleEval
{
    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Número de renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Fecha de la evaluación
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Objetivos de la evaluación
    /// </summary>
    public string? Objetivos { get; set; }

    /// <summary>
    /// Fortalezas del empleado durante la fase de evaluación
    /// </summary>
    public string? Fortalezas { get; set; }

    /// <summary>
    /// Debilidades del empleado durante la fase de evaluación
    /// </summary>
    public string? Debilidades { get; set; }

    /// <summary>
    /// Debilidades del empleado durante la fase de evaluación
    /// </summary>
    public string Observaciones { get; set; } = null!;

    /// <summary>
    /// Comentarios de la evaluación
    /// </summary>
    public string? Comentarios { get; set; }

    /// <summary>
    /// Codigo del Cargo
    /// </summary>
    public string? CoCargo { get; set; }

    /// <summary>
    /// Porcentaje de aumento
    /// </summary>
    public decimal? PorcentAum { get; set; }

    /// <summary>
    /// Guarda el Tipo Estado: (1) Fijo; (2) Temporal
    /// </summary>
    public string? Estatus { get; set; }

    /// <summary>
    /// Sueldo final del empleado
    /// </summary>
    public decimal? SueldoFin { get; set; }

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

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
