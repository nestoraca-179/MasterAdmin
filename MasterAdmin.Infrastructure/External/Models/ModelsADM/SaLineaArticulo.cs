namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaLineaArticulo
{
    /// <summary>
    /// Codigo de Linea
    /// </summary>
    public string CoLin { get; set; } = null!;

    /// <summary>
    /// Descripción de la Linea
    /// </summary>
    public string LinDes { get; set; } = null!;

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Código Impuesto Municipal
    /// </summary>
    public string? CoImun { get; set; }

    /// <summary>
    /// Codigo de concepto de I.S.L.R.
    /// </summary>
    public string? CoReten { get; set; }

    /// <summary>
    /// Porcentaje de Comisión por Ventas
    /// </summary>
    public decimal ComiLin { get; set; }

    /// <summary>
    /// Porcentaje de Comisión por Cobros
    /// </summary>
    public decimal ComiLin2 { get; set; }

    /// <summary>
    /// Descripción Otro Idioma
    /// </summary>
    public string? ILinDes { get; set; }

    /// <summary>
    /// Enviar a eProfit
    /// </summary>
    public bool Va { get; set; }

    /// <summary>
    /// Registro proveniente de Profit Móvil
    /// </summary>
    public bool Movil { get; set; }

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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    public virtual SaConIslr? CoRetenNavigation { get; set; }

    public virtual ICollection<SaArtCaracteristica> SaArtCaracteristicaCoLin01Navigation { get; set; } = new List<SaArtCaracteristica>();

    public virtual ICollection<SaArtCaracteristica> SaArtCaracteristicaCoLin02Navigation { get; set; } = new List<SaArtCaracteristica>();

    public virtual ICollection<SaArtCaracteristica> SaArtCaracteristicaCoLin03Navigation { get; set; } = new List<SaArtCaracteristica>();

    public virtual ICollection<SaArtCaracteristica> SaArtCaracteristicaCoLin04Navigation { get; set; } = new List<SaArtCaracteristica>();

    public virtual ICollection<SaArtCaracteristica> SaArtCaracteristicaCoLin05Navigation { get; set; } = new List<SaArtCaracteristica>();

    public virtual ICollection<SaComisionGeneracion> SaComisionGeneracionCoLinDesdeNavigation { get; set; } = new List<SaComisionGeneracion>();

    public virtual ICollection<SaComisionGeneracion> SaComisionGeneracionCoLinHastaNavigation { get; set; } = new List<SaComisionGeneracion>();

    public virtual ICollection<SaComisionPrecioLinea> SaComisionPrecioLinea { get; set; } = new List<SaComisionPrecioLinea>();

    public virtual ICollection<SaComisionRentabLinea> SaComisionRentabLinea { get; set; } = new List<SaComisionRentabLinea>();

    public virtual ICollection<SaDescLinea> SaDescLinea { get; set; } = new List<SaDescLinea>();

    public virtual ICollection<SaSubLinea> SaSubLinea { get; set; } = new List<SaSubLinea>();
}
