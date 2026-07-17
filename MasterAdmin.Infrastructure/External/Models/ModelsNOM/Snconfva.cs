namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snconfva
{
    /// <summary>
    /// Código de la configuracion del campo
    /// </summary>
    public string CoConfva { get; set; } = null!;

    /// <summary>
    /// Descripción de la configuracion del campo
    /// </summary>
    public string DesConfva { get; set; } = null!;

    /// <summary>
    /// Indica si son visibles las variables de uso ocacional
    /// </summary>
    public bool Varoca { get; set; }

    /// <summary>
    /// Indica si son visibles las variables de uso frecuente
    /// </summary>
    public bool Varfre { get; set; }

    /// <summary>
    /// Indica si son visibles las variables no editables
    /// </summary>
    public bool Noedit { get; set; }

    /// <summary>
    /// Codigo del mapa
    /// </summary>
    public string CoMapa { get; set; } = null!;

    /// <summary>
    /// Indica si se seleccionaron todos los contratos
    /// </summary>
    public bool Todoscont { get; set; }

    /// <summary>
    /// Indica si se seleccionaron todos los departamentos
    /// </summary>
    public bool Todosdepart { get; set; }

    /// <summary>
    /// Indica si se seleccionaron todas las ubicaciones
    /// </summary>
    public bool Todasubica { get; set; }

    /// <summary>
    /// Indica si se seleccionaron todas las agrupaciones
    /// </summary>
    public bool Todosgru { get; set; }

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
    public string? CoUsMo { get; set; }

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
    /// Uso interno para manejo de concurrencia.
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual ICollection<SnconfvaAgru> SnconfvaAgru { get; set; } = new List<SnconfvaAgru>();

    public virtual ICollection<SnconfvaCont> SnconfvaCont { get; set; } = new List<SnconfvaCont>();

    public virtual ICollection<SnconfvaDepa> SnconfvaDepa { get; set; } = new List<SnconfvaDepa>();

    public virtual ICollection<SnconfvaUbic> SnconfvaUbic { get; set; } = new List<SnconfvaUbic>();
}
