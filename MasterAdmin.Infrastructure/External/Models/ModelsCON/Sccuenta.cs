namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Sccuenta
{
    /// <summary>
    /// Código de la cuenta contable
    /// </summary>
    public string CoCue { get; set; } = null!;

    /// <summary>
    /// Descripción de la cuenta contable.
    /// </summary>
    public string DesCue { get; set; } = null!;

    /// <summary>
    /// Detalle.Identificador de que la cuenta es de movimiento o no.
    /// </summary>
    public bool Detalle { get; set; }

    /// <summary>
    /// Ajuste fiscal .Identificador de que a la cuenta contable se le aplicará el ajuste fiscal.
    /// </summary>
    public bool AjIslr { get; set; }

    /// <summary>
    /// Método del ajuste fiscal.Identificador de el tipo de método que se utilizará para el cálculo de el ajuste: 1(normal), 2(simple) o 3(otro).
    /// </summary>
    public int MeIslr { get; set; }

    /// <summary>
    /// Ajuste DPC10.Identificador de que la cuenta contable se le aplicará el ajuste DPC10.
    /// </summary>
    public bool AjDpc { get; set; }

    /// <summary>
    /// Método para el cálculo del ajuste DPC10.Tipo de método utilizado para el cálculo del ajuste  DPC10:  1(normal), 2(simple) o 3(otro).
    /// </summary>
    public int MeDpc { get; set; }

    /// <summary>
    /// Tipo de cuenta.Tipo de cuenta : 0(Monetario) ,1 (No monetaria).
    /// </summary>
    public int Opciones { get; set; }

    /// <summary>
    /// Saldo inicial.Monto inicial de la cuenta .
    /// </summary>
    public decimal? SaldoIni { get; set; }

    /// <summary>
    /// Saldo anterior.Monto anterior inicial de la cuenta contable .(no se encuentra actualmente en uso).
    /// </summary>
    public decimal Saldan { get; set; }

    /// <summary>
    /// Código del centro de costo.Este campo se relaciona a la tabla SCCENTRO  a través de el campo CO_CEN de la tabla.
    /// </summary>
    public string CentroCo { get; set; } = null!;

    /// <summary>
    /// Moneda adicional.Identificador de que la cuenta contable utilizará moneda adicional.
    /// </summary>
    public bool MonedaAdi { get; set; }

    /// <summary>
    /// Maneja auxiliar. Identificador de que la cuenta contable maneja auxiliares.
    /// </summary>
    public bool ManAux { get; set; }

    /// <summary>
    /// Tipo de auxiliar.Tipos de auxiliar: C(cliente),P(proveedor),O(otro),T(trabajador).
    /// </summary>
    public string? Tipoaux { get; set; }

    /// <summary>
    /// Maneja documento.Identificador de que las cuentas manejan documentos. .
    /// </summary>
    public bool ManDoc { get; set; }

    /// <summary>
    /// Maneja fecha de documento.Identificador de que las cuentas manejan fecha de documento.
    /// </summary>
    public bool ManFecdoc { get; set; }

    /// <summary>
    /// Cuenta de gasto.Identificador de que las cuentas contables  manejan cuentas de gasto .
    /// </summary>
    public bool CueGasto { get; set; }

    /// <summary>
    /// Código de la cuenta de gasto.Este campo se relaciona a la tabla SCGASTOS  a través de el campo CO_GAS de la tabla.
    /// </summary>
    public string? CoGas { get; set; }

    /// <summary>
    /// Maneja atributos 1.Identificador de que se manejan atributo 1.
    /// </summary>
    public bool ManAdi { get; set; }

    /// <summary>
    /// Código del tipo de atributo.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_TAB de la tabla.
    /// </summary>
    public string? CoTab { get; set; }

    /// <summary>
    /// Maneja atributos 2.Identificador de que se manejan atributo 2.
    /// </summary>
    public bool ManAdi2 { get; set; }

    /// <summary>
    /// Código del tipo de atributo 2.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_TAB de la tabla.
    /// </summary>
    public string? CoTab2 { get; set; }

    /// <summary>
    /// Maneja atributos 3.Identificador de que se manejan atributo 3.
    /// </summary>
    public bool ManAdi3 { get; set; }

    /// <summary>
    /// Código del tipo de atributo 3.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_TAB de la tabla.
    /// </summary>
    public string? CoTab3 { get; set; }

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
    /// Inactivo.Identificador de que la cuenta está inactiva.
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Fecha en la que se colocá inactiva una cuenta contable.
    /// </summary>
    public DateTime? FecInac { get; set; }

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

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Cuenta Padre
    /// </summary>
    public string? CoCuepadre { get; set; }

    /// <summary>
    /// Tipo de patrimonio: 1.Capital social y otras cuentas similares 2.Utilidades no distribuidas 3.Otras cuentas de patrimonio
    /// </summary>
    public int TipoPat { get; set; }

    /// <summary>
    /// Campo lögico utilizado para indicar si la cuenta maneja flujo de efectivo.
    /// </summary>
    public bool FlujoEfe { get; set; }

    /// <summary>
    /// Campo lógico utilizado para indicar si la cuenta afecta la posesión monetaria.
    /// </summary>
    public bool AfectaPm { get; set; }

    /// <summary>
    /// Tipo de inventario
    /// </summary>
    public int TipoInv { get; set; }

    /// <summary>
    /// Tipo de IPC empleado en el ajuste fiscal
    /// </summary>
    public int IpcIslr { get; set; }

    /// <summary>
    /// Tipo de IPC empleado en el ajuste por DPC-10
    /// </summary>
    public int IpcDpc { get; set; }

    /// <summary>
    /// Exclusiones fiscales historicas al patrimonio
    /// </summary>
    public bool ExcPat { get; set; }

    /// <summary>
    /// Número de meses por rotación de inventario utilizados para el ajuste por inflación
    /// </summary>
    public int MesesRotacion { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[]? Validador { get; set; }

    public virtual Sccentro CentroCoNavigation { get; set; } = null!;

    public virtual Sccuenta? CoCuepadreNavigation { get; set; }

    public virtual Scgastos? CoGasNavigation { get; set; }

    public virtual Sctiptab? CoTab2Navigation { get; set; }

    public virtual Sctiptab? CoTab3Navigation { get; set; }

    public virtual Sctiptab? CoTabNavigation { get; set; }

    public virtual ICollection<Sccuenta> InverseCoCuepadreNavigation { get; set; } = new List<Sccuenta>();

    public virtual ICollection<ParEmp> ParEmpCoCueExcNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCoCuePatNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuActivoNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuAdicionalNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuAjuste1Navigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuAjusteNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuCapitalNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuPasivoNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuPrimariaNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ParEmp> ParEmpCuSecundariaNavigation { get; set; } = new List<ParEmp>();

    public virtual ICollection<ScAsociarNotaCuenta> ScAsociarNotaCuenta { get; set; } = new List<ScAsociarNotaCuenta>();

    public virtual ICollection<Scactivo> ScactivoCtaActivoNavigation { get; set; } = new List<Scactivo>();

    public virtual ICollection<Scactivo> ScactivoCtaDepactNavigation { get; set; } = new List<Scactivo>();

    public virtual ICollection<Scactivo> ScactivoCtaDepacuNavigation { get; set; } = new List<Scactivo>();

    public virtual ICollection<Scctaint> Scctaint { get; set; } = new List<Scctaint>();

    public virtual ICollection<ScrenCo> ScrenCo { get; set; } = new List<ScrenCo>();

    public virtual ICollection<ScrenMapeo> ScrenMapeo { get; set; } = new List<ScrenMapeo>();

    public virtual ICollection<ScrenMo> ScrenMo { get; set; } = new List<ScrenMo>();

    public virtual ICollection<ScrenPr> ScrenPr { get; set; } = new List<ScrenPr>();
}
