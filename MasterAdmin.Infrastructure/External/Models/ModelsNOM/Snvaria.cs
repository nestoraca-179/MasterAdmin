namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snvaria
{
    /// <summary>
    /// Código del campo de trabajador.
    /// </summary>
    public string CoVar { get; set; } = null!;

    /// <summary>
    /// Descripción del campo de trabajador
    /// </summary>
    public string? DesVar { get; set; }

    /// <summary>
    /// Uso del campo del trabajador. Identifica si el campo es de uso: Variacion Ocasional (1), Variacion Frecuente (2) o No Editable (3)
    /// </summary>
    public int Uso { get; set; }

    /// <summary>
    /// Tipo del campo de trabajador. Identifica si el campo es de tipo: Numérico (1), Carácter (2), Fecha (3) o Entero (4)
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Histórico. Identificador que el campo es usado en los históricos.
    /// </summary>
    public bool? Historico { get; set; }

    /// <summary>
    /// Tipo de Constante
    /// </summary>
    public string CoTipo { get; set; } = null!;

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

    public virtual Sntipo CoTipoNavigation { get; set; } = null!;

    public virtual ICollection<SnasiCo> SnasiCo { get; set; } = new List<SnasiCo>();

    public virtual ICollection<SncontrPol> SncontrPolCoCampofamNavigation { get; set; } = new List<SncontrPol>();

    public virtual ICollection<SncontrPol> SncontrPolCoCampotrabNavigation { get; set; } = new List<SncontrPol>();

    public virtual ICollection<SnemVa> SnemVa { get; set; } = new List<SnemVa>();

    public virtual ICollection<Snhistor> Snhistor { get; set; } = new List<Snhistor>();

    public virtual ICollection<Sngrupo> CoGru { get; set; } = new List<Sngrupo>();
}
