namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snubicacion
{
    /// <summary>
    /// Código de la ubicación
    /// </summary>
    public string CoUbicacion { get; set; } = null!;

    /// <summary>
    /// Descripción de la ubicación
    /// </summary>
    public string? DesUbicacion { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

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

    /// <summary>
    /// Código de la Cuenta de Ingreso del Contrato
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código del Beneficiario
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de caja
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Forma de pago
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Código de la sucursal
    /// </summary>
    public string? CodSuc { get; set; }

    public virtual ICollection<SnconfvaUbic> SnconfvaUbic { get; set; } = new List<SnconfvaUbic>();

    public virtual ICollection<Snemple> Snemple { get; set; } = new List<Snemple>();

    public virtual ICollection<Sngenbensocial> Sngenbensocial { get; set; } = new List<Sngenbensocial>();

    public virtual ICollection<Snreqpers> Snreqpers { get; set; } = new List<Snreqpers>();
}
