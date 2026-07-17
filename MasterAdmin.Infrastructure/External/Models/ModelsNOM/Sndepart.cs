namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sndepart
{
    /// <summary>
    /// Código del departamento.
    /// </summary>
    public string CoDepart { get; set; } = null!;

    /// <summary>
    /// Descripción del departamento.
    /// </summary>
    public string? DesDepart { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código del beneficiario. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de la caja. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de la forma de pago. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Código de la sucursal. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodSuc { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Código del Calendario de dias laborales
    /// </summary>
    public string? CoCalenlaboral { get; set; }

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

    public virtual Sncalen? CoCalenlaboralNavigation { get; set; }

    public virtual Sncalenrota? Sncalenrota { get; set; }

    public virtual ICollection<Sncargo> Sncargo { get; set; } = new List<Sncargo>();

    public virtual ICollection<SnconfvaDepa> SnconfvaDepa { get; set; } = new List<SnconfvaDepa>();

    public virtual ICollection<Snemple> Snemple { get; set; } = new List<Snemple>();

    public virtual ICollection<Sngenbensocial> Sngenbensocial { get; set; } = new List<Sngenbensocial>();

    public virtual ICollection<Sngennomi> SngennomiCoDepartDNavigation { get; set; } = new List<Sngennomi>();

    public virtual ICollection<Sngennomi> SngennomiCoDepartHNavigation { get; set; } = new List<Sngennomi>();

    public virtual ICollection<Snrecibo> Snrecibo { get; set; } = new List<Snrecibo>();

    public virtual ICollection<Snreqpers> Snreqpers { get; set; } = new List<Snreqpers>();
}
