namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnempleExpl
{
    /// <summary>
    /// Código de la experiencia laboral del empleado
    /// </summary>
    public string CodEmpExpl { get; set; } = null!;

    /// <summary>
    /// Número de renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Identificador de la Tabla: Si el valor es 1 hace referencia el registro al Empleado de lo contrario cuando es 2 hace referencia a  Candidato
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Código del trabajador.
    /// </summary>
    public string? CodEmp { get; set; }

    /// <summary>
    /// Código del Candidato
    /// </summary>
    public string? CoCandi { get; set; }

    /// <summary>
    /// Nombre de la Empresa
    /// </summary>
    public string Empresa { get; set; } = null!;

    /// <summary>
    /// Dirección de la Empresa
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Teléfonos de la Empresa
    /// </summary>
    public string? Telefonos { get; set; }

    /// <summary>
    /// No (0), Si (1)
    /// </summary>
    public string EmpleoAct { get; set; } = null!;

    /// <summary>
    /// Cargo del trabajador
    /// </summary>
    public string Cargo { get; set; } = null!;

    /// <summary>
    /// Funciones del trabajador
    /// </summary>
    public string? Funciones { get; set; }

    /// <summary>
    /// Fecha de ingreso del empleado en la empresa
    /// </summary>
    public DateTime FechaIng { get; set; }

    /// <summary>
    /// Fecha de egreso del empleado en la empresa
    /// </summary>
    public DateTime? FechaEg { get; set; }

    /// <summary>
    /// Motivo de egreso del trabajador
    /// </summary>
    public string? MotivoEg { get; set; }

    /// <summary>
    /// Salario del trabajador
    /// </summary>
    public decimal? Salario { get; set; }

    /// <summary>
    /// Supervisor del trabajador
    /// </summary>
    public string? Supervisor { get; set; }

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

    public virtual Sncandi? CoCandiNavigation { get; set; }

    public virtual Snemple? CodEmpNavigation { get; set; }
}
