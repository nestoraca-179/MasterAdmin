namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sncont
{
    /// <summary>
    /// Código del contrato.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Descripción del contrato.
    /// </summary>
    public string DesCont { get; set; } = null!;

    /// <summary>
    /// Código del Calendario de dias laborales
    /// </summary>
    public string CoCalenlaboral { get; set; } = null!;

    /// <summary>
    /// Fecha de inicio del contrato. A partir del cual se comenzará a generar las nóminas del contrato.
    /// </summary>
    public DateTime FecInic { get; set; }

    /// <summary>
    /// Fecha de la última nómina generada al contrato.
    /// </summary>
    public DateTime? FecUlt { get; set; }

    /// <summary>
    /// Tipo de Contrato. Identifica si el contrato es de tipo: 1: semanal, 2: quincenal, 3: mensual o 4: otro.
    /// </summary>
    public int TipCont { get; set; }

    /// <summary>
    /// Código del beneficiario. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de la caja. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de la forma de pago. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Código de la sucursal. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodSuc { get; set; }

    /// <summary>
    /// Manejo de vacaciones
    /// </summary>
    public bool TipVac { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta las vacaciones en los dias trabajados
    /// </summary>
    public bool Vacaciones { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta los reposos en los dias trabajados
    /// </summary>
    public bool Reposos { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta las inasistencias justificadas en los dias trabajados
    /// </summary>
    public bool InaJustif { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta  las inasistencias injustificadas en los dias trabajados
    /// </summary>
    public bool InaInjustif { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta las suspensiones en los dias trabajados
    /// </summary>
    public bool Suspension { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta otro tipo de inasistencias en los dias trabajados
    /// </summary>
    public bool Otro1 { get; set; }

    /// <summary>
    /// Indica si se toman en cuanta otro tipo de inasistencias en los dias trabajados
    /// </summary>
    public bool Otro2 { get; set; }

    /// <summary>
    /// Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional 1. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.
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

    public virtual Sncalen CoCalenlaboralNavigation { get; set; } = null!;

    public virtual ICollection<ParEmp> ParEmpContBonoNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContDirNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContEmpNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContLiqNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContObrNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContOtro1Navigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContOtro2Navigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContOtro3Navigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContPagIntNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContPresNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContUtiNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpContVacNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<Sncernomi> Sncernomi { get; set; } = new List<Sncernomi>();

    public virtual ICollection<SnconfvaCont> SnconfvaCont { get; set; } = new List<SnconfvaCont>();

    public virtual ICollection<SncontPrec> SncontPrecCoContNavigation { get; set; } = new List<SncontPrec>();

    public virtual ICollection<SncontPrec> SncontPrecCoContPrecNavigation { get; set; } = new List<SncontPrec>();

    public virtual ICollection<SnemGr> SnemGr { get; set; } = new List<SnemGr>();

    public virtual ICollection<Snemple> Snemple { get; set; } = new List<Snemple>();

    public virtual ICollection<Sngenbensocial> Sngenbensocial { get; set; } = new List<Sngenbensocial>();

    public virtual ICollection<Sngennomi> Sngennomi { get; set; } = new List<Sngennomi>();

    public virtual ICollection<Snhistor> Snhistor { get; set; } = new List<Snhistor>();

    public virtual ICollection<Snintegr> Snintegr { get; set; } = new List<Snintegr>();

    public virtual ICollection<Snintegra> SnintegraCoContDesdeNavigation { get; set; } = new List<Snintegra>();

    public virtual ICollection<Snintegra> SnintegraCoContHastaNavigation { get; set; } = new List<Snintegra>();

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();

    public virtual ICollection<Snrecibo> Snrecibo { get; set; } = new List<Snrecibo>();

    public virtual ICollection<Snvacaci> Snvacaci { get; set; } = new List<Snvacaci>();

    public virtual ICollection<Sngrupo> CoGru { get; set; } = new List<Sngrupo>();
}
