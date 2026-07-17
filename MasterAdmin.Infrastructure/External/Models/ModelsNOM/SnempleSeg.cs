namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnempleSeg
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
    /// Electrocardiograma (ELEC), Prueba de agudeza visual (PVIS), Prueba de agudeza auditiva (PAUD), Análisis de laboratorio Perfil 20 (AP20), Análisis de laboratorio Drogas (ADRO), Rx de Tórax (RXTO), Espirometría (ESPI), Audiometría (AUDI), , Rx: Estudio de columna vertebral (RXCO),Inmunización  preventiva para Hepatitis &quot;B&quot; (IHEP), Toxoide  y antigripal (TOXO)
    /// </summary>
    public string Examen { get; set; } = null!;

    /// <summary>
    /// Fecha del examen
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Por Retiro (PRET), Pre Empleo (PEMP), Pre Vacacional (PRVA), Post Vacacional (POVA), Mensual (MENS), Trimestral (TRIM), Semestral (SEME), Anual (ANUA).
    /// </summary>
    public string Tipo { get; set; } = null!;

    /// <summary>
    /// Comentarios del empleado con respecto al examen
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
    /// Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Revisado { get; set; }

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
