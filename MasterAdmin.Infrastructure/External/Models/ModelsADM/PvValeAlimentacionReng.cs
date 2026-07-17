namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvValeAlimentacionReng
{
    /// <summary>
    /// Número del renglón
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Código Vale Alimentación
    /// </summary>
    public string CoVale { get; set; } = null!;

    /// <summary>
    /// Valor del Vale Alimentación
    /// </summary>
    public decimal Valor { get; set; }

    /// <summary>
    /// Indica si la denominacion del CestaTicket se encuentra o no activa
    /// </summary>
    public bool Inactivo { get; set; }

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
    public string CoUsIn { get; set; } = null!;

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
    /// Fecha de última modificación del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado para el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado para el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Reservado para el sistema
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador único
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual PvValeAlimentacion CoValeNavigation { get; set; } = null!;

    public virtual ICollection<PvRenglonTicket> PvRenglonTicket { get; set; } = new List<PvRenglonTicket>();
}
