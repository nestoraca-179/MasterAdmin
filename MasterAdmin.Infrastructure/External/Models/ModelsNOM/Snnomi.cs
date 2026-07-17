namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snnomi
{
    /// <summary>
    /// Número del recibo de pago.
    /// </summary>
    public int ReciNum { get; set; }

    /// <summary>
    /// Número del renglón del recibo de pago.
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Código al trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Fecha de inicio del recibo de pago. Identificará adicionalmente la fecha inicial de la nómina generada para el recibo de pago.
    /// </summary>
    public DateTime FecInic { get; set; }

    /// <summary>
    /// Fecha de emisión del recibo de pago. Identificará adicionalmente la fecha final de la nómina generada para el recibo de pago.
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.
    /// </summary>
    public string CoConce { get; set; } = null!;

    /// <summary>
    /// Monto del concepto por renglón.
    /// </summary>
    public decimal Monto { get; set; }

    /// <summary>
    /// Tipo del concepto. Identifica si el concepto es de tipo: 1: asignación, 2: deducción, 3: retención o 4: otro.
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Número del registro de vacaciones procesado en el renglón.
    /// </summary>
    public int? NumVac { get; set; }

    /// <summary>
    /// Código que identifica el Reposo o Permiso por día.
    /// </summary>
    public int? CoNovedadDia { get; set; }

    /// <summary>
    /// Código que identifica el Reposo o Permiso por hora.
    /// </summary>
    public int? CoNovedadHora { get; set; }

    /// <summary>
    /// Número del registro de préstamos procesado en el renglón.
    /// </summary>
    public int? NumPres { get; set; }

    /// <summary>
    /// Número de control de préstamo
    /// </summary>
    public int? NumContpres { get; set; }

    /// <summary>
    /// Valor del auxiliar de tipo carácter.
    /// </summary>
    public string? AuxiCha { get; set; }

    /// <summary>
    /// Valor del auxiliar de tipo numérico.
    /// </summary>
    public decimal AuxiNum { get; set; }

    /// <summary>
    /// Comentario del renglón del recibo de pago.
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Fecha inicial de pago
    /// </summary>
    public DateTime? FeciniPago { get; set; }

    /// <summary>
    /// Fecha final del pago
    /// </summary>
    public DateTime? FecfinPago { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Número del comprobante. Número del comprobante generado en la integración contable del recibo.
    /// </summary>
    public int Numcom { get; set; }

    /// <summary>
    /// Fecha del comprobante. Fecha del comprobante generado en la integración contable del recibo.
    /// </summary>
    public DateTime? Feccom { get; set; }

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
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// campo calculado (uso interno)
    /// </summary>
    public int? Fechaunica { get; set; }

    public virtual Snconcep CoConceNavigation { get; set; } = null!;

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual SnnovedadDia? CoNovedadDiaNavigation { get; set; }

    public virtual SnnovedadHora? CoNovedadHoraNavigation { get; set; }

    public virtual Snemple CodEmpNavigation { get; set; } = null!;

    public virtual Snpresdet? NumContpresNavigation { get; set; }

    public virtual Snpresta? NumPresNavigation { get; set; }

    public virtual Snvacaci? NumVacNavigation { get; set; }

    public virtual Snrecibo ReciNumNavigation { get; set; } = null!;
}
