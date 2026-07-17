namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScrenCo
{
    /// <summary>
    /// Número del comprobante.
    /// </summary>
    public int CompNum { get; set; }

    /// <summary>
    /// Fecha de emisión del comprobante.
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Número de renglón.
    /// </summary>
    public int RengNum { get; set; }

    /// <summary>
    /// Campo calculado (No actualizable) que representa el mes de emision del comprobante.
    /// </summary>
    public int? Mes { get; set; }

    /// <summary>
    /// Campo calculado (No actualizable) que representa el anio de emision del comprobante.
    /// </summary>
    public int? Anho { get; set; }

    /// <summary>
    /// Monto por el haber del renglón.
    /// </summary>
    public decimal MontoH { get; set; }

    /// <summary>
    /// Monto por el debe del renglón.
    /// </summary>
    public decimal MontoD { get; set; }

    /// <summary>
    /// Descripción del renglón.
    /// </summary>
    public string? Descri { get; set; }

    /// <summary>
    /// Documento de referencia.Número de documento físico relacionado con el renglón.
    /// </summary>
    public string? Docref { get; set; }

    /// <summary>
    /// Fecha del documento renglon de comprobante
    /// </summary>
    public DateTime? FecDoc { get; set; }

    /// <summary>
    /// Código de la cuenta.Este campo se relaciona a la tabla SCCUENTA a través de el campo CO_CUE de la tabla.
    /// </summary>
    public string CoCue { get; set; } = null!;

    /// <summary>
    /// Código de centro de costo.Este campo se relaciona a la tabla SCCENTRO a través de el campo CO_CEN de la tabla.
    /// </summary>
    public string CoCen { get; set; } = null!;

    /// <summary>
    /// Código de la moneda.Este campo se relaciona a la tabla SCMONEDA a través de el campo CO_MONE de la tabla.
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Tasa de cambio.
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o  AN(anticipo).
    /// </summary>
    public string? TipoDoc { get; set; }

    /// <summary>
    /// Código del auxiliar.Este campo se relaciona a la tabla SCAUXILI  a través de el campo CO_AUX de la tabla.
    /// </summary>
    public string? CoAux { get; set; }

    /// <summary>
    /// Código del atributo.Este campo se relaciona a la tabla SNTABADI a través de el campo CO_ADI de la tabla.
    /// </summary>
    public string? CoAdi { get; set; }

    /// <summary>
    /// Código del atributo2.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.
    /// </summary>
    public string? CoAdi2 { get; set; }

    /// <summary>
    /// Código del atributo 3.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.
    /// </summary>
    public string? CoAdi3 { get; set; }

    /// <summary>
    /// Código de la cuenta de gasto.Este campo se relaciona a la tabla SCGASTOS  a través de el campo CU_GASTO de la tabla.
    /// </summary>
    public string? CuGasto { get; set; }

    /// <summary>
    /// Código del activo. Este campo se relaciona a la tabla SCACTIVO  a través de el campo CO_ACTI de la tabla.
    /// </summary>
    public string? CoActi { get; set; }

    /// <summary>
    /// Fecha de Inicio de la depreciación del Activo.
    /// </summary>
    public DateTime? FecIniDep { get; set; }

    /// <summary>
    /// Reglas de integracion
    /// </summary>
    public string? Regla { get; set; }

    /// <summary>
    /// Fecha inicio de depreciación. 
    /// </summary>
    public DateTime? FecDesde { get; set; }

    /// <summary>
    /// Fecha fin de depreciación. 
    /// </summary>
    public DateTime? FecHasta { get; set; }

    /// <summary>
    /// Es la diferencia entre el monto del renglón y el monto efectivo. Por defecto es cero y se actualiza por renglones de comprobantes diario y por el proceso de ajuste tanto para fiscal como para DPC-10. En el caso de ajuste se guarda el monto no efectivo ajustado (Por JCR)
    /// </summary>
    public decimal MontoNoEfectivo { get; set; }

    /// <summary>
    /// Para futuras implementaciones
    /// </summary>
    public decimal MontoFis { get; set; }

    /// <summary>
    /// Para futuras implementaciones
    /// </summary>
    public decimal MontoDpc { get; set; }

    /// <summary>
    /// afecta la posición monetaria. Valores: Si/No.
    /// </summary>
    public bool AfectaPm { get; set; }

    /// <summary>
    /// Es la diferencia entre el monto del renglón y el monto que afecta la posición monetaria. Por defecto es cero y se actualiza por renglones de comprobantes diario y por el proceso de ajuste tanto para fiscal como para DPC-10. En el caso de ajuste se guarda el monto de exclusión ajustado (Por JCR)
    /// </summary>
    public decimal MontoExcPm { get; set; }

    /// <summary>
    /// valor de la sucursal. Por defecto “Todos” y guarda null en el campo.
    /// </summary>
    public string? CoSucu { get; set; }

    /// <summary>
    /// valor del contrato. Por defecto “Todos” y guarda null en el campo.
    /// </summary>
    public string? CoCont { get; set; }

    /// <summary>
    /// Indica si se modifica el patrimonio neto. Valores: Si/No.
    /// </summary>
    public bool VarPatri { get; set; }

    /// <summary>
    /// Campo lógico que indica si el renglon afecta el flujo de efectivo
    /// </summary>
    public bool AfectaEfectivo { get; set; }

    /// <summary>
    /// Número de comprobante que generó el ajuste por inflación.
    /// </summary>
    public int? CompNumAju { get; set; }

    /// <summary>
    /// Fecha del comprobante que generó el ajuste por inflación.
    /// </summary>
    public DateTime? FecEmisAju { get; set; }

    /// <summary>
    /// Número de renglón del comprobante que generó el ajuste por inflación.
    /// </summary>
    public int? RengNumAju { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo8 { get; set; }

    public virtual Scactivo? CoActiNavigation { get; set; }

    public virtual Sccentro CoCenNavigation { get; set; } = null!;

    public virtual Sccuenta CoCueNavigation { get; set; } = null!;

    public virtual Scmoneda CoMoneNavigation { get; set; } = null!;

    public virtual Scgastos? CuGastoNavigation { get; set; }

    public virtual Sccompro Sccompro { get; set; } = null!;

    public virtual Sctipdoc? TipoDocNavigation { get; set; }
}
