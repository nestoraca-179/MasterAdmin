namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaPista
{
    /// <summary>
    /// Fecha y Hora
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Tablas
    /// </summary>
    public string TablaOri { get; set; } = null!;

    public Guid? RowguidOri { get; set; }

    /// <summary>
    /// Código del usuario 
    /// </summary>
    public string UsuarioId { get; set; } = null!;

    /// <summary>
    /// Código Sucursal
    /// </summary>
    public string? CoSucu { get; set; }

    /// <summary>
    /// Tipo de operación
    /// </summary>
    public string TipoOp { get; set; } = null!;

    /// <summary>
    /// Maquina del usuario
    /// </summary>
    public string? Maquina { get; set; }

    /// <summary>
    /// Campos
    /// </summary>
    public string? Campos { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public decimal? Aux01 { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public string? Aux02 { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }
}
