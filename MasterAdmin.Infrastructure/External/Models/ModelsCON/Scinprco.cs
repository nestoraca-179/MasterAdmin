namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Scinprco
{
    /// <summary>
    /// Año del índice de precios al consumidor.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Monto del IPC de enero.
    /// </summary>
    public decimal EneMont { get; set; }

    /// <summary>
    /// Monto de inflación de Febrero.
    /// </summary>
    public decimal FebMont { get; set; }

    /// <summary>
    /// Monto del IPC de Marzo.
    /// </summary>
    public decimal MarMont { get; set; }

    /// <summary>
    /// Monto de inflación de Abril.
    /// </summary>
    public decimal AbrMont { get; set; }

    /// <summary>
    /// Monto del IPC de Mayo.
    /// </summary>
    public decimal MayMont { get; set; }

    /// <summary>
    /// Monto de inflación de Junio.
    /// </summary>
    public decimal JunMont { get; set; }

    /// <summary>
    /// Monto del IPC de Julio.
    /// </summary>
    public decimal JulMont { get; set; }

    /// <summary>
    /// Monto del IPC de Agosto.
    /// </summary>
    public decimal AgoMont { get; set; }

    /// <summary>
    /// Monto del IPC de Septiembre.
    /// </summary>
    public decimal SepMont { get; set; }

    /// <summary>
    /// Monto del IPC de Octubre.
    /// </summary>
    public decimal OctMont { get; set; }

    /// <summary>
    /// Monto del IPC de Noviembre.
    /// </summary>
    public decimal NovMont { get; set; }

    /// <summary>
    /// Monto del IPC de Diciembre.
    /// </summary>
    public decimal DicMont { get; set; }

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
}
