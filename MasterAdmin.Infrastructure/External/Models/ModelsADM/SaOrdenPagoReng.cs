namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaOrdenPagoReng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Número Correlativo para las ordenes de pago
    /// </summary>
    public string OrdNum { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta de egreso
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    public string? CoIslr { get; set; }

    /// <summary>
    /// Monto del debe
    /// </summary>
    public decimal MontoD { get; set; }

    /// <summary>
    /// monto del haber
    /// </summary>
    public decimal MontoH { get; set; }

    public decimal MontoIva { get; set; }

    /// <summary>
    /// Porcentaje de Retencion
    /// </summary>
    public decimal PorcRetn { get; set; }

    public decimal? MontoObj { get; set; }

    public decimal Sustraendo { get; set; }

    public decimal MontoReten { get; set; }

    /// <summary>
    /// Tipo de impuesto (1) aplicado
    /// </summary>
    public string TipoImp { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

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

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaConIslr? CoIslrNavigation { get; set; }

    public virtual SaOrdenPago OrdNumNavigation { get; set; } = null!;
}
