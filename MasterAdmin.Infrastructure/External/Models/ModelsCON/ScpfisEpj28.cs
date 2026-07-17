namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class ScpfisEpj28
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
    /// Razón Social del contribuyente (01)
    /// </summary>
    public string? RazSoc { get; set; }

    /// <summary>
    /// NIT  del contribuyente
    /// </summary>
    public string? Nit { get; set; }

    /// <summary>
    /// RIF  del contribuyente(03)
    /// </summary>
    public string? Rif { get; set; }

    /// <summary>
    /// Número de la planilla(07)
    /// </summary>
    public string? NumPlanilla { get; set; }

    /// <summary>
    /// Número de la porción a cancelar(21)
    /// </summary>
    public int? NumPorcionD { get; set; }

    /// <summary>
    /// Número total de porciones en la que se va a cancelar el tributo(21)
    /// </summary>
    public int? NumPorcionH { get; set; }

    public string? Ciudad { get; set; }

    /// <summary>
    /// Fecha de inicio del ejercicio gravable(15)
    /// </summary>
    public DateTime? FecEjerGvbD { get; set; }

    /// <summary>
    /// Fecha de culminación del ejercicio gravable(16)
    /// </summary>
    public DateTime? FecEjerGvbH { get; set; }

    public int? TipoPer { get; set; }

    /// <summary>
    /// Dirección o domicilio fiscal del contribuyente(06)
    /// </summary>
    public string? DirFis { get; set; }

    public string? Estado { get; set; }

    public string? CoGeo { get; set; }

    public string? ZonPos { get; set; }

    public string? ActEco { get; set; }

    public string? Telefono { get; set; }

    public string? CoCiiu { get; set; }

    public bool? RentExe { get; set; }

    public int? TipoSoc { get; set; }

    public bool? SocLuc { get; set; }

    public string? NumResol { get; set; }

    public DateTime? FecResol { get; set; }

    /// <summary>
    /// Nombre del apoderado o representante legal
    /// </summary>
    public string? NombreRl { get; set; }

    /// <summary>
    /// RIF del apoderado o representante legal
    /// </summary>
    public string? RifRl { get; set; }

    public string? NitRl { get; set; }

    public string? CiRl { get; set; }

    public string? DirFisRl { get; set; }

    public string? CiudadRl { get; set; }

    public string? EstadoRl { get; set; }

    public string? CiCont { get; set; }

    public string? CpcCont { get; set; }

    public string? NombreCont { get; set; }

    public decimal? ImpDeter { get; set; }

    /// <summary>
    /// 75% del impuesto determinado en 6 - Tarifa 2 (183)
    /// </summary>
    public decimal? PorImpGvbT2 { get; set; }

    /// <summary>
    /// 96% del impuesto determinado en 6 - Tarifa 3 (184)
    /// </summary>
    public decimal? PorImpGvbT3 { get; set; }

    /// <summary>
    /// Total impuestos retenidos hasta el mes anterior al plazo para declarar(221)
    /// </summary>
    public decimal? ImpRetAnt { get; set; }

    /// <summary>
    /// Anticipo por enajenación de inmuebles(280)
    /// </summary>
    public decimal? PorAntInmb { get; set; }

    /// <summary>
    /// Impuesto pagado en declaración sustituida planilla N°(233)
    /// </summary>
    public decimal? PorImpPag { get; set; }

    public decimal? OtrasReb { get; set; }

    /// <summary>
    /// Fecha de inicio del ejercicio gravable anterior
    /// </summary>
    public DateTime? FecGvbAntD { get; set; }

    /// <summary>
    /// Fecha de culminación del ejercicio gravable anterior
    /// </summary>
    public DateTime? FecGvbAntH { get; set; }

    /// <summary>
    /// Número de la declaración anterior
    /// </summary>
    public string? NumDeclAnt { get; set; }

    /// <summary>
    /// Fecha de la declaración anterior
    /// </summary>
    public DateTime? FecDeclAnt { get; set; }

    /// <summary>
    /// Fuente territorial: Enriquecimiento Neto - Gravable con tarifa 3(182)
    /// </summary>
    public decimal? EnrqNetoEsperT3 { get; set; }

    /// <summary>
    /// Fuente territorial: Enriquecimiento Neto - Gravable con tarifa 2(181)
    /// </summary>
    public decimal? EnrqNetoEsperT2 { get; set; }

    public DateTime? FecCancel { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string? CoUsIn { get; set; }

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime? FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string? CoUsMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime? FeUsMo { get; set; }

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
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[]? Validador { get; set; }

    /// <summary>
    /// Fecha de inicio del ejercicio(190)
    /// </summary>
    public DateTime? FecEjerPerAnt1D { get; set; }

    /// <summary>
    /// Fecha de culminación del ejercicio(190)
    /// </summary>
    public DateTime? FecEjerPerAnt1H { get; set; }

    /// <summary>
    /// Fuente territorial: Perdida de años anteriores - Gravable con tarifa 2(173)
    /// </summary>
    public decimal? PerAnt1T2 { get; set; }

    /// <summary>
    /// Fuente territorial: Perdida de años anteriores - Gravable con tarifa 3 (174)
    /// </summary>
    public decimal? PerAnt1T3 { get; set; }

    /// <summary>
    /// Fecha de inicio del ejercicio(196)
    /// </summary>
    public DateTime? FecEjerPerAnt2D { get; set; }

    /// <summary>
    /// Fecha de culminación del ejercicio(196)
    /// </summary>
    public DateTime? FecEjerPerAnt2H { get; set; }

    /// <summary>
    /// Fuente extra territorial: Enriquecimiento Neto o Perdida Fiscal - Gravable con tarifa 2 (401)
    /// </summary>
    public decimal? PerAnt2T2 { get; set; }

    /// <summary>
    /// Fuente extra territorial: Enriquecimiento Neto o Perdida Fiscal - Gravable con tarifa 3 (406)
    /// </summary>
    public decimal? PerAnt2T3 { get; set; }

    /// <summary>
    /// Fecha de inicio del ejercicio(197)
    /// </summary>
    public DateTime? FecEjerPerAnt3D { get; set; }

    /// <summary>
    /// Fecha de culminación del ejercicio(197)
    /// </summary>
    public DateTime? FecEjerPerAnt3H { get; set; }

    /// <summary>
    /// Perdida de anhos anteriores pendientes de compensación- Tarifa 2 (168)
    /// </summary>
    public decimal? PerAnt3T2 { get; set; }

    /// <summary>
    /// Perdida de anhos anteriores pendientes de compensación- Tarifa 3 (159)
    /// </summary>
    public decimal? PerAnt3T3 { get; set; }

    /// <summary>
    /// Excedente de rebajas de años anteriores-Inversión Anterior(820)
    /// </summary>
    public decimal? IdhExeRebAntIa { get; set; }

    /// <summary>
    /// Excedente de rebajas de años anteriores-Inversión Estimada(821)
    /// </summary>
    public decimal? IdhExeRebAntIe { get; set; }

    /// <summary>
    /// Excedente de rebajas de años anteriores-Rebajas Impuestos(822)
    /// </summary>
    public decimal? IdhExeRebAntRi { get; set; }

    /// <summary>
    /// Actividades industriales, agroindustriales y turisticas - Inversión Anterior(831)
    /// </summary>
    public decimal? IdhActIatIa { get; set; }

    /// <summary>
    /// Actividades industriales, agroindustriales y turisticas - Inversión Estimada(832)
    /// </summary>
    public decimal? IdhActIatIe { get; set; }

    /// <summary>
    /// Actividades industriales, agroindustriales y turisticas -Rebajas Impuestos(833)
    /// </summary>
    public decimal? IdhActIatRi { get; set; }

    /// <summary>
    /// Actividades agricolas, pecuarias, pesqueras o piscicolas-Inversión Anterior(842)
    /// </summary>
    public decimal? IdhActApppIa { get; set; }

    /// <summary>
    /// Actividades agricolas, pecuarias, pesqueras o piscicolas-Inversión Estimada(843)
    /// </summary>
    public decimal? IdhActApppIe { get; set; }

    /// <summary>
    /// Actividades agricolas, pecuarias, pesqueras o piscicolas-Rebajas Impuestos(844)
    /// </summary>
    public decimal? IdhActApppRi { get; set; }

    /// <summary>
    /// Inversión de actividades de minas, hidrocarburos y conexas Excedente Anios Anteriores-Inversión Anterior(701)
    /// </summary>
    public decimal? ImhcExeRebAntIa { get; set; }

    /// <summary>
    /// Inversión de actividades de minas, hidrocarburos y conexas Excedente Anios Anteriores-Inversión Estimada(702)
    /// </summary>
    public decimal? ImhcExeRebAntIe { get; set; }

    /// <summary>
    /// Inversión de actividades de minas, hidrocarburos y conexas Excedente Anios Anteriores - Rebajas Impuestos(703)
    /// </summary>
    public decimal? ImhcExeRebAntRi { get; set; }

    /// <summary>
    /// Inversión de actividades de minas, hidrocarburos y conexas, Nuevas Inversiones- Inversión Anteriores(704)
    /// </summary>
    public decimal? ImhcNuevInvIa { get; set; }

    /// <summary>
    /// Inversión de actividades de minas, hidrocarburos y conexas, Nuevas Inversiones- Inversión Estimada(705)
    /// </summary>
    public decimal? ImhcNuevInvIe { get; set; }

    /// <summary>
    /// Inversión de actividades de minas, hidrocarburos y conexas, Nuevas Inversiones- Rebajas Impuestos(706)
    /// </summary>
    public decimal? ImhcNuevInvRi { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- ejercicio(245)
    /// </summary>
    public int? AnhoEjerImpPagExcAnt1 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- fecha(245)
    /// </summary>
    public DateTime? FecDecImpPagExcAnt1 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- Número planilla(245)
    /// </summary>
    public string? NumPlanImpPagExcAnt1 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.-monto(243)
    /// </summary>
    public decimal? MontoImpPagExcAnt1 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- ejercicio(246)
    /// </summary>
    public int? AnhoEjerImpPagExcAnt2 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- fecha(246)
    /// </summary>
    public DateTime? FecDecImpPagExcAnt2 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- Número planilla(246)
    /// </summary>
    public string? NumPlanImpPagExcAnt2 { get; set; }

    /// <summary>
    /// Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.-monto(244)
    /// </summary>
    public decimal? MontoImpPagExcAnt2 { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-ejercicio(167)
    /// </summary>
    public DateTime? FecExcImpAe1D { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-ejercicio(167)
    /// </summary>
    public DateTime? FecExcImpAe1H { get; set; }

    public string? NumPlanExcImpAe1 { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-Monto(212)
    /// </summary>
    public decimal? MontoExcImpAe1 { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-ejercicio(165)
    /// </summary>
    public DateTime? FecExcImpAe2D { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-ejercicio(165)
    /// </summary>
    public DateTime? FecExcImpAe2H { get; set; }

    public string? NumPlanExcImpAe2 { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-Monto(213)
    /// </summary>
    public decimal? MontoExcImpAe2 { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-ejercicio(166)
    /// </summary>
    public DateTime? FecExcImpAe3D { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-ejercicio(166)
    /// </summary>
    public DateTime? FecExcImpAe3H { get; set; }

    public string? NumPlanExcImpAe3 { get; set; }

    /// <summary>
    /// Excedente Impuestos de Activos Empresariales-Monto(214)
    /// </summary>
    public decimal? MontoExcImpAe3 { get; set; }

    public int? DiaPlzoPago { get; set; }

    public decimal? PagoEfectivo { get; set; }

    public decimal? PagoBonoExp { get; set; }

    public decimal? PagoCertTrib { get; set; }

    public decimal? PagoBonoDpn { get; set; }

    public decimal? PagoCheqGer { get; set; }

    public bool? Cancelado { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Enriquecimiento neto territorial - Tarifa 3
    /// </summary>
    public decimal? EnrqGlobNetoT3 { get; set; }

    /// <summary>
    /// Enriquecimiento neto territorial - Tarifa 2
    /// </summary>
    public decimal? EnrqGlobNetoT2 { get; set; }

    /// <summary>
    /// Impuesto pagado en exceso a compensar(249)
    /// </summary>
    public decimal? Impxpagar { get; set; }

    /// <summary>
    /// Número de la declaración (311)
    /// </summary>
    public string? NumDecla1 { get; set; }

    /// <summary>
    /// Tributo (312)
    /// </summary>
    public string? Tributo1 { get; set; }

    /// <summary>
    /// Ejercicio (313)
    /// </summary>
    public DateTime? Ejercicio1 { get; set; }

    /// <summary>
    /// Monto (314)
    /// </summary>
    public decimal? Monto1 { get; set; }

    /// <summary>
    /// RIF cedente(315)
    /// </summary>
    public string? RifCedente1 { get; set; }

    /// <summary>
    /// Número de la declaración (316)
    /// </summary>
    public string? NumDecla2 { get; set; }

    /// <summary>
    /// Tributo (317)
    /// </summary>
    public string? Tributo2 { get; set; }

    /// <summary>
    /// Ejercicio (318)
    /// </summary>
    public DateTime? Ejercicio2 { get; set; }

    /// <summary>
    /// Monto (319)
    /// </summary>
    public decimal? Monto2 { get; set; }

    /// <summary>
    /// RIF cedente(321)
    /// </summary>
    public string? RifCedente2 { get; set; }

    /// <summary>
    /// Número de la declaración (322)
    /// </summary>
    public string? NumDecla3 { get; set; }

    /// <summary>
    /// Tributo (323)
    /// </summary>
    public string? Tributo3 { get; set; }

    /// <summary>
    /// Ejercicio (324)
    /// </summary>
    public DateTime? Ejercicio3 { get; set; }

    /// <summary>
    /// Monto (325)
    /// </summary>
    public decimal? Monto3 { get; set; }

    /// <summary>
    /// Tipo de Resolución(326)
    /// </summary>
    public string? TipoRes1 { get; set; }

    /// <summary>
    /// Tipo de Resolución(331)
    /// </summary>
    public string? TipoRes2 { get; set; }

    /// <summary>
    /// Tipo de Resolución(336)
    /// </summary>
    public string? TipoRes3 { get; set; }

    /// <summary>
    /// Tipo de Resolución(341)
    /// </summary>
    public string? TipoRes4 { get; set; }

    /// <summary>
    /// RIF cedente(327)
    /// </summary>
    public string? RifCedente3 { get; set; }

    /// <summary>
    /// RIF cedente(332)
    /// </summary>
    public string? RifCedente4 { get; set; }

    /// <summary>
    /// RIF cedente(337)
    /// </summary>
    public string? RifCedente5 { get; set; }

    /// <summary>
    /// RIF cedente(342)
    /// </summary>
    public string? RifCedente6 { get; set; }

    /// <summary>
    /// Número de la resolución (328)
    /// </summary>
    public string? NumResol1 { get; set; }

    /// <summary>
    /// Número de la resolución (333)
    /// </summary>
    public string? NumResol2 { get; set; }

    /// <summary>
    /// Número de la resolución (338)
    /// </summary>
    public string? NumResol3 { get; set; }

    /// <summary>
    /// Número de la resolución (343)
    /// </summary>
    public string? NumResol4 { get; set; }

    /// <summary>
    /// Fecha (329)
    /// </summary>
    public DateTime? Fecha1 { get; set; }

    /// <summary>
    /// Fecha (334)
    /// </summary>
    public DateTime? Fecha2 { get; set; }

    /// <summary>
    /// Fecha (339)
    /// </summary>
    public DateTime? Fecha3 { get; set; }

    /// <summary>
    /// Fecha (344)
    /// </summary>
    public DateTime? Fecha4 { get; set; }

    /// <summary>
    /// Monto (330)
    /// </summary>
    public decimal? Monto4 { get; set; }

    /// <summary>
    /// Monto (335)
    /// </summary>
    public decimal? Monto5 { get; set; }

    /// <summary>
    /// Monto (340)
    /// </summary>
    public decimal? Monto6 { get; set; }

    /// <summary>
    /// Monto (345)
    /// </summary>
    public decimal? Monto7 { get; set; }

    /// <summary>
    /// Enriquecimiento neto estimado extra territorial - Tarifa 2
    /// </summary>
    public decimal? EnrqGlobNetoEsperExtraT2 { get; set; }

    /// <summary>
    /// Enriquecimiento neto estimado extra territorial - Tarifa 3
    /// </summary>
    public decimal? EnrqGlobNetoEsperExtraT3 { get; set; }

    /// <summary>
    /// Enriquecimiento neto extra territorial - Tarifa 2
    /// </summary>
    public decimal? EnrqGlobNetoExtraT2 { get; set; }

    /// <summary>
    /// Enriquecimiento neto extra territorial - Tarifa 3
    /// </summary>
    public decimal? EnrqGlobNetoExtraT3 { get; set; }

    public decimal? ImpPagExces { get; set; }

    /// <summary>
    /// Crédito de impuestos a los activos empresariales aplicables en el ejercicio (243)
    /// </summary>
    public decimal? Crediae { get; set; }

    /// <summary>
    /// Compensación(356)
    /// </summary>
    public decimal? ImpPagExceACompenIpp { get; set; }

    public decimal? TotalImpPagarDespComp { get; set; }

    public decimal? ImpPagExceNocompen { get; set; }

    public decimal? ImpPagExceACompenIap { get; set; }

    public decimal? TotalImpPagExceSincompenIap { get; set; }

    public decimal? TotalImpPagExceSincompenIpp { get; set; }

    public decimal? CrediEjer { get; set; }

    public decimal? Pagar301010111 { get; set; }

    public decimal? Pagar301010102 { get; set; }

    public decimal? Pagar301010103 { get; set; }

    public decimal? Pagar301010107 { get; set; }

    public decimal? Pagar301010108 { get; set; }
}
