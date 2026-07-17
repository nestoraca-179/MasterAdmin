namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvParEmp
{
    /// <summary>
    /// Código de la empresa
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Código Superusuario
    /// </summary>
    public string CodUsu { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta de ingreso/egreso a transferir (Tabla saCuentaIngEgr)
    /// </summary>
    public string CoCtaIngrEgr { get; set; } = null!;

    /// <summary>
    /// Código de la cuenta de ingreso/egreso a Factura y Devolución
    /// </summary>
    public string CoCtaIngrEgrFacDev { get; set; } = null!;

    /// <summary>
    /// Código caja principal a transferir
    /// </summary>
    public string CodCaja { get; set; } = null!;

    /// <summary>
    /// Mostrar configuración Vendedor
    /// </summary>
    public bool TfVendedor { get; set; }

    /// <summary>
    /// Mostrar configuración Número de Turno
    /// </summary>
    public bool TfNumTurno { get; set; }

    /// <summary>
    /// Mostrar configuración Consecutivos
    /// </summary>
    public bool TfConsecutivos { get; set; }

    /// <summary>
    /// Mostrar configuración Caja
    /// </summary>
    public bool TfCaja { get; set; }

    /// <summary>
    /// Mostrar configuración Sucursal
    /// </summary>
    public bool TfSucursal { get; set; }

    /// <summary>
    /// Mostrar configuración Cajero
    /// </summary>
    public bool TfCajero { get; set; }

    /// <summary>
    /// Mostrar número de items
    /// </summary>
    public bool TfNumItems { get; set; }

    /// <summary>
    /// Punto de Venta Maneja turno
    /// </summary>
    public bool ManTurno { get; set; }

    /// <summary>
    /// Permitir manejo de identificadores
    /// </summary>
    public bool ManejoIdentificadores { get; set; }

    /// <summary>
    /// Código de la imagen
    /// </summary>
    public string? CoImagen { get; set; }

    /// <summary>
    /// Menor resolución de la imagen
    /// </summary>
    public string? DescripImagen { get; set; }

    /// <summary>
    /// Permitir uso de notas de crédito
    /// </summary>
    public bool UsoNcr { get; set; }

    /// <summary>
    /// Permitir efectivo como forma de paGO-
    /// </summary>
    public bool FpEfectivo { get; set; }

    /// <summary>
    /// Permitir vale de alimentación como forma de pago
    /// </summary>
    public bool FpVale { get; set; }

    /// <summary>
    /// Permitir cheque como forma de pago
    /// </summary>
    public bool FpCheque { get; set; }

    /// <summary>
    /// Permitir tarjeta de débito como forma de pago
    /// </summary>
    public bool FpTarjd { get; set; }

    /// <summary>
    /// Permitir tarjeta de crédito como forma de pago
    /// </summary>
    public bool FpTarjc { get; set; }

    /// <summary>
    /// Monto máximo para el vuelto
    /// </summary>
    public decimal? MontoMaxVuelto { get; set; }

    /// <summary>
    /// Monto mínimo aceptado para pagos efectuados con cheque
    /// </summary>
    public decimal? MontoMinCheque { get; set; }

    /// <summary>
    /// Monto mínimo aceptado para pagos efectuados con tarjeta de débito
    /// </summary>
    public decimal? MontoMinTarjd { get; set; }

    /// <summary>
    /// Monto mínimo aceptado para pagos efectuados con tarjeta de crédito
    /// </summary>
    public decimal? MontoMinTarjc { get; set; }

    /// <summary>
    /// Permitir devolución de dinero con cobros hechos en efectivo
    /// </summary>
    public bool DevEfectivo { get; set; }

    /// <summary>
    /// Permitir devolución de dinero con cobros hechos en cheque
    /// </summary>
    public bool DevCheque { get; set; }

    /// <summary>
    /// Permitir devolución de dinero con cobros hechos con tarjetas
    /// </summary>
    public bool DevTarjeta { get; set; }

    /// <summary>
    /// Permitir devolución de dinero con cobros hechos con notas de cédito
    /// </summary>
    public bool DevNcr { get; set; }

    /// <summary>
    /// Permitir devolución de dinero con cobros hechos con vales de alimentación
    /// </summary>
    public bool DevVale { get; set; }

    /// <summary>
    /// Indica la expresion regular usada para el campo teléfono
    /// </summary>
    public string? ExpreRegTelefVal { get; set; }

    /// <summary>
    /// ejemplo de expresion regular para telefono
    /// </summary>
    public string? ExpreRegTelefEjm { get; set; }

    /// <summary>
    /// Indica la expresion regular usada para el campo email
    /// </summary>
    public string? ExpreRegEmailVal { get; set; }

    /// <summary>
    /// ejemplo de expresion regular para email
    /// </summary>
    public string? ExpreRegEmailEjm { get; set; }

    /// <summary>
    /// Tipo de cliente usado como referencia para la consulta de precios
    /// </summary>
    public string TipoCliente { get; set; } = null!;

    /// <summary>
    /// Identificación del nombre del impuesto a mostrar, dependiendo de la configuración regional de la aplicación
    /// </summary>
    public string? EtiquetaImpuesto { get; set; }

    /// <summary>
    /// Logo Empresa
    /// </summary>
    public string? LogoEmpresa { get; set; }

    /// <summary>
    /// Solicitar autorización para devoluciones de dinero en efectivo
    /// </summary>
    public bool AutorizaDevEfect { get; set; }

    /// <summary>
    /// Días máximos para devolución
    /// </summary>
    public int? DiasMaxDev { get; set; }

    /// <summary>
    /// Monto mínimo en devoluciones
    /// </summary>
    public decimal? MontoMinDev { get; set; }

    /// <summary>
    /// Monto máximo en devoluciones
    /// </summary>
    public decimal? MontoMaxDev { get; set; }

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
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador único
    /// </summary>
    public Guid Rowguid { get; set; }

    public bool? FpEfectivoMoneda2 { get; set; }

    public bool? UsoNcrMoneda2 { get; set; }

    public bool? FpChequeMoneda2 { get; set; }

    public decimal? MontoMinChequeMoneda2 { get; set; }

    public bool? FpTarjdMoneda2 { get; set; }

    public decimal? MontoMinTarjdMoneda2 { get; set; }

    public bool? FpDepositoMoneda2 { get; set; }

    public decimal? MontoMinDepositoMoneda2 { get; set; }

    public bool? FpTransferenciaMoneda2 { get; set; }

    public decimal? MontoMinTransferenciaMoneda2 { get; set; }

    public bool? FpTarjcMoneda2 { get; set; }

    public decimal? MontoMinTarjcMoneda2 { get; set; }

    public bool? FpValeMoneda2 { get; set; }

    public decimal? MontoMaxVueltoMoneda2 { get; set; }

    public string? CodCajaMoneda2 { get; set; }

    public string? CoCtaIngrEgrMoneda2 { get; set; }

    public string? CoCtaIngrEgrFacdevMoneda2 { get; set; }

    public string? CoCtaIngrEgrBancoMoneda2 { get; set; }

    public string? CoMoneMoneda2 { get; set; }

    public bool? FpEfectivoMoneda3 { get; set; }

    public bool? UsoNcrMoneda3 { get; set; }

    public bool? FpChequeMoneda3 { get; set; }

    public decimal? MontoMinChequeMoneda3 { get; set; }

    public bool? FpTarjdMoneda3 { get; set; }

    public decimal? MontoMinTarjdMoneda3 { get; set; }

    public bool? FpDepositoMoneda3 { get; set; }

    public decimal? MontoMinDepositoMoneda3 { get; set; }

    public bool? FpTransferenciaMoneda3 { get; set; }

    public decimal? MontoMinTransferenciaMoneda3 { get; set; }

    public bool? FpTarjcMoneda3 { get; set; }

    public decimal? MontoMinTarjcMoneda3 { get; set; }

    public bool? FpValeMoneda3 { get; set; }

    public decimal? MontoMaxVueltoMoneda3 { get; set; }

    public string? CodCajaMoneda3 { get; set; }

    public string? CoCtaIngrEgrMoneda3 { get; set; }

    public string? CoCtaIngrEgrFacdevMoneda3 { get; set; }

    public string? CoCtaIngrEgrBancoMoneda3 { get; set; }

    public string? CoMoneMoneda3 { get; set; }

    public bool FpDeposito { get; set; }

    public bool FpTransferencia { get; set; }

    public decimal? MontoMinDeposito { get; set; }

    public decimal? MontoMinTransferencia { get; set; }

    public string? CoCtaIngrEgrBanco { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrBancoMoneda2Navigation { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrBancoMoneda3Navigation { get; set; }

    public virtual SaCuentaIngEgr CoCtaIngrEgrFacDevNavigation { get; set; } = null!;

    public virtual SaCuentaIngEgr? CoCtaIngrEgrFacdevMoneda2Navigation { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrFacdevMoneda3Navigation { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrMoneda2Navigation { get; set; }

    public virtual SaCuentaIngEgr? CoCtaIngrEgrMoneda3Navigation { get; set; }

    public virtual SaCuentaIngEgr CoCtaIngrEgrNavigation { get; set; } = null!;

    public virtual SaCaja? CodCajaMoneda2Navigation { get; set; }

    public virtual SaCaja? CodCajaMoneda3Navigation { get; set; }

    public virtual SaCaja CodCajaNavigation { get; set; } = null!;
}
