namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaOrdenPago
{
    /// <summary>
    /// Número Correlativo para las ordenes de pago
    /// </summary>
    public string OrdNum { get; set; } = null!;

    /// <summary>
    /// 0: no procesada, 1: parcialmente procesada: 2: procesada totalmente
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// Fecha del Movimiento
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del beneficiario relacionado
    /// </summary>
    public string CodBen { get; set; } = null!;

    /// <summary>
    /// Descripción del registro o documento
    /// </summary>
    public string? Descrip { get; set; }

    /// <summary>
    /// Forma de pago (Cheque,CH,Efectivo,EF,Transferencia,TR)
    /// </summary>
    public string FormaPag { get; set; } = null!;

    /// <summary>
    /// Fecha de Pago.
    /// </summary>
    public DateTime FecPag { get; set; }

    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Numero de documento
    /// </summary>
    public string? DocNum { get; set; }

    /// <summary>
    /// Código de la Caja
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Número del movimiento de banco creado
    /// </summary>
    public string? MovNumC { get; set; }

    public string? MovNumB { get; set; }

    /// <summary>
    /// Informacion Contable: fecha de procesamiento en contabilidad
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Informacion Contable: numero de comprobante de contabilidad asociado
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// tasa de conversion de la moneda del documento con respecto a la moneda base
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Codigo de la moneda
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Indica si el registro7documento esta anulado
    /// </summary>
    public bool Anulado { get; set; }

    /// <summary>
    /// Determina si tiene se ha aplicado retencion o no a la orden de pago
    /// </summary>
    public bool SinoReten { get; set; }

    /// <summary>
    /// *
    /// </summary>
    public int Pagar { get; set; }

    /// <summary>
    /// Indica cual es el origen del documento. Ej: M=Profit Móvil, E= eProfit
    /// </summary>
    public string? Origen { get; set; }

    /// <summary>
    /// Indica el Número del documento origen registrado en el campo ORIGEN.
    /// </summary>
    public string? OrigenD { get; set; }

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

    public virtual SaMoneda CoMoneNavigation { get; set; } = null!;

    public virtual SaBeneficiario CodBenNavigation { get; set; } = null!;

    public virtual SaCaja? CodCajaNavigation { get; set; }

    public virtual SaCuentaBancaria? CodCtaNavigation { get; set; }

    public virtual SaMovimientoBanco? MovNumBNavigation { get; set; }

    public virtual SaMovimientoCaja? MovNumCNavigation { get; set; }

    public virtual ICollection<SaOrdenPagoReng> SaOrdenPagoReng { get; set; } = new List<SaOrdenPagoReng>();
}
