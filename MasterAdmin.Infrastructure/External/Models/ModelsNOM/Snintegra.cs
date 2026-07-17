namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snintegra
{
    /// <summary>
    /// Código del contabilización
    /// </summary>
    public int ContNum { get; set; }

    /// <summary>
    /// Fecha de la contabilización
    /// </summary>
    public DateTime? FecEmis { get; set; }

    /// <summary>
    /// Fecha de inicio de la contabilización
    /// </summary>
    public DateTime Desde { get; set; }

    /// <summary>
    /// Fecha final de la contabilización
    /// </summary>
    public DateTime Hasta { get; set; }

    /// <summary>
    /// Fecha de comprobante generado por la contabilización
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Número del comprobante generado por la contabilización
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Descripción del contabilización
    /// </summary>
    public string? DesCont { get; set; }

    /// <summary>
    /// Número del documento contabilizado
    /// </summary>
    public bool Docnoint { get; set; }

    /// <summary>
    /// Indicar si se marcan los documentos contabilizados
    /// </summary>
    public bool Marcar { get; set; }

    /// <summary>
    /// Indicar si se valida que el comprobante generado este cuadrado
    /// </summary>
    public bool ValCuad { get; set; }

    /// <summary>
    /// Indicar si se generan los comprobantes por fecha
    /// </summary>
    public bool Compxfec { get; set; }

    /// <summary>
    /// Tipo de agrupación
    /// </summary>
    public int Agrupam { get; set; }

    /// <summary>
    /// Ajuste por diferencia
    /// </summary>
    public bool Ajustexdif { get; set; }

    /// <summary>
    /// Contabiliza la nómina
    /// </summary>
    public bool Nomina { get; set; }

    /// <summary>
    /// Actualizar última fecha de contabilización
    /// </summary>
    public bool ActUltf { get; set; }

    /// <summary>
    /// Código de contrato inicial
    /// </summary>
    public string? CoContDesde { get; set; }

    /// <summary>
    /// Código de contrato final
    /// </summary>
    public string? CoContHasta { get; set; }

    /// <summary>
    /// Orden de la contabilización
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Orden de la contabilización
    /// </summary>
    public bool AuxiliarNom { get; set; }

    /// <summary>
    /// Procesado. Identificador de que el registro esta procesado.(no se encuentra actualmente en uso).
    /// </summary>
    public int Procesado { get; set; }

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

    public virtual Sncont? CoContDesdeNavigation { get; set; }

    public virtual Sncont? CoContHastaNavigation { get; set; }
}
