namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncargo
{
    /// <summary>
    /// Código del cargo del trabajador.
    /// </summary>
    public string CoCargo { get; set; } = null!;

    /// <summary>
    /// Descripción del cargo del trabajador.
    /// </summary>
    public string DesCargo { get; set; } = null!;

    /// <summary>
    /// Código de clasificacion del cargo en el seguro social
    /// </summary>
    public string? CoOcupacion { get; set; }

    /// <summary>
    /// Código del departamento asociado al cargo
    /// </summary>
    public string? CoDepart { get; set; }

    /// <summary>
    /// Código del cargo supervisor inmediato
    /// </summary>
    public string? DependeDe { get; set; }

    /// <summary>
    /// Indica si el cargo califica como de dirección o de confianza
    /// </summary>
    public bool DireccConfianza { get; set; }

    /// <summary>
    /// Sueldo sugerido para el cargo
    /// </summary>
    public decimal SueldoSug { get; set; }

    /// <summary>
    /// Cantidad de trabajadores requeridos para el cargo
    /// </summary>
    public int NumTrabSug { get; set; }

    /// <summary>
    /// Funcion general del cargo
    /// </summary>
    public string? FuncGeneral { get; set; }

    /// <summary>
    /// Funciones especificas del cargo
    /// </summary>
    public string? FuncEspecifica { get; set; }

    /// <summary>
    /// Grado de instrucción, habilidades y destrezas exigidas para el cargo.
    /// </summary>
    public string? Requisitos { get; set; }

    /// <summary>
    /// Comentarios del grado de instrucción, habilidades y destrezas exigidas para el cargo.
    /// </summary>
    public string? Comentarios { get; set; }

    /// <summary>
    /// Niveles de riesgo de un cargo RM- Minimo; RB- Bajo; RMD- Medio; RA: Alto; RMX- Maximo
    /// </summary>
    public string Riesgo { get; set; } = null!;

    /// <summary>
    /// Comentario, sobre el riesgo relacionado al cargo
    /// </summary>
    public string? ClasifRiesgo { get; set; }

    /// <summary>
    /// Lesiones a las que esta expuesto el trabajador que ocupe el cargo
    /// </summary>
    public string? Lesiones { get; set; }

    /// <summary>
    /// Comentario de las medidas que se deben  considerar para prevenir los riesgos que posee el cargo
    /// </summary>
    public string? Prevenciones { get; set; }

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

    public string? CoMone { get; set; }

    public virtual Sndepart? CoDepartNavigation { get; set; }

    public virtual SnMoneda? CoMoneNavigation { get; set; }

    public virtual Sncargo? DependeDeNavigation { get; set; }

    public virtual ICollection<Sncargo> InverseDependeDeNavigation { get; set; } = new List<Sncargo>();

    public virtual ICollection<SncargoSueldo> SncargoSueldo { get; set; } = new List<SncargoSueldo>();

    public virtual ICollection<Snemple> Snemple { get; set; } = new List<Snemple>();

    public virtual ICollection<Snreqpers> Snreqpers { get; set; } = new List<Snreqpers>();
}
