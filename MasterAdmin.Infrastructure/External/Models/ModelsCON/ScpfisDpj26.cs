namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScpfisDpj26
{
    /// <summary>
    /// Código de la planilla
    /// </summary>
    public string CoPlan { get; set; } = null!;

    /// <summary>
    /// Descripción de la planilla
    /// </summary>
    public string? DesPlan { get; set; }

    /// <summary>
    /// Fecha de emisión de la planilla
    /// </summary>
    public DateTime? FecEmisPlan { get; set; }

    /// <summary>
    /// (01) Razón Social (Datos del Contribuyente)
    /// </summary>
    public string? RazSoc { get; set; }

    public DateTime? FecIniPerPag { get; set; }

    public DateTime? FecFinPerPag { get; set; }

    /// <summary>
    /// (23) Efectivo (forma de Pago en Planilla de Pago)
    /// </summary>
    public decimal? PagoEfectivo { get; set; }

    /// <summary>
    /// (23) Bonos de Exportación(forma de Pago en Planilla de Pago)
    /// </summary>
    public decimal? PagoBonoExp { get; set; }

    /// <summary>
    /// (23) Certificado de Reintegro (forma de Pago en Planilla de Pago)
    /// </summary>
    public decimal? PagoCertTrib { get; set; }

    /// <summary>
    /// (23) Bonos de la Deuda Pública (forma de Pago en Planilla de Pago)
    /// </summary>
    public decimal? PagoBonoDpn { get; set; }

    /// <summary>
    /// (23) Cheque de Gerencia (forma de Pago en Planilla de Pago)
    /// </summary>
    public decimal? PagoCheqGer { get; set; }

    public string? NumSerialLiqui { get; set; }

    /// <summary>
    /// Fecha de Declaración
    /// </summary>
    public DateTime? FechaDeclaracion { get; set; }

    public decimal? ImpSobrRentaPerJuri { get; set; }

    public decimal? ImpEmprHidrocarburos { get; set; }

    public decimal? ImpEmprMineras { get; set; }

    /// <summary>
    /// Ciudad (Planilla Forma de Pago)
    /// </summary>
    public string? Ciudad { get; set; }

    /// <summary>
    /// N° de planilla de la declaración anterior
    /// </summary>
    public string? NumPlanilla { get; set; }

    /// <summary>
    /// NIT
    /// </summary>
    public string? Nit { get; set; }

    /// <summary>
    /// RIF
    /// </summary>
    public string? Rif { get; set; }

    /// <summary>
    /// (15) Fecha de inicio del Ejercicio Gravable
    /// </summary>
    public DateTime? FecEjerGvbD { get; set; }

    /// <summary>
    /// (16) Fecha final Ejercicio Gravable
    /// </summary>
    public DateTime? FecEjerGvbH { get; set; }

    public string? TipoPer { get; set; }

    /// <summary>
    /// (06) Dirección o Domicilio Fiscal (Datos del Contribuyente)
    /// </summary>
    public string? DirFis { get; set; }

    /// <summary>
    /// Estado
    /// </summary>
    public string? Estado { get; set; }

    public string? CoGeo { get; set; }

    /// <summary>
    /// Zona Postal
    /// </summary>
    public string? ZonPos { get; set; }

    /// <summary>
    /// Teléfono
    /// </summary>
    public string? Telefono { get; set; }

    public string? ActEco { get; set; }

    public string? CoCiiu { get; set; }

    /// <summary>
    /// Domicilio
    /// </summary>
    public bool DomicEnElPais { get; set; }

    public bool RentExe { get; set; }

    public bool BaseFijaVzla { get; set; }

    public bool SocSinLucros { get; set; }

    /// <summary>
    /// Numero de Resolución
    /// </summary>
    public string? NumResol { get; set; }

    /// <summary>
    /// Fecha de Resolución
    /// </summary>
    public DateTime? FecResol { get; set; }

    public string? TipoSociedad { get; set; }

    /// <summary>
    /// Nombre del Representante Legal
    /// </summary>
    public string? NombreRl { get; set; }

    /// <summary>
    /// RIF del Representante Legal
    /// </summary>
    public string? RifRl { get; set; }

    /// <summary>
    /// NIT del Representante Legal
    /// </summary>
    public string? NitRl { get; set; }

    /// <summary>
    /// Cedula de Identidad del Representante Legal
    /// </summary>
    public string? CiRl { get; set; }

    /// <summary>
    /// Nacionalidad del Representante Legal 
    /// </summary>
    public bool CiRlVeneOExtr { get; set; }

    /// <summary>
    /// Dirección Fiscal del Representante Legal
    /// </summary>
    public string? DirFisRl { get; set; }

    /// <summary>
    /// Ciudad (Representante Legal)
    /// </summary>
    public string? CiudadRl { get; set; }

    /// <summary>
    /// Estado (Representante Legal)
    /// </summary>
    public string? EstadoRl { get; set; }

    /// <summary>
    /// Telefono  (Representante Legal)
    /// </summary>
    public string? TelefonoRl { get; set; }

    /// <summary>
    /// Cédula de Identidad del Contador
    /// </summary>
    public string? CiCont { get; set; }

    /// <summary>
    /// Numero de registro en el colegio de contadores de Vzla
    /// </summary>
    public string? CpcCont { get; set; }

    /// <summary>
    /// Nombre del contador
    /// </summary>
    public string? NombreCont { get; set; }

    /// <summary>
    /// Fuente Territorial: Enriquecimiento Neto con Tarifa No. 2
    /// </summary>
    public decimal? FtEnriqueNet2 { get; set; }

    /// <summary>
    /// Fuente Territorial: Pérdidas Años Anteriores con Tarifa No. 2
    /// </summary>
    public decimal? FtPerdAntes2 { get; set; }

    /// <summary>
    /// (178) Fuente Territorial:Enriquecimiento Gravable con tarifa No.2 (Fuente Territorial:Enriquecimiento neto - Fuente Territorial:Pérdidas años anteriores) 
    /// </summary>
    public decimal? FtEnriGrav2 { get; set; }

    /// <summary>
    /// (401) Fuente Extra Territorial:Enriquecimiento Gravable o pérdida fiscal con tarifa No.2  
    /// </summary>
    public decimal? FetEnriNeto2 { get; set; }

    /// <summary>
    /// (431) Renta Neta Mundial Gravable o pérdida Fiscal con tarifa No.2
    /// </summary>
    public decimal? RenNetMundGrav2 { get; set; }

    /// <summary>
    /// (185) Impuesto determinado según tarifa No.2 y Gravable con Tarifa No.2
    /// </summary>
    public decimal? ImpDetSegunTarifa22 { get; set; }

    /// <summary>
    /// Fuente Territorial: Enriquecimiento Neto con Tarifa No. 3
    /// </summary>
    public decimal? FtEnriqueNet3 { get; set; }

    /// <summary>
    /// Fuente Territorial: Pérdidas Años Anteriores con Tarifa No. 3
    /// </summary>
    public decimal? FtPerdAntes3 { get; set; }

    /// <summary>
    /// (170) Fuente Territorial:Enriquecimiento Gravable con tarifa No.3 
    /// </summary>
    public decimal? FtEnriGrav3 { get; set; }

    /// <summary>
    /// (406) Fuente Extra Territorial:Enriquecimiento Gravable o pérdida fiscal con tarifa No.3
    /// </summary>
    public decimal? FetEnriNeto3 { get; set; }

    /// <summary>
    /// Renta Neta Mundial Gravable o pérdida Fiscal con tarifa No.3
    /// </summary>
    public decimal? RenNetMundGrav3 { get; set; }

    /// <summary>
    /// Impuesto determinado según tarifa No.2 y Gravable con tarifa No.3
    /// </summary>
    public decimal? ImpDetSegunTarifa23 { get; set; }

    /// <summary>
    /// (441) Impuesto acreditable pagado en el exterior gravable con tarifa No.2
    /// </summary>
    public decimal? ImpAcrePagExt2 { get; set; }

    /// <summary>
    /// Impuesto acreditable pagado en el exterior gravable con tarifa No.3
    /// </summary>
    public decimal? ImpAcrePagExt3 { get; set; }

    /// <summary>
    /// (442) Total Impuesto Determinado gravable con tarifa No.3
    /// </summary>
    public decimal? TotalImpDeter3 { get; set; }

    /// <summary>
    /// (445) Fuente Territorial: Enriquecimiento Gravable (Base Imponible)
    /// </summary>
    public decimal? FtEnriGravBi { get; set; }

    /// <summary>
    /// (455) Fuente territorial: Ganancias fortuitas en especies (Base Imponible)
    /// </summary>
    public decimal? FtGanForEspeBi { get; set; }

    /// <summary>
    /// (460) Fuente Extra Territorial: Enriquecimiento Gravable (Base Imponible)
    /// </summary>
    public decimal? FetEnriGravBi { get; set; }

    /// <summary>
    /// (465) Fuente Extra territorial: Dividendos mineros (Base Imponible)
    /// </summary>
    public decimal? FetDivMinerosBi { get; set; }

    /// <summary>
    /// (470) Fuente Extra territorial: Dividendos petroleros (Base Imponible)
    /// </summary>
    public decimal? FetDivPetroBi { get; set; }

    /// <summary>
    /// (475) Fuente Extra territorial: Otros dividendos  (Base Imponible)
    /// </summary>
    public decimal? FetOtrosDivBi { get; set; }

    /// <summary>
    /// (480) Fuente Extra territorial: Ganancias fortuitas (Base Imponible)
    /// </summary>
    public decimal? FetGanForBi { get; set; }

    /// <summary>
    /// (446) Fuente territorial: Enriquesimiento gravable (Impuesto Base Territorial)
    /// </summary>
    public decimal? FtEnriGravIba { get; set; }

    /// <summary>
    /// (456) Fuente territorial: Ganancias fortuitas en especies (Impuesto Base Territorial)
    /// </summary>
    public decimal? FtGanForEspeIba { get; set; }

    /// <summary>
    /// (461) Fuente  Extra Territorial: Enriquesimiento gravable (Impuesto Base Territorial)
    /// </summary>
    public decimal? FetEnriGravIba { get; set; }

    /// <summary>
    /// (466) Fuente Extra Territorial: Dividendos Mineros (Impuesto Base Territorial)
    /// </summary>
    public decimal? FetDivMinerosIba { get; set; }

    /// <summary>
    /// (471) Fuente Extra Territorial: Dividendos Petroleros (Impuesto Base Territorial)
    /// </summary>
    public decimal? FetDivPetroIba { get; set; }

    /// <summary>
    /// (476) Fuente Extra Territorial: Otros Dividendos (Impuesto Base Territorial)
    /// </summary>
    public decimal? FetOtrosDivIba { get; set; }

    /// <summary>
    /// (481) Fuente Extra Territorial: Ganancias Fortiutas (Impuesto Base Territorial)
    /// </summary>
    public decimal? FetGanForIba { get; set; }

    /// <summary>
    /// Fuente Territorial: Enriquesimiento gravable (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FtEnriGravIap { get; set; }

    /// <summary>
    /// Fuente Territorial: Ganancias Fortuitas en especies (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FtGanForEspeIap { get; set; }

    /// <summary>
    /// (462) Fuente Extra Territorial: Enriquesimiento gravable (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FetEnriGravIap { get; set; }

    /// <summary>
    /// (467) Fuente Extra Territorial: Dividendos mineros (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FetDivMinerosIap { get; set; }

    /// <summary>
    /// (472) Fuente Extra Territorial: Dividendos Petroleros (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FetDivPetroIap { get; set; }

    /// <summary>
    /// (477) Fuente Extra Territorial: Otros Dividendos (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FetOtrosDivIap { get; set; }

    /// <summary>
    /// (482) Fuente Extra Territorial: Ganancias Fortuitas (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? FetGanForIap { get; set; }

    /// <summary>
    /// (448) Fuente Territorial: Enriquesimiento gravable (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FtEnriGravIpp { get; set; }

    /// <summary>
    /// (295) Fuente Territorial: Ganancias fortuitas en especies (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FtGanForEspeIpp { get; set; }

    /// <summary>
    /// (463) Fuente Extra Territorial: Enriquesimiento gravable (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FetEnriGravIpp { get; set; }

    /// <summary>
    /// (468) Fuente Extra Territorial: Dividendos Mineros (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FetDivMinerosIpp { get; set; }

    /// <summary>
    /// (473) Fuente Extra Territorial: Dividendos Pëtroleros (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FetDivPetroIpp { get; set; }

    /// <summary>
    /// (478) Fuente Extra Territorial: Otros dividendos (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FetOtrosDivIpp { get; set; }

    /// <summary>
    /// (483) Fuente Extra Territorial: Ganancias Fortuitas (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? FetGanForIpp { get; set; }

    /// <summary>
    /// (489) Total impuesto proporcional
    /// </summary>
    public decimal? TotalImpProp { get; set; }

    /// <summary>
    /// (389) Total Impuesto autoliquidado ante de los anticipos
    /// </summary>
    public decimal? TotalImpAutoliq { get; set; }

    /// <summary>
    /// (211) Rebajas por Inversiones (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? RebInverIap { get; set; }

    /// <summary>
    /// (234) Otras Rebajas (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? OtrasRebajasIap { get; set; }

    /// <summary>
    /// Rebajas por Inversiones (Impuesto Proporcional a pagar)
    /// </summary>
    public decimal? RebInverIpp { get; set; }

    /// <summary>
    /// Otras Rebajas (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? OtrasRebajasIpp { get; set; }

    /// <summary>
    /// (866) Total Rebajas
    /// </summary>
    public decimal? TotalRebajas { get; set; }

    /// <summary>
    /// (220) Total Impuesto del ejercicio
    /// </summary>
    public decimal? TotalImpEjer { get; set; }

    public decimal? ImpEjerIgualCero { get; set; }

    /// <summary>
    /// (221) Impuestos Retenidos en el ejercicio (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? ImpRetEjerIap { get; set; }

    /// <summary>
    /// (230) Anticipo por enajenación de Inmuebles (Impuesto acreditable Pagado)
    /// </summary>
    public decimal? AntiEnajeInmuIap { get; set; }

    /// <summary>
    /// (231) Anticipo de Impuestos Declaración Estimada.(Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? AntiImpDeclEstiIap { get; set; }

    /// <summary>
    /// (233) Impuesto Pagado en Declaración Sustituída (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? ImpPagDeclSustiIap { get; set; }

    /// <summary>
    /// Impuestos Retenidos en el ejercicio (Impuesto Proporcional a pagar)
    /// </summary>
    public decimal? ImpRetEjerIpp { get; set; }

    /// <summary>
    /// Anticipo por enajenación de Inmuebles (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? AntiEnajeInmuIpp { get; set; }

    /// <summary>
    /// Anticipo de Impuestos Declaración Estimada. (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? AntiImpDeclEstiIpp { get; set; }

    /// <summary>
    /// Impuesto Pagado en Declaración Sustituída (Impuesto proporcional a Pagar)
    /// </summary>
    public decimal? ImpPagDeclSustiIpp { get; set; }

    /// <summary>
    /// (291) Total Anticipos
    /// </summary>
    public decimal? TotalAnti { get; set; }

    /// <summary>
    /// (290) Total Impuesto
    /// </summary>
    public decimal? TotalImp { get; set; }

    /// <summary>
    /// (297) Crédito del ejercicio
    /// </summary>
    public decimal? CrediEjer { get; set; }

    /// <summary>
    /// (242) Crédito de impuesto a los Activos Empresariales Acumulados (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? CredImpActiEmprAcuIap { get; set; }

    /// <summary>
    /// (243) Créditos de impuesto a los Activos Empresariales Aplicable en el ejercicio (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? CredImpAeAEjerIap { get; set; }

    /// <summary>
    /// Total Impuesto después de aplicar créditos de Activos empresariales (Impuesto Acreditable a Pagar)
    /// </summary>
    public decimal? TotalImpDespDeCredIap { get; set; }

    /// <summary>
    /// (245) Créditos de impuestos a los Activos empresariales Transladable para el ejercicio siguiente (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? CredImpTraslaEjerIap { get; set; }

    /// <summary>
    /// (8) Crédito de impuesto a los Activos Empresariales Acumulados (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? CredImpActiEmprAcuIpp { get; set; }

    /// <summary>
    /// Créditos de impuesto a los Activos Empresariales Aplicable en el ejercicio (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? CredImpAeAEjerIpp { get; set; }

    /// <summary>
    /// (244) Total Impuesto después de aplicar créditos de Activos empresariales (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? TotalImpDespDeCredIpp { get; set; }

    /// <summary>
    /// (5) Créditos de impuestos a los Activos empresariales Transladable para el ejercicio siguiente (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? CredImpTraslaEjerIpp { get; set; }

    /// <summary>
    /// (249) Impuesto Pagado en Exceso a Rebajar (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? TotalImpPagExceSincompenIap { get; set; }

    /// <summary>
    /// (241) Total impuesto Pagado en exceso de años anteriores (Impuesto Acreditable Pagado)
    /// </summary>
    public decimal? ImpPagExceACompenIap { get; set; }

    /// <summary>
    /// (355) Total Impuesto a Pagar, antes de las compensaciones (Impuesto Proporcional a Pagar)
    /// </summary>
    public decimal? TotalImpPagExceSincompenIpp { get; set; }

    /// <summary>
    /// Total impuesto Pagado en exceso de años anteriores (Impuesto Porporcional a Pagar)
    /// </summary>
    public decimal? ImpPagExceACompenIpp { get; set; }

    /// <summary>
    /// (90) Total Impuesto a Pagar despues de las Compensaciones
    /// </summary>
    public decimal? TotalImpPagarDespComp { get; set; }

    /// <summary>
    /// (87) Impuesto Pagado en Exceso no compensado
    /// </summary>
    public decimal? ImpPagExceNocompen { get; set; }

    /// <summary>
    /// (901) Saldos a Reajustar (Activo fijo)
    /// </summary>
    public decimal? SaldosReajuAf { get; set; }

    /// <summary>
    /// (912) Reajustes por inflación (Activo fijo)
    /// </summary>
    public decimal? ReajuXInflaAf { get; set; }

    /// <summary>
    /// (902) Saldos a Reajustar (Inventarios)
    /// </summary>
    public decimal? SaldosReajuI { get; set; }

    /// <summary>
    /// (913) Reajustes por inflación (Inventarios)
    /// </summary>
    public decimal? ReajuXInflaI { get; set; }

    /// <summary>
    /// (903) Saldos a Reajustar (Cuentas por cobrar Reajustables)
    /// </summary>
    public decimal? SaldosReajuCxc { get; set; }

    /// <summary>
    /// (914) Reajustes por inflación (Cuentas por Cobrar Reajustable)
    /// </summary>
    public decimal? ReajuXInflaCxc { get; set; }

    /// <summary>
    /// (904) Saldos a Reajustar (Otros No Monetarios)
    /// </summary>
    public decimal? SaldosReajuOnm1 { get; set; }

    /// <summary>
    /// (915) Reajustes por inflación (Otros No Monetarios)
    /// </summary>
    public decimal? ReajuXInflaOnm1 { get; set; }

    /// <summary>
    /// (916) Total Reajuste por Inflación (Activos No Monetarios)
    /// </summary>
    public decimal? TotalReajuXInfla1 { get; set; }

    /// <summary>
    /// (921) Saldos a Reajustar (Cuentas por Pagar Reajustable)
    /// </summary>
    public decimal? SaldosReajuCxp { get; set; }

    /// <summary>
    /// (932) Reajustes por inflación (Cuentas Por Pagar Reajustable)
    /// </summary>
    public decimal? ReajuXInflaCxp { get; set; }

    /// <summary>
    /// (922) Saldos a Reajustar (Corto plazo Reajustable)
    /// </summary>
    public decimal? SaldosReajuCpr { get; set; }

    /// <summary>
    /// (933) Reajustes por inflación (Corto Plazo Reajustable)
    /// </summary>
    public decimal? ReajuXInflaCpr { get; set; }

    /// <summary>
    /// (923) Saldos a Reajustar (Largp Plazo Reajustable)
    /// </summary>
    public decimal? SaldosReajuLpr { get; set; }

    /// <summary>
    /// (934) Reajustes por inflación (Largo Plazo Reajustable)
    /// </summary>
    public decimal? ReajuXInflaLpr { get; set; }

    /// <summary>
    /// (924) Saldos a Reajustar (Otros no monetarios, Pasivos No Monetarios)
    /// </summary>
    public decimal? SaldosReajuOnm2 { get; set; }

    /// <summary>
    /// (935) Reajustes por inflación (Otros No monetarios, Pasivos No monetarios)
    /// </summary>
    public decimal? ReajuXInflaOnm2 { get; set; }

    /// <summary>
    /// (936) Total Reajuste por Inflación (Pasivos no monetarios)
    /// </summary>
    public decimal? TotalReajuXInfla2 { get; set; }

    /// <summary>
    /// (943) Saldos a Reajustar (Patrimonio Neto Inicial)
    /// </summary>
    public decimal? SaldosReajuPni { get; set; }

    /// <summary>
    /// (854) Reajustes por inflación (Patrimonio Neto Inicial)
    /// </summary>
    public decimal? ReajuXInflaPni { get; set; }

    /// <summary>
    /// (944) Saldos a Reajustar (Aumentos)
    /// </summary>
    public decimal? SaldosReajuA { get; set; }

    /// <summary>
    /// (955) Reajustes por inflación (Aumentos)
    /// </summary>
    public decimal? ReajuXInflaA { get; set; }

    /// <summary>
    /// (945) Saldos a Reajustar (Disminuciones)
    /// </summary>
    public decimal? SaldosReajuD { get; set; }

    /// <summary>
    /// (956) Reajustes por inflación (Disminuciones)
    /// </summary>
    public decimal? ReajuXInflaD { get; set; }

    /// <summary>
    /// (957) Total Reajuste por Inflación (Patrimonio Neto)
    /// </summary>
    public decimal? TotalReajuXInfla3 { get; set; }

    /// <summary>
    /// Total Reajuste Por Inflación del ejercicio
    /// </summary>
    public decimal? TotalReajInfEjer { get; set; }

    /// <summary>
    /// (701) Exportaciones (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? Exportaciones { get; set; }

    /// <summary>
    /// (702)Ventas Brutas al sector Publico  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? VentasBrutSecPub { get; set; }

    /// <summary>
    /// (703) Ventas Brutas al sector Privado (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? VentasBrutSecPri { get; set; }

    /// <summary>
    /// (704) Venta de Inmuebles (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? VentasInmCred { get; set; }

    /// <summary>
    /// (705) Regalias No Mineras y analogas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? RegNoMinerasAnalo { get; set; }

    /// <summary>
    /// (706) Regalias Minerales y Participaciones analogas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? RegMinerPartiAnalo { get; set; }

    /// <summary>
    /// (707) Intereses sobre Créditos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? InteSobrCred { get; set; }

    /// <summary>
    /// (708) Arrendamientos y subarrendamientos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ArrendSubarrend { get; set; }

    /// <summary>
    /// (709) Otros Ingresos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? OtrosIngresos { get; set; }

    /// <summary>
    /// (710) Menos: Devoluciones, Rebajas y Descuentos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosDevRebDesc { get; set; }

    /// <summary>
    /// (711) Total Ingresos Netos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalIngrNetos { get; set; }

    /// <summary>
    /// (712) Inventario Inicial (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? InveIni { get; set; }

    /// <summary>
    /// (713) Compras Netas Nacionales (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? CompNetNac { get; set; }

    /// <summary>
    /// (714) Compras Netas Exterior (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? CompNetExt { get; set; }

    /// <summary>
    /// (715) Total compras Netas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalCompNet { get; set; }

    /// <summary>
    /// (716) Total Mercancia disponible (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalMercDisp { get; set; }

    /// <summary>
    /// (717) Menos: Inventario Final (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosInvFin { get; set; }

    /// <summary>
    /// (718) Costo de Ventas mercancias Vendidas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? CostoVentMerVend { get; set; }

    /// <summary>
    /// (719) Inventario Inicial de Materia Prima
    /// </summary>
    public decimal? InvIniMp { get; set; }

    /// <summary>
    /// (720) Compras Netas de Materia Prima (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ComprNetMp { get; set; }

    /// <summary>
    /// (721) Menos Inventario Final de materias primas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosInvFinMp { get; set; }

    /// <summary>
    /// (722) Mano de Obra Directa (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ManoObraDirecta { get; set; }

    /// <summary>
    /// (723) Costo Primo  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? CostoPrimo { get; set; }

    /// <summary>
    /// (724) Otras Remuneraciones (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? OtrasRemune { get; set; }

    /// <summary>
    /// (725) Contribuciones (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? Contri { get; set; }

    /// <summary>
    /// (726) Compra de bienes y Servicios (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ComprBienServi { get; set; }

    /// <summary>
    /// (727) Inventario Inicial de productos en proceso (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? InvIniProdProc { get; set; }

    /// <summary>
    /// (728) Menos  Inventario Inicial de productos en proceso (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosInvFinProdProc { get; set; }

    /// <summary>
    /// (729) Inventario inicial de productos Terminados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? InvIniProdTermi { get; set; }

    /// <summary>
    /// (730) Menos  Inventario inicial de productos Terminados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosInvFinProdTermi { get; set; }

    /// <summary>
    /// (731) Costo de Ventas productos Terminados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? CostoVentProdTermi { get; set; }

    /// <summary>
    /// (732) Otros Costos de Ventas  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? OtrosCostosVent { get; set; }

    /// <summary>
    /// (733) Costos de Prestaciones de servicios  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? CostosServicios { get; set; }

    /// <summary>
    /// (734) Total costos de Ventas  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalCostosVentas { get; set; }

    /// <summary>
    /// (735) Sueldos y Salarios  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? SueldosSalarios { get; set; }

    /// <summary>
    /// (736) Intereses sobre Créditos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? IntSobrCred { get; set; }

    /// <summary>
    /// (737) Tributos Transladables  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ContriSocia { get; set; }

    /// <summary>
    /// (738) Indemnizaciones Laborables  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? PresSocia { get; set; }

    /// <summary>
    /// (739) Gastos Administrativos y Conservación de Inmuebles  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? GastosAdminiConse { get; set; }

    /// <summary>
    /// (740) Gastos de Administración de Regalias  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? GastosAdminis { get; set; }

    /// <summary>
    /// (741) Depreciaciones y Amortizaciones  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? DepreAmortizaGastos { get; set; }

    /// <summary>
    /// (742) Otros Gastos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? OtrosGastosGasots { get; set; }

    /// <summary>
    /// (743) Total Gastos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalDeGastos { get; set; }

    /// <summary>
    /// (744) Utilidad o Pérdida del Ejercicio contable  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? UtilidadPerdida { get; set; }

    /// <summary>
    /// (745) Tributos No pagados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ContriSociNopag { get; set; }

    /// <summary>
    /// (746) Provisiones, Reservas y Apartados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ReserProviApar { get; set; }

    /// <summary>
    /// (747) Multas y Sanciones Pecuniarias  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MultasSanc { get; set; }

    /// <summary>
    /// (748) Gastos Deducidos en Ejercicios Anteriores No Pagados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? GastosDeduciEjerAnt { get; set; }

    /// <summary>
    /// (749) Ingresos Causados en ejercicios anterirores Cobrados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? IngrCausEjerAnt { get; set; }

    /// <summary>
    /// (750) Excedente de Sueldos a Directivos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? ExceSueldosDirec { get; set; }

    /// <summary>
    /// (751) Depreciaciones, Amortizaciones y otros  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? DepreAmortizaMas { get; set; }

    /// <summary>
    /// (752) Otro  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? OtrosMas { get; set; }

    /// <summary>
    /// (753) Utilidad ajuste Por Inflación  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? UtiliAjusInfla { get; set; }

    /// <summary>
    /// (754) Total  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalMas { get; set; }

    /// <summary>
    /// (756) Ingresos Contabilizados No cobrados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? IngrContNocobr { get; set; }

    /// <summary>
    /// (757) Gastos Causados en periodos anteriores y Pagados en el ejercicio  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? GastCausPerioAnt { get; set; }

    /// <summary>
    /// (758) Depreciones, Amortizaciones y otros  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? DepreAmortOtros { get; set; }

    /// <summary>
    /// (759) Perdida Ajuste Por Inflación
    /// </summary>
    public decimal? PerdiAjuInfla { get; set; }

    /// <summary>
    /// (760) Total  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? TotalMenos { get; set; }

    /// <summary>
    /// (761) Utilidad o Perdida fiscal  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? UtiliPerdiFiscal { get; set; }

    /// <summary>
    /// (762) Menos: Regalias Mineras y Demás enriquecimiento neto Gravables con tarifa No.3  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosRegalMine { get; set; }

    /// <summary>
    /// (764) Menos: Rentas Sujetas a Impuestos Proporcionales  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? MenosRentSujeImp { get; set; }

    /// <summary>
    /// (763) Enriquecimiento Neto o pérdida Fiscal  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)
    /// </summary>
    public decimal? EnriqNetPerdiFiscalMenos { get; set; }

    /// <summary>
    /// (780) Ingresos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? IngrPropActiv { get; set; }

    /// <summary>
    /// (781) Costos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? Costos { get; set; }

    /// <summary>
    /// (782) Gastos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? Gastos { get; set; }

    /// <summary>
    /// (785) Utilidad o Pérdida Fiscal (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? UtiliOPerdidaFiscal { get; set; }

    /// <summary>
    /// (786) Menos: Regalias Mineras y Demas enriquecimientos Netos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? MenosRegMineEnriqNetos { get; set; }

    /// <summary>
    /// (787) Menos Rentas sujetas a impuestos Proporcionales (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? MenosRentSujImpProp { get; set; }

    /// <summary>
    /// (788) Enriquecimiento Neto o Pérdida fiscal (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)
    /// </summary>
    public decimal? EnriqNetoPerdiFiscal { get; set; }

    /// <summary>
    /// (190) Fecha del Ejercicio desde (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public DateTime? Desde1 { get; set; }

    /// <summary>
    /// (190) Fecha de Ejercicio Hasta  (Pérdidas de Años anteriores de compensación: fuente Territorial)
    /// </summary>
    public DateTime? Hasta1 { get; set; }

    /// <summary>
    /// (155) Tarifa No.2  (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? Tarifa21 { get; set; }

    /// <summary>
    /// (156) Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? Tarifa31 { get; set; }

    /// <summary>
    /// (196) Fecha del Ejercicio desde (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public DateTime? Desde2 { get; set; }

    /// <summary>
    /// (196) Fecha de Ejercicio Hasta  (Pérdidas de Años anteriores de compensación: fuente Territorial)
    /// </summary>
    public DateTime? Hasta2 { get; set; }

    /// <summary>
    /// (157) Tarifa No.2  (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? Tarifa22 { get; set; }

    /// <summary>
    /// (158) Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? Tarifa32 { get; set; }

    /// <summary>
    /// (197) Fecha del Ejercicio desde (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public DateTime? Desde3 { get; set; }

    /// <summary>
    /// (197) Fecha de Ejercicio Hasta  (Pérdidas de Años anteriores de compensación: fuente Territorial)
    /// </summary>
    public DateTime? Hasta3 { get; set; }

    /// <summary>
    /// (168) Tarifa No.2  (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? Tarifa23 { get; set; }

    /// <summary>
    /// (169) Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? Tarifa33 { get; set; }

    /// <summary>
    /// (193)Total pérdidas Fuente territorial con Tarifa No.2 (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? TotalPerdiTarfN2 { get; set; }

    /// <summary>
    /// (194) Total pérdidas Fuente territorial con Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)
    /// </summary>
    public decimal? TotalPerdiTarfN3 { get; set; }

    /// <summary>
    /// Excedentes de Rebajas por inversiones en actividades petroleras monto Neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? ExcRebXInvActPetroMn { get; set; }

    /// <summary>
    /// Por nuevas inversiones petroleras monto neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? NuevasInvActPetroMn { get; set; }

    /// <summary>
    /// Excedentes de rebajas por inversiones en otras actividades monto neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? ExceRebInvOtrasActMn { get; set; }

    /// <summary>
    /// Nuevas Inversiones Monto Neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? NuevasInvMn { get; set; }

    /// <summary>
    /// (861) Excedentes de Rebajas por inversiones en actividades petroleras Total rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? ExcRebXInvActPetroTr { get; set; }

    /// <summary>
    /// (862) Por nuevas inversiones petroleras Total Rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? NuevasInvActPetroTr { get; set; }

    /// <summary>
    /// (863)Excedentes de rebajas por inversiones en otras actividades Total Rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? ExceRebInvOtrasActTr { get; set; }

    /// <summary>
    /// (864) Nuevas Inversiones Total Rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? NuevasInvTr { get; set; }

    /// <summary>
    /// (870) Total Rebajas  (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)
    /// </summary>
    public decimal? TotalRebajasTr { get; set; }

    /// <summary>
    /// (167) Fecha Ejercicio Desde (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public DateTime? IaeDesde1 { get; set; }

    /// <summary>
    /// (167) Fecha Ejercicio Hasta (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public DateTime? IaeHasta1 { get; set; }

    /// <summary>
    /// (212) Monto (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public decimal? IaeMonto1 { get; set; }

    /// <summary>
    /// (165) Fecha Ejercicio Desde (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public DateTime? IaeDesde2 { get; set; }

    /// <summary>
    /// (165) Fecha Ejercicio Hasta (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public DateTime? IaeHasta2 { get; set; }

    /// <summary>
    /// (213)  Monto (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public decimal? IaeMonto2 { get; set; }

    /// <summary>
    /// (166) Fecha Ejercicio Desde (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public DateTime? IaeDesde3 { get; set; }

    /// <summary>
    /// (166) Fecha Ejercicio Hasta (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public DateTime? IaeHasta3 { get; set; }

    /// <summary>
    /// (214)  Monto (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public decimal? IaeMonto3 { get; set; }

    /// <summary>
    /// (242) Total Excedente Fuente Territorial (Crédito Acumulado de impuesto de Activos Empresariales)
    /// </summary>
    public decimal? TotalExcedente { get; set; }

    /// <summary>
    /// Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)
    /// </summary>
    public string? Ejercicio1 { get; set; }

    /// <summary>
    /// Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)
    /// </summary>
    public decimal? DeclaFisc1 { get; set; }

    /// <summary>
    /// Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)
    /// </summary>
    public decimal? Nro1 { get; set; }

    /// <summary>
    /// (247) Fecha Inicial del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public DateTime? ImpPagExcesoDesde1 { get; set; }

    /// <summary>
    /// (247) (247) Fecha Final del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public DateTime? ImpPagExcesoHasta1 { get; set; }

    /// <summary>
    /// (248) Monto (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public decimal? Monto1 { get; set; }

    /// <summary>
    /// Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)
    /// </summary>
    public string? Ejercicio2 { get; set; }

    /// <summary>
    /// Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)
    /// </summary>
    public decimal? DeclaFisc2 { get; set; }

    /// <summary>
    /// Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)
    /// </summary>
    public decimal? Nro2 { get; set; }

    /// <summary>
    /// (246) Fecha Inicial del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public DateTime? ImpPagExcesoDesde2 { get; set; }

    /// <summary>
    /// (246) Fecha Inicial del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public DateTime? ImpPagExcesoHasta2 { get; set; }

    /// <summary>
    /// (250) Monto (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public decimal? Monto2 { get; set; }

    /// <summary>
    /// (241) Total impuesto Pagado en Exceso (Impuesto Pagado en Exceso en Ejercicios Anteriores)
    /// </summary>
    public decimal? TotalImpPagEnExceso { get; set; }

    /// <summary>
    /// (790) Impuesto Pagado: Regalias (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)
    /// </summary>
    public decimal? Regalias { get; set; }

    /// <summary>
    /// (791) Impuesto Pagado: Dividendos Mineros  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)
    /// </summary>
    public decimal? DivMin { get; set; }

    /// <summary>
    /// (792) Impuesto Pagado: Dividendos Petroleros  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)
    /// </summary>
    public decimal? DivPetro { get; set; }

    /// <summary>
    /// (793) Impuesto Pagado: Otros Dividendos  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)
    /// </summary>
    public decimal? OtrosDiv { get; set; }

    /// <summary>
    /// (794) Impuesto Pagado: Ganancias Fortuitas  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)
    /// </summary>
    public decimal? GananFortu { get; set; }

    /// <summary>
    /// (795) Impuesto Pagado: Enriquesimiento Neto  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)
    /// </summary>
    public decimal? EnriqNeto { get; set; }

    public bool Cancelada { get; set; }

    public DateTime? FechaCanc { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string? Revisado { get; set; }

    public string? Trasnfe { get; set; }

    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// (311) Número Declaración (Compensaciones con Créditos Propios)
    /// </summary>
    public string? NumDecla1 { get; set; }

    /// <summary>
    /// (312) Tributo (Compensaciones con Créditos Propios)
    /// </summary>
    public string? Tributo1 { get; set; }

    /// <summary>
    /// (313) Ejercicio (Compensaciones con Créditos Propios)
    /// </summary>
    public DateTime? Ejercicio11 { get; set; }

    /// <summary>
    /// (314) Monto (Compensaciones con Créditos Propios)
    /// </summary>
    public decimal? Monto11 { get; set; }

    /// <summary>
    /// (315)  RIF Cedente (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public string? RifCedente1 { get; set; }

    /// <summary>
    /// (316) Numero Declaración (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public string? NumDecla2 { get; set; }

    /// <summary>
    /// (317) Tributo (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public string? Tributo2 { get; set; }

    /// <summary>
    /// (318) Ejercicio (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public DateTime? Ejercicio21 { get; set; }

    /// <summary>
    /// (319) Monto (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public decimal? Monto21 { get; set; }

    /// <summary>
    /// (321) RIF Cedente (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? RifCedente2 { get; set; }

    /// <summary>
    /// (322) Numero Declaración (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? NumDecla3 { get; set; }

    /// <summary>
    /// (323) Tributo  (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public string? Tributo3 { get; set; }

    /// <summary>
    /// (324) Ejercicio  (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public DateTime? Ejercicio3 { get; set; }

    /// <summary>
    /// (325) Monto  (Compensaciones con Créditos Adquiridos (Cesion))
    /// </summary>
    public decimal? Monto3 { get; set; }

    /// <summary>
    /// (326) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? TipoRes1 { get; set; }

    /// <summary>
    /// (331) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? TipoRes2 { get; set; }

    /// <summary>
    /// (336) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? TipoRes3 { get; set; }

    /// <summary>
    /// (341) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? TipoRes4 { get; set; }

    /// <summary>
    /// (327) RIF Cedente  (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? RifCedente3 { get; set; }

    /// <summary>
    ///  (332) RIF Cedente (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? RifCedente4 { get; set; }

    /// <summary>
    /// 337
    /// </summary>
    public string? RifCedente5 { get; set; }

    /// <summary>
    /// (342)  RIF Cedente (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? RifCedente6 { get; set; }

    /// <summary>
    /// (328) Numero Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? NumResol1 { get; set; }

    /// <summary>
    /// (333) Número Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? NumResol2 { get; set; }

    /// <summary>
    /// (338) Número Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? NumResol3 { get; set; }

    /// <summary>
    /// (343) Número Resolución (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public string? NumResol4 { get; set; }

    /// <summary>
    /// (329) Fecha (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public DateTime? Fecha1 { get; set; }

    /// <summary>
    /// (334) Fecha (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public DateTime? Fecha2 { get; set; }

    /// <summary>
    /// (339) Fecha (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public DateTime? Fecha3 { get; set; }

    /// <summary>
    /// (344) Fecha (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public DateTime? Fecha4 { get; set; }

    /// <summary>
    /// (330) Monto (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public decimal? Monto4 { get; set; }

    /// <summary>
    /// (335) Monto (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public decimal? Monto5 { get; set; }

    /// <summary>
    /// (340) Monto (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public decimal? Monto6 { get; set; }

    /// <summary>
    /// (345) Monto (Resoluciones de Reconocimiento de Créditos)
    /// </summary>
    public decimal? Monto7 { get; set; }

    /// <summary>
    /// (91) Impuesto sobre la renta otras personas juridicas (Planilla de Pago)
    /// </summary>
    public decimal? Pagar301010111 { get; set; }

    /// <summary>
    /// (91) Impuesto a empresas de Hidrocarburos públicas operadoras y cormecializadoras (Planilla de Pago)
    /// </summary>
    public decimal? Pagar301010102 { get; set; }

    /// <summary>
    /// (91) Impuesto a empresas de Hidrocarburos públicas petroleos de venezuela, casa matriz y otras (Planilla de Pago)
    /// </summary>
    public decimal? Pagar301010103 { get; set; }

    /// <summary>
    /// (91) Impuesto a empresas mineras sector Hierro (Planilla de Pago)
    /// </summary>
    public decimal? Pagar301010107 { get; set; }

    /// <summary>
    /// (91) Impuesto a empresas mineras sector otros minerales (Planilla de Pago)
    /// </summary>
    public decimal? Pagar301010108 { get; set; }
}
