namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Sccompro
{
    /// <summary>
    /// Número del comprobante.
    /// </summary>
    public int CompNum { get; set; }

    /// <summary>
    /// Fecha de emisión del comprobante.
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Campo calculado (No actualizable) que representa el mes de emision del comprobante.
    /// </summary>
    public int? Mes { get; set; }

    /// <summary>
    /// Campo calculado (No actualizable) que representa el anio de emision del comprobante.
    /// </summary>
    public int? Anho { get; set; }

    /// <summary>
    /// Tipo de comprobante.Tipo de comprobantes: 1 (diario), 2(ajuste fiscal), 3(ajuste por DPC10) o 4(otros ajustes).
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Procesado. Identificador de que el registro esta procesado o no.
    /// </summary>
    public bool Procesado { get; set; }

    /// <summary>
    /// Descripción del comprobante.
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Origen. Identificador que señala  que proceso originó el comprobante: CON(contabilidad), CIE(cierre), DEP(depreciación) o AJU(ajuste).
    /// </summary>
    public string? Origen { get; set; }

    /// <summary>
    /// Número de integración.Este campo se relaciona a la tabla SCINTEGR  a través de el campo INTE_NUM de la tabla.
    /// </summary>
    public int? InteNum { get; set; }

    public string? InteNum2 { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public bool AjuFisIni { get; set; }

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

    public virtual ICollection<Scdeprec> Scdeprec { get; set; } = new List<Scdeprec>();

    public virtual ICollection<ScrenCo> ScrenCo { get; set; } = new List<ScrenCo>();
}
