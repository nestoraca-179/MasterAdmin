namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snemple
{
    /// <summary>
    /// Código del trabajador.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Nombre del trabajador.
    /// </summary>
    public string Nombres { get; set; } = null!;

    /// <summary>
    /// Apellidos del trabajador.  (no se encuentra actualmente en uso)
    /// </summary>
    public string Apellidos { get; set; } = null!;

    /// <summary>
    /// Cédula de identidad del trabajador.
    /// </summary>
    public string Ci { get; set; } = null!;

    /// <summary>
    /// Pasaporte del trabajador
    /// </summary>
    public string? Pasaporte { get; set; }

    /// <summary>
    /// RIF del trabajador
    /// </summary>
    public string? Rif { get; set; }

    /// <summary>
    /// Número de Libreta Militar del trabajador
    /// </summary>
    public string? LibMilitar { get; set; }

    /// <summary>
    /// Profesion del empleado.
    /// </summary>
    public string Profesion { get; set; } = null!;

    /// <summary>
    /// Nivel Academico del empleado: Superor (0), Técnica (1), Secundaria (2), Primaria (3), Analfabeta (4)
    /// </summary>
    public int NivelAcad { get; set; }

    /// <summary>
    /// Nacionalidad del empleado. Identifica la nacionalidad del empleado: 1: Venezolano, 2: extranjero
    /// </summary>
    public int Nac { get; set; }

    /// <summary>
    /// Sexo del trabajador. Identifica el sexo del trabajador: M : Masculino, F : Femenino.
    /// </summary>
    public string Sexo { get; set; } = null!;

    /// <summary>
    /// Estado civil del trabajador. Identifica el estado civil del trabajador: C: casado, D: divorciado, S: soltero, V: viudo u O: otro.
    /// </summary>
    public string EdoCiv { get; set; } = null!;

    /// <summary>
    /// Correo Electronico del trabajador
    /// </summary>
    public string? CorreoE { get; set; }

    /// <summary>
    /// Status del Trabajador. Identificador del status del trabajador: A: activo, I: inactivo, L: liquidado, O: otro , PL: por liquidar o EL: Parcialmente liquidado.
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Fecha de nacimiento del trabajador.
    /// </summary>
    public DateTime FechaNac { get; set; }

    /// <summary>
    /// Lugar de Nacimiento  del trabajador
    /// </summary>
    public string? LugarNac { get; set; }

    /// <summary>
    /// Fecha de ingreso del trabajador.
    /// </summary>
    public DateTime FechaIng { get; set; }

    /// <summary>
    /// Fecha de egreso del trabajador.
    /// </summary>
    public DateTime? FechaEgr { get; set; }

    /// <summary>
    /// Tipo de egreso del trabajador. Identifica el tipo de egreso del trabajador: DJ: despido justificado, DI: despido injustificado, R: renuncia, O1: otro 1, O2: otro 2 u O3: otro 3.
    /// </summary>
    public string? TipEgr { get; set; }

    /// <summary>
    /// Motivo de egreso del trabajador.
    /// </summary>
    public string? Motivo { get; set; }

    /// <summary>
    /// Teléfono del trabajador.
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// Dirección del trabajador.
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Código del departamento. Este campo se relaciona a la tabla SNDEPART  a través del campo CO_DEPART de la tabla.
    /// </summary>
    public string CoDepart { get; set; } = null!;

    /// <summary>
    /// Código de la ubicación de la empresa donde labora el trabajador
    /// </summary>
    public string? CoUbicacion { get; set; }

    /// <summary>
    /// Código del banco.
    /// </summary>
    public string? CoBan { get; set; }

    /// <summary>
    /// Código del cargo del trabajador. Este campo se relaciona a la tabla SNCARGO  a través del campo CO_CARGO de la tabla.
    /// </summary>
    public string CoCargo { get; set; } = null!;

    /// <summary>
    /// Foto del trabajador. Pueden ser archivos de tipo: BMP, JPG y GIF
    /// </summary>
    public byte[]? Foto { get; set; }

    /// <summary>
    /// No se encuentra actualmente en uso.
    /// </summary>
    public string? DesFoto { get; set; }

    /// <summary>
    /// Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.
    /// </summary>
    public string? CtaBanc { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código del beneficiario. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de la caja. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de la forma de pago. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Código de la sucursal. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodSuc { get; set; }

    /// <summary>
    /// Avisar en caso de emergencia. Nombre de la persona contacto en caso de emergencia
    /// </summary>
    public string? AvisarA { get; set; }

    /// <summary>
    /// Teléfono de contacto. Teléfono de contacto en caso de emergecia
    /// </summary>
    public string? TelfContact { get; set; }

    /// <summary>
    /// Dirección de contacto. Dirección de la persona contacto en caso de emergencia
    /// </summary>
    public string? DirContact { get; set; }

    /// <summary>
    /// codigo del candidato en caso de que se haya exportado desde la pantalla candidato
    /// </summary>
    public string? CodCandi { get; set; }

    /// <summary>
    /// Carnet. Número de carnet del trabajador
    /// </summary>
    public string? Carnet { get; set; }

    /// <summary>
    /// Supervisor. Código del trabajador supervisor
    /// </summary>
    public string? Supervisor { get; set; }

    /// <summary>
    /// Sindicalizado. Indica si el trabajador está sindicalizado
    /// </summary>
    public bool Sindicalizado { get; set; }

    /// <summary>
    /// Uniformes. Indica si el trabajador utilza uniforme
    /// </summary>
    public bool Uniformes { get; set; }

    /// <summary>
    /// Vehículo. Indica si el trabajador posee vehículo
    /// </summary>
    public bool Vehiculo { get; set; }

    /// <summary>
    /// Talla de zapatos. Indica la talla de zapatos del trabajador
    /// </summary>
    public string? TallaZap { get; set; }

    /// <summary>
    /// Talla de pantalón. Indica la talla de pantalón del trabajador
    /// </summary>
    public string? TallaPant { get; set; }

    /// <summary>
    /// Talla de camisa. Indica la talla de camisa del trabajador
    /// </summary>
    public string? TallaCamisa { get; set; }

    /// <summary>
    /// Talla de Casco. Indica la talla del Casco del trabajador
    /// </summary>
    public string? TallaCasco { get; set; }

    /// <summary>
    /// Talla otro 1. Se utiliza como auxiliar para guardar una talla
    /// </summary>
    public string? TallaOtro1 { get; set; }

    /// <summary>
    /// Talla otro 2. Se utiliza como auxiliar para guardar una talla
    /// </summary>
    public string? TallaOtro2 { get; set; }

    /// <summary>
    /// Licencia. Indica el número de la licencia del trabajador
    /// </summary>
    public string? Licencia { get; set; }

    /// <summary>
    /// Grado de licencia. Indica el grado de la licencia del trabajador
    /// </summary>
    public int? GradoLic { get; set; }

    /// <summary>
    /// Código del banco.
    /// </summary>
    public string? CoBan1 { get; set; }

    /// <summary>
    /// Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.
    /// </summary>
    public string? CtaBanc1 { get; set; }

    /// <summary>
    /// Fecha de Ingreso de la cuenta 1 (Nomina)
    /// </summary>
    public DateTime? CtaFecing1 { get; set; }

    /// <summary>
    /// Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador
    /// </summary>
    public string? TipoCta1 { get; set; }

    /// <summary>
    /// Código del banco.
    /// </summary>
    public string? CoBan2 { get; set; }

    /// <summary>
    /// Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.
    /// </summary>
    public string? CtaBanc2 { get; set; }

    /// <summary>
    /// Fecha de Ingreso de la cuenta 2 (Apartado de Vivienda)
    /// </summary>
    public DateTime? CtaFecing2 { get; set; }

    /// <summary>
    /// Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador
    /// </summary>
    public string? TipoCta2 { get; set; }

    /// <summary>
    /// Código del banco.
    /// </summary>
    public string? CoBan3 { get; set; }

    /// <summary>
    /// Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.
    /// </summary>
    public string? CtaBanc3 { get; set; }

    /// <summary>
    /// Fecha de Ingreso de la cuenta 3 (Fideicomiso)
    /// </summary>
    public DateTime? CtaFecing3 { get; set; }

    /// <summary>
    /// Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador
    /// </summary>
    public string? TipoCta3 { get; set; }

    /// <summary>
    /// Código del banco.
    /// </summary>
    public string? CoBan4 { get; set; }

    /// <summary>
    /// Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.
    /// </summary>
    public string? CtaBanc4 { get; set; }

    /// <summary>
    /// Fecha de Ingreso de la cuenta 4 (Bono Alimentación)
    /// </summary>
    public DateTime? CtaFecing4 { get; set; }

    /// <summary>
    /// Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador
    /// </summary>
    public string? CodEmpresa { get; set; }

    /// <summary>
    /// Define si el trabajador goza de fuero sindical
    /// </summary>
    public bool FueroSindic { get; set; }

    /// <summary>
    /// Peso. Indica el peso del trabajador
    /// </summary>
    public decimal Peso { get; set; }

    /// <summary>
    /// Estatura. Indica la estatura del trabajador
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
    /// Clasificación. Indica la clasificación de discapacidad del trabajador
    /// </summary>
    public string? Clasificacion { get; set; }

    /// <summary>
    /// Tratamiento. Indica si el trabajador se somete a algún tipo de tratamiento
    /// </summary>
    public string? Tratamiento { get; set; }

    /// <summary>
    /// Fecha de Expedición. Inidica la fecha de expedición del carnet de discapacidad
    /// </summary>
    public DateTime? FechaExp { get; set; }

    /// <summary>
    /// Fecha de vencimiento. Indica la fecha de vencimiento del carnet de discapacidad
    /// </summary>
    public DateTime? FechaVenc { get; set; }

    /// <summary>
    /// Tipo de discapacidad. Indica el tipo de discapacidad del trabajador
    /// </summary>
    public string? TipoDiscapac { get; set; }

    /// <summary>
    /// Observaciones. Indica alguna observación adicional del trabajador
    /// </summary>
    public string? Observaciones { get; set; }

    /// <summary>
    /// Código del asegurado. Indica el código del trabajador asegurado por el Seguro Social
    /// </summary>
    public string? CoAsegurado { get; set; }

    /// <summary>
    /// Condición. Indica la condición del trabajador
    /// </summary>
    public string? Condicion { get; set; }

    /// <summary>
    /// Representante de seguridad industrial. Indica el nombre del representante de seguridad industrial
    /// </summary>
    public bool RepSegindust { get; set; }

    /// <summary>
    /// Código del representante de seguridad industrial. Indica el código del representante de seguridad industrial
    /// </summary>
    public string? CoRepsegind { get; set; }

    /// <summary>
    /// Tipo MINTRA. Indica el tip de trabajador ante el MINTRA
    /// </summary>
    public int TipoMintra { get; set; }

    /// <summary>
    /// Ocupación. Indica la ocupación del trabajador: Propietario o Socio (PROP), Trabajadores (TRAB), Gerente o Director (GERE), Empleado (EMPL), Obrero (OBRE), Aprendices (APRE), Trabajadores que laboran menos de la jornada laboral, Adolescente (ADOL), Extranjero (EXTR), Discapacitado (DISC)
    /// </summary>
    public string? Ocupacion { get; set; }

    /// <summary>
    /// Certificado de aptitud. Indica el certificado de aptitud del trabajador
    /// </summary>
    public string? CertAptitud { get; set; }

    /// <summary>
    /// Permiso al menor. Indica el número de permiso al menor para el trabajador
    /// </summary>
    public string? PermMenor { get; set; }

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
    /// Ubicación. Ubicación de residencia del trabajador
    /// </summary>
    public string? Ubicacion { get; set; }

    /// <summary>
    /// tipo de contrato del trabajador Tiempo Determinado (TD), Tiempo Indeterminado (TI) o Obra Determinada (OD)
    /// </summary>
    public string TipoCont { get; set; } = null!;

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

    public string? CorreoE2 { get; set; }

    public bool Cargosueldo { get; set; }

    public string? CoMone { get; set; }

    public virtual Snbanco? CoBan1Navigation { get; set; }

    public virtual Snbanco? CoBan2Navigation { get; set; }

    public virtual Snbanco? CoBan3Navigation { get; set; }

    public virtual Snbanco? CoBan4Navigation { get; set; }

    public virtual Snbanco? CoBanNavigation { get; set; }

    public virtual Sncargo CoCargoNavigation { get; set; } = null!;

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual Sndepart CoDepartNavigation { get; set; } = null!;

    public virtual SnMoneda? CoMoneNavigation { get; set; }

    public virtual Snubicacion? CoUbicacionNavigation { get; set; }

    public virtual ICollection<Snemple> InverseSupervisorNavigation { get; set; } = new List<Snemple>();

    public virtual ICollection<Snbensocial> Snbensocial { get; set; } = new List<Snbensocial>();

    public virtual ICollection<Sndocumentodigital> Sndocumentodigital { get; set; } = new List<Sndocumentodigital>();

    public virtual ICollection<SnemCo> SnemCo { get; set; } = new List<SnemCo>();

    public virtual ICollection<SnemGr> SnemGr { get; set; } = new List<SnemGr>();

    public virtual ICollection<SnemVa> SnemVa { get; set; } = new List<SnemVa>();

    public virtual ICollection<SnempleCur> SnempleCur { get; set; } = new List<SnempleCur>();

    public virtual SnempleCv? SnempleCv { get; set; }

    public virtual SnempleDatlab? SnempleDatlab { get; set; }

    public virtual ICollection<SnempleDot> SnempleDot { get; set; } = new List<SnempleDot>();

    public virtual ICollection<SnempleEval> SnempleEval { get; set; } = new List<SnempleEval>();

    public virtual ICollection<SnempleExpa> SnempleExpa { get; set; } = new List<SnempleExpa>();

    public virtual ICollection<SnempleExpl> SnempleExpl { get; set; } = new List<SnempleExpl>();

    public virtual ICollection<SnempleNovedad> SnempleNovedad { get; set; } = new List<SnempleNovedad>();

    public virtual ICollection<SnempleSeg> SnempleSeg { get; set; } = new List<SnempleSeg>();

    public virtual ICollection<Snentrevista> Snentrevista { get; set; } = new List<Snentrevista>();

    public virtual ICollection<SnficEm> SnficEm { get; set; } = new List<SnficEm>();

    public virtual ICollection<Sngenbensocial> Sngenbensocial { get; set; } = new List<Sngenbensocial>();

    public virtual ICollection<Sngennomi> SngennomiCodEmpDNavigation { get; set; } = new List<Sngennomi>();

    public virtual ICollection<Sngennomi> SngennomiCodEmpHNavigation { get; set; } = new List<Sngennomi>();

    public virtual ICollection<SngruFa> SngruFa { get; set; } = new List<SngruFa>();

    public virtual ICollection<Snhistor> Snhistor { get; set; } = new List<Snhistor>();

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();

    public virtual ICollection<SnnovedadDia> SnnovedadDiaAutorizadoPorNavigation { get; set; } = new List<SnnovedadDia>();

    public virtual ICollection<SnnovedadDia> SnnovedadDiaCodEmpNavigation { get; set; } = new List<SnnovedadDia>();

    public virtual ICollection<SnnovedadHora> SnnovedadHoraAutorizadoPorNavigation { get; set; } = new List<SnnovedadHora>();

    public virtual ICollection<SnnovedadHora> SnnovedadHoraCodEmpNavigation { get; set; } = new List<SnnovedadHora>();

    public virtual ICollection<Snpolitrab> Snpolitrab { get; set; } = new List<Snpolitrab>();

    public virtual ICollection<Snpresdet> Snpresdet { get; set; } = new List<Snpresdet>();

    public virtual ICollection<Snpresta> Snpresta { get; set; } = new List<Snpresta>();

    public virtual ICollection<Snrecibo> Snrecibo { get; set; } = new List<Snrecibo>();

    public virtual ICollection<SnrenGenbensocial> SnrenGenbensocial { get; set; } = new List<SnrenGenbensocial>();

    public virtual ICollection<Snreqpers> Snreqpers { get; set; } = new List<Snreqpers>();

    public virtual ICollection<SnreqpersAsp> SnreqpersAspCoRespNavigation { get; set; } = new List<SnreqpersAsp>();

    public virtual ICollection<SnreqpersAsp> SnreqpersAspCodEmpNavigation { get; set; } = new List<SnreqpersAsp>();

    public virtual ICollection<Snvacaci> SnvacaciAutorizadoPorNavigation { get; set; } = new List<Snvacaci>();

    public virtual ICollection<Snvacaci> SnvacaciCodEmpNavigation { get; set; } = new List<Snvacaci>();

    public virtual Snemple? SupervisorNavigation { get; set; }
}
