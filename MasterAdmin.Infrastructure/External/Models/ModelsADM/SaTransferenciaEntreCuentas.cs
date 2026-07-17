namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTransferenciaEntreCuentas
{
    /// <summary>
    /// Código de la transferencia
    /// </summary>
    public string CoTransBan { get; set; } = null!;

    /// <summary>
    /// Descripción de la transferenca
    /// </summary>
    public string? DesTransBan { get; set; }

    /// <summary>
    /// Fecha de la transferencia
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Indica si la transferencia ya se procesó
    /// </summary>
    public bool Procesado { get; set; }

    /// <summary>
    /// Monto
    /// </summary>
    public decimal Monto { get; set; }

    /// <summary>
    /// Comisión
    /// </summary>
    public decimal? Comision { get; set; }

    /// <summary>
    /// Cuenta de donde se debita
    /// </summary>
    public string CtaOrigen { get; set; } = null!;

    /// <summary>
    /// Cuenta de ingreso-egreso de donde se debita
    /// </summary>
    public string CtaIngrEgrOrigen { get; set; } = null!;

    /// <summary>
    /// Fecha en la cual se debita
    /// </summary>
    public DateTime FechaOrigen { get; set; }

    /// <summary>
    /// Código del movimiento de banco del debito
    /// </summary>
    public string? MovBanOrigen { get; set; }

    public string? ReferenciaOrigen { get; set; }

    /// <summary>
    /// Cuenta donde se cobrará la comisión
    /// </summary>
    public string? CtaComision { get; set; }

    /// <summary>
    /// Cuenta de ingreso-egreso de donde se debita la comisión
    /// </summary>
    public string? CtaIngrEgrComision { get; set; }

    /// <summary>
    /// Código del movimiento de banco de la comisión
    /// </summary>
    public string? MovBanComision { get; set; }

    /// <summary>
    /// Cuenta donde se abona
    /// </summary>
    public string CtaDestino { get; set; } = null!;

    /// <summary>
    /// Cuenta de ingreso-egreso en la que se abona
    /// </summary>
    public string CtaIngrEgrDestino { get; set; } = null!;

    /// <summary>
    /// Fecha del abono
    /// </summary>
    public DateTime FechaDestino { get; set; }

    /// <summary>
    /// Código del movimiento de banco del abono
    /// </summary>
    public string? MovBanDestino { get; set; }

    public string? ReferenciaDestino { get; set; }

    public decimal TasaOrigen { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    ///  Campo Adicional
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que ingreso el registro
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
    /// Fecha de la ultima modificación del registro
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
    /// Identificador único
    /// </summary>
    public Guid Rowguid { get; set; }

    public decimal Tasa { get; set; }

    public string? ReferenciaComis { get; set; }

    public virtual SaCuentaBancaria? CtaComisionNavigation { get; set; }

    public virtual SaCuentaBancaria CtaDestinoNavigation { get; set; } = null!;

    public virtual SaCuentaIngEgr? CtaIngrEgrComisionNavigation { get; set; }

    public virtual SaCuentaIngEgr CtaIngrEgrDestinoNavigation { get; set; } = null!;

    public virtual SaCuentaIngEgr CtaIngrEgrOrigenNavigation { get; set; } = null!;

    public virtual SaCuentaBancaria CtaOrigenNavigation { get; set; } = null!;

    public virtual SaMovimientoBanco? MovBanComisionNavigation { get; set; }

    public virtual SaMovimientoBanco? MovBanDestinoNavigation { get; set; }

    public virtual SaMovimientoBanco? MovBanOrigenNavigation { get; set; }
}
