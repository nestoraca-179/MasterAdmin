namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvRenglonTicket
{
    /// <summary>
    /// Identificador del cobro (Tabla saCobro)
    /// </summary>
    public string CobNum { get; set; } = null!;

    /// <summary>
    /// Número de renglón del cobro asociado
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Renglón del tipo de cestaticket (Tabla pvValeAlimentacionReng)
    /// </summary>
    public int RengNumVale { get; set; }

    /// <summary>
    /// Identificador de Cestaticket (Tabla pvValeAlimentacionReng)
    /// </summary>
    public string CoVale { get; set; } = null!;

    /// <summary>
    /// Cantidad de cestatickets
    /// </summary>
    public int Cantidad { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que ingresó el registro
    /// </summary>
    public string? CoUsIn { get; set; }

    /// <summary>
    /// Código de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de inserción del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue modificado por última vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual PvValeAlimentacionReng PvValeAlimentacionReng { get; set; } = null!;

    public virtual SaCobroTpreng SaCobroTpreng { get; set; } = null!;
}
