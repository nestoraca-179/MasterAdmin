namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTipoDocumento
{
    public string CoTipoDoc { get; set; } = null!;

    public string Descrip { get; set; } = null!;

    public string TipoMov { get; set; } = null!;

    public bool UsarVentas { get; set; }

    public bool UsarCompras { get; set; }

    public bool RegistroSistema { get; set; }

    public bool NumFactFisVenta { get; set; }

    public bool NumContVenta { get; set; }

    public bool SerialImpFisVenta { get; set; }

    public bool RengVenta { get; set; }

    public bool NumIvaVenta { get; set; }

    public bool ReacDocCompra { get; set; }

    public bool ReacDocVenta { get; set; }

    public bool AnulDocVenta { get; set; }

    public bool AnulDocCompra { get; set; }

    public bool DocProvCompra { get; set; }

    public bool NumControlCompra { get; set; }

    public bool RengCompra { get; set; }

    public bool NumIvaCompra { get; set; }

    public bool ManualVenta { get; set; }

    public bool ManualCompra { get; set; }

    public bool DocAsocCompra { get; set; }

    public bool DocAsocVenta { get; set; }

    public bool ActProgPago { get; set; }

    public bool AplicaDxppVenta { get; set; }

    public bool AplicaDxppCompra { get; set; }

    public bool AplicaRivaVenta { get; set; }

    public bool AplicaRivaCompra { get; set; }

    /// <summary>
    /// Tipo de impuesto (1) aplicado
    /// </summary>
    public string TipoImp { get; set; } = null!;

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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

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

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompraCoTipoDocNavigation { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoCompra> SaDocumentoCompraDocOrigNavigation { get; set; } = new List<SaDocumentoCompra>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVentaCoTipoDocNavigation { get; set; } = new List<SaDocumentoVenta>();

    public virtual ICollection<SaDocumentoVenta> SaDocumentoVentaDocOrigNavigation { get; set; } = new List<SaDocumentoVenta>();
}
