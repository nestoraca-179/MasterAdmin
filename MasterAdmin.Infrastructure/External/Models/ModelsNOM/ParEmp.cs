namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class ParEmp
{
    /// <summary>
    /// Código de la empresa
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public int? TabNum { get; set; }

    /// <summary>
    /// Camino de la empresa, Integracion Contabilidad
    /// </summary>
    public string? EmpImp { get; set; }

    /// <summary>
    /// Camino de la empresa, Integracion Administrativo
    /// </summary>
    public string? EmpAdm { get; set; }

    /// <summary>
    /// Datos de la empresa en SQL Server
    /// </summary>
    public bool? EmpSql { get; set; }

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public int? VacRepPer { get; set; }

    /// <summary>
    /// Logo
    /// </summary>
    public byte[]? Logo { get; set; }

    /// <summary>
    /// Correlativo Prestamo
    /// </summary>
    public int? Prestamo { get; set; }

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public DateTime FechaRes { get; set; }

    /// <summary>
    /// XML en donde se configura la distribucion de los controles en la pantalla del curriculum vitae del trabajador dinamicamente.
    /// </summary>
    public string? XmlCv { get; set; }

    /// <summary>
    /// XML en donde se configura la distribucion de los controles en la pantalla de condiciones del contrato dinamicamente
    /// </summary>
    public string? XmlCond { get; set; }

    /// <summary>
    /// XML en donde se configura la distribucion de los controles en la pantalla de Evaluaciones de pre-empleo dinamicamente
    /// </summary>
    public string? XmlEval { get; set; }

    /// <summary>
    /// XML para ser usado en futuras versiones (actualmente no esta en uso)
    /// </summary>
    public string? Xml1 { get; set; }

    /// <summary>
    /// XML para ser usado en futuras versiones (actualmente no esta en uso)
    /// </summary>
    public string? Xml2 { get; set; }

    /// <summary>
    /// XML para ser usado en futuras versiones (actualmente no esta en uso)
    /// </summary>
    public string? Xml3 { get; set; }

    /// <summary>
    /// XML para ser usado en futuras versiones (actualmente no esta en uso)
    /// </summary>
    public string? Xml4 { get; set; }

    /// <summary>
    /// XML para ser usado en futuras versiones (actualmente no esta en uso)
    /// </summary>
    public string? Xml5 { get; set; }

    /// <summary>
    /// Campos Adicionales.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campos Adicionales.
    /// </summary>
    public string? Format1 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campos Adicionales......
    /// </summary>
    public string? Format2 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Format3 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Format4 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campos Adicionales
    /// </summary>
    public string? Format5 { get; set; }

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public string? Delimita { get; set; }

    /// <summary>
    /// Manejo de Vacaciones tornando en cuentas Días Laborales
    /// </summary>
    public bool TipVac { get; set; }

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public string? CoVar { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para empleados
    /// </summary>
    public string? ContEmp { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Obreros
    /// </summary>
    public string? ContObr { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Directivos
    /// </summary>
    public string? ContDir { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Utilidades
    /// </summary>
    public string? ContUti { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Vacaciones
    /// </summary>
    public string? ContVac { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para liquidaciones
    /// </summary>
    public string? ContLiq { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Prestaciones
    /// </summary>
    public string? ContPres { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para el pago de intereses
    /// </summary>
    public string? ContPagInt { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Bono de Alimentación
    /// </summary>
    public string? ContBono { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Otro1
    /// </summary>
    public string? ContOtro1 { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Otro2
    /// </summary>
    public string? ContOtro2 { get; set; }

    /// <summary>
    /// Campo donde se le asigna el  numero de contrato para Otro3
    /// </summary>
    public string? ContOtro3 { get; set; }

    /// <summary>
    /// Código del usuario que incluyo el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha en que el usuario incluyoel registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que modificó el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha en que el usuario modificó el registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 1
    /// </summary>
    public string? TempChar1 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 2
    /// </summary>
    public string? TempChar2 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor3
    /// </summary>
    public string? TempChar3 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 4
    /// </summary>
    public string? TempChar4 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 5
    /// </summary>
    public string? TempChar5 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 6
    /// </summary>
    public string? TempChar6 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 7
    /// </summary>
    public string? TempChar7 { get; set; }

    /// <summary>
    /// Parametros Especiales Valor 8
    /// </summary>
    public string? TempChar8 { get; set; }

    /// <summary>
    /// Parametros Especiales Fecha
    /// </summary>
    public DateTime TempFech { get; set; }

    /// <summary>
    /// Parametros Especiales Correlativo
    /// </summary>
    public int TempNum { get; set; }

    /// <summary>
    /// Nombre del servidor
    /// </summary>
    public string Server { get; set; } = null!;

    /// <summary>
    /// Nombre de la base de datos
    /// </summary>
    public string Namedb { get; set; } = null!;

    /// <summary>
    /// Usuario del WebService para la integración con Administrativo
    /// </summary>
    public string? Login { get; set; }

    /// <summary>
    /// Contraseña del WebService para la integración con Administrativo
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[]? Validador { get; set; }

    /// <summary>
    /// Dirección URL de Sistema de Contabilidad al cual se va a integrar
    /// </summary>
    public string? UrlservidorwebCont { get; set; }

    /// <summary>
    /// Dirección URL de Sistema Administrativo al cual se va a integrar
    /// </summary>
    public string? UrlservidorwebAdmin { get; set; }

    /// <summary>
    /// Dirección URL de Sistema de Nómina al cual se va a integrar
    /// </summary>
    public string? UrlservidorwebNom { get; set; }

    /// <summary>
    /// Usuario del WebService para la integración con Contabilidad
    /// </summary>
    public string? LoginAdmin { get; set; }

    /// <summary>
    /// Contraseña del WebService para la integración con Contabilidad
    /// </summary>
    public string? PasswordAdmin { get; set; }

    /// <summary>
    /// Fecha de la última contabilización
    /// </summary>
    public DateTime FecCont { get; set; }

    /// <summary>
    /// Código de la cuenta de ajuste por diferencia
    /// </summary>
    public string? CoCueAju { get; set; }

    /// <summary>
    /// Unidad Tributaria para desgravámen único Art. 60 de la Ley de Impuesto Sobre la Renta
    /// </summary>
    public int? UtDesgravamen { get; set; }

    /// <summary>
    /// Unidad Tributaria para rebaja de impuesto de personas naturales Art.61 de la Ley de Impuesto Sobre la Renta
    /// </summary>
    public int? UtPersonasNaturales { get; set; }

    /// <summary>
    /// Unidad Tributaria para rebaja por persona a cargo del contribuyente de  Art. 60 de la Ley de Impuesto Sobre la Renta
    /// </summary>
    public int? UtPersonasContribuyente { get; set; }

    /// <summary>
    /// Unidad Tributaria para declaración ARI-I Art.79 de la Ley de Impuesto Sobre la Renta
    /// </summary>
    public int? UtAri { get; set; }

    /// <summary>
    /// Definición de vacaciones en la configuración de la empresa
    /// </summary>
    public string? GrVacaciones { get; set; }

    /// <summary>
    /// Definición de utilidades en la configuración de la empresa
    /// </summary>
    public string? GrUtilidades { get; set; }

    /// <summary>
    /// Definición de prestaciones sociales en la configuración de la empresa
    /// </summary>
    public string? GrPrestacionesSociales { get; set; }

    /// <summary>
    /// Definición de la liquidacion en la configuración de la empresa
    /// </summary>
    public string? GrLiquidacion { get; set; }

    /// <summary>
    /// Definición de asignaciones basicas en la configuración de la empresa
    /// </summary>
    public string? GrAsigBasicas { get; set; }

    /// <summary>
    /// Definición de asignaciones especiales en la configuración de la empresa
    /// </summary>
    public string? GrAsigEspeciales { get; set; }

    /// <summary>
    /// Definición de deducciones basicas en la configuración de la empresa
    /// </summary>
    public string? GrDeducBasicas { get; set; }

    /// <summary>
    /// Definición de deducciones especiales en la configuración de la empresa
    /// </summary>
    public string? GrDeducEspeciales { get; set; }

    /// <summary>
    /// Definición de otros valores en la configuración de la empresa
    /// </summary>
    public string? GrOtro1 { get; set; }

    /// <summary>
    /// Definición de otros valores en la configuración de la empresa
    /// </summary>
    public string? GrOtro2 { get; set; }

    /// <summary>
    /// Definición de otros valores en la configuración de la empresa
    /// </summary>
    public string? GrOtro3 { get; set; }

    /// <summary>
    /// Definición de otros valores en la configuración de la empresa
    /// </summary>
    public string? GrOtro4 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros1 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros2 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros3 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros4 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros5 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros6 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros7 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros8 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros9 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros10 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros11 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros12 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros13 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros14 { get; set; }

    /// <summary>
    /// Denominación de Agrupadores de Concepto
    /// </summary>
    public string? ConcepOtros15 { get; set; }

    /// <summary>
    /// Hora de inicio de la jornada laboral diurna según la LOT
    /// </summary>
    public DateTime? LotJornadaDiurnaD { get; set; }

    /// <summary>
    /// Hora de finalización de la jornada laboral diurna según la LOT
    /// </summary>
    public DateTime? LotJornadaDiurnaH { get; set; }

    /// <summary>
    /// Hora de inicio de la jornada laboral nocturna según la LOT
    /// </summary>
    public DateTime? LotJornadaNocturnaD { get; set; }

    /// <summary>
    /// Hora de finalización de la jornada laboral nocturna según la LOT
    /// </summary>
    public DateTime? LotJornadaNocturnaH { get; set; }

    /// <summary>
    /// Total de horas diarias en horario diurno según la LOT
    /// </summary>
    public decimal LotHorasDiurnas { get; set; }

    /// <summary>
    /// Total de horas diarias en horario nocturno según la LOT
    /// </summary>
    public decimal LotHorasNocturna { get; set; }

    /// <summary>
    /// Total de horas diarias en horario mixto según la LOT
    /// </summary>
    public decimal LotHorasMixtas { get; set; }

    /// <summary>
    /// Total de horas semanales en horario diurno según la LOT
    /// </summary>
    public decimal LotHorasSemanalDiurna { get; set; }

    /// <summary>
    /// Total de horas semanales en horario nocturno según la LOT
    /// </summary>
    public decimal LotHorasSemanalNocturna { get; set; }

    /// <summary>
    /// Total de horas semanales en horario mixto según la LOT
    /// </summary>
    public decimal LotHorasSemanalMixta { get; set; }

    /// <summary>
    /// Campo tipo numerico para uso interno
    /// </summary>
    public int? Tempor1 { get; set; }

    /// <summary>
    /// Hora de inicio de otra jornada laboral diurna
    /// </summary>
    public DateTime? LotJornada1D { get; set; }

    /// <summary>
    /// Hora de finalización de otra jornada laboral diurna
    /// </summary>
    public DateTime? LotJornada1H { get; set; }

    /// <summary>
    /// Hora de inicio de otra jornada laboral nocturna
    /// </summary>
    public DateTime? LotJornada2D { get; set; }

    /// <summary>
    /// Hora de finalización de otra jornada laboral nocturna
    /// </summary>
    public DateTime? LotJornada2H { get; set; }

    /// <summary>
    /// Total de horas diarias en horario diurno de otra jornada laboral
    /// </summary>
    public decimal LotHorasDiurnas1 { get; set; }

    /// <summary>
    /// Total de horas semanales del horario diurno de otra jornada laboral
    /// </summary>
    public decimal LotHorasSemanalDiurna1 { get; set; }

    /// <summary>
    /// Total de horas diarias en horario nocturno de otra jornada laboral
    /// </summary>
    public decimal LotHorasNocturna2 { get; set; }

    /// <summary>
    /// Total de horas semanales del horario nocturno de otra jornada laboral
    /// </summary>
    public decimal LotHorasSemanalNocturna2 { get; set; }

    public bool BeneficioPrestamo { get; set; }

    public bool Admin80 { get; set; }

    public string? Correoservidor { get; set; }

    public int Correopuerto { get; set; }

    public short CorreometodoEnt { get; set; }

    public bool Correossl { get; set; }

    public short CorreotiempoExp { get; set; }

    public bool CorreocredencialDef { get; set; }

    public string? Correousuario { get; set; }

    public string? Correopass { get; set; }

    public string? Correoasunto { get; set; }

    public string? Correocc { get; set; }

    public string? Correobcc { get; set; }

    public string? Correocuerpo { get; set; }

    public string? Correofirma { get; set; }

    public string? Recibosruta { get; set; }

    public string? Correodir { get; set; }

    public string? CoMone { get; set; }

    public bool Manejamoneda { get; set; }

    public virtual SnMoneda? CoMoneNavigation { get; set; }

    public virtual Sncont? ContBonoNavigation { get; set; }

    public virtual Sncont? ContDirNavigation { get; set; }

    public virtual Sncont? ContEmpNavigation { get; set; }

    public virtual Sncont? ContLiqNavigation { get; set; }

    public virtual Sncont? ContObrNavigation { get; set; }

    public virtual Sncont? ContOtro1Navigation { get; set; }

    public virtual Sncont? ContOtro2Navigation { get; set; }

    public virtual Sncont? ContOtro3Navigation { get; set; }

    public virtual Sncont? ContPagIntNavigation { get; set; }

    public virtual Sncont? ContPresNavigation { get; set; }

    public virtual Sncont? ContUtiNavigation { get; set; }

    public virtual Sncont? ContVacNavigation { get; set; }

    public virtual Sntipo? GrAsigBasicasNavigation { get; set; }

    public virtual Sntipo? GrAsigEspecialesNavigation { get; set; }

    public virtual Sntipo? GrDeducBasicasNavigation { get; set; }

    public virtual Sntipo? GrDeducEspecialesNavigation { get; set; }

    public virtual Sntipo? GrLiquidacionNavigation { get; set; }

    public virtual Sntipo? GrOtro1Navigation { get; set; }

    public virtual Sntipo? GrOtro2Navigation { get; set; }

    public virtual Sntipo? GrOtro3Navigation { get; set; }

    public virtual Sntipo? GrOtro4Navigation { get; set; }

    public virtual Sntipo? GrPrestacionesSocialesNavigation { get; set; }

    public virtual Sntipo? GrUtilidadesNavigation { get; set; }

    public virtual Sntipo? GrVacacionesNavigation { get; set; }
}
