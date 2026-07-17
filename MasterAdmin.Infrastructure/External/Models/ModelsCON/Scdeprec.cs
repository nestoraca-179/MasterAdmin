namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Scdeprec
{
    /// <summary>
    /// Número de depreciación.
    /// </summary>
    public int DeprNum { get; set; }

    /// <summary>
    /// Fecha de la depresiación.
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Descripción de la depreciación.
    /// </summary>
    public string? DesDepr { get; set; }

    /// <summary>
    /// Código del activo en donde comienza la depreciación.Este campo se relaciona a la tabla SCACTIVO  a través del campo CO_ACTI de la tabla. 
    /// </summary>
    public string? DesdeAct { get; set; }

    /// <summary>
    /// Código del activo en donde termina la depreciación.Este campo se relaciona a la tabla SCACTIVO  a través del campo CO_ACTI de la tabla. 
    /// </summary>
    public string? HastaAct { get; set; }

    /// <summary>
    /// Código del grupo de activos donde comienza la depreciación.Este campo se relaciona a la tabla SCGRUPO  a través del campo CO_GRU de la tabla.
    /// </summary>
    public string? DesdeGru { get; set; }

    /// <summary>
    /// Código del grupo de activos donde termina la depreciación.Este campo se relaciona a la tabla SCGRUPO  a través del campo CO_GRU de la tabla.
    /// </summary>
    public string? HastaGru { get; set; }

    /// <summary>
    /// Código de la ubicación del activo en donde se comienza la depreciación.Este campo se relaciona a la tabla SCUBICA  a través del campo CO_UBIC de la tabla.
    /// </summary>
    public string? DesdeUbi { get; set; }

    /// <summary>
    /// Código de la ubicación del activo en donde se termina la depreciación.Este campo se relaciona a la tabla SCUBICA  a través del campo CO_UBIC de la tabla.
    /// </summary>
    public string? HastaUbi { get; set; }

    /// <summary>
    /// Código del centro de costo en donde comienza la depreciación.Este campo se relaciona a la tabla SCCENTRO  a través del campo CO_CEN de la tabla.
    /// </summary>
    public string? DesdeCen { get; set; }

    /// <summary>
    /// Código del centro de costo en donde termina la depreciación.Este campo se relaciona a la tabla SCCENTRO  a través del campo CO_CEN de la tabla.
    /// </summary>
    public string? HastaCen { get; set; }

    /// <summary>
    /// Fecha del cálculo de la depreciación.
    /// </summary>
    public DateTime FechaCal { get; set; }

    /// <summary>
    /// Tipo de depreciación.Método de depreciación utilizada para los cálculos.L(línea recta), D(progresiva decreciente),C(progresiva creciente).
    /// </summary>
    public string? Tipo { get; set; }

    /// <summary>
    /// Número de comprobante.Número de comprobante generado por la depreciación.
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Fecha del comprobante.Fecha de la generación del comprobante por la depreciación.
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Comprobante procesado. Identificador de que el comprobante se encuentra procesado o no.
    /// </summary>
    public bool ProcComp { get; set; }

    /// <summary>
    /// Desincorporar. Identificador de que el activo se encuentra desincorporado o no.
    /// </summary>
    public bool DesIncor { get; set; }

    /// <summary>
    /// Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.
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
    /// 0: Depreciable, 1: No Depreciable, 2: Amortizable, 3: Realizable
    /// </summary>
    public int Caract { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Tranferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// 0: no procesada, 1: procesada.
    /// </summary>
    public bool Procesado { get; set; }

    /// <summary>
    /// Fecha de generación del comprobante cuando se encuentra procesado.
    /// </summary>
    public DateTime? FeccomProcesado { get; set; }

    /// <summary>
    /// Número de comprobante generado cuando se encuentra procesado.
    /// </summary>
    public int? NumcomProcesado { get; set; }

    public virtual Scactivo? DesdeActNavigation { get; set; }

    public virtual Sccentro? DesdeCenNavigation { get; set; }

    public virtual Scgrupo? DesdeGruNavigation { get; set; }

    public virtual Scubica? DesdeUbiNavigation { get; set; }

    public virtual Scactivo? HastaActNavigation { get; set; }

    public virtual Sccentro? HastaCenNavigation { get; set; }

    public virtual Scgrupo? HastaGruNavigation { get; set; }

    public virtual Scubica? HastaUbiNavigation { get; set; }

    public virtual Sccompro? Sccompro { get; set; }
}
