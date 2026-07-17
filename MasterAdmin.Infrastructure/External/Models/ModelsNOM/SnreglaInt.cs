namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnreglaInt
{
    /// <summary>
    /// Código de la regla de integración.
    /// </summary>
    public string CoReg { get; set; } = null!;

    /// <summary>
    /// Descripción de la regla de integración.
    /// </summary>
    public string? DesReg { get; set; }

    /// <summary>
    /// Tipo de documento involucrado en la regla de integración.
    /// </summary>
    public string? Tipo { get; set; }

    /// <summary>
    /// Destino. Identificador de que el monto se coloque por el debe o haber de la cuenta.1(Debe), 2(Haber).
    /// </summary>
    public int Debehaber { get; set; }

    /// <summary>
    /// Aplicar cuando. Expresión que refleja en que momento se debe aplicar la regla.
    /// </summary>
    public string? Aplica { get; set; }

    /// <summary>
    /// Monto. Expresión que refleja el monto del asiento contable.
    /// </summary>
    public string? Monto { get; set; }

    /// <summary>
    /// Cuenta de Gasto.Expresión en donde se determina el código de la cuenta de gastos  asociada a la regla de integración.
    /// </summary>
    public string? Gasto { get; set; }

    /// <summary>
    /// Distribución por centro de costo.Expresión que determina la distribución por el centro de costo asociado a la regla de integración.
    /// </summary>
    public string? Distri { get; set; }

    /// <summary>
    /// Descripción del asiento.Expresión en donde se coloca la descripción del asiento.
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Código de la cuenta contable. Expresión en donde se selecciona el código de la cuenta asociada a la regla de integración.
    /// </summary>
    public string? Cuenta { get; set; }

    /// <summary>
    /// Expresión en donde se selecciona el código de la cuenta asociada a la regla de integración.
    /// </summary>
    public string? Encabezado { get; set; }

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
    /// Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.vvv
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
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Campo que indica la versión en la cual fue creada la regla de integración.
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia.
    /// </summary>
    public byte[] Validador { get; set; } = null!;
}
