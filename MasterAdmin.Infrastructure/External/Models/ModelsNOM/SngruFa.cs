namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SngruFa
{
    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código del grupo familiar. Código que identifica a la persona dentro del grupo familiar del trabajador.
    /// </summary>
    public string CoGruFa { get; set; } = null!;

    /// <summary>
    /// Número de renglón
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Nombre. Nombre de la persona que integra el grupo familiar del trabajador.
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Nacionalidad del empleado. Identifica la nacionalidad del empleado: 1: Venezolano, 2: extranjero
    /// </summary>
    public int Nac { get; set; }

    /// <summary>
    /// Cédula de Identidad de la persona que integra el grupo familiar del trabajador
    /// </summary>
    public string? Ci { get; set; }

    /// <summary>
    /// Fecha de nacimiento de la persona que integra el grupo familiar del trabajador.
    /// </summary>
    public DateTime FechaNac { get; set; }

    /// <summary>
    /// Tipo del grupo familiar. Identifica de que tipo de grupo familiar es la persona ingresada: E: esposa(o), HI: hijo(a), HE: hermana(o), P: padres u O: otro.
    /// </summary>
    public string TipGruFa { get; set; } = null!;

    /// <summary>
    /// Sexo. Sexo de la persona que integra el grupo familiar del trabajador.
    /// </summary>
    public string Sexo { get; set; } = null!;

    /// <summary>
    /// Estatura. Indica la estatura del trabajador
    /// </summary>
    public decimal? Estatura { get; set; }

    /// <summary>
    /// Peso. Peso de la persona que integra el grupo familiar del trabajador
    /// </summary>
    public decimal? Peso { get; set; }

    /// <summary>
    /// Ocupación. Ocupación de la persona que integra el grupo familiar del trabajador
    /// </summary>
    public string? Ocupacion { get; set; }

    /// <summary>
    /// Indica si tiene Guarderia
    /// </summary>
    public bool Guarderia { get; set; }

    /// <summary>
    /// Indica si tiene Seguro Social Obligatorio.
    /// </summary>
    public bool Sso { get; set; }

    /// <summary>
    /// Impuesto.
    /// </summary>
    public bool Impuesto { get; set; }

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
    /// Campo adicional numérico 1.
    /// </summary>
    public decimal? Num1 { get; set; }

    /// <summary>
    /// Campo adicional numérico 2.
    /// </summary>
    public decimal? Num2 { get; set; }

    /// <summary>
    /// Campo adicional numérico 3.
    /// </summary>
    public decimal? Num3 { get; set; }

    /// <summary>
    /// Campo adicional lógico 1.
    /// </summary>
    public bool Log1 { get; set; }

    /// <summary>
    /// Campo adicional lógico 2.
    /// </summary>
    public bool Log2 { get; set; }

    /// <summary>
    /// Campo adicional lógico 3.
    /// </summary>
    public bool Log3 { get; set; }

    /// <summary>
    /// Campo adicional lógico 4.
    /// </summary>
    public bool Log4 { get; set; }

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

    public virtual ICollection<Snpolifam> Snpolifam { get; set; } = new List<Snpolifam>();
}
