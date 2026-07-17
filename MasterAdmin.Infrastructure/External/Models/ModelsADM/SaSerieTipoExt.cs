namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaSerieTipoExt
{
    public Guid RowguidSerietipo { get; set; }

    /// <summary>
    /// Código de la cliente de los &quot;NCF&quot;
    /// </summary>
    public string? CoSerie { get; set; }

    /// <summary>
    /// Código del área de negocio de la serie para &quot;NCF&quot;
    /// </summary>
    public string? CoNegocio { get; set; }

    /// <summary>
    /// Identificador que clasifica las diferentes sucursales que posea cada división del negocio para la secuencia del &quot;NCF&quot;
    /// </summary>
    public string? PuntoEmi { get; set; }

    /// <summary>
    /// Identificador de los diferentes puntos de venta por cada punto de emisión (sucursales) que posea la división del negocio para la secuencia del &quot;NCF&quot;
    /// </summary>
    public string? AreaImp { get; set; }

    /// <summary>
    /// Iidentificador  de tipo de Comprobante Fiscal de uso común o especial, para la secuencia del &quot;NCF&quot;
    /// </summary>
    public string? CoTipo { get; set; }

    /// <summary>
    /// Fecha Vencimiento de la Serie NCF establecida por la DGII
    /// </summary>
    public DateTime FeVenc { get; set; }

    /// <summary>
    /// Cantidad de días establecidos para alertar al usuario sobre el vencimiento de la serie NCF
    /// </summary>
    public int Notidiavenc { get; set; }

    /// <summary>
    /// Cantidad de correlativos disponibles para alertar al usuario sobre la culminación del rango de la serie NCF
    /// </summary>
    public int Notifinserie { get; set; }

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
    public string? Transfe { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador único
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaAreaImpresion? AreaImpNavigation { get; set; }

    public virtual SaPuntoEmision? PuntoEmiNavigation { get; set; }

    public virtual SaSerieTipo RowguidSerietipoNavigation { get; set; } = null!;
}
