namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Pistas
{
    /// <summary>
    /// Tabla a la que pertenece el registro auditado
    /// </summary>
    public string Tabla { get; set; } = null!;

    /// <summary>
    /// Código del registro auditado(string compuesto)
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Fecha y Hora de la operación
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del usuario
    /// </summary>
    public string UsuarioId { get; set; } = null!;

    /// <summary>
    /// Tipo de operacion: M- Modificar, I- Insertar, E- Eliminar
    /// </summary>
    public string TipoOp { get; set; } = null!;

    /// <summary>
    /// Máquina del usuario
    /// </summary>
    public string Maquina { get; set; } = null!;

    /// <summary>
    /// Campos de los campos modificados. Valor viejo -&gt; Valor nuevo
    /// </summary>
    public string? Campos { get; set; }

    public decimal? Aux01 { get; set; }

    public string? Aux02 { get; set; }
}
