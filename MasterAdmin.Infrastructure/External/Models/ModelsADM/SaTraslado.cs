namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTraslado
{
    /// <summary>
    /// Codigo de Traslado
    /// </summary>
    public string TrasNum { get; set; } = null!;

    /// <summary>
    /// Explicación o motivo de lo que causo el traslado
    /// </summary>
    public string? MotivoGlo { get; set; }

    /// <summary>
    /// Fecha del Movimiento
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen origen
    /// </summary>
    public string AlmOrig { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen temporal
    /// </summary>
    public string AlmTmp { get; set; } = null!;

    /// <summary>
    /// Codigo del almacen destino
    /// </summary>
    public string? AlmDest { get; set; }

    /// <summary>
    /// Monto Adicional a distribuir en los renglones (afecta costo)
    /// </summary>
    public decimal? MontoDist { get; set; }

    /// <summary>
    /// Confirmacion del Traslado
    /// </summary>
    public bool Confirma { get; set; }

    /// <summary>
    /// Fecha en la que el inventario es descontado del origen y pasa al almacen temporal
    /// </summary>
    public DateTime FecSal { get; set; }

    /// <summary>
    /// Fecha de la Confirmación
    /// </summary>
    public DateTime? FecConf { get; set; }

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public int? SerialesS { get; set; }

    /// <summary>
    /// Reservado para futuras implementaciones
    /// </summary>
    public int? SerialesE { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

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

    public virtual SaAlmacen? AlmDestNavigation { get; set; }

    public virtual SaAlmacen AlmOrigNavigation { get; set; } = null!;

    public virtual SaAlmacen AlmTmpNavigation { get; set; } = null!;

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual ICollection<SaTrasladoReng> SaTrasladoReng { get; set; } = new List<SaTrasladoReng>();
}
