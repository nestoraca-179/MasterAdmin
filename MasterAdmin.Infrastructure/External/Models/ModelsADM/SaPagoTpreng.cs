namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaPagoTpreng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Número del pago
    /// </summary>
    public string CobNum { get; set; } = null!;

    /// <summary>
    /// Forma de Pago
    /// </summary>
    public string FormaPag { get; set; } = null!;

    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de la Caja
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de Movimiento creado en Banco
    /// </summary>
    public string? MovNumC { get; set; }

    public string? MovNumB { get; set; }

    /// <summary>
    /// Numero de documento del cual fue importado (referencia, usar rowguid_doc)
    /// </summary>
    public string? NumDoc { get; set; }

    /// <summary>
    /// Si hubo cheque devuelto
    /// </summary>
    public bool Devuelto { get; set; }

    /// <summary>
    /// Monto del renglón de Pago
    /// </summary>
    public decimal MontDoc { get; set; }

    /// <summary>
    /// Fecha del Cheque
    /// </summary>
    public DateTime FechaChe { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaPago CobNumNavigation { get; set; } = null!;

    public virtual SaCaja? CodCajaNavigation { get; set; }

    public virtual SaCuentaBancaria? CodCtaNavigation { get; set; }

    public virtual SaMovimientoBanco? MovNumBNavigation { get; set; }

    public virtual SaMovimientoCaja? MovNumCNavigation { get; set; }
}
