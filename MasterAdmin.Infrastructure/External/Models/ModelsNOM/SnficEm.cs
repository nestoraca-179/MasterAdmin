namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnficEm
{
    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código de la ficha del trabajador. Este campo se relaciona a la tabla SNFICHA  a través del campo CO_FICHA de la tabla.
    /// </summary>
    public string CoFicha { get; set; } = null!;

    /// <summary>
    /// Número de la ficha del trabajador. Número que identifica a la ficha registrada para ese trabajador para el tipo de ficha escogida.
    /// </summary>
    public string CoFicem { get; set; } = null!;

    /// <summary>
    /// Valor  del campo de tipo fecha en las fichas del trabajador.
    /// </summary>
    public DateTime? CamFec { get; set; }

    /// <summary>
    /// Valor  del campo de tipo memo en las fichas del trabajador.
    /// </summary>
    public string? CamMemo { get; set; }

    /// <summary>
    /// Valor del campo de tipo numérico 1 en las fichas del trabajador.
    /// </summary>
    public double? CamNum1 { get; set; }

    /// <summary>
    /// Valor del campo de tipo numérico 2 en las fichas del trabajador.
    /// </summary>
    public double? CamNum2 { get; set; }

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

    public virtual Snficha CoFichaNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
