namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snconcep
{
    /// <summary>
    /// Código del concepto.
    /// </summary>
    public string CoConce { get; set; } = null!;

    /// <summary>
    /// Descripción del concepto.
    /// </summary>
    public string DesConce { get; set; } = null!;

    /// <summary>
    /// Descripción de lo que hace el concepto
    /// </summary>
    public string? Funcion { get; set; }

    /// <summary>
    /// Tipo de Concepto. Identifica si el concepto es de tipo: 1: asignación, 2: deducción, 3: retención o 4: otro.
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// No enviar a contabilidad. Identificador que el concepto cuando se este integrando a contabilidad no sea tomado en cuenta.
    /// </summary>
    public bool Noenviar { get; set; }

    /// <summary>
    /// Ejecutar Concepto. Indica en que momento debe ser ejecutado el concepto, si al generar la nómina:1 normal, 2 cierre,3  reapertura
    /// </summary>
    public int Ejecutar { get; set; }

    /// <summary>
    /// Aplicar cuando. Fórmula del &quot;aplicar cuando&quot; del concepto.
    /// </summary>
    public string? Aplica { get; set; }

    /// <summary>
    /// Expresión. Fórmula del valor del concepto
    /// </summary>
    public string? Expresion { get; set; }

    /// <summary>
    /// Auxiliar. Fórmula del valor auxiliar del concepto.
    /// </summary>
    public string? Auxiliar { get; set; }

    /// <summary>
    /// Comentario. Fórmula del valor del comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Inhabilitado. Identificador de que el concepto se encuentra inhabilitado, si se encuentra marcado como verdadero no será tomado en cuenta en la generación, cierre o reapertura de la nómina.
    /// </summary>
    public bool Inhabilitado { get; set; }

    /// <summary>
    /// Préstamo. Identificador que el concepto es usado para préstamos.
    /// </summary>
    public bool Otros5 { get; set; }

    /// <summary>
    /// Vacación. Identificador que el concepto es usado para vacaciones.
    /// </summary>
    public bool Vacacion { get; set; }

    /// <summary>
    /// Prestaciones. Identificador que el concepto es usado para prestaciones.
    /// </summary>
    public bool Prestaciones { get; set; }

    /// <summary>
    /// Acumulado. Identificador que el concepto es usado para acumulados.
    /// </summary>
    public bool Acumula { get; set; }

    /// <summary>
    /// Utilidad. Identificador que el concepto es usado para utilidades.
    /// </summary>
    public bool Utilidad { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros1 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros2 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros3 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros4 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros6 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros7 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros8 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros9 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros10 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros11 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros12 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros13 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros14 { get; set; }

    /// <summary>
    /// Para utilizar en casos especiales
    /// </summary>
    public bool Otros15 { get; set; }

    /// <summary>
    /// Salario segun articulo 133.
    /// </summary>
    public bool SalarioArt { get; set; }

    /// <summary>
    /// Concepto relacionado con prestamo
    /// </summary>
    public bool RePrestamo { get; set; }

    /// <summary>
    /// Concepto relacionado con resposos o permisos
    /// </summary>
    public bool ReNovedaddia { get; set; }

    /// <summary>
    /// Concepto relacionado con resposos o permisos
    /// </summary>
    public bool ReNovedadhora { get; set; }

    /// <summary>
    /// Concepto relacionado con Vacaciones
    /// </summary>
    public bool ReVacacion { get; set; }

    /// <summary>
    /// Concepto relacionado con prestamos detallados
    /// </summary>
    public bool ReControlprestamo { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Codigo del Tipo de Constante
    /// </summary>
    public string CoTipo { get; set; } = null!;

    /// <summary>
    /// Encabezado de la clase generada del concepto
    /// </summary>
    public string? Encabezado { get; set; }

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

    public virtual Sntipo CoTipoNavigation { get; set; } = null!;

    public virtual ICollection<SnasiCo> SnasiCo { get; set; } = new List<SnasiCo>();

    public virtual ICollection<SnemCo> SnemCo { get; set; } = new List<SnemCo>();

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();

    public virtual ICollection<Sngrupo> CoGru { get; set; } = new List<Sngrupo>();
}
