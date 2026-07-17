namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Pistas
{
    /// <summary>
    /// Código del registro auditado(string compuesto)
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Tabla a la que pertenece el registro auditado
    /// </summary>
    public string Tabla { get; set; } = null!;

    /// <summary>
    /// Fecha y Hora de la operación
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del usuario
    /// </summary>
    public string UsuarioId { get; set; } = null!;

    /// <summary>
    /// Nombre de la maquina local del usuario
    /// </summary>
    public string Maquina { get; set; } = null!;

    /// <summary>
    /// Tipo de operacion: M- Modificar, I- Insertar, E- Eliminar
    /// </summary>
    public string TipoOp { get; set; } = null!;

    /// <summary>
    /// Descripcion de la pista
    /// </summary>
    public string? Campos { get; set; }

    public decimal? Aux01 { get; set; }

    public string? Aux02 { get; set; }

    public Guid? RowguidOri { get; set; }

    public Guid Rowguid { get; set; }
}
