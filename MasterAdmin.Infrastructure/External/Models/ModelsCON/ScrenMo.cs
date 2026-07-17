namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScrenMo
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
    /// Documento de referencia.Número de documento físico asociado a el renglón.
    /// </summary>
    public string? Docref { get; set; }

    /// <summary>
    /// Código de la cuenta.Este campo se relaciona a la tabla SCCUENTA  a través de el campo CO_CUE de la tabla.
    /// </summary>
    public string CoCue { get; set; } = null!;

    /// <summary>
    /// Código de centro de costo.Este campo se relaciona a la tabla SCCENTRO  a través de el campo CO_CEN de la tabla.
    /// </summary>
    public string CoCen { get; set; } = null!;

    /// <summary>
    /// Código de la moneda.Este campo se relaciona a la tabla SCMONEDA  a través de el campo CO_MONE de la tabla.
    /// </summary>
    public string CoMone { get; set; } = null!;

    /// <summary>
    /// Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o AN(anticipo).
    /// </summary>
    public decimal Tasa { get; set; }

    /// <summary>
    /// Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o AN(anticipo).
    /// </summary>
    public string? TipoDoc { get; set; }

    /// <summary>
    /// Código del auxiliar.Este campo se relaciona a la tabla SCAUX  a través de el campo CO_AUX de la tabla.
    /// </summary>
    public string? CoAux { get; set; }

    /// <summary>
    /// Código del atributo.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.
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
    /// Valor lógico que determina si el renglon afecta el flujo de efectivo
    /// </summary>
    public bool AfectaEfectivo { get; set; }

    /// <summary>
    /// Valor lógico que determina si el monto no afecta el flujo de efectivo.
    /// </summary>
    public decimal MontoNoEfectivo { get; set; }

    /// <summary>
    /// Afecta la posición monetaria. Valores: Si/No.
    /// </summary>
    public bool AfectaPm { get; set; }

    /// <summary>
    /// Monto que afecta la posición monetaria.
    /// </summary>
    public decimal MontoExcPm { get; set; }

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

    public virtual Sccentro CoCenNavigation { get; set; } = null!;

    public virtual Sccuenta CoCueNavigation { get; set; } = null!;

    public virtual Scmoneda CoMoneNavigation { get; set; } = null!;

    public virtual Scmodelo CompNumNavigation { get; set; } = null!;

    public virtual Scgastos? CuGastoNavigation { get; set; }

    public virtual Sctipdoc? TipoDocNavigation { get; set; }
}
