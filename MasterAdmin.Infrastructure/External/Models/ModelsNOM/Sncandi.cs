namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncandi
{
    /// <summary>
    /// Código del Candidato
    /// </summary>
    public string CoCandi { get; set; } = null!;

    /// <summary>
    /// Nombre del candidato
    /// </summary>
    public string Nombres { get; set; } = null!;

    /// <summary>
    /// Apellido del candidato
    /// </summary>
    public string Apellidos { get; set; } = null!;

    /// <summary>
    /// Nacionalidad del candidato. Venezolano (1), Extranjero (2)
    /// </summary>
    public int Nac { get; set; }

    /// <summary>
    /// Cedula de Identidad del candidato
    /// </summary>
    public string Ci { get; set; } = null!;

    /// <summary>
    /// Fecha de Nacimiento del candidato
    /// </summary>
    public DateTime FechaNac { get; set; }

    /// <summary>
    /// Lugar de Nacimiento del candidato
    /// </summary>
    public string? LugarNac { get; set; }

    /// <summary>
    /// Sexo del candidato. Masculino (&quot;M&quot;), Femenino (&quot;F&quot;).
    /// </summary>
    public string Sexo { get; set; } = null!;

    /// <summary>
    /// Estado civil del trabajador. Casado (&quot;C&quot;), Divorciado (&quot;D&quot;), Soltero (&quot;S&quot;), Viudo (&quot;V&quot;) u Otro (&quot;O&quot;).
    /// </summary>
    public string EdoCiv { get; set; } = null!;

    /// <summary>
    /// Profesion del candidato
    /// </summary>
    public string Profesion { get; set; } = null!;

    /// <summary>
    /// Nivel Academico. Analfabeta (1), Primaria (2), Secundaria (3), Tecnica (4) ó Superior (5)
    /// </summary>
    public int NivelAcad { get; set; }

    /// <summary>
    /// Estado. Estado de residencia del trabajador
    /// </summary>
    public string? Estado { get; set; }

    /// <summary>
    /// Municipio. Municipio de residencia del trabajador
    /// </summary>
    public string? Municipio { get; set; }

    /// <summary>
    /// Parroquia. Parroquia de residencia del trabajador
    /// </summary>
    public string? Parroquia { get; set; }

    /// <summary>
    /// Direccion. Direccion del candidato
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Telefono. Telefono del candidato
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// Correo Electronico del candidato
    /// </summary>
    public string? CorreoE { get; set; }

    /// <summary>
    /// Peso. Peso del candidato
    /// </summary>
    public decimal Peso { get; set; }

    /// <summary>
    /// Estatura. Estatura del candidato
    /// </summary>
    public decimal Estatura { get; set; }

    /// <summary>
    /// Zurdo. Indica si el trabajador es zurdo
    /// </summary>
    public bool Zurdo { get; set; }

    /// <summary>
    /// Grupo sanguíneo. Indica el grupo sanguíneo del trabajador
    /// </summary>
    public string GrupoSang { get; set; } = null!;

    /// <summary>
    /// Alergico a. Indica si el trabajador padece de alergias
    /// </summary>
    public string? AlergicoA { get; set; }

    /// <summary>
    /// Enfermedades. Indica las enfermedades que padece el trabajador
    /// </summary>
    public string? Enfermedades { get; set; }

    /// <summary>
    /// Discapacitado. Indica si el trabajador sufre de discapacidad
    /// </summary>
    public bool Discapacitado { get; set; }

    /// <summary>
    /// Código de certificación. Código del certificado del trabajador
    /// </summary>
    public string? CoCert { get; set; }

    /// <summary>
    /// Estado del Candidato: Activo (1), Inactivo (2)
    /// </summary>
    public int? Estatus { get; set; }

    /// <summary>
    /// Clasificación de Discapacidad: Visual (VISU), Intelectual (INTE), Auditiva (AUDI), Multiple (MULT), Físico-Motora (FIMO).
    /// </summary>
    public string? Clasificacion { get; set; }

    /// <summary>
    /// Tratamiento. Indica si el trabajador se somete a algún tipo de tratamiento
    /// </summary>
    public string? Tratamiento { get; set; }

    /// <summary>
    /// Fecha de Ingreso del Candidato
    /// </summary>
    public DateTime FechaIng { get; set; }

    /// <summary>
    /// Fecha de expedición del certificado del candidato
    /// </summary>
    public DateTime? FechaExp { get; set; }

    /// <summary>
    /// Fecha de vencimiento del certificado del candidato
    /// </summary>
    public DateTime? FechaVenc { get; set; }

    /// <summary>
    /// Tipo de Discapacidad: Adquirida (ADQU), Congénita (CONG), Hereditaria (HERE)
    /// </summary>
    public string? TipoDiscapac { get; set; }

    /// <summary>
    /// Observaciones generales del candidato
    /// </summary>
    public string? Observaciones { get; set; }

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

    /// <summary>
    /// Apellidos y Nombres del candidato
    /// </summary>
    public string? NombreCompleto { get; set; }

    public virtual SncandiCv? SncandiCv { get; set; }

    public virtual ICollection<SncandiPos> SncandiPos { get; set; } = new List<SncandiPos>();

    public virtual ICollection<SnempleExpa> SnempleExpa { get; set; } = new List<SnempleExpa>();

    public virtual ICollection<SnempleExpl> SnempleExpl { get; set; } = new List<SnempleExpl>();

    public virtual ICollection<SnreqpersAsp> SnreqpersAsp { get; set; } = new List<SnreqpersAsp>();
}
