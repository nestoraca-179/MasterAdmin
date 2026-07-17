namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaPagoRetenIvaReng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    public Guid RowguidRengCob { get; set; }

    public string RifContribuyente { get; set; } = null!;

    public decimal PeriodoImpositivo { get; set; }

    public DateTime FechaDocumento { get; set; }

    public string TipoOperacion { get; set; } = null!;

    public string TipoDocumento { get; set; } = null!;

    public string RifComprador { get; set; } = null!;

    public string? NumeroDocumento { get; set; }

    public string? NumeroControlDocumento { get; set; }

    public decimal MontoDocumento { get; set; }

    public decimal BaseImponible { get; set; }

    public decimal MontoRetImp { get; set; }

    public string NumeroDocumentoAfectado { get; set; } = null!;

    public string NumComprobante { get; set; } = null!;

    public decimal MontoExcento { get; set; }

    public decimal Alicuota { get; set; }

    /// <summary>
    /// Indica si es generada por una retención a terceros
    /// </summary>
    public bool RetenTercero { get; set; }

    public string NumeroExpediente { get; set; } = null!;

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la ultima modificacion del registro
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
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaPagoDocReng RowguidRengCobNavigation { get; set; } = null!;
}
