namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Scactivo
{
    /// <summary>
    /// Código del activo. 
    /// </summary>
    public string CoActi { get; set; } = null!;

    /// <summary>
    /// Descripción del activo.
    /// </summary>
    public string? DesActi { get; set; }

    /// <summary>
    /// Desincorporar. Identificador de que  el activo se encuentra  desincorporación o no. 
    /// </summary>
    public bool Desin { get; set; }

    /// <summary>
    /// Código de centro de costo. Este campo se relaciona a la tabla SCCENTRO a través del campo CO_CEN de la tabla.
    /// </summary>
    public string CoCen { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta del activo. Este campo se relaciona a la tabla 
    /// </summary>
    public string CtaActivo { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta de depreciación del activo. Este campo se relaciona a la tabla SCCUENTA a través del campo CO_CUE de la tabla.
    /// </summary>
    public string CtaDepact { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta de depreciación acumulada. Este campo se relaciona a la tabla SCCUENTA a través del campo CO_CUE de la tabla.
    /// </summary>
    public string CtaDepacu { get; set; } = null!;

    /// <summary>
    /// Fecha de adquisición
    /// </summary>
    public DateTime FecAdq { get; set; }

    /// <summary>
    /// Fecha de inicio de la depreciación.
    /// </summary>
    public DateTime FecIni { get; set; }

    /// <summary>
    /// Fecha de la depreciación inicial.
    /// </summary>
    public DateTime FecDepIni { get; set; }

    /// <summary>
    /// Fecha de la última depreciación.
    /// </summary>
    public DateTime FecUlt { get; set; }

    /// <summary>
    /// Fecha de inclusión. Fecha de inclusión del activo dentro de la empresa.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Valor de adquisición.Monto de adquisición del activo.
    /// </summary>
    public decimal ValAdq { get; set; }

    /// <summary>
    /// Valor de salvamento.Monto de salvamento del activo.
    /// </summary>
    public decimal ValSal { get; set; }

    /// <summary>
    /// Depreciación inicial.
    /// </summary>
    public decimal DeprInic { get; set; }

    /// <summary>
    /// Vida útil anual.Cantidad  de años de vida útil del activo.
    /// </summary>
    public int VidaUtilA { get; set; }

    /// <summary>
    /// Vida útil mensual.Cantidad  de meses adicionales a los años de vida útil del activo.
    /// </summary>
    public int VidaUtilM { get; set; }

    /// <summary>
    /// Método de depreciación. Método utilizado para el cálculo de la depreciación del activo: L(línea recta), C(progresivo creciente),D(progresivo decreciente).
    /// </summary>
    public string Metodo { get; set; } = null!;

    /// <summary>
    /// Monto de la última depreciación.
    /// </summary>
    public decimal MensFij { get; set; }

    /// <summary>
    /// Monto acumulado.Monto acumulado de la depreciación del activo.
    /// </summary>
    public decimal Acumulado { get; set; }

    /// <summary>
    /// Código del grupo de activos.Este campo se relaciona a la tabla SCGRUPO  a través de el campo CO_GRU de la tabla.
    /// </summary>
    public string CoGru { get; set; } = null!;

    /// <summary>
    /// Código de ubicación del activo.Este campo se relaciona a la tabla SCUBICA  a través de el campo CO_UBIC de la tabla.
    /// </summary>
    public string CoUbic { get; set; } = null!;

    /// <summary>
    /// Código de la moneda.Este campo se relaciona a la tabla SCMONEDA  a través de el campo CO_MONEDA de la tabla.
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Tasa de cambio.
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Campo Adicional 1
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.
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
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Serial
    /// </summary>
    public string? Serial { get; set; }

    /// <summary>
    /// Característica del Activo / Pasivo. Valores:0  Depreciable 1  NoDepreciable 2  Amortizable 3  Realizable
    /// </summary>
    public int Caract { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Sccentro CoCenNavigation { get; set; } = null!;

    public virtual Scgrupo CoGruNavigation { get; set; } = null!;

    public virtual Scmoneda CoMoneNavigation { get; set; } = null!;

    public virtual Scubica CoUbicNavigation { get; set; } = null!;

    public virtual Sccuenta CtaActivoNavigation { get; set; } = null!;

    public virtual Sccuenta CtaDepactNavigation { get; set; } = null!;

    public virtual Sccuenta CtaDepacuNavigation { get; set; } = null!;

    public virtual ICollection<Scdeprec> ScdeprecDesdeActNavigation { get; set; } = new List<Scdeprec>();

    public virtual ICollection<Scdeprec> ScdeprecHastaActNavigation { get; set; } = new List<Scdeprec>();

    public virtual ICollection<ScrenCo> ScrenCo { get; set; } = new List<ScrenCo>();
}
