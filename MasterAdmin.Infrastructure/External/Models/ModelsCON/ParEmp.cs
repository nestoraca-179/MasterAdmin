namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ParEmp
{
    /// <summary>
    /// Código de la empresa...
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public bool Importar { get; set; }

    /// <summary>
    /// Integración con Administrativo (Ruta a la empresa)
    /// </summary>
    public string? EmpImp { get; set; }

    /// <summary>
    /// Integracion con Nómina (Ruta a la empresa)
    /// </summary>
    public string? EmpNom { get; set; }

    /// <summary>
    /// Nombre del primer Atributo
    /// </summary>
    public string? Tabla1 { get; set; }

    /// <summary>
    /// Nombre del segundo Atributo
    /// </summary>
    public string? Tabla2 { get; set; }

    /// <summary>
    /// Nombre del tercer Atributo
    /// </summary>
    public string? Tabla3 { get; set; }

    /// <summary>
    /// Cuentas de la empresa (Activo)
    /// </summary>
    public string? CuActivo { get; set; }

    /// <summary>
    /// Cuentas de la empresa(Pasivo)
    /// </summary>
    public string? CuPasivo { get; set; }

    /// <summary>
    /// Cuentas de la empresa (Capital)
    /// </summary>
    public string? CuCapital { get; set; }

    /// <summary>
    /// Cuentas de Reajuste por inflación (Ajuste Fiscal)
    /// </summary>
    public string? CuAjuste { get; set; }

    /// <summary>
    /// Compatibilidad con versiones anteriores
    /// </summary>
    public bool ImporSys { get; set; }

    /// <summary>
    /// Valor 1 en parametros especiales
    /// </summary>
    public string? TempChar1 { get; set; }

    /// <summary>
    /// Valor 2 en parametros especiales
    /// </summary>
    public string? TempChar2 { get; set; }

    /// <summary>
    /// Código para identificar clientes particulares
    /// </summary>
    public int Tempor1 { get; set; }

    /// <summary>
    /// Logo
    /// </summary>
    public byte[]? Logo { get; set; }

    /// <summary>
    /// Fecha del ultimo respaldo
    /// </summary>
    public DateTime? FechaRes { get; set; }

    /// <summary>
    /// Fecha de la ultima reindexación
    /// </summary>
    public DateTime? FecRei { get; set; }

    /// <summary>
    /// Niveles de las Cta
    /// </summary>
    public int Niveles { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 1
    /// </summary>
    public int Niv1 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 2.
    /// </summary>
    public int Niv2 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 3
    /// </summary>
    public int Niv3 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 4
    /// </summary>
    public int Niv4 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 5
    /// </summary>
    public int Niv5 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 6
    /// </summary>
    public int Niv6 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 7
    /// </summary>
    public int Niv7 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 8
    /// </summary>
    public int Niv8 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 9
    /// </summary>
    public int Niv9 { get; set; }

    /// <summary>
    /// Numero digitos de plan de cuentas nivel 10
    /// </summary>
    public int Niv10 { get; set; }

    /// <summary>
    /// caracter de separación de los grupos de las cuentas
    /// </summary>
    public string CarSep { get; set; } = null!;

    /// <summary>
    /// fecha de inicio del ejercicio
    /// </summary>
    public DateTime InicEje { get; set; }

    /// <summary>
    /// Fecha de fin de ejercicio
    /// </summary>
    public DateTime FinEje { get; set; }

    /// <summary>
    /// Fecha del último procesamiento de comprobantes
    /// </summary>
    public DateTime FecCont { get; set; }

    /// <summary>
    /// Fecha de inicio de la contabilidad
    /// </summary>
    public DateTime InicCon { get; set; }

    /// <summary>
    /// Cuando entra en una pantalla entra automaticamente en modo incluir
    /// </summary>
    public bool PEntNew { get; set; }

    /// <summary>
    /// Parametros para la funcion bus_sal (buscar saldo) y optimizar reportes.
    /// </summary>
    public bool PSalRep { get; set; }

    /// <summary>
    /// Maneja inventario permanente
    /// </summary>
    public bool PInvPer { get; set; }

    /// <summary>
    /// Maneja inventario detallado
    /// </summary>
    public bool PInvDet { get; set; }

    /// <summary>
    /// Parámetro lógico extendido(1) para uso de requerimientos adicionales.
    /// </summary>
    public bool Param1 { get; set; }

    /// <summary>
    /// Parámetro lógico extendido(2) para uso de requerimientos adicionales.
    /// </summary>
    public bool Param2 { get; set; }

    /// <summary>
    /// Parámetro lógico extendido (3) para uso de requerimientos adicionales.
    /// </summary>
    public bool Param3 { get; set; }

    /// <summary>
    /// Parámetro lógico extendido(4) para uso de requerimientos adicionales.
    /// </summary>
    public bool Param4 { get; set; }

    /// <summary>
    /// Parámetro lógico extendido(5) para uso de requerimientos adicionales.
    /// </summary>
    public bool Param5 { get; set; }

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
    /// Parámetro alfanúmerico extendido(3) para uso de requerimientos adicionales.
    /// </summary>
    public string? TempChar3 { get; set; }

    /// <summary>
    /// Parámetro alfanúmerico extendido(4) para uso de requerimientos adicionales.
    /// </summary>
    public string? TempChar4 { get; set; }

    /// <summary>
    /// Parámetro alfanúmerico extendido(5) para uso de requerimientos adicionales.
    /// </summary>
    public string? TempChar5 { get; set; }

    /// <summary>
    /// Parámetro alfanúmerico extendido(6) para uso de requerimientos adicionales.
    /// </summary>
    public string? TempChar6 { get; set; }

    /// <summary>
    /// Parámetro alfanúmerico extendido(7) para uso de requerimientos adicionales.
    /// </summary>
    public string? TempChar7 { get; set; }

    /// <summary>
    /// Parámetro alfanúmerico extendido(8) para uso de requerimientos adicionales.
    /// </summary>
    public string? TempChar8 { get; set; }

    /// <summary>
    /// Para futuras implementaciones
    /// </summary>
    public int CfxgNum { get; set; }

    /// <summary>
    /// Parámetro DateTime extendido(1) para uso de requerimientos adicionales.
    /// </summary>
    public DateTime? TempFech { get; set; }

    /// <summary>
    /// Cuenta utilidad no distribuida ( DPC-10 )
    /// </summary>
    public string? CuAjuste1 { get; set; }

    /// <summary>
    /// Cuenta de orden primario
    /// </summary>
    public string? CuPrimaria { get; set; }

    /// <summary>
    /// Cuenta de orden secundario
    /// </summary>
    public string? CuSecundaria { get; set; }

    /// <summary>
    /// Parámetro númerico extendido(8) para uso de requerimientos adicionales.
    /// </summary>
    public int TempNum { get; set; }

    /// <summary>
    /// Código de la moneda base que se maneja en la empresa
    /// </summary>
    public string? Moneda { get; set; }

    /// <summary>
    /// Cuentas de la empresa (Reales adicionales)
    /// </summary>
    public string? CuAdicional { get; set; }

    /// <summary>
    /// Cuenta de actualización de patrimonio(Ajuste Fiscal)
    /// </summary>
    public string? CoCuePat { get; set; }

    /// <summary>
    /// Cuenta de exclusión fiscal  ( Ajuste Fiscal )
    /// </summary>
    public string? CoCueExc { get; set; }

    /// <summary>
    /// Número de la versión
    /// </summary>
    public string? NumVer { get; set; }

    /// <summary>
    /// Mes de la declaración
    /// </summary>
    public string? MesDec { get; set; }

    /// <summary>
    /// Unidades tributarias limite para la declaración
    /// </summary>
    public decimal LimiteUt { get; set; }

    /// <summary>
    /// Porcentaje neto
    /// </summary>
    public decimal PorcNeto { get; set; }

    /// <summary>
    /// Impuesto liquidable 1
    /// </summary>
    public decimal ImpLiq1 { get; set; }

    /// <summary>
    /// Impuesto liquidable 2
    /// </summary>
    public decimal ImpLiq2 { get; set; }

    /// <summary>
    /// Tipo de tarifa para I.S.R.L.
    /// </summary>
    public int CoTar { get; set; }

    /// <summary>
    /// Porcentaje de RAR23
    /// </summary>
    public decimal PorcRar23 { get; set; }

    /// <summary>
    /// Ruta donde se encuentra el sevidor Administrativo
    /// </summary>
    public string? EmpImpName { get; set; }

    /// <summary>
    /// Ruta donde se encuentra el sevidor de Nomina
    /// </summary>
    public string? EmpNomName { get; set; }

    /// <summary>
    /// Nombre del servidor donde se encuentra el Administrativo
    /// </summary>
    public string? ServerAdmin { get; set; }

    /// <summary>
    /// Nombre del servidor donde se encuentra Nomina
    /// </summary>
    public string? ServerNomi { get; set; }

    public bool Admin80 { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Sccuenta? CoCueExcNavigation { get; set; }

    public virtual Sccuenta? CoCuePatNavigation { get; set; }

    public virtual Sccuenta? CuActivoNavigation { get; set; }

    public virtual Sccuenta? CuAdicionalNavigation { get; set; }

    public virtual Sccuenta? CuAjuste1Navigation { get; set; }

    public virtual Sccuenta? CuAjusteNavigation { get; set; }

    public virtual Sccuenta? CuCapitalNavigation { get; set; }

    public virtual Sccuenta? CuPasivoNavigation { get; set; }

    public virtual Sccuenta? CuPrimariaNavigation { get; set; }

    public virtual Sccuenta? CuSecundariaNavigation { get; set; }

    public virtual Scmoneda? MonedaNavigation { get; set; }
}
