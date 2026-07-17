using Microsoft.EntityFrameworkCore;
using MasterAdmin.Infrastructure.External.Models.ModelsNom;

namespace MasterAdmin.Infrastructure.External.Contexts;

public partial class NomDbContext : DbContext
{
    public NomDbContext()
    {
    }

    public NomDbContext(DbContextOptions<NomDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ParEmp> ParEmp { get; set; }

    public virtual DbSet<Pistas> Pistas { get; set; }

    public virtual DbSet<SnMoneda> SnMoneda { get; set; }

    public virtual DbSet<SnTasa> SnTasa { get; set; }

    public virtual DbSet<Snari> Snari { get; set; }

    public virtual DbSet<SnasiCo> SnasiCo { get; set; }

    public virtual DbSet<Snbanco> Snbanco { get; set; }

    public virtual DbSet<Snbensocial> Snbensocial { get; set; }

    public virtual DbSet<Sncalen> Sncalen { get; set; }

    public virtual DbSet<Sncalenfijo> Sncalenfijo { get; set; }

    public virtual DbSet<Sncalenrota> Sncalenrota { get; set; }

    public virtual DbSet<Sncampadi> Sncampadi { get; set; }

    public virtual DbSet<Sncandi> Sncandi { get; set; }

    public virtual DbSet<SncandiCv> SncandiCv { get; set; }

    public virtual DbSet<SncandiPos> SncandiPos { get; set; }

    public virtual DbSet<Sncargo> Sncargo { get; set; }

    public virtual DbSet<SncargoSueldo> SncargoSueldo { get; set; }

    public virtual DbSet<Sncernomi> Sncernomi { get; set; }

    public virtual DbSet<Snconcep> Snconcep { get; set; }

    public virtual DbSet<Snconfva> Snconfva { get; set; }

    public virtual DbSet<SnconfvaAgru> SnconfvaAgru { get; set; }

    public virtual DbSet<SnconfvaCont> SnconfvaCont { get; set; }

    public virtual DbSet<SnconfvaDepa> SnconfvaDepa { get; set; }

    public virtual DbSet<SnconfvaUbic> SnconfvaUbic { get; set; }

    public virtual DbSet<Snconsecutivo> Snconsecutivo { get; set; }

    public virtual DbSet<Snconst> Snconst { get; set; }

    public virtual DbSet<Sncont> Sncont { get; set; }

    public virtual DbSet<SncontPrec> SncontPrec { get; set; }

    public virtual DbSet<SncontrPol> SncontrPol { get; set; }

    public virtual DbSet<Sncurso> Sncurso { get; set; }

    public virtual DbSet<Sndepart> Sndepart { get; set; }

    public virtual DbSet<Sndocumentodigital> Sndocumentodigital { get; set; }

    public virtual DbSet<SnemCo> SnemCo { get; set; }

    public virtual DbSet<SnemGr> SnemGr { get; set; }

    public virtual DbSet<SnemVa> SnemVa { get; set; }

    public virtual DbSet<Snemple> Snemple { get; set; }

    public virtual DbSet<SnempleCur> SnempleCur { get; set; }

    public virtual DbSet<SnempleCv> SnempleCv { get; set; }

    public virtual DbSet<SnempleDatlab> SnempleDatlab { get; set; }

    public virtual DbSet<SnempleDot> SnempleDot { get; set; }

    public virtual DbSet<SnempleEval> SnempleEval { get; set; }

    public virtual DbSet<SnempleExpa> SnempleExpa { get; set; }

    public virtual DbSet<SnempleExpl> SnempleExpl { get; set; }

    public virtual DbSet<SnempleNovedad> SnempleNovedad { get; set; }

    public virtual DbSet<SnempleSeg> SnempleSeg { get; set; }

    public virtual DbSet<Snempserv> Snempserv { get; set; }

    public virtual DbSet<Snentrevista> Snentrevista { get; set; }

    public virtual DbSet<Snferiado> Snferiado { get; set; }

    public virtual DbSet<SnficEm> SnficEm { get; set; }

    public virtual DbSet<Snficha> Snficha { get; set; }

    public virtual DbSet<Sngenbensocial> Sngenbensocial { get; set; }

    public virtual DbSet<Sngennomi> Sngennomi { get; set; }

    public virtual DbSet<SngruFa> SngruFa { get; set; }

    public virtual DbSet<Sngrupadi> Sngrupadi { get; set; }

    public virtual DbSet<Sngrupo> Sngrupo { get; set; }

    public virtual DbSet<Snhistor> Snhistor { get; set; }

    public virtual DbSet<Snintegr> Snintegr { get; set; }

    public virtual DbSet<Snintegra> Snintegra { get; set; }

    public virtual DbSet<Snnomi> Snnomi { get; set; }

    public virtual DbSet<SnnovedadDia> SnnovedadDia { get; set; }

    public virtual DbSet<SnnovedadHora> SnnovedadHora { get; set; }

    public virtual DbSet<Snplanifcurso> Snplanifcurso { get; set; }

    public virtual DbSet<Snpolifam> Snpolifam { get; set; }

    public virtual DbSet<Snpolitrab> Snpolitrab { get; set; }

    public virtual DbSet<Snpresdet> Snpresdet { get; set; }

    public virtual DbSet<Snpresta> Snpresta { get; set; }

    public virtual DbSet<Snrecibo> Snrecibo { get; set; }

    public virtual DbSet<Snrecibopdfgen> Snrecibopdfgen { get; set; }

    public virtual DbSet<SnreglaInt> SnreglaInt { get; set; }

    public virtual DbSet<SnrenCa> SnrenCa { get; set; }

    public virtual DbSet<SnrenCf> SnrenCf { get; set; }

    public virtual DbSet<SnrenContrpol> SnrenContrpol { get; set; }

    public virtual DbSet<SnrenCr> SnrenCr { get; set; }

    public virtual DbSet<SnrenGenbensocial> SnrenGenbensocial { get; set; }

    public virtual DbSet<SnrenPd> SnrenPd { get; set; }

    public virtual DbSet<SnrenTa> SnrenTa { get; set; }

    public virtual DbSet<SnrenTar> SnrenTar { get; set; }

    public virtual DbSet<Snreqpers> Snreqpers { get; set; }

    public virtual DbSet<SnreqpersAsp> SnreqpersAsp { get; set; }

    public virtual DbSet<SnreqpersCo> SnreqpersCo { get; set; }

    public virtual DbSet<SnreqpersEv> SnreqpersEv { get; set; }

    public virtual DbSet<Sntabla> Sntabla { get; set; }

    public virtual DbSet<SntarIslr> SntarIslr { get; set; }

    public virtual DbSet<Sntipo> Sntipo { get; set; }

    public virtual DbSet<SntipoDocDigital> SntipoDocDigital { get; set; }

    public virtual DbSet<Sntipoaus> Sntipoaus { get; set; }

    public virtual DbSet<Sntipobensoc> Sntipobensoc { get; set; }

    public virtual DbSet<Sntipocurso> Sntipocurso { get; set; }

    public virtual DbSet<Sntipoprest> Sntipoprest { get; set; }

    public virtual DbSet<Snubicacion> Snubicacion { get; set; }

    public virtual DbSet<SnuniTrib> SnuniTrib { get; set; }

    public virtual DbSet<Snvacaci> Snvacaci { get; set; }

    public virtual DbSet<Snvaria> Snvaria { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<ParEmp>(entity =>
        {
            entity.HasKey(e => e.CodEmp);

            entity.ToTable("par_emp");

            entity.HasIndex(e => e.CodEmp, "IX_par_emp");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la empresa")
                .HasColumnName("cod_emp");
            entity.Property(e => e.BeneficioPrestamo).HasColumnName("beneficio_prestamo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campos Adicionales.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campos Adicionales")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campos Adicionales")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campos Adicionales")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campos Adicionales")
                .HasColumnName("campo5");
            entity.Property(e => e.CoCueAju)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de ajuste por diferencia")
                .HasColumnName("co_cue_aju");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_mone");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyo el registro")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que modificó el registro")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CoVar)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnName("co_var");
            entity.Property(e => e.ConcepOtros1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros1");
            entity.Property(e => e.ConcepOtros10)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros10");
            entity.Property(e => e.ConcepOtros11)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros11");
            entity.Property(e => e.ConcepOtros12)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros12");
            entity.Property(e => e.ConcepOtros13)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros13");
            entity.Property(e => e.ConcepOtros14)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros14");
            entity.Property(e => e.ConcepOtros15)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros15");
            entity.Property(e => e.ConcepOtros2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros2");
            entity.Property(e => e.ConcepOtros3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros3");
            entity.Property(e => e.ConcepOtros4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros4");
            entity.Property(e => e.ConcepOtros5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros5");
            entity.Property(e => e.ConcepOtros6)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros6");
            entity.Property(e => e.ConcepOtros7)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros7");
            entity.Property(e => e.ConcepOtros8)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros8");
            entity.Property(e => e.ConcepOtros9)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Denominación de Agrupadores de Concepto")
                .HasColumnName("concep_otros9");
            entity.Property(e => e.ContBono)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Bono de Alimentación")
                .HasColumnName("cont_bono");
            entity.Property(e => e.ContDir)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Directivos")
                .HasColumnName("cont_dir");
            entity.Property(e => e.ContEmp)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para empleados")
                .HasColumnName("cont_emp");
            entity.Property(e => e.ContLiq)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para liquidaciones")
                .HasColumnName("cont_liq");
            entity.Property(e => e.ContObr)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Obreros")
                .HasColumnName("cont_obr");
            entity.Property(e => e.ContOtro1)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Otro1")
                .HasColumnName("cont_otro1");
            entity.Property(e => e.ContOtro2)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Otro2")
                .HasColumnName("cont_otro2");
            entity.Property(e => e.ContOtro3)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Otro3")
                .HasColumnName("cont_otro3");
            entity.Property(e => e.ContPagInt)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para el pago de intereses")
                .HasColumnName("cont_pag_int");
            entity.Property(e => e.ContPres)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Prestaciones")
                .HasColumnName("cont_pres");
            entity.Property(e => e.ContUti)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Utilidades")
                .HasColumnName("cont_uti");
            entity.Property(e => e.ContVac)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo donde se le asigna el  numero de contrato para Vacaciones")
                .HasColumnName("cont_vac");
            entity.Property(e => e.Correoasunto)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("correoasunto");
            entity.Property(e => e.Correobcc)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("correobcc");
            entity.Property(e => e.Correocc)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("correocc");
            entity.Property(e => e.CorreocredencialDef).HasColumnName("correocredencial_def");
            entity.Property(e => e.Correocuerpo)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("correocuerpo");
            entity.Property(e => e.Correodir)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("correodir");
            entity.Property(e => e.Correofirma)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("correofirma");
            entity.Property(e => e.CorreometodoEnt)
                .HasDefaultValue((short)1, "DF_par_emp_correometodo_ent")
                .HasColumnName("correometodo_ent");
            entity.Property(e => e.Correopass)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("correopass");
            entity.Property(e => e.Correopuerto)
                .HasDefaultValue(25, "DF_par_emp_correopuerto")
                .HasColumnName("correopuerto");
            entity.Property(e => e.Correoservidor)
                .HasMaxLength(512)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("correoservidor");
            entity.Property(e => e.Correossl).HasColumnName("correossl");
            entity.Property(e => e.CorreotiempoExp)
                .HasDefaultValue((short)5, "DF_par_emp_correotiempo_exp")
                .HasColumnName("correotiempo_exp");
            entity.Property(e => e.Correousuario)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("correousuario");
            entity.Property(e => e.Delimita)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnName("delimita");
            entity.Property(e => e.EmpAdm)
                .HasMaxLength(250)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Camino de la empresa, Integracion Administrativo")
                .HasColumnName("emp_adm");
            entity.Property(e => e.EmpImp)
                .HasMaxLength(250)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Camino de la empresa, Integracion Contabilidad")
                .HasColumnName("emp_imp");
            entity.Property(e => e.EmpSql)
                .HasComment("Datos de la empresa en SQL Server")
                .HasColumnName("emp_sql");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha en que el usuario incluyoel registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha en que el usuario modificó el registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecCont)
                .HasComment("Fecha de la última contabilización")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_cont");
            entity.Property(e => e.FechaRes)
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_res");
            entity.Property(e => e.Format1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campos Adicionales.")
                .HasColumnName("format1");
            entity.Property(e => e.Format2)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campos Adicionales......")
                .HasColumnName("format2");
            entity.Property(e => e.Format3)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campos Adicionales")
                .HasColumnName("format3");
            entity.Property(e => e.Format4)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campos Adicionales")
                .HasColumnName("format4");
            entity.Property(e => e.Format5)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campos Adicionales")
                .HasColumnName("format5");
            entity.Property(e => e.GrAsigBasicas)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de asignaciones basicas en la configuración de la empresa")
                .HasColumnName("gr_asig_basicas");
            entity.Property(e => e.GrAsigEspeciales)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de asignaciones especiales en la configuración de la empresa")
                .HasColumnName("gr_asig_especiales");
            entity.Property(e => e.GrDeducBasicas)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de deducciones basicas en la configuración de la empresa")
                .HasColumnName("gr_deduc_basicas");
            entity.Property(e => e.GrDeducEspeciales)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de deducciones especiales en la configuración de la empresa")
                .HasColumnName("gr_deduc_especiales");
            entity.Property(e => e.GrLiquidacion)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de la liquidacion en la configuración de la empresa")
                .HasColumnName("gr_liquidacion");
            entity.Property(e => e.GrOtro1)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de otros valores en la configuración de la empresa")
                .HasColumnName("gr_otro1");
            entity.Property(e => e.GrOtro2)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de otros valores en la configuración de la empresa")
                .HasColumnName("gr_otro2");
            entity.Property(e => e.GrOtro3)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de otros valores en la configuración de la empresa")
                .HasColumnName("gr_otro3");
            entity.Property(e => e.GrOtro4)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de otros valores en la configuración de la empresa")
                .HasColumnName("gr_otro4");
            entity.Property(e => e.GrPrestacionesSociales)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de prestaciones sociales en la configuración de la empresa")
                .HasColumnName("gr_prestaciones_sociales");
            entity.Property(e => e.GrUtilidades)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de utilidades en la configuración de la empresa")
                .HasColumnName("gr_utilidades");
            entity.Property(e => e.GrVacaciones)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Definición de vacaciones en la configuración de la empresa")
                .HasColumnName("gr_vacaciones");
            entity.Property(e => e.Login)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Usuario del WebService para la integración con Administrativo")
                .HasColumnName("login");
            entity.Property(e => e.LoginAdmin)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Usuario del WebService para la integración con Contabilidad")
                .HasColumnName("login_admin");
            entity.Property(e => e.Logo)
                .HasComment("Logo")
                .HasColumnType("image")
                .HasColumnName("logo");
            entity.Property(e => e.LotHorasDiurnas)
                .HasComment("Total de horas diarias en horario diurno según la LOT")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_diurnas");
            entity.Property(e => e.LotHorasDiurnas1)
                .HasComment("Total de horas diarias en horario diurno de otra jornada laboral")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_diurnas1");
            entity.Property(e => e.LotHorasMixtas)
                .HasComment("Total de horas diarias en horario mixto según la LOT")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_mixtas");
            entity.Property(e => e.LotHorasNocturna)
                .HasComment("Total de horas diarias en horario nocturno según la LOT")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_nocturna");
            entity.Property(e => e.LotHorasNocturna2)
                .HasComment("Total de horas diarias en horario nocturno de otra jornada laboral")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_nocturna2");
            entity.Property(e => e.LotHorasSemanalDiurna)
                .HasComment("Total de horas semanales en horario diurno según la LOT")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_semanal_diurna");
            entity.Property(e => e.LotHorasSemanalDiurna1)
                .HasComment("Total de horas semanales del horario diurno de otra jornada laboral")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_semanal_diurna1");
            entity.Property(e => e.LotHorasSemanalMixta)
                .HasComment("Total de horas semanales en horario mixto según la LOT")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_semanal_mixta");
            entity.Property(e => e.LotHorasSemanalNocturna)
                .HasComment("Total de horas semanales en horario nocturno según la LOT")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_semanal_nocturna");
            entity.Property(e => e.LotHorasSemanalNocturna2)
                .HasComment("Total de horas semanales del horario nocturno de otra jornada laboral")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("lot_horas_semanal_nocturna2");
            entity.Property(e => e.LotJornada1D)
                .HasComment("Hora de inicio de otra jornada laboral diurna")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada1_d");
            entity.Property(e => e.LotJornada1H)
                .HasComment("Hora de finalización de otra jornada laboral diurna")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada1_h");
            entity.Property(e => e.LotJornada2D)
                .HasComment("Hora de inicio de otra jornada laboral nocturna")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada2_d");
            entity.Property(e => e.LotJornada2H)
                .HasComment("Hora de finalización de otra jornada laboral nocturna")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada2_h");
            entity.Property(e => e.LotJornadaDiurnaD)
                .HasComment("Hora de inicio de la jornada laboral diurna según la LOT")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada_diurna_d");
            entity.Property(e => e.LotJornadaDiurnaH)
                .HasComment("Hora de finalización de la jornada laboral diurna según la LOT")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada_diurna_h");
            entity.Property(e => e.LotJornadaNocturnaD)
                .HasComment("Hora de inicio de la jornada laboral nocturna según la LOT")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada_nocturna_d");
            entity.Property(e => e.LotJornadaNocturnaH)
                .HasComment("Hora de finalización de la jornada laboral nocturna según la LOT")
                .HasColumnType("smalldatetime")
                .HasColumnName("lot_jornada_nocturna_h");
            entity.Property(e => e.Manejamoneda).HasColumnName("manejamoneda");
            entity.Property(e => e.Namedb)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre de la base de datos")
                .HasColumnName("namedb");
            entity.Property(e => e.Password)
                .HasMaxLength(128)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Contraseña del WebService para la integración con Administrativo")
                .HasColumnName("password");
            entity.Property(e => e.PasswordAdmin)
                .HasMaxLength(128)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Contraseña del WebService para la integración con Contabilidad")
                .HasColumnName("password_admin");
            entity.Property(e => e.Prestamo)
                .HasComment("Correlativo Prestamo")
                .HasColumnName("prestamo");
            entity.Property(e => e.Recibosruta)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("recibosruta");
            entity.Property(e => e.Server)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre del servidor")
                .HasColumnName("server");
            entity.Property(e => e.TabNum)
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnName("tab_num");
            entity.Property(e => e.TempChar1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 1")
                .HasColumnName("temp_char1");
            entity.Property(e => e.TempChar2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 2")
                .HasColumnName("temp_char2");
            entity.Property(e => e.TempChar3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor3")
                .HasColumnName("temp_char3");
            entity.Property(e => e.TempChar4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 4")
                .HasColumnName("temp_char4");
            entity.Property(e => e.TempChar5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 5")
                .HasColumnName("temp_char5");
            entity.Property(e => e.TempChar6)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 6")
                .HasColumnName("temp_char6");
            entity.Property(e => e.TempChar7)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 7")
                .HasColumnName("temp_char7");
            entity.Property(e => e.TempChar8)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Parametros Especiales Valor 8")
                .HasColumnName("temp_char8");
            entity.Property(e => e.TempFech)
                .HasComment("Parametros Especiales Fecha")
                .HasColumnType("smalldatetime")
                .HasColumnName("temp_fech");
            entity.Property(e => e.TempNum)
                .HasComment("Parametros Especiales Correlativo")
                .HasColumnName("temp_num");
            entity.Property(e => e.Tempor1)
                .HasComment("Campo tipo numerico para uso interno")
                .HasColumnName("tempor1");
            entity.Property(e => e.TipVac)
                .HasComment("Manejo de Vacaciones tornando en cuentas Días Laborales")
                .HasColumnName("tip_vac");
            entity.Property(e => e.UrlservidorwebAdmin)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasComment("Dirección URL de Sistema Administrativo al cual se va a integrar")
                .HasColumnName("urlservidorweb_admin");
            entity.Property(e => e.UrlservidorwebCont)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasComment("Dirección URL de Sistema de Contabilidad al cual se va a integrar")
                .HasColumnName("urlservidorweb_cont");
            entity.Property(e => e.UrlservidorwebNom)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasComment("Dirección URL de Sistema de Nómina al cual se va a integrar")
                .HasColumnName("urlservidorweb_nom");
            entity.Property(e => e.UtAri)
                .HasComment("Unidad Tributaria para declaración ARI-I Art.79 de la Ley de Impuesto Sobre la Renta")
                .HasColumnName("ut_ari");
            entity.Property(e => e.UtDesgravamen)
                .HasComment("Unidad Tributaria para desgravámen único Art. 60 de la Ley de Impuesto Sobre la Renta")
                .HasColumnName("ut_desgravamen");
            entity.Property(e => e.UtPersonasContribuyente)
                .HasComment("Unidad Tributaria para rebaja por persona a cargo del contribuyente de  Art. 60 de la Ley de Impuesto Sobre la Renta")
                .HasColumnName("ut_personas_contribuyente");
            entity.Property(e => e.UtPersonasNaturales)
                .HasComment("Unidad Tributaria para rebaja de impuesto de personas naturales Art.61 de la Ley de Impuesto Sobre la Renta")
                .HasColumnName("ut_personas_naturales");
            entity.Property(e => e.VacRepPer)
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnName("vac_rep_per");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Xml1)
                .HasComment("XML para ser usado en futuras versiones (actualmente no esta en uso)")
                .HasColumnType("xml")
                .HasColumnName("xml_1");
            entity.Property(e => e.Xml2)
                .HasComment("XML para ser usado en futuras versiones (actualmente no esta en uso)")
                .HasColumnType("xml")
                .HasColumnName("xml_2");
            entity.Property(e => e.Xml3)
                .HasComment("XML para ser usado en futuras versiones (actualmente no esta en uso)")
                .HasColumnType("xml")
                .HasColumnName("xml_3");
            entity.Property(e => e.Xml4)
                .HasComment("XML para ser usado en futuras versiones (actualmente no esta en uso)")
                .HasColumnType("xml")
                .HasColumnName("xml_4");
            entity.Property(e => e.Xml5)
                .HasComment("XML para ser usado en futuras versiones (actualmente no esta en uso)")
                .HasColumnType("xml")
                .HasColumnName("xml_5");
            entity.Property(e => e.XmlCond)
                .HasComment("XML en donde se configura la distribucion de los controles en la pantalla de condiciones del contrato dinamicamente")
                .HasColumnType("xml")
                .HasColumnName("xml_cond");
            entity.Property(e => e.XmlCv)
                .HasComment("XML en donde se configura la distribucion de los controles en la pantalla del curriculum vitae del trabajador dinamicamente.")
                .HasColumnType("xml")
                .HasColumnName("xml_cv");
            entity.Property(e => e.XmlEval)
                .HasComment("XML en donde se configura la distribucion de los controles en la pantalla de Evaluaciones de pre-empleo dinamicamente")
                .HasColumnType("xml")
                .HasColumnName("xml_eval");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.ParEmp)
                .HasForeignKey(d => d.CoMone)
                .HasConstraintName("FK_par_emp_snMoneda");

            entity.HasOne(d => d.ContBonoNavigation).WithMany(p => p.ParEmpContBonoNavigation)
                .HasForeignKey(d => d.ContBono)
                .HasConstraintName("FK_par_emp_sncont_bono");

            entity.HasOne(d => d.ContDirNavigation).WithMany(p => p.ParEmpContDirNavigation)
                .HasForeignKey(d => d.ContDir)
                .HasConstraintName("FK_par_emp_sncont_dir");

            entity.HasOne(d => d.ContEmpNavigation).WithMany(p => p.ParEmpContEmpNavigation)
                .HasForeignKey(d => d.ContEmp)
                .HasConstraintName("FK_par_emp_sncont_emp");

            entity.HasOne(d => d.ContLiqNavigation).WithMany(p => p.ParEmpContLiqNavigation)
                .HasForeignKey(d => d.ContLiq)
                .HasConstraintName("FK_par_emp_sncont_liq");

            entity.HasOne(d => d.ContObrNavigation).WithMany(p => p.ParEmpContObrNavigation)
                .HasForeignKey(d => d.ContObr)
                .HasConstraintName("FK_par_emp_sncont_obr");

            entity.HasOne(d => d.ContOtro1Navigation).WithMany(p => p.ParEmpContOtro1Navigation)
                .HasForeignKey(d => d.ContOtro1)
                .HasConstraintName("FK_par_emp_sncont_otro1");

            entity.HasOne(d => d.ContOtro2Navigation).WithMany(p => p.ParEmpContOtro2Navigation)
                .HasForeignKey(d => d.ContOtro2)
                .HasConstraintName("FK_par_emp_sncont_otro2");

            entity.HasOne(d => d.ContOtro3Navigation).WithMany(p => p.ParEmpContOtro3Navigation)
                .HasForeignKey(d => d.ContOtro3)
                .HasConstraintName("FK_par_emp_sncont_otro3");

            entity.HasOne(d => d.ContPagIntNavigation).WithMany(p => p.ParEmpContPagIntNavigation)
                .HasForeignKey(d => d.ContPagInt)
                .HasConstraintName("FK_par_emp_sncont_pag_int");

            entity.HasOne(d => d.ContPresNavigation).WithMany(p => p.ParEmpContPresNavigation)
                .HasForeignKey(d => d.ContPres)
                .HasConstraintName("FK_par_emp_sncont_pres");

            entity.HasOne(d => d.ContUtiNavigation).WithMany(p => p.ParEmpContUtiNavigation)
                .HasForeignKey(d => d.ContUti)
                .HasConstraintName("FK_par_emp_sncont_uti");

            entity.HasOne(d => d.ContVacNavigation).WithMany(p => p.ParEmpContVacNavigation)
                .HasForeignKey(d => d.ContVac)
                .HasConstraintName("FK_par_emp_sncont");

            entity.HasOne(d => d.GrAsigBasicasNavigation).WithMany(p => p.ParEmpGrAsigBasicasNavigation)
                .HasForeignKey(d => d.GrAsigBasicas)
                .HasConstraintName("FK_par_emp_sntipo_asig_basicas");

            entity.HasOne(d => d.GrAsigEspecialesNavigation).WithMany(p => p.ParEmpGrAsigEspecialesNavigation)
                .HasForeignKey(d => d.GrAsigEspeciales)
                .HasConstraintName("FK_par_emp_sntipo_asig_especiales");

            entity.HasOne(d => d.GrDeducBasicasNavigation).WithMany(p => p.ParEmpGrDeducBasicasNavigation)
                .HasForeignKey(d => d.GrDeducBasicas)
                .HasConstraintName("FK_par_emp_sntipo_deduc_basicas");

            entity.HasOne(d => d.GrDeducEspecialesNavigation).WithMany(p => p.ParEmpGrDeducEspecialesNavigation)
                .HasForeignKey(d => d.GrDeducEspeciales)
                .HasConstraintName("FK_par_emp_sntipo_deduc_especiales");

            entity.HasOne(d => d.GrLiquidacionNavigation).WithMany(p => p.ParEmpGrLiquidacionNavigation)
                .HasForeignKey(d => d.GrLiquidacion)
                .HasConstraintName("FK_par_emp_sntipo_liquidacion");

            entity.HasOne(d => d.GrOtro1Navigation).WithMany(p => p.ParEmpGrOtro1Navigation)
                .HasForeignKey(d => d.GrOtro1)
                .HasConstraintName("FK_par_emp_sntipo_otro1");

            entity.HasOne(d => d.GrOtro2Navigation).WithMany(p => p.ParEmpGrOtro2Navigation)
                .HasForeignKey(d => d.GrOtro2)
                .HasConstraintName("FK_par_emp_sntipo_otro2");

            entity.HasOne(d => d.GrOtro3Navigation).WithMany(p => p.ParEmpGrOtro3Navigation)
                .HasForeignKey(d => d.GrOtro3)
                .HasConstraintName("FK_par_emp_sntipo_otro3");

            entity.HasOne(d => d.GrOtro4Navigation).WithMany(p => p.ParEmpGrOtro4Navigation)
                .HasForeignKey(d => d.GrOtro4)
                .HasConstraintName("FK_par_emp_sntipo_otro4");

            entity.HasOne(d => d.GrPrestacionesSocialesNavigation).WithMany(p => p.ParEmpGrPrestacionesSocialesNavigation)
                .HasForeignKey(d => d.GrPrestacionesSociales)
                .HasConstraintName("FK_par_emp_sntipo_prestaciones_sociales");

            entity.HasOne(d => d.GrUtilidadesNavigation).WithMany(p => p.ParEmpGrUtilidadesNavigation)
                .HasForeignKey(d => d.GrUtilidades)
                .HasConstraintName("FK_par_emp_sntipo_utilidades");

            entity.HasOne(d => d.GrVacacionesNavigation).WithMany(p => p.ParEmpGrVacacionesNavigation)
                .HasForeignKey(d => d.GrVacaciones)
                .HasConstraintName("FK_par_emp_sntipo_vacaciones");
        });

        modelBuilder.Entity<Pistas>(entity =>
        {
            entity.HasKey(e => e.Rowguid).IsClustered(false);

            entity.HasIndex(e => e.UsuarioId, "IX_Pistas");

            entity.HasIndex(e => e.Fecha, "IX_Pistas_1").IsClustered();

            entity.HasIndex(e => e.UsuarioId, "IX_Pistas_2");

            entity.HasIndex(e => e.Codigo, "IX_Pistas_4");

            entity.Property(e => e.Rowguid)
                .ValueGeneratedNever()
                .HasColumnName("rowguid");
            entity.Property(e => e.Aux01)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("aux01");
            entity.Property(e => e.Aux02)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("aux02");
            entity.Property(e => e.Campos)
                .HasComment("Descripcion de la pista")
                .HasColumnName("campos");
            entity.Property(e => e.Codigo)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasComment("Código del registro auditado(string compuesto)")
                .HasColumnName("codigo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha y Hora de la operación")
                .HasDefaultValueSql("(getdate())", "DF_Pistas_fecha")
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Maquina)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Nombre de la maquina local del usuario")
                .HasColumnName("maquina");
            entity.Property(e => e.RowguidOri).HasColumnName("rowguidOri");
            entity.Property(e => e.Tabla)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tabla a la que pertenece el registro auditado")
                .HasColumnName("tabla");
            entity.Property(e => e.TipoOp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de operacion: M- Modificar, I- Insertar, E- Eliminar")
                .HasColumnName("tipo_op");
            entity.Property(e => e.UsuarioId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario")
                .HasColumnName("usuario_id");
        });

        modelBuilder.Entity<SnMoneda>(entity =>
        {
            entity.HasKey(e => e.CoMone);

            entity.ToTable("snMoneda");

            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la moneda")
                .HasColumnName("co_mone");
            entity.Property(e => e.Cambio)
                .HasComment("Tasa de cambio de la moneda")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("cambio");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo8");
            entity.Property(e => e.CoSucuIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la sucursal donde fue ingresado el registro")
                .HasColumnName("co_sucu_in");
            entity.Property(e => e.CoSucuMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la sucursal donde fue modificado por ultima vez el registro")
                .HasColumnName("co_sucu_mo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del usuario que ingreso el registro")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del usuario que hizo la ultima modificación en el registro")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de insercion del registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la ultima modificacion del registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.MoneDes)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la moneda")
                .HasColumnName("mone_des");
            entity.Property(e => e.Relacion).HasColumnName("relacion");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reservado por el sistema")
                .HasColumnName("revisado");
            entity.Property(e => e.Rowguid)
                .HasComment("Identificador Unico")
                .HasDefaultValueSql("(newid())", "DF_snMoneda_rowguid")
                .HasColumnName("rowguid");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reservado por el sistema")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Marca de tiempo usada en el control de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<SnTasa>(entity =>
        {
            entity.HasKey(e => new { e.CoMone, e.Fecha });

            entity.ToTable("snTasa");

            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la moneda")
                .HasColumnName("co_mone");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha del Movimiento")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo8");
            entity.Property(e => e.CoSucuIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la sucursal donde fue ingresado el registro")
                .HasColumnName("co_sucu_in");
            entity.Property(e => e.CoSucuMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la sucursal donde fue modificado por ultima vez el registro")
                .HasColumnName("co_sucu_mo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del usuario que ingreso el registro")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del usuario que hizo la ultima modificación en el registro")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de insercion del registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la ultima modificacion del registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reservado por el sistema")
                .HasColumnName("revisado");
            entity.Property(e => e.Rowguid)
                .HasComment("Identificador Unico")
                .HasDefaultValueSql("(newid())", "DF_snTasa_rowguid")
                .HasColumnName("rowguid");
            entity.Property(e => e.TasaC)
                .HasComment("tasa para la compra")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa_c");
            entity.Property(e => e.TasaV)
                .HasComment("tasa para la venta")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa_v");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reservado por el sistema")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Marca de tiempo usada en el control de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.SnTasa)
                .HasForeignKey(d => d.CoMone)
                .HasConstraintName("FK_snTasa_snMoneda");
        });

        modelBuilder.Entity<Snari>(entity =>
        {
            entity.HasKey(e => new { e.Fecha, e.CodEmp, e.Variacion });

            entity.ToTable("snari");

            entity.HasIndex(e => new { e.Anho, e.CodEmp, e.Variacion }, "UK_snari").IsUnique();

            entity.Property(e => e.Fecha)
                .HasComment("Fecha de registro")
                .HasDefaultValueSql("(getdate())", "DF_snari_fecha")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Variacion)
                .HasComment("Variacion del ARI. 1: Primera Declaracion del Ejercicio, 2: marzo, 3:junio,  4:Septiembre , 5:Diciembre")
                .HasColumnName("variacion");
            entity.Property(e => e.Anho)
                .HasComputedColumnSql("(datepart(year,[fecha]))", true)
                .HasComment("Establece el año que va a ser cargado en el calendario")
                .HasColumnName("anho");
            entity.Property(e => e.AnhoGravable)
                .HasComment("Anho gravable de la planilla AR-I")
                .HasColumnName("anho_gravable");
            entity.Property(e => e.BsImpuestosReten)
                .HasComment("Bolivares en impuestos retenidos en anhos anteriores")
                .HasDefaultValue(0m, "DF_snari_bs_impuestos_reten")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("bs_impuestos_reten");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CantCargaFami)
                .HasComment("Cantidad de personas como carga familiar")
                .HasDefaultValue(0, "DF_snari_cant_carga_fami")
                .HasColumnName("cant_carga_fami");
            entity.Property(e => e.CantEmpresaA)
                .HasComment("Cantidad de la Empresa A")
                .HasDefaultValue(0m, "DF_snari_cant_empresa_a")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cant_empresa_a");
            entity.Property(e => e.CantEmpresaB)
                .HasComment("Cantidad de la Empresa B")
                .HasDefaultValue(0m, "DF_snari_cant_empresa_b")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cant_empresa_b");
            entity.Property(e => e.CantEmpresaC)
                .HasComment("Cantidad de la Empresa C")
                .HasDefaultValue(0m, "DF_snari_cant_empresa_c")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cant_empresa_c");
            entity.Property(e => e.CantEmpresaD)
                .HasComment("Cantidad de la Empresa D")
                .HasDefaultValue(0m, "DF_snari_cant_empresa_d")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cant_empresa_d");
            entity.Property(e => e.CargaFamiliar)
                .HasComment("Valor de Carga Familiar")
                .HasDefaultValue(0m, "DF_snari_reb_perso_natural1")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("carga_familiar");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la planilla ARI")
                .HasColumnName("descripcion");
            entity.Property(e => e.EmpresaA)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasComment("Nombre de la Empresa A")
                .HasColumnName("empresa_a");
            entity.Property(e => e.EmpresaB)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasComment("Nombre de la Empresa B")
                .HasColumnName("empresa_b");
            entity.Property(e => e.EmpresaC)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasComment("Nombre de la Empresa C")
                .HasColumnName("empresa_c");
            entity.Property(e => e.EmpresaD)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasComment("Nombre de la Empresa D")
                .HasColumnName("empresa_d");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.ImpRetenAnhosAnter)
                .HasComment("Impuestos retenidos de más en años anteriores")
                .HasDefaultValue(0m, "DF_snari_imp_reten_anhos_anter")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_reten_anhos_anter");
            entity.Property(e => e.InstDocentes)
                .HasComment("Institutos docentes por la educación del contribuyente y descendientes no mayores de 25 años")
                .HasDefaultValue(0m, "DF_snari_inst_docentes")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("inst_docentes");
            entity.Property(e => e.InteresesVivienda)
                .HasComment("Intereses para la adquisición de la vivienda principal o de lo pagado por alquiler de la vivienda que le sirve de asiento permanente del hogar")
                .HasDefaultValue(0m, "DF_snari_intereses_vivienda")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("intereses_vivienda");
            entity.Property(e => e.PrimariasSegHcm)
                .HasComment("Primas de seguros de hospitalización, cirugía y maternidad. ")
                .HasDefaultValue(0m, "DF_snari_primarias_seg_hcm")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("primarias_seg_hcm");
            entity.Property(e => e.RebPersoNatural)
                .HasComment("Rebaja persona natural")
                .HasDefaultValue(0m, "DF_snari_reb_perso_natural")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reb_perso_natural");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.ServiciosMoh)
                .HasComment("Servicios médicos odontológicos y de hospitalización  (incluye carga familiar).")
                .HasDefaultValue(0m, "DF_snari_servicios_moh")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("servicios_moh");
            entity.Property(e => e.TotalA)
                .HasComment("Total que estima percibir (Cant_empresa_a+Cant_empresa_b+Cant_empresa_c+Cant_empresa_d)")
                .HasDefaultValue(0m, "DF_snari_cant_empresa_d1")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_A");
            entity.Property(e => e.TotalB)
                .HasComment("Conversión de las Remuneraciones Estimadas en A a Unidades Tributarias (U.T.)")
                .HasDefaultValue(0m, "DF_snari_conver_remun_unid_trib")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_B");
            entity.Property(e => e.TotalC)
                .HasComment("Suma de los 4 montos previos")
                .HasDefaultValue(0m, "DF_snari_total_estima_percibir1")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_C");
            entity.Property(e => e.TotalD)
                .HasComment("Conversión de los Desgravamenes Estimados en C a Unidades Tributarias (U.T.)")
                .HasDefaultValue(0m, "DF_snari_conver_desgrav_unid_trib")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_D");
            entity.Property(e => e.TotalE)
                .HasComment("Desgravamen Único")
                .HasDefaultValue(0m, "DF_snari_desgrav_en_unico")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_E");
            entity.Property(e => e.TotalF)
                .HasComment("Remuneraciones Determinadas en B menos Desgravamenes Determinados en C")
                .HasDefaultValue(0m, "DF_snari_remun_B_DoE")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_F");
            entity.Property(e => e.TotalG)
                .HasComment("Cálculo de Impuesto Estimado para el año gravable")
                .HasDefaultValue(0m, "DF_snari_imp_estim_anho_grav")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_G");
            entity.Property(e => e.TotalH)
                .HasComment("Total de rebajas de impuesto")
                .HasDefaultValue(0m, "DF_snari_total_desgravamen1_1")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_H");
            entity.Property(e => e.TotalI)
                .HasComment("Impuesto estimado retenido anhos gravable")
                .HasDefaultValue(0m, "DF_snari_imp_estim_reten_anho")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_I");
            entity.Property(e => e.TotalImpHasta)
                .HasComment("Total impuesto hasta la fecha")
                .HasDefaultValue(0m, "DF_snari_total_imp_reten_hasta_fecha")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_hasta");
            entity.Property(e => e.TotalJ)
                .HasComment("Porcentaje de retención inicial")
                .HasDefaultValue(0m, "DF_snari_porcent_reten_inicia")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_J");
            entity.Property(e => e.TotalK)
                .HasComment("Total remuneraciones hasta la fecha")
                .HasDefaultValue(0m, "DF_snari_total_desgravamen1")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_K");
            entity.Property(e => e.TotalRemunHasta)
                .HasComment("Total remuneraciones hasta la fecha")
                .HasDefaultValue(0m, "DF_snari_total_remun_hasta_fecha")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_remun_hasta");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.UnidadTributaria)
                .HasComment("Valor de la Unidad Tributaria")
                .HasDefaultValue(0m, "DF_snari_unidad_tributaria")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("unidad_tributaria");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<SnasiCo>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("snasi_co", tb => tb.HasComment("Asignación de conceptos"));

            entity.HasIndex(e => e.CoConce, "IX_snasi_co_co_conce");

            entity.HasIndex(e => e.CoVar, "IX_snasi_co_co_var");

            entity.Property(e => e.Codigo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del concepto genérico. Código que  identifica a los conceptos parametrizados para ser utilizados en los reportes y procesos.")
                .HasColumnName("codigo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoConce)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.")
                .HasColumnName("co_conce");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CoVar)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo. Este campo se relaciona a la tabla SNVARIA a través del campo CO_VAR de la tabla.")
                .HasColumnName("co_var");
            entity.Property(e => e.DesConce)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del concepto genérico.")
                .HasColumnName("des_conce");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Sistema)
                .HasComment("Indica si la asignacion del concepto pertenece al sistema, es decir, no es modificable")
                .HasColumnName("sistema");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoConceNavigation).WithMany(p => p.SnasiCo)
                .HasForeignKey(d => d.CoConce)
                .HasConstraintName("FK_snasi_co_snconcep");

            entity.HasOne(d => d.CoVarNavigation).WithMany(p => p.SnasiCo)
                .HasForeignKey(d => d.CoVar)
                .HasConstraintName("FK_snasi_co_snvaria");
        });

        modelBuilder.Entity<Snbanco>(entity =>
        {
            entity.HasKey(e => e.CoBan);

            entity.ToTable("snbanco");

            entity.HasIndex(e => e.DesBan, "IX_snbanco_des_ban");

            entity.Property(e => e.CoBan)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del banco.")
                .HasColumnName("co_ban");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesBan)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del banco.")
                .HasColumnName("des_ban");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Snbensocial>(entity =>
        {
            entity.HasKey(e => e.CoBensocial);

            entity.ToTable("snbensocial");

            entity.HasIndex(e => e.CodEmp, "IX_snbensocial_cod_emp");

            entity.Property(e => e.CoBensocial)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Beneficio Social")
                .HasColumnName("co_bensocial");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CheqNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de cheque")
                .HasColumnName("cheq_num");
            entity.Property(e => e.CoEmpserv)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo de la Empresa de servicio")
                .HasColumnName("co_empserv");
            entity.Property(e => e.CoGruFa)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Grupo familiar")
                .HasColumnName("co_gru_fa");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la Cuenta de Ingreso del Contrato")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoTipobensoc)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Tipo de beneficio social")
                .HasColumnName("co_tipobensoc");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Beneficiario")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de caja")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal")
                .HasColumnName("cod_suc");
            entity.Property(e => e.Comentario)
                .HasComment("Comentario del Beneficio Social")
                .HasColumnName("comentario");
            entity.Property(e => e.DesBensocial)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripcion del Beneficio Social")
                .HasColumnName("des_bensocial");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fechaemision)
                .HasComment("Fecha de emision del Beneficio Social")
                .HasColumnType("smalldatetime")
                .HasColumnName("fechaemision");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Forma de pago")
                .HasColumnName("forma_pag");
            entity.Property(e => e.Frecuencia)
                .HasComment("Frecuencia de pago: Semanal(1), Quincenal(2), Mensual(3)")
                .HasColumnName("frecuencia");
            entity.Property(e => e.Inactivo)
                .HasComment("Indica si el beneficio social esta inactivo")
                .HasColumnName("inactivo");
            entity.Property(e => e.Montoacancelar)
                .HasComment("Monto a cancelar del Beneficio Social")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montoacancelar");
            entity.Property(e => e.Montototal)
                .HasComment("Monto total del Beneficio Social")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montototal");
            entity.Property(e => e.Porcentajeacancelar)
                .HasComment("Porcentaje a cancelar del Beneficio Social")
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("porcentajeacancelar");
            entity.Property(e => e.Proximopago)
                .HasComment("Fecha del proximo pago")
                .HasColumnType("smalldatetime")
                .HasColumnName("proximopago");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoEmpservNavigation).WithMany(p => p.Snbensocial)
                .HasForeignKey(d => d.CoEmpserv)
                .HasConstraintName("FK_snbensocial_snempserv");

            entity.HasOne(d => d.CoTipobensocNavigation).WithMany(p => p.Snbensocial)
                .HasForeignKey(d => d.CoTipobensoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snbensocial_sntipobensoc");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snbensocial)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snbensocial_snemple");
        });

        modelBuilder.Entity<Sncalen>(entity =>
        {
            entity.HasKey(e => e.CoCalen);

            entity.ToTable("sncalen");

            entity.HasIndex(e => e.DesCalen, "IX_sncalen_des_cale");

            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.")
                .HasColumnName("co_calen");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesCalen)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del calendario.")
                .HasColumnName("des_calen");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Rotativo)
                .HasComment("Indicia si el Calendario es rotativo")
                .HasColumnName("rotativo");
            entity.Property(e => e.T1FinalA)
                .HasComment("Hora fin del bloque A del turno 1")
                .HasColumnType("smalldatetime")
                .HasColumnName("t1_final_a");
            entity.Property(e => e.T1FinalB)
                .HasComment("Hora fin del bloque B del turno 1")
                .HasColumnType("smalldatetime")
                .HasColumnName("t1_final_b");
            entity.Property(e => e.T1InicialA)
                .HasComment("Hora de inicio del bloque A del turno 1")
                .HasColumnType("smalldatetime")
                .HasColumnName("t1_inicial_a");
            entity.Property(e => e.T1InicialB)
                .HasComment("Hora de inicio del bloque B del turno 1")
                .HasColumnType("smalldatetime")
                .HasColumnName("t1_inicial_b");
            entity.Property(e => e.T1Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 1 (actualmente no esta en uso)")
                .HasColumnName("t1_otros1");
            entity.Property(e => e.T1Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 1 (actualmente no esta en uso)")
                .HasColumnName("t1_otros2");
            entity.Property(e => e.T2FinalA)
                .HasComment("Hora fin del bloque A del turno 2")
                .HasColumnType("smalldatetime")
                .HasColumnName("t2_final_a");
            entity.Property(e => e.T2FinalB)
                .HasComment("Hora fin del bloque B del turno 2")
                .HasColumnType("smalldatetime")
                .HasColumnName("t2_final_b");
            entity.Property(e => e.T2InicialA)
                .HasComment("Hora de inicio del bloque A del turno 2")
                .HasColumnType("smalldatetime")
                .HasColumnName("t2_inicial_a");
            entity.Property(e => e.T2InicialB)
                .HasComment("Hora de inicio del bloque B del turno 2")
                .HasColumnType("smalldatetime")
                .HasColumnName("t2_inicial_b");
            entity.Property(e => e.T2Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 2 (actualmente no esta en uso)")
                .HasColumnName("t2_otros1");
            entity.Property(e => e.T2Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 2 (actualmente no esta en uso)")
                .HasColumnName("t2_otros2");
            entity.Property(e => e.T3FinalA)
                .HasComment("Hora fin del bloque A del turno 3")
                .HasColumnType("smalldatetime")
                .HasColumnName("t3_final_a");
            entity.Property(e => e.T3FinalB)
                .HasComment("Hora fin del bloque B del turno 3")
                .HasColumnType("smalldatetime")
                .HasColumnName("t3_final_b");
            entity.Property(e => e.T3InicialA)
                .HasComment("Hora de inicio del bloque A del turno 3")
                .HasColumnType("smalldatetime")
                .HasColumnName("t3_inicial_a");
            entity.Property(e => e.T3InicialB)
                .HasComment("Hora de inicio del bloque B del turno 3")
                .HasColumnType("smalldatetime")
                .HasColumnName("t3_inicial_b");
            entity.Property(e => e.T3Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 3 (actualmente no esta en uso)")
                .HasColumnName("t3_otros1");
            entity.Property(e => e.T3Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 3 (actualmente no esta en uso)")
                .HasColumnName("t3_otros2");
            entity.Property(e => e.T4FinalA)
                .HasComment("Hora fin del bloque A del turno 4")
                .HasColumnType("smalldatetime")
                .HasColumnName("t4_final_a");
            entity.Property(e => e.T4FinalB)
                .HasComment("Hora fin del bloque B del turno 4")
                .HasColumnType("smalldatetime")
                .HasColumnName("t4_final_b");
            entity.Property(e => e.T4InicialA)
                .HasComment("Hora de inicio del bloque A del turno 4")
                .HasColumnType("smalldatetime")
                .HasColumnName("t4_inicial_a");
            entity.Property(e => e.T4InicialB)
                .HasComment("Hora de inicio del bloque B del turno 4")
                .HasColumnType("smalldatetime")
                .HasColumnName("t4_inicial_b");
            entity.Property(e => e.T4Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 4 (actualmente no esta en uso)")
                .HasColumnName("t4_otros1");
            entity.Property(e => e.T4Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 4 (actualmente no esta en uso)")
                .HasColumnName("t4_otros2");
            entity.Property(e => e.T5FinalA)
                .HasComment("Hora fin del bloque A del turno 5")
                .HasColumnType("smalldatetime")
                .HasColumnName("t5_final_a");
            entity.Property(e => e.T5FinalB)
                .HasComment("Hora fin del bloque B del turno 5")
                .HasColumnType("smalldatetime")
                .HasColumnName("t5_final_b");
            entity.Property(e => e.T5InicialA)
                .HasComment("Hora de inicio del bloque A del turno 5")
                .HasColumnType("smalldatetime")
                .HasColumnName("t5_inicial_a");
            entity.Property(e => e.T5InicialB)
                .HasComment("Hora de inicio del bloque B del turno 5")
                .HasColumnType("smalldatetime")
                .HasColumnName("t5_inicial_b");
            entity.Property(e => e.T5Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 5 (actualmente no esta en uso)")
                .HasColumnName("t5_otros1");
            entity.Property(e => e.T5Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 5 (actualmente no esta en uso)")
                .HasColumnName("t5_otros2");
            entity.Property(e => e.T6FinalA)
                .HasComment("Hora fin del bloque A del turno 6")
                .HasColumnType("smalldatetime")
                .HasColumnName("t6_final_a");
            entity.Property(e => e.T6FinalB)
                .HasComment("Hora fin del bloque B del turno 6")
                .HasColumnType("smalldatetime")
                .HasColumnName("t6_final_b");
            entity.Property(e => e.T6InicialA)
                .HasComment("Hora de inicio del bloque A del turno 6")
                .HasColumnType("smalldatetime")
                .HasColumnName("t6_inicial_a");
            entity.Property(e => e.T6InicialB)
                .HasComment("Hora de inicio del bloque B del turno 6")
                .HasColumnType("smalldatetime")
                .HasColumnName("t6_inicial_b");
            entity.Property(e => e.T6Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 6 (actualmente no esta en uso)")
                .HasColumnName("t6_otros1");
            entity.Property(e => e.T6Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 6 (actualmente no esta en uso)")
                .HasColumnName("t6_otros2");
            entity.Property(e => e.T7FinalA)
                .HasComment("Hora fin del bloque A del turno 7")
                .HasColumnType("smalldatetime")
                .HasColumnName("t7_final_a");
            entity.Property(e => e.T7FinalB)
                .HasComment("Hora fin del bloque B del turno 7")
                .HasColumnType("smalldatetime")
                .HasColumnName("t7_final_b");
            entity.Property(e => e.T7InicialA)
                .HasComment("Hora de inicio del bloque A del turno 7")
                .HasColumnType("smalldatetime")
                .HasColumnName("t7_inicial_a");
            entity.Property(e => e.T7InicialB)
                .HasComment("Hora de inicio del bloque B del turno 7")
                .HasColumnType("smalldatetime")
                .HasColumnName("t7_inicial_b");
            entity.Property(e => e.T7Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 7 (actualmente no esta en uso)")
                .HasColumnName("t7_otros1");
            entity.Property(e => e.T7Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 7 (actualmente no esta en uso)")
                .HasColumnName("t7_otros2");
            entity.Property(e => e.T8FinalA)
                .HasComment("Hora fin del bloque A del turno 8")
                .HasColumnType("smalldatetime")
                .HasColumnName("t8_final_a");
            entity.Property(e => e.T8FinalB)
                .HasComment("Hora fin del bloque B del turno 8")
                .HasColumnType("smalldatetime")
                .HasColumnName("t8_final_b");
            entity.Property(e => e.T8InicialA)
                .HasComment("Hora de inicio del bloque A del turno 8")
                .HasColumnType("smalldatetime")
                .HasColumnName("t8_inicial_a");
            entity.Property(e => e.T8InicialB)
                .HasComment("Hora de inicio del bloque B del turno 8")
                .HasColumnType("smalldatetime")
                .HasColumnName("t8_inicial_b");
            entity.Property(e => e.T8Otros1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 8 (actualmente no esta en uso)")
                .HasColumnName("t8_otros1");
            entity.Property(e => e.T8Otros2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Registro para el turno 8 (actualmente no esta en uso)")
                .HasColumnName("t8_otros2");
            entity.Property(e => e.TipoCalen)
                .HasComment("0- Laboral, 1-Feriado")
                .HasColumnName("tipo_calen");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sncalenfijo>(entity =>
        {
            entity.HasKey(e => e.CoCalen);

            entity.ToTable("sncalenfijo");

            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del calendario fijo")
                .HasColumnName("co_calen");
            entity.Property(e => e.CoFeriado)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario feriado")
                .HasColumnName("co_feriado");

            entity.HasOne(d => d.CoCalenNavigation).WithOne(p => p.SncalenfijoCoCalenNavigation)
                .HasForeignKey<Sncalenfijo>(d => d.CoCalen)
                .HasConstraintName("FK_sncalenfijo_sncalen");

            entity.HasOne(d => d.CoFeriadoNavigation).WithMany(p => p.SncalenfijoCoFeriadoNavigation)
                .HasForeignKey(d => d.CoFeriado)
                .HasConstraintName("FK_sncalenfijo_sncalenfijo");
        });

        modelBuilder.Entity<Sncalenrota>(entity =>
        {
            entity.HasKey(e => e.CoCalen).HasName("PK_sncalenrota_1");

            entity.ToTable("sncalenrota");

            entity.HasIndex(e => e.CoDepart, "IX_sncalenrota").IsUnique();

            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Calendario Rotativo")
                .HasColumnName("co_calen");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento. Este campo se relaciona a la tabla SNDEPART  a través del campo CO_DEPART de la tabla.")
                .HasColumnName("co_depart");
            entity.Property(e => e.CoFeriado)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Calendario Feriado")
                .HasColumnName("co_feriado");
            entity.Property(e => e.FechaDesde)
                .HasComment("fecha de inicio del calendario rotativo")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_desde");
            entity.Property(e => e.FechaHasta)
                .HasComment("fecha de finalización del calendario rotativo")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_hasta");

            entity.HasOne(d => d.CoCalenNavigation).WithOne(p => p.SncalenrotaCoCalenNavigation)
                .HasForeignKey<Sncalenrota>(d => d.CoCalen)
                .HasConstraintName("FK_sncalenrota_sncalen");

            entity.HasOne(d => d.CoDepartNavigation).WithOne(p => p.Sncalenrota)
                .HasForeignKey<Sncalenrota>(d => d.CoDepart)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sncalenrota_sndepart");

            entity.HasOne(d => d.CoFeriadoNavigation).WithMany(p => p.SncalenrotaCoFeriadoNavigation)
                .HasForeignKey(d => d.CoFeriado)
                .HasConstraintName("FK_sncalenrota_sncalen1");
        });

        modelBuilder.Entity<Sncampadi>(entity =>
        {
            entity.HasKey(e => new { e.CoCampadi, e.CoGrupadi }).HasName("PK_campadi");

            entity.ToTable("sncampadi");

            entity.Property(e => e.CoCampadi)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo adicional")
                .HasColumnName("co_campadi");
            entity.Property(e => e.CoGrupadi)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo adicional")
                .HasColumnName("co_grupadi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesCampadi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del campo adicional")
                .HasColumnName("des_campadi");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fijo)
                .HasComment("Especifica registro del sistema que tiene capacidad edición limitada al usuario final")
                .HasColumnName("fijo");
            entity.Property(e => e.Observacion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("Observaciones sobre los campos adicionales")
                .HasColumnName("observacion");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Identifica si el campo es de tipo: Numérico (1), Carácter (2), Fecha (3) o Entero (4)")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValCampoadi)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasComment("Valor del campo adicional")
                .HasColumnName("val_campoadi");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoGrupadiNavigation).WithMany(p => p.Sncampadi)
                .HasForeignKey(d => d.CoGrupadi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_campadi_grupadi");
        });

        modelBuilder.Entity<Sncandi>(entity =>
        {
            entity.HasKey(e => e.CoCandi);

            entity.ToTable("sncandi");

            entity.Property(e => e.CoCandi)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Candidato")
                .HasColumnName("co_candi");
            entity.Property(e => e.AlergicoA)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Alergico a. Indica si el trabajador padece de alergias")
                .HasColumnName("alergico_a");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Apellido del candidato")
                .HasColumnName("apellidos");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Ci)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cedula de Identidad del candidato")
                .HasColumnName("ci");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Clasificación de Discapacidad: Visual (VISU), Intelectual (INTE), Auditiva (AUDI), Multiple (MULT), Físico-Motora (FIMO).")
                .HasColumnName("clasificacion");
            entity.Property(e => e.CoCert)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Código de certificación. Código del certificado del trabajador")
                .HasColumnName("co_cert");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CorreoE)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Correo Electronico del candidato")
                .HasColumnName("correo_e");
            entity.Property(e => e.Direccion)
                .IsUnicode(false)
                .HasComment("Direccion. Direccion del candidato")
                .HasColumnName("direccion");
            entity.Property(e => e.Discapacitado)
                .HasComment("Discapacitado. Indica si el trabajador sufre de discapacidad")
                .HasColumnName("discapacitado");
            entity.Property(e => e.EdoCiv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Estado civil del trabajador. Casado (\"C\"), Divorciado (\"D\"), Soltero (\"S\"), Viudo (\"V\") u Otro (\"O\").")
                .HasColumnName("edo_civ");
            entity.Property(e => e.Enfermedades)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Enfermedades. Indica las enfermedades que padece el trabajador")
                .HasColumnName("enfermedades");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Estado. Estado de residencia del trabajador")
                .HasColumnName("estado");
            entity.Property(e => e.Estatura)
                .HasComment("Estatura. Estatura del candidato")
                .HasColumnType("decimal(11, 2)")
                .HasColumnName("estatura");
            entity.Property(e => e.Estatus)
                .HasComment("Estado del Candidato: Activo (1), Inactivo (2)")
                .HasColumnName("estatus");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaExp)
                .HasComment("Fecha de expedición del certificado del candidato")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_exp");
            entity.Property(e => e.FechaIng)
                .HasComment("Fecha de Ingreso del Candidato")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_ing");
            entity.Property(e => e.FechaNac)
                .HasComment("Fecha de Nacimiento del candidato")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_nac");
            entity.Property(e => e.FechaVenc)
                .HasComment("Fecha de vencimiento del certificado del candidato")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_venc");
            entity.Property(e => e.GrupoSang)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Grupo sanguíneo. Indica el grupo sanguíneo del trabajador")
                .HasColumnName("grupo_sang");
            entity.Property(e => e.LugarNac)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Lugar de Nacimiento del candidato")
                .HasColumnName("lugar_nac");
            entity.Property(e => e.Municipio)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Municipio. Municipio de residencia del trabajador")
                .HasColumnName("municipio");
            entity.Property(e => e.Nac)
                .HasComment("Nacionalidad del candidato. Venezolano (1), Extranjero (2)")
                .HasColumnName("nac");
            entity.Property(e => e.NivelAcad)
                .HasComment("Nivel Academico. Analfabeta (1), Primaria (2), Secundaria (3), Tecnica (4) ó Superior (5)")
                .HasColumnName("nivel_acad");
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(122)
                .IsUnicode(false)
                .HasComputedColumnSql("(rtrim(ltrim(([apellidos]+', ')+[nombres])))", false)
                .HasComment("Apellidos y Nombres del candidato")
                .HasColumnName("nombre_completo");
            entity.Property(e => e.Nombres)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Nombre del candidato")
                .HasColumnName("nombres");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Observaciones generales del candidato")
                .HasColumnName("observaciones");
            entity.Property(e => e.Parroquia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parroquia. Parroquia de residencia del trabajador")
                .HasColumnName("parroquia");
            entity.Property(e => e.Peso)
                .HasComment("Peso. Peso del candidato")
                .HasColumnType("decimal(11, 3)")
                .HasColumnName("peso");
            entity.Property(e => e.Profesion)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Profesion del candidato")
                .HasColumnName("profesion");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Sexo del candidato. Masculino (\"M\"), Femenino (\"F\").")
                .HasColumnName("sexo");
            entity.Property(e => e.Telefono)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Telefono. Telefono del candidato")
                .HasColumnName("telefono");
            entity.Property(e => e.TipoDiscapac)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de Discapacidad: Adquirida (ADQU), Congénita (CONG), Hereditaria (HERE)")
                .HasColumnName("tipo_discapac");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Tratamiento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Tratamiento. Indica si el trabajador se somete a algún tipo de tratamiento")
                .HasColumnName("tratamiento");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Zurdo)
                .HasComment("Zurdo. Indica si el trabajador es zurdo")
                .HasColumnName("zurdo");
        });

        modelBuilder.Entity<SncandiCv>(entity =>
        {
            entity.HasKey(e => e.CoCandi);

            entity.ToTable("sncandi_cv");

            entity.Property(e => e.CoCandi)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del candidato")
                .HasColumnName("co_candi");
            entity.Property(e => e.XmlCv)
                .HasComment("XML que contiene el curriculum vitae del candidato")
                .HasColumnType("xml")
                .HasColumnName("xml_cv");

            entity.HasOne(d => d.CoCandiNavigation).WithOne(p => p.SncandiCv)
                .HasForeignKey<SncandiCv>(d => d.CoCandi)
                .HasConstraintName("FK_sncandi_cv_sncandi");
        });

        modelBuilder.Entity<SncandiPos>(entity =>
        {
            entity.HasKey(e => new { e.CoCandi, e.RengNum }).HasName("PK_snren_pos");

            entity.ToTable("sncandi_pos");

            entity.Property(e => e.CoCandi)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del candidato")
                .HasColumnName("co_candi");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Cargo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cargo para el que se postula el candidato")
                .HasColumnName("cargo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de la postulación para el cargo")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Resultado)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Resultado de la evaluación o entrevista del participante")
                .HasColumnName("resultado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoCandiNavigation).WithMany(p => p.SncandiPos)
                .HasForeignKey(d => d.CoCandi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sncandi_pos_sncandi");
        });

        modelBuilder.Entity<Sncargo>(entity =>
        {
            entity.HasKey(e => e.CoCargo);

            entity.ToTable("sncargo");

            entity.HasIndex(e => e.DesCargo, "IX_sncargo_des_cargo");

            entity.Property(e => e.CoCargo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del cargo del trabajador.")
                .HasColumnName("co_cargo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.ClasifRiesgo)
                .IsUnicode(false)
                .HasComment("Comentario, sobre el riesgo relacionado al cargo")
                .HasColumnName("clasif_riesgo");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento asociado al cargo")
                .HasColumnName("co_depart");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_mone");
            entity.Property(e => e.CoOcupacion)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de clasificacion del cargo en el seguro social")
                .HasColumnName("co_ocupacion");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .IsUnicode(false)
                .HasComment("Comentarios del grado de instrucción, habilidades y destrezas exigidas para el cargo.")
                .HasColumnName("comentarios");
            entity.Property(e => e.DependeDe)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del cargo supervisor inmediato")
                .HasColumnName("depende_de");
            entity.Property(e => e.DesCargo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del cargo del trabajador.")
                .HasColumnName("des_cargo");
            entity.Property(e => e.DireccConfianza)
                .HasComment("Indica si el cargo califica como de dirección o de confianza")
                .HasColumnName("direcc_confianza");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FuncEspecifica)
                .IsUnicode(false)
                .HasComment("Funciones especificas del cargo")
                .HasColumnName("func_especifica");
            entity.Property(e => e.FuncGeneral)
                .IsUnicode(false)
                .HasComment("Funcion general del cargo")
                .HasColumnName("func_general");
            entity.Property(e => e.Lesiones)
                .IsUnicode(false)
                .HasComment("Lesiones a las que esta expuesto el trabajador que ocupe el cargo")
                .HasColumnName("lesiones");
            entity.Property(e => e.NumTrabSug)
                .HasComment("Cantidad de trabajadores requeridos para el cargo")
                .HasColumnName("num_trab_sug");
            entity.Property(e => e.Prevenciones)
                .IsUnicode(false)
                .HasComment("Comentario de las medidas que se deben  considerar para prevenir los riesgos que posee el cargo")
                .HasColumnName("prevenciones");
            entity.Property(e => e.Requisitos)
                .IsUnicode(false)
                .HasComment("Grado de instrucción, habilidades y destrezas exigidas para el cargo.")
                .HasColumnName("requisitos");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Riesgo)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Niveles de riesgo de un cargo RM- Minimo; RB- Bajo; RMD- Medio; RA: Alto; RMX- Maximo")
                .HasColumnName("riesgo");
            entity.Property(e => e.SueldoSug)
                .HasComment("Sueldo sugerido para el cargo")
                .HasColumnType("decimal(11, 2)")
                .HasColumnName("sueldo_sug");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoDepartNavigation).WithMany(p => p.Sncargo)
                .HasForeignKey(d => d.CoDepart)
                .HasConstraintName("FK_sncargo_sndepart");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.Sncargo)
                .HasForeignKey(d => d.CoMone)
                .HasConstraintName("FK_sncargo_snMoneda");

            entity.HasOne(d => d.DependeDeNavigation).WithMany(p => p.InverseDependeDeNavigation)
                .HasForeignKey(d => d.DependeDe)
                .HasConstraintName("FK_sncargo_sncargo");
        });

        modelBuilder.Entity<SncargoSueldo>(entity =>
        {
            entity.HasKey(e => new { e.CoCargo, e.Fecha }).HasName("PK_snsueldocargo");

            entity.ToTable("sncargoSueldo");

            entity.Property(e => e.CoCargo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de cargo asociado al registro")
                .HasColumnName("co_cargo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha desde la cual se tomará en cuenta el Sueldo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Sueldo)
                .HasComment("Sueldo para el cargo")
                .HasColumnType("decimal(11, 2)")
                .HasColumnName("sueldo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCargoNavigation).WithMany(p => p.SncargoSueldo)
                .HasForeignKey(d => d.CoCargo)
                .HasConstraintName("FK_snsueldocargo_sncargo");
        });

        modelBuilder.Entity<Sncernomi>(entity =>
        {
            entity.HasKey(e => e.CoCernomi);

            entity.ToTable("sncernomi");

            entity.HasIndex(e => e.DesCernomi, "IX_sncernomi_des_cernomi");

            entity.Property(e => e.CoCernomi)
                .ValueGeneratedNever()
                .HasComment("Código de contabilizacion")
                .HasColumnName("co_cernomi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesCernomi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del contabilizacion")
                .HasColumnName("des_cernomi");
            entity.Property(e => e.Estado)
                .HasComment("Indica si la nomina ha sido generada o esta cerrada")
                .HasColumnName("estado");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecFin)
                .HasComment("Fecha de finalizacion de la nomina a generar")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_fin");
            entity.Property(e => e.Recupfijo)
                .HasComment("Indica si el proceso a ejecutar se recuperara campos fijos")
                .HasColumnName("recupfijo");
            entity.Property(e => e.Recupnofijo)
                .HasComment("Indica si el proceso a ejecutar se recuperara campos no fijos")
                .HasColumnName("recupnofijo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Sncernomi)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sncernomi_sncont");
        });

        modelBuilder.Entity<Snconcep>(entity =>
        {
            entity.HasKey(e => e.CoConce);

            entity.ToTable("snconcep");

            entity.HasIndex(e => e.DesConce, "IX_snconcep_des_conce");

            entity.Property(e => e.CoConce)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del concepto.")
                .HasColumnName("co_conce");
            entity.Property(e => e.Acumula)
                .HasComment("Acumulado. Identificador que el concepto es usado para acumulados.")
                .HasColumnName("acumula");
            entity.Property(e => e.Aplica)
                .IsUnicode(false)
                .HasComment("Aplicar cuando. Fórmula del \"aplicar cuando\" del concepto.")
                .HasColumnName("aplica");
            entity.Property(e => e.Auxiliar)
                .IsUnicode(false)
                .HasComment("Auxiliar. Fórmula del valor auxiliar del concepto.")
                .HasColumnName("auxiliar");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoTipo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Tipo de Constante")
                .HasColumnName("co_tipo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario. Fórmula del valor del comentario")
                .HasColumnName("comentario");
            entity.Property(e => e.DesConce)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Descripción del concepto.")
                .HasColumnName("des_conce");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.Ejecutar)
                .HasComment("Ejecutar Concepto. Indica en que momento debe ser ejecutado el concepto, si al generar la nómina:1 normal, 2 cierre,3  reapertura")
                .HasColumnName("ejecutar");
            entity.Property(e => e.Encabezado)
                .IsUnicode(false)
                .HasComment("Encabezado de la clase generada del concepto")
                .HasColumnName("encabezado");
            entity.Property(e => e.Expresion)
                .IsUnicode(false)
                .HasComment("Expresión. Fórmula del valor del concepto")
                .HasColumnName("expresion");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Funcion)
                .IsUnicode(false)
                .HasComment("Descripción de lo que hace el concepto")
                .HasColumnName("funcion");
            entity.Property(e => e.Inhabilitado)
                .HasComment("Inhabilitado. Identificador de que el concepto se encuentra inhabilitado, si se encuentra marcado como verdadero no será tomado en cuenta en la generación, cierre o reapertura de la nómina.")
                .HasColumnName("inhabilitado");
            entity.Property(e => e.Noenviar)
                .HasComment("No enviar a contabilidad. Identificador que el concepto cuando se este integrando a contabilidad no sea tomado en cuenta.")
                .HasColumnName("noenviar");
            entity.Property(e => e.Otros1)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros1");
            entity.Property(e => e.Otros10)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros10");
            entity.Property(e => e.Otros11)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros11");
            entity.Property(e => e.Otros12)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros12");
            entity.Property(e => e.Otros13)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros13");
            entity.Property(e => e.Otros14)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros14");
            entity.Property(e => e.Otros15)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros15");
            entity.Property(e => e.Otros2)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros2");
            entity.Property(e => e.Otros3)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros3");
            entity.Property(e => e.Otros4)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros4");
            entity.Property(e => e.Otros5)
                .HasComment("Préstamo. Identificador que el concepto es usado para préstamos.")
                .HasColumnName("otros5");
            entity.Property(e => e.Otros6)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros6");
            entity.Property(e => e.Otros7)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros7");
            entity.Property(e => e.Otros8)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros8");
            entity.Property(e => e.Otros9)
                .HasComment("Para utilizar en casos especiales")
                .HasColumnName("otros9");
            entity.Property(e => e.Prestaciones)
                .HasComment("Prestaciones. Identificador que el concepto es usado para prestaciones.")
                .HasColumnName("prestaciones");
            entity.Property(e => e.ReControlprestamo)
                .HasComment("Concepto relacionado con prestamos detallados")
                .HasColumnName("re_controlprestamo");
            entity.Property(e => e.ReNovedaddia)
                .HasComment("Concepto relacionado con resposos o permisos")
                .HasColumnName("re_novedaddia");
            entity.Property(e => e.ReNovedadhora)
                .HasComment("Concepto relacionado con resposos o permisos")
                .HasColumnName("re_novedadhora");
            entity.Property(e => e.RePrestamo)
                .HasComment("Concepto relacionado con prestamo")
                .HasColumnName("re_prestamo");
            entity.Property(e => e.ReVacacion)
                .HasComment("Concepto relacionado con Vacaciones")
                .HasColumnName("re_vacacion");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.SalarioArt)
                .HasComment("Salario segun articulo 133.")
                .HasColumnName("salarioArt");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de Concepto. Identifica si el concepto es de tipo: 1: asignación, 2: deducción, 3: retención o 4: otro.")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Utilidad)
                .HasComment("Utilidad. Identificador que el concepto es usado para utilidades.")
                .HasColumnName("utilidad");
            entity.Property(e => e.Vacacion)
                .HasComment("Vacación. Identificador que el concepto es usado para vacaciones.")
                .HasColumnName("vacacion");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoTipoNavigation).WithMany(p => p.Snconcep)
                .HasForeignKey(d => d.CoTipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snconcep_sntipo");

            entity.HasMany(d => d.CoGru).WithMany(p => p.CoConce)
                .UsingEntity<Dictionary<string, object>>(
                    "SngrCo",
                    r => r.HasOne<Sngrupo>().WithMany()
                        .HasForeignKey("CoGru")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_sngr_co_sngrupo"),
                    l => l.HasOne<Snconcep>().WithMany()
                        .HasForeignKey("CoConce")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_sngr_co_snconcep"),
                    j =>
                    {
                        j.HasKey("CoConce", "CoGru");
                        j.ToTable("sngr_co");
                        j.HasIndex(new[] { "CoConce" }, "IX_sngr_co_co_conce");
                        j.HasIndex(new[] { "CoGru" }, "IX_sngr_co_co_gru");
                        j.IndexerProperty<string>("CoConce")
                            .HasMaxLength(12)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasComment("Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.")
                            .HasColumnName("co_conce");
                        j.IndexerProperty<string>("CoGru")
                            .HasMaxLength(12)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasComment("Código del grupo del trabajador.  Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.")
                            .HasColumnName("co_gru");
                    });
        });

        modelBuilder.Entity<Snconfva>(entity =>
        {
            entity.HasKey(e => e.CoConfva);

            entity.ToTable("snconfva");

            entity.HasIndex(e => e.CoMapa, "UK_snconfva").IsUnique();

            entity.Property(e => e.CoConfva)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la configuracion del campo")
                .HasColumnName("co_confva");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoMapa)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del mapa")
                .HasColumnName("co_mapa");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesConfva)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la configuracion del campo")
                .HasColumnName("des_confva");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Noedit)
                .HasComment("Indica si son visibles las variables no editables")
                .HasColumnName("noedit");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Todasubica)
                .HasComment("Indica si se seleccionaron todas las ubicaciones")
                .HasColumnName("todasubica");
            entity.Property(e => e.Todoscont)
                .HasComment("Indica si se seleccionaron todos los contratos")
                .HasColumnName("todoscont");
            entity.Property(e => e.Todosdepart)
                .HasComment("Indica si se seleccionaron todos los departamentos")
                .HasColumnName("todosdepart");
            entity.Property(e => e.Todosgru)
                .HasComment("Indica si se seleccionaron todas las agrupaciones")
                .HasColumnName("todosgru");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");
            entity.Property(e => e.Varfre)
                .HasComment("Indica si son visibles las variables de uso frecuente")
                .HasColumnName("varfre");
            entity.Property(e => e.Varoca)
                .HasComment("Indica si son visibles las variables de uso ocacional")
                .HasColumnName("varoca");
        });

        modelBuilder.Entity<SnconfvaAgru>(entity =>
        {
            entity.HasKey(e => new { e.CoConfva, e.RengNum });

            entity.ToTable("snconfva_agru");

            entity.HasIndex(e => new { e.CoConfva, e.Codigo }, "UK_snconfva_agru").IsUnique();

            entity.Property(e => e.CoConfva)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la configuracion del camp")
                .HasColumnName("co_confva");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del valor de la configuracion de la agrupación.")
                .HasColumnName("codigo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoConfvaNavigation).WithMany(p => p.SnconfvaAgru)
                .HasForeignKey(d => d.CoConfva)
                .HasConstraintName("FK_snconfva_agrup_snconfva");

            entity.HasOne(d => d.CodigoNavigation).WithMany(p => p.SnconfvaAgru)
                .HasForeignKey(d => d.Codigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snconfva_agru_sntipo");
        });

        modelBuilder.Entity<SnconfvaCont>(entity =>
        {
            entity.HasKey(e => new { e.CoConfva, e.RengNum });

            entity.ToTable("snconfva_cont");

            entity.HasIndex(e => new { e.CoConfva, e.Codigo }, "UK_snconfva_cont").IsUnique();

            entity.Property(e => e.CoConfva)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la configuracion del campo")
                .HasColumnName("co_confva");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del valor de la configuracion del contrato.")
                .HasColumnName("codigo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoConfvaNavigation).WithMany(p => p.SnconfvaCont)
                .HasForeignKey(d => d.CoConfva)
                .HasConstraintName("FK_snconfva_cont_snconfva");

            entity.HasOne(d => d.CodigoNavigation).WithMany(p => p.SnconfvaCont)
                .HasForeignKey(d => d.Codigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snconfva_cont_sncont");
        });

        modelBuilder.Entity<SnconfvaDepa>(entity =>
        {
            entity.HasKey(e => new { e.CoConfva, e.RengNum });

            entity.ToTable("snconfva_depa");

            entity.HasIndex(e => new { e.CoConfva, e.Codigo }, "UK_snconfva_depa").IsUnique();

            entity.Property(e => e.CoConfva)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la configuración del campo")
                .HasColumnName("co_confva");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del valor de la configuracion del departamento.")
                .HasColumnName("codigo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoConfvaNavigation).WithMany(p => p.SnconfvaDepa)
                .HasForeignKey(d => d.CoConfva)
                .HasConstraintName("FK_snconfva_depa_snconfva");

            entity.HasOne(d => d.CodigoNavigation).WithMany(p => p.SnconfvaDepa)
                .HasForeignKey(d => d.Codigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snconfva_depa_sndepart");
        });

        modelBuilder.Entity<SnconfvaUbic>(entity =>
        {
            entity.HasKey(e => new { e.CoConfva, e.RengNum });

            entity.ToTable("snconfva_ubic");

            entity.HasIndex(e => new { e.CoConfva, e.Codigo }, "UK_snconfva_ubic").IsUnique();

            entity.Property(e => e.CoConfva)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la configuración del campo")
                .HasColumnName("co_confva");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del valor de la configuracion de la ubicación.")
                .HasColumnName("codigo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoConfvaNavigation).WithMany(p => p.SnconfvaUbic)
                .HasForeignKey(d => d.CoConfva)
                .HasConstraintName("FK_snconfva_ubic_snconfva");

            entity.HasOne(d => d.CodigoNavigation).WithMany(p => p.SnconfvaUbic)
                .HasForeignKey(d => d.Codigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snconfva_ubic_snubicacion");
        });

        modelBuilder.Entity<Snconsecutivo>(entity =>
        {
            entity.HasKey(e => e.Campo);

            entity.ToTable("snconsecutivo");

            entity.Property(e => e.Campo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre del campo de la tabla del cual se va a almacenar el ultimo valor cosecutivo almacenado para ese campo")
                .HasColumnName("campo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Valor)
                .HasComment("Valor del último cosecutivo almacenado para un campo")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<Snconst>(entity =>
        {
            entity.HasKey(e => e.CoConst);

            entity.ToTable("snconst");

            entity.HasIndex(e => e.DesConst, "IX_snconst_des_const");

            entity.Property(e => e.CoConst)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la constante.")
                .HasColumnName("co_const");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoTipo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Tipo de Constante")
                .HasColumnName("co_tipo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesConst)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la constante.")
                .HasColumnName("des_const");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de Constante. Identifica si la constante es de tipo: 1: numérico, 2: alfanumérico o 3: fecha.")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValC)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Valor de la constante si es de tipo carácter.")
                .HasColumnName("val_c");
            entity.Property(e => e.ValF)
                .HasComment("Valor de la constante si es de tipo fecha.")
                .HasColumnType("smalldatetime")
                .HasColumnName("val_f");
            entity.Property(e => e.ValN)
                .HasComment("Valor de la constante si es de tipo numérico.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("val_n");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoTipoNavigation).WithMany(p => p.Snconst)
                .HasForeignKey(d => d.CoTipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snconst_sntipo");
        });

        modelBuilder.Entity<Sncont>(entity =>
        {
            entity.HasKey(e => e.CoCont);

            entity.ToTable("sncont");

            entity.HasIndex(e => e.CoIngr, "IX_sncont_co_ingr");

            entity.HasIndex(e => e.CodBen, "IX_sncont_cod_ben");

            entity.HasIndex(e => e.CodCaja, "IX_sncont_cod_caja");

            entity.HasIndex(e => e.CodCta, "IX_sncont_cod_cta");

            entity.HasIndex(e => e.DesCont, "IX_sncont_des_cont");

            entity.HasIndex(e => e.FormaPag, "IX_sncont_forma_pag");

            entity.HasIndex(e => e.TipCont, "IX_sncont_tip_cont");

            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato.")
                .HasColumnName("co_cont");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCalenlaboral)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Calendario de dias laborales")
                .HasColumnName("co_calenlaboral");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del beneficiario. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la caja. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_suc");
            entity.Property(e => e.DesCont)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del contrato.")
                .HasColumnName("des_cont");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecInic)
                .HasComment("Fecha de inicio del contrato. A partir del cual se comenzará a generar las nóminas del contrato.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_inic");
            entity.Property(e => e.FecUlt)
                .HasComment("Fecha de la última nómina generada al contrato.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ult");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la forma de pago. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("forma_pag");
            entity.Property(e => e.InaInjustif)
                .HasComment("Indica si se toman en cuanta  las inasistencias injustificadas en los dias trabajados")
                .HasColumnName("ina_injustif");
            entity.Property(e => e.InaJustif)
                .HasComment("Indica si se toman en cuanta las inasistencias justificadas en los dias trabajados")
                .HasColumnName("ina_justif");
            entity.Property(e => e.Otro1)
                .HasComment("Indica si se toman en cuanta otro tipo de inasistencias en los dias trabajados")
                .HasColumnName("otro1");
            entity.Property(e => e.Otro2)
                .HasComment("Indica si se toman en cuanta otro tipo de inasistencias en los dias trabajados")
                .HasColumnName("otro2");
            entity.Property(e => e.Reposos)
                .HasComment("Indica si se toman en cuanta los reposos en los dias trabajados")
                .HasColumnName("reposos");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Suspension)
                .HasComment("Indica si se toman en cuanta las suspensiones en los dias trabajados")
                .HasColumnName("suspension");
            entity.Property(e => e.TipCont)
                .HasComment("Tipo de Contrato. Identifica si el contrato es de tipo: 1: semanal, 2: quincenal, 3: mensual o 4: otro.")
                .HasColumnName("tip_cont");
            entity.Property(e => e.TipVac)
                .HasComment("Manejo de vacaciones")
                .HasColumnName("tip_vac");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Vacaciones)
                .HasComment("Indica si se toman en cuanta las vacaciones en los dias trabajados")
                .HasColumnName("vacaciones");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCalenlaboralNavigation).WithMany(p => p.Sncont)
                .HasForeignKey(d => d.CoCalenlaboral)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sncont_sncalen");

            entity.HasMany(d => d.CoGru).WithMany(p => p.CoCont)
                .UsingEntity<Dictionary<string, object>>(
                    "SnconGr",
                    r => r.HasOne<Sngrupo>().WithMany()
                        .HasForeignKey("CoGru")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_sncon_gr_sngrupo"),
                    l => l.HasOne<Sncont>().WithMany()
                        .HasForeignKey("CoCont")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_sncon_gr_sncont"),
                    j =>
                    {
                        j.HasKey("CoCont", "CoGru");
                        j.ToTable("sncon_gr");
                        j.HasIndex(new[] { "CoCont" }, "IX_sncon_gr_co_cont");
                        j.HasIndex(new[] { "CoGru" }, "IX_sncon_gr_co_gru");
                        j.IndexerProperty<string>("CoCont")
                            .HasMaxLength(12)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.")
                            .HasColumnName("co_cont");
                        j.IndexerProperty<string>("CoGru")
                            .HasMaxLength(12)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasComment("Código del grupo del trabajador. Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.")
                            .HasColumnName("co_gru");
                    });
        });

        modelBuilder.Entity<SncontPrec>(entity =>
        {
            entity.HasKey(e => new { e.CoCont, e.CoContPrec });

            entity.ToTable("sncont_prec");

            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de Contrato")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoContPrec)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de Contrato de Precedencia")
                .HasColumnName("co_cont_prec");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que ingreso el registro")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inserción del registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la ultima modificación del registro")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reservado por el sistema")
                .HasColumnName("revisado");
            entity.Property(e => e.Rowguid)
                .HasComment("Identificador Unico")
                .HasDefaultValueSql("(newid())", "DF_sncont_prec_rowguid")
                .HasColumnName("rowguid");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de Precedencia (Advertir - No permitir)")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reservado por el sistema")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Marca de tiempo usada en el control de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.SncontPrecCoContNavigation)
                .HasForeignKey(d => d.CoCont)
                .HasConstraintName("FK_sncont_prec_sncont");

            entity.HasOne(d => d.CoContPrecNavigation).WithMany(p => p.SncontPrecCoContPrecNavigation)
                .HasForeignKey(d => d.CoContPrec)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sncont_prec_sncont1");
        });

        modelBuilder.Entity<SncontrPol>(entity =>
        {
            entity.HasKey(e => e.NumContrpol);

            entity.ToTable("sncontr_pol");

            entity.Property(e => e.NumContrpol)
                .ValueGeneratedNever()
                .HasComment("Número del control de póliza")
                .HasColumnName("num_contrpol");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCampofam)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo (para la deduccion de la poliza del Familiar)")
                .HasColumnName("co_campofam");
            entity.Property(e => e.CoCampotrab)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo (para la deduccion de la poliza del trabajador)")
                .HasColumnName("co_campotrab");
            entity.Property(e => e.CoEmpserv)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la Empresa de Servicios")
                .HasColumnName("co_empserv");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .IsUnicode(false)
                .HasComment("Comentarios")
                .HasColumnName("comentarios");
            entity.Property(e => e.DesPoliza)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del control de la póliza")
                .HasColumnName("des_poliza");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecRegistro)
                .HasComment("Fecha de registro del control de la póliza")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_registro");
            entity.Property(e => e.Inactivo)
                .HasComment("Indica si esta Inactivo o no")
                .HasColumnName("inactivo");
            entity.Property(e => e.PorcentPatr)
                .HasComment("Porcentraje del Patrono a cancelar")
                .HasColumnName("porcent_patr");
            entity.Property(e => e.PorcentTrab)
                .HasComment("Porcentraje del Trabajador a cancelar")
                .HasColumnName("porcent_trab");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.TipoPoliza)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de Póliza")
                .HasColumnName("tipo_poliza");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCampofamNavigation).WithMany(p => p.SncontrPolCoCampofamNavigation)
                .HasForeignKey(d => d.CoCampofam)
                .HasConstraintName("FK_sncontr_pol2_snvaria");

            entity.HasOne(d => d.CoCampotrabNavigation).WithMany(p => p.SncontrPolCoCampotrabNavigation)
                .HasForeignKey(d => d.CoCampotrab)
                .HasConstraintName("FK_sncontr_pol1_snvaria");

            entity.HasOne(d => d.CoEmpservNavigation).WithMany(p => p.SncontrPol)
                .HasForeignKey(d => d.CoEmpserv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sncontr_pol_snempserv");
        });

        modelBuilder.Entity<Sncurso>(entity =>
        {
            entity.HasKey(e => e.CoCurso);

            entity.ToTable("sncurso");

            entity.HasIndex(e => e.DesCurso, "IX_sncurso_des_curso");

            entity.Property(e => e.CoCurso)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Curso")
                .HasColumnName("co_curso");
            entity.Property(e => e.Asistentegrupo)
                .HasComment("Indicará si el costo es por persona o por grupo de persona. (0) Por asistente. (1) Por grupo")
                .HasColumnName("asistentegrupo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoTipocurso)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Adiestramiento")
                .HasColumnName("co_tipocurso");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Contenido)
                .IsUnicode(false)
                .HasComment("Contenido del curso")
                .HasColumnName("contenido");
            entity.Property(e => e.Costoxhora)
                .HasComment("Costo x hora del curso")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costoxhora");
            entity.Property(e => e.DesCurso)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del Curso")
                .HasColumnName("des_curso");
            entity.Property(e => e.Duracion)
                .HasComment("Duración de curso")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("duracion");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Modalidad)
                .HasComment("Hora de Inicio del Curso")
                .HasColumnName("modalidad");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoTipocursoNavigation).WithMany(p => p.Sncurso)
                .HasForeignKey(d => d.CoTipocurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sntipocurso_sncurso");
        });

        modelBuilder.Entity<Sndepart>(entity =>
        {
            entity.HasKey(e => e.CoDepart);

            entity.ToTable("sndepart");

            entity.HasIndex(e => e.CoIngr, "IX_sndepart_co_ingr");

            entity.HasIndex(e => e.CodBen, "IX_sndepart_cod_ben");

            entity.HasIndex(e => e.CodCaja, "IX_sndepart_cod_caja");

            entity.HasIndex(e => e.CodCta, "IX_sndepart_cod_cta");

            entity.HasIndex(e => e.DesDepart, "IX_sndepart_des_depart");

            entity.HasIndex(e => e.FormaPag, "IX_sndepart_forma_pag");

            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento.")
                .HasColumnName("co_depart");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCalenlaboral)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Calendario de dias laborales")
                .HasColumnName("co_calenlaboral");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del beneficiario. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la caja. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_suc");
            entity.Property(e => e.DesDepart)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del departamento.")
                .HasColumnName("des_depart");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la forma de pago. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("forma_pag");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCalenlaboralNavigation).WithMany(p => p.Sndepart)
                .HasForeignKey(d => d.CoCalenlaboral)
                .HasConstraintName("FK_sndepart_sncalen");
        });

        modelBuilder.Entity<Sndocumentodigital>(entity =>
        {
            entity.HasKey(e => new { e.CoDocDig, e.CodEmp }).HasName("PK_sndocumentodigital_1");

            entity.ToTable("sndocumentodigital");

            entity.Property(e => e.CoDocDig)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código documento digital")
                .HasColumnName("co_doc_dig");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código trabajador")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Archivo)
                .HasComment("Archivo xps")
                .HasColumnName("archivo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoTipoDoc)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código tipo de documento digital")
                .HasColumnName("co_tipo_doc");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesDocDig)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción documento digital")
                .HasColumnName("des_doc_dig");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoTipoDocNavigation).WithMany(p => p.Sndocumentodigital)
                .HasForeignKey(d => d.CoTipoDoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sndocumentodigital_sntipoDocDigital");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Sndocumentodigital)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sndocumentodigital_snemple");
        });

        modelBuilder.Entity<SnemCo>(entity =>
        {
            entity.HasKey(e => new { e.CoConce, e.CodEmp });

            entity.ToTable("snem_co");

            entity.HasIndex(e => e.CoConce, "IX_snem_co_co_conce");

            entity.HasIndex(e => e.CoGru, "IX_snem_co_co_gru");

            entity.HasIndex(e => e.CodEmp, "IX_snem_co_cod_emp");

            entity.Property(e => e.CoConce)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.")
                .HasColumnName("co_conce");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CoGru)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de conceptos. Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.")
                .HasColumnName("co_gru");

            entity.HasOne(d => d.CoConceNavigation).WithMany(p => p.SnemCo)
                .HasForeignKey(d => d.CoConce)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snem_co_snconcep");

            entity.HasOne(d => d.CoGruNavigation).WithMany(p => p.SnemCo)
                .HasForeignKey(d => d.CoGru)
                .HasConstraintName("FK_snem_co_sngrupo");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnemCo)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snem_co_snemple");
        });

        modelBuilder.Entity<SnemGr>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.CoGru });

            entity.ToTable("snem_gr");

            entity.HasIndex(e => e.CoCont, "IX_snem_gr_co_cont");

            entity.HasIndex(e => e.CoGru, "IX_snem_gr_co_gru");

            entity.HasIndex(e => e.CodEmp, "IX_snem_gr_cod_emp");

            entity.HasIndex(e => new { e.CodEmp, e.CoGru }, "IX_snem_gr_cod_emp_co_gru");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CoGru)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo del trabajador. Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.")
                .HasColumnName("co_gru");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.SnemGr)
                .HasForeignKey(d => d.CoCont)
                .HasConstraintName("FK_snem_gr_sncont");

            entity.HasOne(d => d.CoGruNavigation).WithMany(p => p.SnemGr)
                .HasForeignKey(d => d.CoGru)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snem_gr_sngrupo");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnemGr)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snem_gr_snemple");
        });

        modelBuilder.Entity<SnemVa>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.CoVar });

            entity.ToTable("snem_va");

            entity.HasIndex(e => e.CoGru, "IX_snem_va_co_gru");

            entity.HasIndex(e => e.CoVar, "IX_snem_va_co_var");

            entity.HasIndex(e => e.CodEmp, "IX_snem_va_cod_emp");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CoVar)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo del trabajador. Este campo se relaciona a la tabla SNVARIA  a través del campo CO_VAR de la tabla.")
                .HasColumnName("co_var");
            entity.Property(e => e.CoGru)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de conceptos. Este campo se relaciona a la tabla SNGRUPO a través del campo CO_GRU de la tabla.")
                .HasColumnName("co_gru");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario del campo del trabajador.")
                .HasColumnName("comentario");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValC)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasComment("Valor del campo del trabajador si es de tipo carácter.")
                .HasColumnName("val_c");
            entity.Property(e => e.ValF)
                .HasComment("Valor del campo del trabajador si es de tipo fecha.")
                .HasColumnType("smalldatetime")
                .HasColumnName("val_f");
            entity.Property(e => e.ValN)
                .HasComment("Valor del campo del trabajador si es de tipo numérico.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("val_n");

            entity.HasOne(d => d.CoGruNavigation).WithMany(p => p.SnemVa)
                .HasForeignKey(d => d.CoGru)
                .HasConstraintName("FK_snem_va_sngrupo");

            entity.HasOne(d => d.CoVarNavigation).WithMany(p => p.SnemVa)
                .HasForeignKey(d => d.CoVar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snem_va_snvaria");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnemVa)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snem_va_snemple");
        });

        modelBuilder.Entity<Snemple>(entity =>
        {
            entity.HasKey(e => e.CodEmp);

            entity.ToTable("snemple", tb => tb.HasTrigger("TrigNovedades_snemple"));

            entity.HasIndex(e => e.Apellidos, "IX_snemple_apellidos");

            entity.HasIndex(e => e.Ci, "IX_snemple_ci");

            entity.HasIndex(e => e.CoBan, "IX_snemple_co_ban");

            entity.HasIndex(e => e.CoCargo, "IX_snemple_co_cargo");

            entity.HasIndex(e => e.CoCont, "IX_snemple_co_cont");

            entity.HasIndex(e => e.CoDepart, "IX_snemple_co_depart");

            entity.HasIndex(e => e.CoIngr, "IX_snemple_co_ingr");

            entity.HasIndex(e => e.CodBen, "IX_snemple_cod_ben");

            entity.HasIndex(e => e.CodCaja, "IX_snemple_cod_caja");

            entity.HasIndex(e => e.CodCta, "IX_snemple_cod_cta");

            entity.HasIndex(e => e.FormaPag, "IX_snemple_forma_pag");

            entity.HasIndex(e => e.Nombres, "IX_snemple_nombres");

            entity.HasIndex(e => e.Status, "IX_snemple_status");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.AlergicoA)
                .IsUnicode(false)
                .HasComment("Alergico a. Indica si el trabajador padece de alergias")
                .HasColumnName("alergico_a");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Apellidos del trabajador.  (no se encuentra actualmente en uso)")
                .HasColumnName("apellidos");
            entity.Property(e => e.AvisarA)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Avisar en caso de emergencia. Nombre de la persona contacto en caso de emergencia")
                .HasColumnName("avisar_a");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Cargosueldo).HasColumnName("cargosueldo");
            entity.Property(e => e.Carnet)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasComment("Carnet. Número de carnet del trabajador")
                .HasColumnName("carnet");
            entity.Property(e => e.CertAptitud)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("Certificado de aptitud. Indica el certificado de aptitud del trabajador")
                .HasColumnName("cert_aptitud");
            entity.Property(e => e.Ci)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cédula de identidad del trabajador.")
                .HasColumnName("ci");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Clasificación. Indica la clasificación de discapacidad del trabajador")
                .HasColumnName("clasificacion");
            entity.Property(e => e.CoAsegurado)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Código del asegurado. Indica el código del trabajador asegurado por el Seguro Social")
                .HasColumnName("co_asegurado");
            entity.Property(e => e.CoBan)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del banco.")
                .HasColumnName("co_ban");
            entity.Property(e => e.CoBan1)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del banco.")
                .HasColumnName("co_ban1");
            entity.Property(e => e.CoBan2)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del banco.")
                .HasColumnName("co_ban2");
            entity.Property(e => e.CoBan3)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del banco.")
                .HasColumnName("co_ban3");
            entity.Property(e => e.CoBan4)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del banco.")
                .HasColumnName("co_ban4");
            entity.Property(e => e.CoCargo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del cargo del trabajador. Este campo se relaciona a la tabla SNCARGO  a través del campo CO_CARGO de la tabla.")
                .HasColumnName("co_cargo");
            entity.Property(e => e.CoCert)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Código de certificación. Código del certificado del trabajador")
                .HasColumnName("co_cert");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento. Este campo se relaciona a la tabla SNDEPART  a través del campo CO_DEPART de la tabla.")
                .HasColumnName("co_depart");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_mone");
            entity.Property(e => e.CoRepsegind)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Código del representante de seguridad industrial. Indica el código del representante de seguridad industrial")
                .HasColumnName("co_repsegind");
            entity.Property(e => e.CoUbicacion)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la ubicación de la empresa donde labora el trabajador")
                .HasColumnName("co_ubicacion");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del beneficiario. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la caja. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCandi)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("codigo del candidato en caso de que se haya exportado desde la pantalla candidato")
                .HasColumnName("cod_candi");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodEmpresa)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador")
                .HasColumnName("cod_empresa");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_suc");
            entity.Property(e => e.Condicion)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComment("Condición. Indica la condición del trabajador")
                .HasColumnName("condicion");
            entity.Property(e => e.CorreoE)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Correo Electronico del trabajador")
                .HasColumnName("correo_e");
            entity.Property(e => e.CorreoE2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_snemple_correo_e_2")
                .HasColumnName("correo_e_2");
            entity.Property(e => e.CtaBanc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.")
                .HasColumnName("cta_banc");
            entity.Property(e => e.CtaBanc1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.")
                .HasColumnName("cta_banc1");
            entity.Property(e => e.CtaBanc2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.")
                .HasColumnName("cta_banc2");
            entity.Property(e => e.CtaBanc3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.")
                .HasColumnName("cta_banc3");
            entity.Property(e => e.CtaBanc4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Cuenta bancaria del Trabajador. El número de cuenta bancaria en la cual se le deposita al trabajador.")
                .HasColumnName("cta_banc4");
            entity.Property(e => e.CtaFecing1)
                .HasComment("Fecha de Ingreso de la cuenta 1 (Nomina)")
                .HasColumnType("smalldatetime")
                .HasColumnName("cta_fecing1");
            entity.Property(e => e.CtaFecing2)
                .HasComment("Fecha de Ingreso de la cuenta 2 (Apartado de Vivienda)")
                .HasColumnType("smalldatetime")
                .HasColumnName("cta_fecing2");
            entity.Property(e => e.CtaFecing3)
                .HasComment("Fecha de Ingreso de la cuenta 3 (Fideicomiso)")
                .HasColumnType("smalldatetime")
                .HasColumnName("cta_fecing3");
            entity.Property(e => e.CtaFecing4)
                .HasComment("Fecha de Ingreso de la cuenta 4 (Bono Alimentación)")
                .HasColumnType("smalldatetime")
                .HasColumnName("cta_fecing4");
            entity.Property(e => e.DesFoto)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("No se encuentra actualmente en uso.")
                .HasColumnName("des_foto");
            entity.Property(e => e.DirContact)
                .IsUnicode(false)
                .HasComment("Dirección de contacto. Dirección de la persona contacto en caso de emergencia")
                .HasColumnName("dir_contact");
            entity.Property(e => e.Direccion)
                .IsUnicode(false)
                .HasComment("Dirección del trabajador.")
                .HasColumnName("direccion");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.Discapacitado)
                .HasComment("Discapacitado. Indica si el trabajador sufre de discapacidad")
                .HasColumnName("discapacitado");
            entity.Property(e => e.EdoCiv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Estado civil del trabajador. Identifica el estado civil del trabajador: C: casado, D: divorciado, S: soltero, V: viudo u O: otro.")
                .HasColumnName("edo_civ");
            entity.Property(e => e.Enfermedades)
                .IsUnicode(false)
                .HasComment("Enfermedades. Indica las enfermedades que padece el trabajador")
                .HasColumnName("enfermedades");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Estado. Estado de residencia del trabajador")
                .HasColumnName("estado");
            entity.Property(e => e.Estatura)
                .HasComment("Estatura. Indica la estatura del trabajador")
                .HasColumnType("decimal(11, 2)")
                .HasColumnName("estatura");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaEgr)
                .HasComment("Fecha de egreso del trabajador.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_egr");
            entity.Property(e => e.FechaExp)
                .HasComment("Fecha de Expedición. Inidica la fecha de expedición del carnet de discapacidad")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_exp");
            entity.Property(e => e.FechaIng)
                .HasComment("Fecha de ingreso del trabajador.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_ing");
            entity.Property(e => e.FechaNac)
                .HasComment("Fecha de nacimiento del trabajador.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_nac");
            entity.Property(e => e.FechaVenc)
                .HasComment("Fecha de vencimiento. Indica la fecha de vencimiento del carnet de discapacidad")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_venc");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la forma de pago. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("forma_pag");
            entity.Property(e => e.Foto)
                .HasComment("Foto del trabajador. Pueden ser archivos de tipo: BMP, JPG y GIF")
                .HasColumnType("image")
                .HasColumnName("foto");
            entity.Property(e => e.FueroSindic)
                .HasComment("Define si el trabajador goza de fuero sindical")
                .HasColumnName("fuero_sindic");
            entity.Property(e => e.GradoLic)
                .HasComment("Grado de licencia. Indica el grado de la licencia del trabajador")
                .HasColumnName("grado_lic");
            entity.Property(e => e.GrupoSang)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Grupo sanguíneo. Indica el grupo sanguíneo del trabajador")
                .HasColumnName("grupo_sang");
            entity.Property(e => e.LibMilitar)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Número de Libreta Militar del trabajador")
                .HasColumnName("lib_militar");
            entity.Property(e => e.Licencia)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Licencia. Indica el número de la licencia del trabajador")
                .HasColumnName("licencia");
            entity.Property(e => e.LugarNac)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Lugar de Nacimiento  del trabajador")
                .HasColumnName("lugar_nac");
            entity.Property(e => e.Motivo)
                .IsUnicode(false)
                .HasComment("Motivo de egreso del trabajador.")
                .HasColumnName("motivo");
            entity.Property(e => e.Municipio)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Municipio. Municipio de residencia del trabajador")
                .HasColumnName("municipio");
            entity.Property(e => e.Nac)
                .HasComment("Nacionalidad del empleado. Identifica la nacionalidad del empleado: 1: Venezolano, 2: extranjero")
                .HasColumnName("nac");
            entity.Property(e => e.NivelAcad)
                .HasComment("Nivel Academico del empleado: Superor (0), Técnica (1), Secundaria (2), Primaria (3), Analfabeta (4)")
                .HasColumnName("nivel_acad");
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(122)
                .IsUnicode(false)
                .HasComputedColumnSql("(rtrim(ltrim(([apellidos]+', ')+[nombres])))", false)
                .HasComment("Apellidos y Nombres del candidato")
                .HasColumnName("nombre_completo");
            entity.Property(e => e.Nombres)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Nombre del trabajador.")
                .HasColumnName("nombres");
            entity.Property(e => e.Observaciones)
                .IsUnicode(false)
                .HasComment("Observaciones. Indica alguna observación adicional del trabajador")
                .HasColumnName("observaciones");
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComment("Ocupación. Indica la ocupación del trabajador: Propietario o Socio (PROP), Trabajadores (TRAB), Gerente o Director (GERE), Empleado (EMPL), Obrero (OBRE), Aprendices (APRE), Trabajadores que laboran menos de la jornada laboral, Adolescente (ADOL), Extranjero (EXTR), Discapacitado (DISC)")
                .HasColumnName("ocupacion");
            entity.Property(e => e.Parroquia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parroquia. Parroquia de residencia del trabajador")
                .HasColumnName("parroquia");
            entity.Property(e => e.Pasaporte)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasComment("Pasaporte del trabajador")
                .HasColumnName("pasaporte");
            entity.Property(e => e.PermMenor)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("Permiso al menor. Indica el número de permiso al menor para el trabajador")
                .HasColumnName("perm_menor");
            entity.Property(e => e.Peso)
                .HasComment("Peso. Indica el peso del trabajador")
                .HasColumnType("decimal(11, 3)")
                .HasColumnName("peso");
            entity.Property(e => e.Profesion)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Profesion del empleado.")
                .HasColumnName("profesion");
            entity.Property(e => e.RepSegindust)
                .HasComment("Representante de seguridad industrial. Indica el nombre del representante de seguridad industrial")
                .HasColumnName("rep_segindust");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Rif)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("RIF del trabajador")
                .HasColumnName("rif");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Sexo del trabajador. Identifica el sexo del trabajador: M : Masculino, F : Femenino.")
                .HasColumnName("sexo");
            entity.Property(e => e.Sindicalizado)
                .HasComment("Sindicalizado. Indica si el trabajador está sindicalizado")
                .HasColumnName("sindicalizado");
            entity.Property(e => e.Status)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Status del Trabajador. Identificador del status del trabajador: A: activo, I: inactivo, L: liquidado, O: otro , PL: por liquidar o EL: Parcialmente liquidado.")
                .HasColumnName("status");
            entity.Property(e => e.Supervisor)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Supervisor. Código del trabajador supervisor")
                .HasColumnName("supervisor");
            entity.Property(e => e.TallaCamisa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("Talla de camisa. Indica la talla de camisa del trabajador")
                .HasColumnName("talla_camisa");
            entity.Property(e => e.TallaCasco)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("Talla de Casco. Indica la talla del Casco del trabajador")
                .HasColumnName("talla_casco");
            entity.Property(e => e.TallaOtro1)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("Talla otro 1. Se utiliza como auxiliar para guardar una talla")
                .HasColumnName("talla_otro1");
            entity.Property(e => e.TallaOtro2)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("Talla otro 2. Se utiliza como auxiliar para guardar una talla")
                .HasColumnName("talla_otro2");
            entity.Property(e => e.TallaPant)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("Talla de pantalón. Indica la talla de pantalón del trabajador")
                .HasColumnName("talla_pant");
            entity.Property(e => e.TallaZap)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasComment("Talla de zapatos. Indica la talla de zapatos del trabajador")
                .HasColumnName("talla_zap");
            entity.Property(e => e.Telefono)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Teléfono del trabajador.")
                .HasColumnName("telefono");
            entity.Property(e => e.TelfContact)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Teléfono de contacto. Teléfono de contacto en caso de emergecia")
                .HasColumnName("telf_contact");
            entity.Property(e => e.TipEgr)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de egreso del trabajador. Identifica el tipo de egreso del trabajador: DJ: despido justificado, DI: despido injustificado, R: renuncia, O1: otro 1, O2: otro 2 u O3: otro 3.")
                .HasColumnName("tip_egr");
            entity.Property(e => e.TipoCont)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("tipo de contrato del trabajador Tiempo Determinado (TD), Tiempo Indeterminado (TI) o Obra Determinada (OD)")
                .HasColumnName("tipo_cont");
            entity.Property(e => e.TipoCta1)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador")
                .HasColumnName("tipo_cta1");
            entity.Property(e => e.TipoCta2)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador")
                .HasColumnName("tipo_cta2");
            entity.Property(e => e.TipoCta3)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de cuenta. Indica el tipo de cuenta de la cuenta del trabajador")
                .HasColumnName("tipo_cta3");
            entity.Property(e => e.TipoDiscapac)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de discapacidad. Indica el tipo de discapacidad del trabajador")
                .HasColumnName("tipo_discapac");
            entity.Property(e => e.TipoMintra)
                .HasComment("Tipo MINTRA. Indica el tip de trabajador ante el MINTRA")
                .HasColumnName("tipo_mintra");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Tratamiento)
                .IsUnicode(false)
                .HasComment("Tratamiento. Indica si el trabajador se somete a algún tipo de tratamiento")
                .HasColumnName("tratamiento");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Ubicación. Ubicación de residencia del trabajador")
                .HasColumnName("ubicacion");
            entity.Property(e => e.Uniformes)
                .HasComment("Uniformes. Indica si el trabajador utilza uniforme")
                .HasColumnName("uniformes");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Vehiculo)
                .HasComment("Vehículo. Indica si el trabajador posee vehículo")
                .HasColumnName("vehiculo");
            entity.Property(e => e.Zurdo)
                .HasComment("Zurdo. Indica si el trabajador es zurdo")
                .HasColumnName("zurdo");

            entity.HasOne(d => d.CoBanNavigation).WithMany(p => p.SnempleCoBanNavigation)
                .HasForeignKey(d => d.CoBan)
                .HasConstraintName("FK_snemple_snbanco");

            entity.HasOne(d => d.CoBan1Navigation).WithMany(p => p.SnempleCoBan1Navigation)
                .HasForeignKey(d => d.CoBan1)
                .HasConstraintName("FK_snemple_snbanco1");

            entity.HasOne(d => d.CoBan2Navigation).WithMany(p => p.SnempleCoBan2Navigation)
                .HasForeignKey(d => d.CoBan2)
                .HasConstraintName("FK_snemple_snbanco2");

            entity.HasOne(d => d.CoBan3Navigation).WithMany(p => p.SnempleCoBan3Navigation)
                .HasForeignKey(d => d.CoBan3)
                .HasConstraintName("FK_snemple_snbanco3");

            entity.HasOne(d => d.CoBan4Navigation).WithMany(p => p.SnempleCoBan4Navigation)
                .HasForeignKey(d => d.CoBan4)
                .HasConstraintName("FK_snemple_snbanco4");

            entity.HasOne(d => d.CoCargoNavigation).WithMany(p => p.Snemple)
                .HasForeignKey(d => d.CoCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snemple_sncargo");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Snemple)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snemple_sncont");

            entity.HasOne(d => d.CoDepartNavigation).WithMany(p => p.Snemple)
                .HasForeignKey(d => d.CoDepart)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snemple_sndepart");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.Snemple)
                .HasForeignKey(d => d.CoMone)
                .HasConstraintName("FK_snemple_snMoneda");

            entity.HasOne(d => d.CoUbicacionNavigation).WithMany(p => p.Snemple)
                .HasForeignKey(d => d.CoUbicacion)
                .HasConstraintName("FK_snemple_snubicacion");

            entity.HasOne(d => d.SupervisorNavigation).WithMany(p => p.InverseSupervisorNavigation)
                .HasForeignKey(d => d.Supervisor)
                .HasConstraintName("FK_snemple_snemple");
        });

        modelBuilder.Entity<SnempleCur>(entity =>
        {
            entity.HasKey(e => new { e.CoPlanifcurso, e.RengNum });

            entity.ToTable("snemple_cur");

            entity.HasIndex(e => e.CodEmp, "IX_cod_emp");

            entity.HasIndex(e => new { e.CoPlanifcurso, e.CodEmp }, "UK_snemple_cur").IsUnique();

            entity.Property(e => e.CoPlanifcurso)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del curso")
                .HasColumnName("co_planifcurso");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Calificacion)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Establece la calificacion obtenida por el trabajador con respecto al curso")
                .HasColumnName("calificacion");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Certificado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Establece si el trabajador obtuvo el certificado del curso")
                .HasColumnName("certificado");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Empleado")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Confirmado)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Establece si el trabajador está confirmado")
                .HasColumnName("confirmado");
            entity.Property(e => e.Culmino)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Establece si el trabajador culminó el curso")
                .HasColumnName("culmino");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoPlanifcursoNavigation).WithMany(p => p.SnempleCur)
                .HasForeignKey(d => d.CoPlanifcurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snemple_cur_snplanifcurso");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleCur)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snemple_cur_snemple");
        });

        modelBuilder.Entity<SnempleCv>(entity =>
        {
            entity.HasKey(e => e.CodEmp);

            entity.ToTable("snemple_cv");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.XmlCv)
                .HasComment("XML que contiene el curriculum vitae del empleado")
                .HasColumnType("xml")
                .HasColumnName("xml_cv");

            entity.HasOne(d => d.CodEmpNavigation).WithOne(p => p.SnempleCv)
                .HasForeignKey<SnempleCv>(d => d.CodEmp)
                .HasConstraintName("FK_snemple_cv_snemple");
        });

        modelBuilder.Entity<SnempleDatlab>(entity =>
        {
            entity.HasKey(e => e.CodEmp);

            entity.ToTable("snemple_datlab");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cod_emp");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CargaFamiliar).HasColumnName("carga_familiar");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("co_us_mo")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DiscAccidTrabajo).HasColumnName("disc_accid_trabajo");
            entity.Property(e => e.DiscAuditiva).HasColumnName("disc_auditiva");
            entity.Property(e => e.DiscIntelectual).HasColumnName("disc_intelectual");
            entity.Property(e => e.DiscMental).HasColumnName("disc_mental");
            entity.Property(e => e.DiscMuscEsq).HasColumnName("disc_musc_esq");
            entity.Property(e => e.DiscOtra).HasColumnName("disc_otra");
            entity.Property(e => e.DiscVisual).HasColumnName("disc_visual");
            entity.Property(e => e.Embarazada).HasColumnName("embarazada");
            entity.Property(e => e.EnfOcup).HasColumnName("enf_ocup");
            entity.Property(e => e.Especializacion)
                .HasMaxLength(25)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("especializacion");
            entity.Property(e => e.EtniaIndigena).HasColumnName("etnia_indigena");
            entity.Property(e => e.FamiliarDisc).HasColumnName("familiar_disc");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.HorasExtras)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("horas_extras");
            entity.Property(e => e.HorasLaboradas)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("horas_laboradas");
            entity.Property(e => e.HorasNocturnas)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("horas_nocturnas");
            entity.Property(e => e.IngresoPromedio)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("ingreso_promedio");
            entity.Property(e => e.LaboraDomingo).HasColumnName("labora_domingo");
            entity.Property(e => e.MontoMenEduc)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("monto_men_educ");
            entity.Property(e => e.NumHijosBenef).HasColumnName("num_hijos_benef");
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ocupacion");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Subproceso)
                .HasMaxLength(60)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("subproceso");
            entity.Property(e => e.TipoJornada).HasColumnName("tipo_jornada");
            entity.Property(e => e.TipoTrabajador).HasColumnName("tipo_trabajador");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");

            entity.HasOne(d => d.CodEmpNavigation).WithOne(p => p.SnempleDatlab)
                .HasForeignKey<SnempleDatlab>(d => d.CodEmp)
                .HasConstraintName("FK_snemple_datlab_snemple");
        });

        modelBuilder.Entity<SnempleDot>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.RengNum });

            entity.ToTable("snemple_dot");

            entity.HasIndex(e => e.CodEmp, "IX_snemple_dot_cod_emp");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Articulo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Articulo para la seguridad industrial del trabajador")
                .HasColumnName("articulo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Cantidad)
                .HasComment("Cantidad para la seguridad industrial del trabajador")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .IsUnicode(false)
                .HasComment("Comentarios")
                .HasColumnName("comentarios");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaEnt)
                .HasComment("Fecha entrega")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_ent");
            entity.Property(e => e.FechaVig)
                .HasComment("Fecha vigencia")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_vig");
            entity.Property(e => e.Identificador)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Identificador")
                .HasColumnName("identificador");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleDot)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snemple_dot_snemple");
        });

        modelBuilder.Entity<SnempleEval>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.RengNum });

            entity.ToTable("snemple_eval");

            entity.HasIndex(e => e.CodEmp, "IX_snemple_eval_cod_emp");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCargo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Codigo del Cargo")
                .HasColumnName("co_cargo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .IsUnicode(false)
                .HasComment("Comentarios de la evaluación")
                .HasColumnName("comentarios");
            entity.Property(e => e.Debilidades)
                .IsUnicode(false)
                .HasComment("Debilidades del empleado durante la fase de evaluación")
                .HasColumnName("debilidades");
            entity.Property(e => e.Estatus)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Guarda el Tipo Estado: (1) Fijo; (2) Temporal")
                .HasColumnName("estatus");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de la evaluación")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Fortalezas)
                .IsUnicode(false)
                .HasComment("Fortalezas del empleado durante la fase de evaluación")
                .HasColumnName("fortalezas");
            entity.Property(e => e.Objetivos)
                .IsUnicode(false)
                .HasComment("Objetivos de la evaluación")
                .HasColumnName("objetivos");
            entity.Property(e => e.Observaciones)
                .IsUnicode(false)
                .HasComment("Debilidades del empleado durante la fase de evaluación")
                .HasColumnName("observaciones");
            entity.Property(e => e.PorcentAum)
                .HasComment("Porcentaje de aumento")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("porcent_aum");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.SueldoFin)
                .HasComment("Sueldo final del empleado")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("sueldo_fin");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleEval)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snemple_eval_snemple");
        });

        modelBuilder.Entity<SnempleExpa>(entity =>
        {
            entity.HasKey(e => new { e.CodEmpExpa, e.RengNum, e.Tipo });

            entity.ToTable("snemple_expa");

            entity.HasIndex(e => e.CodEmp, "IX_snemple_expa_cod_emp");

            entity.Property(e => e.CodEmpExpa)
                .HasMaxLength(17)
                .IsUnicode(false)
                .HasComputedColumnSql("(isnull([cod_emp],isnull([co_candi],'')))", false)
                .IsFixedLength()
                .HasComment("Código de la experiencia academica del empleado")
                .HasColumnName("cod_emp_expa");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Tipo)
                .HasComputedColumnSql("(case when [cod_emp] IS NULL then (2) else (1) end)", false)
                .HasComment("Identificador de la Tabla: Si el valor es 1 hace referencia el registro al Empleado de lo contrario cuando es 2 hace referencia a  Candidato")
                .HasColumnName("tipo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCandi)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Candidato")
                .HasColumnName("co_candi");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Estudio)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("Nombre de la Empresa")
                .HasColumnName("estudio");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaFin)
                .HasComment("Fecha de egreso del estudio")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaIni)
                .HasComment("Fecha de inicio del estudio")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_ini");
            entity.Property(e => e.GradoAprob)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Grado de aprobación del estudio")
                .HasColumnName("grado_aprob");
            entity.Property(e => e.InstUniv)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("Instituto o Universidad del estudio")
                .HasColumnName("inst_univ");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Titulo)
                .IsUnicode(false)
                .HasComment("Título obtenido ")
                .HasColumnName("titulo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoCandiNavigation).WithMany(p => p.SnempleExpa)
                .HasForeignKey(d => d.CoCandi)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_snemple_expa_sncandi");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleExpa)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_snemple_expa_snemple");
        });

        modelBuilder.Entity<SnempleExpl>(entity =>
        {
            entity.HasKey(e => new { e.CodEmpExpl, e.RengNum, e.Tipo }).HasName("PK_snexp_lab");

            entity.ToTable("snemple_expl");

            entity.HasIndex(e => e.CodEmp, "IX_snemple_expl_cod_emp");

            entity.Property(e => e.CodEmpExpl)
                .HasMaxLength(17)
                .IsUnicode(false)
                .HasComputedColumnSql("(isnull([cod_emp],isnull([co_candi],'')))", false)
                .IsFixedLength()
                .HasComment("Código de la experiencia laboral del empleado")
                .HasColumnName("cod_emp_expl");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Tipo)
                .HasComputedColumnSql("(case when [cod_emp] IS NULL then (2) else (1) end)", false)
                .HasComment("Identificador de la Tabla: Si el valor es 1 hace referencia el registro al Empleado de lo contrario cuando es 2 hace referencia a  Candidato")
                .HasColumnName("tipo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Cargo del trabajador")
                .HasColumnName("cargo");
            entity.Property(e => e.CoCandi)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Candidato")
                .HasColumnName("co_candi");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Direccion)
                .IsUnicode(false)
                .HasComment("Dirección de la Empresa")
                .HasColumnName("direccion");
            entity.Property(e => e.EmpleoAct)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("No (0), Si (1)")
                .HasColumnName("empleo_act");
            entity.Property(e => e.Empresa)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Nombre de la Empresa")
                .HasColumnName("empresa");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaEg)
                .HasComment("Fecha de egreso del empleado en la empresa")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_eg");
            entity.Property(e => e.FechaIng)
                .HasComment("Fecha de ingreso del empleado en la empresa")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_ing");
            entity.Property(e => e.Funciones)
                .IsUnicode(false)
                .HasComment("Funciones del trabajador")
                .HasColumnName("funciones");
            entity.Property(e => e.MotivoEg)
                .IsUnicode(false)
                .HasComment("Motivo de egreso del trabajador")
                .HasColumnName("motivo_eg");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Salario)
                .HasComment("Salario del trabajador")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("salario");
            entity.Property(e => e.Supervisor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Supervisor del trabajador")
                .HasColumnName("supervisor");
            entity.Property(e => e.Telefonos)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Teléfonos de la Empresa")
                .HasColumnName("telefonos");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoCandiNavigation).WithMany(p => p.SnempleExpl)
                .HasForeignKey(d => d.CoCandi)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_snemple_expl_sncandi");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleExpl)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_snemple_expl_snemple");
        });

        modelBuilder.Entity<SnempleNovedad>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.Fecha, e.Tiponovedad }).HasName("PK_snemple_novedad_ext");

            entity.ToTable("snemple_novedad");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cod_emp");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Tiponovedad)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tiponovedad");
            entity.Property(e => e.Cadenanew)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("cadenanew");
            entity.Property(e => e.Cadenaold)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("cadenaold");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasColumnName("comentario");
            entity.Property(e => e.Decimalnew)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("decimalnew");
            entity.Property(e => e.Decimalold)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("decimalold");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fechanew)
                .HasColumnType("datetime")
                .HasColumnName("fechanew");
            entity.Property(e => e.Fechaold)
                .HasColumnType("datetime")
                .HasColumnName("fechaold");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newid())", "DF_snemple_novedad_rowguid")
                .HasColumnName("rowguid");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleNovedad)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snemple_novedad_snemple");
        });

        modelBuilder.Entity<SnempleSeg>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.RengNum });

            entity.ToTable("snemple_seg");

            entity.HasIndex(e => e.CodEmp, "IX_snemple_seg_cod_emp");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Comentarios del empleado con respecto al examen")
                .HasColumnName("comentarios");
            entity.Property(e => e.Examen)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Electrocardiograma (ELEC), Prueba de agudeza visual (PVIS), Prueba de agudeza auditiva (PAUD), Análisis de laboratorio Perfil 20 (AP20), Análisis de laboratorio Drogas (ADRO), Rx de Tórax (RXTO), Espirometría (ESPI), Audiometría (AUDI), , Rx: Estudio de columna vertebral (RXCO),Inmunización  preventiva para Hepatitis \"B\" (IHEP), Toxoide  y antigripal (TOXO)")
                .HasColumnName("examen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha del examen")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Por Retiro (PRET), Pre Empleo (PEMP), Pre Vacacional (PRVA), Post Vacacional (POVA), Mensual (MENS), Trimestral (TRIM), Semestral (SEME), Anual (ANUA).")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnempleSeg)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snemple_seg_snemple");
        });

        modelBuilder.Entity<Snempserv>(entity =>
        {
            entity.HasKey(e => e.CoEmpserv);

            entity.ToTable("snempserv");

            entity.HasIndex(e => e.DesEmpserv, "IX_snempserv_des_empserv");

            entity.Property(e => e.CoEmpserv)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la empresa de servicio")
                .HasColumnName("co_empserv");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Contactdirec)
                .IsUnicode(false)
                .HasComment("Dirección de Persona y/o Contacto")
                .HasColumnName("contactdirec");
            entity.Property(e => e.Contactelf)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Teléfono de Persona y/o Contacto")
                .HasColumnName("contactelf");
            entity.Property(e => e.Contacto)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Persona Contacto")
                .HasColumnName("contacto");
            entity.Property(e => e.DesEmpserv)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la empresa de servicio")
                .HasColumnName("des_empserv");
            entity.Property(e => e.Direccion)
                .IsUnicode(false)
                .HasComment("Direccion fisica de la empresa de servicio")
                .HasColumnName("direccion");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecharegistro)
                .HasComment("Fecha de registro")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Rif)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("Registro de informacion fiscal de la empresa de servicio")
                .HasColumnName("rif");
            entity.Property(e => e.Telefonos)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Teléfonos de la empresa de servicio")
                .HasColumnName("telefonos");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Snentrevista>(entity =>
        {
            entity.HasKey(e => new { e.CoReqpers, e.RengNum, e.RengNumPadre });

            entity.ToTable("snentrevista");

            entity.Property(e => e.CoReqpers)
                .HasComment("Código de la Tabla de Valores")
                .HasColumnName("co_reqpers");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglon")
                .HasColumnName("reng_num");
            entity.Property(e => e.RengNumPadre)
                .HasComment("Número de renglon padre")
                .HasColumnName("reng_num_padre");
            entity.Property(e => e.CoResp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del responsable de la entrevista.")
                .HasColumnName("co_resp");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Comentarios de la entrevista en general")
                .HasColumnName("comentarios");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de la entrevista.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Resultado)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Resultado de la entrevista.")
                .HasColumnName("resultado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoRespNavigation).WithMany(p => p.Snentrevista)
                .HasForeignKey(d => d.CoResp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snentrevista_snemple");

            entity.HasOne(d => d.SnreqpersAsp).WithMany(p => p.Snentrevista)
                .HasForeignKey(d => new { d.CoReqpers, d.RengNumPadre })
                .HasConstraintName("FK_snentrevista_snreqpers_asp");
        });

        modelBuilder.Entity<Snferiado>(entity =>
        {
            entity.HasKey(e => new { e.CoFecha, e.CoCalen, e.Fecha });

            entity.ToTable("snferiado");

            entity.Property(e => e.CoFecha)
                .HasComment("Código de la fecha feriado")
                .HasColumnName("co_fecha");
            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.")
                .HasColumnName("co_calen");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha del feriado a registrar")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripcion del día feriado")
                .HasColumnName("descripcion");

            entity.HasOne(d => d.CoCalenNavigation).WithMany(p => p.Snferiado)
                .HasForeignKey(d => d.CoCalen)
                .HasConstraintName("FK_snferiado_sncalen");
        });

        modelBuilder.Entity<SnficEm>(entity =>
        {
            entity.HasKey(e => new { e.CoFicha, e.CoFicem, e.CodEmp });

            entity.ToTable("snfic_em");

            entity.HasIndex(e => e.CoFicem, "IX_snfic_em_co_ficem");

            entity.HasIndex(e => e.CoFicha, "IX_snfic_em_co_ficha");

            entity.HasIndex(e => e.CodEmp, "IX_snfic_em_cod_emp");

            entity.Property(e => e.CoFicha)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la ficha del trabajador. Este campo se relaciona a la tabla SNFICHA  a través del campo CO_FICHA de la tabla.")
                .HasColumnName("co_ficha");
            entity.Property(e => e.CoFicem)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Número de la ficha del trabajador. Número que identifica a la ficha registrada para ese trabajador para el tipo de ficha escogida.")
                .HasColumnName("co_ficem");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CamFec)
                .HasComment("Valor  del campo de tipo fecha en las fichas del trabajador.")
                .HasColumnType("smalldatetime")
                .HasColumnName("cam_fec");
            entity.Property(e => e.CamMemo)
                .IsUnicode(false)
                .HasComment("Valor  del campo de tipo memo en las fichas del trabajador.")
                .HasColumnName("cam_memo");
            entity.Property(e => e.CamNum1)
                .HasComment("Valor del campo de tipo numérico 1 en las fichas del trabajador.")
                .HasColumnName("cam_num1");
            entity.Property(e => e.CamNum2)
                .HasComment("Valor del campo de tipo numérico 2 en las fichas del trabajador.")
                .HasColumnName("cam_num2");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoFichaNavigation).WithMany(p => p.SnficEm)
                .HasForeignKey(d => d.CoFicha)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snfic_em_snficha");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnficEm)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snfic_em_snemple");
        });

        modelBuilder.Entity<Snficha>(entity =>
        {
            entity.HasKey(e => e.CoFicha);

            entity.ToTable("snficha");

            entity.HasIndex(e => e.DesFicha, "IX_snficha_des_ficha");

            entity.Property(e => e.CoFicha)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la ficha del trabajador.")
                .HasColumnName("co_ficha");
            entity.Property(e => e.CamFec)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre de la etiqueta del campo fecha. Con este campo será identificado el campo de tipo fecha en las fichas del trabajador.")
                .HasColumnName("cam_fec");
            entity.Property(e => e.CamMemo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre de la etiqueta del campo memo. Con este campo será identificado el campo de tipo memo en las fichas del trabajador.")
                .HasColumnName("cam_memo");
            entity.Property(e => e.CamNum1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre de la etiqueta del campo numérico 1. Con este campo será identificado el campo de tipo numérico 1 en las fichas del trabajador.")
                .HasColumnName("cam_num1");
            entity.Property(e => e.CamNum2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Nombre de la etiqueta del campo numérico 2. Con este campo será identificado el campo de tipo numérico 2 en las fichas del trabajador.")
                .HasColumnName("cam_num2");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesFicha)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la ficha del trabajador.")
                .HasColumnName("des_ficha");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.TipFec1)
                .HasComment("Identifica que la ficha poseerá un campo de tipo fecha.")
                .HasColumnName("tip_fec1");
            entity.Property(e => e.TipMemo)
                .HasComment("Identifica que la ficha poseerá un campo de tipo memo.")
                .HasColumnName("tip_memo");
            entity.Property(e => e.TipNum1)
                .HasComment("Identifica que la ficha poseerá un campo de tipo numérico.")
                .HasColumnName("tip_num1");
            entity.Property(e => e.TipNum2)
                .HasComment("Identifica que la ficha poseerá un campo de tipo numérico.")
                .HasColumnName("tip_num2");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sngenbensocial>(entity =>
        {
            entity.HasKey(e => e.CoGenbensocial);

            entity.ToTable("sngenbensocial");

            entity.Property(e => e.CoGenbensocial)
                .ValueGeneratedNever()
                .HasColumnName("co_genbensocial");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo8");
            entity.Property(e => e.Cerrado).HasColumnName("cerrado");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_cont");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_depart");
            entity.Property(e => e.CoTipobensoc)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_tipobensoc");
            entity.Property(e => e.CoUbicacion)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_ubicacion");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cod_emp");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.Feccom)
                .HasColumnType("smalldatetime")
                .HasColumnName("feccom");
            entity.Property(e => e.InteNum).HasColumnName("inte_num");
            entity.Property(e => e.Numcom).HasColumnName("numcom");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Sngenbensocial)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sngenbensocial_sncont");

            entity.HasOne(d => d.CoDepartNavigation).WithMany(p => p.Sngenbensocial)
                .HasForeignKey(d => d.CoDepart)
                .HasConstraintName("FK_sngenbensocial_sndepart");

            entity.HasOne(d => d.CoTipobensocNavigation).WithMany(p => p.Sngenbensocial)
                .HasForeignKey(d => d.CoTipobensoc)
                .HasConstraintName("FK_sngenbensocial_sntipobensoc");

            entity.HasOne(d => d.CoUbicacionNavigation).WithMany(p => p.Sngenbensocial)
                .HasForeignKey(d => d.CoUbicacion)
                .HasConstraintName("FK_sngenbensocial_snubicacion");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Sngenbensocial)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_sngenbensocial_snemple");
        });

        modelBuilder.Entity<Sngennomi>(entity =>
        {
            entity.HasKey(e => e.CoGennomi);

            entity.ToTable("sngennomi");

            entity.Property(e => e.CoGennomi)
                .ValueGeneratedNever()
                .HasComment("Código de la generación de Nómina")
                .HasColumnName("co_gennomi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Cantcheq1)
                .HasComment("Cantidad de cheques con el consecutivo 1")
                .HasColumnName("cantcheq1");
            entity.Property(e => e.Cantcheq2)
                .HasComment("Cantidad de cheques con el consucutivo 2")
                .HasColumnName("cantcheq2");
            entity.Property(e => e.Cantcheq3)
                .HasComment("Cantidad de cheques con el consucutivo 3")
                .HasColumnName("cantcheq3");
            entity.Property(e => e.Cantcheq4)
                .HasComment("Cantidad de cheques con el consucutivo 4")
                .HasColumnName("cantcheq4");
            entity.Property(e => e.Cantcheq5)
                .HasComment("Cantidad de cheques con el consucutivo 5")
                .HasColumnName("cantcheq5");
            entity.Property(e => e.Canttransf)
                .HasComment("Cantidad de transferencias bancarias")
                .HasColumnName("canttransf");
            entity.Property(e => e.Cheque1)
                .HasComment("Número consecutivo de cheques 1")
                .HasColumnName("cheque1");
            entity.Property(e => e.Cheque2)
                .HasComment("Número consecutivo de cheques 2")
                .HasColumnName("cheque2");
            entity.Property(e => e.Cheque3)
                .HasComment("Número consecutivo de cheques 3")
                .HasColumnName("cheque3");
            entity.Property(e => e.Cheque4)
                .HasComment("Número consecutivo de cheques 4")
                .HasColumnName("cheque4");
            entity.Property(e => e.Cheque5)
                .HasComment("Número consecutivo de cheques 5")
                .HasColumnName("cheque5");
            entity.Property(e => e.CoCernomi)
                .HasComment("Código del contrato de la nómina a generar")
                .HasColumnName("co_cernomi");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoDepartD)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento a generarle la nómina, define el rango inicial del departamento")
                .HasColumnName("co_depart_d");
            entity.Property(e => e.CoDepartH)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento a generarle la nómina, define el rango final del departamento")
                .HasColumnName("co_depart_h");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmpD)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del empleado a generarle la nómina, define el rango inicial de empleado")
                .HasColumnName("cod_emp_d");
            entity.Property(e => e.CodEmpH)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del empleado a generarle la nómina, define el rango final del grupo de empleados")
                .HasColumnName("cod_emp_h");
            entity.Property(e => e.DesGennomi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la generación de Nómina")
                .HasColumnName("des_gennomi");
            entity.Property(e => e.Estado)
                .HasComment("Indica si la nómina ha sido generada o esta cerrada 0- Ninguno, 1-Generada, 2-Cerrada")
                .HasColumnName("estado");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión de recibo, solo para contratos de tipo otros")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.FecFin)
                .HasComment("Fecha de finalización de la nómina a generar")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_fin");
            entity.Property(e => e.FecIni)
                .HasComment("Fecha de inicio de la nómina a generar")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ini");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.SelEmple)
                .HasComment("Indica si el proceso a ejecutar se recuperara campos no fijos")
                .HasColumnType("xml")
                .HasColumnName("sel_emple");
            entity.Property(e => e.Transferencia)
                .HasComment("Número de transferencia bancaria")
                .HasColumnName("transferencia");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCernomiNavigation).WithMany(p => p.Sngennomi)
                .HasForeignKey(d => d.CoCernomi)
                .HasConstraintName("FK_snprocnomi_sncernomi");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Sngennomi)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snprocnomi_sncont");

            entity.HasOne(d => d.CoDepartDNavigation).WithMany(p => p.SngennomiCoDepartDNavigation)
                .HasForeignKey(d => d.CoDepartD)
                .HasConstraintName("FK_snprocnomi_sndepart_d");

            entity.HasOne(d => d.CoDepartHNavigation).WithMany(p => p.SngennomiCoDepartHNavigation)
                .HasForeignKey(d => d.CoDepartH)
                .HasConstraintName("FK_snprocnomi_sndepart_h");

            entity.HasOne(d => d.CodEmpDNavigation).WithMany(p => p.SngennomiCodEmpDNavigation)
                .HasForeignKey(d => d.CodEmpD)
                .HasConstraintName("FK_snprocnomi_snemple_d");

            entity.HasOne(d => d.CodEmpHNavigation).WithMany(p => p.SngennomiCodEmpHNavigation)
                .HasForeignKey(d => d.CodEmpH)
                .HasConstraintName("FK_snprocnomi_snemple_h");
        });

        modelBuilder.Entity<SngruFa>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.RengNum });

            entity.ToTable("sngru_fa");

            entity.HasIndex(e => e.CoGruFa, "IX_sngru_fa_co_gru_fa");

            entity.HasIndex(e => e.CodEmp, "IX_sngru_fa_cod_emp");

            entity.HasIndex(e => new { e.CodEmp, e.CoGruFa }, "UK_sngru_fa").IsUnique();

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Ci)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cédula de Identidad de la persona que integra el grupo familiar del trabajador")
                .HasColumnName("ci");
            entity.Property(e => e.CoGruFa)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo familiar. Código que identifica a la persona dentro del grupo familiar del trabajador.")
                .HasColumnName("co_gru_fa");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Estatura)
                .HasComment("Estatura. Indica la estatura del trabajador")
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("estatura");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaNac)
                .HasComment("Fecha de nacimiento de la persona que integra el grupo familiar del trabajador.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_nac");
            entity.Property(e => e.Guarderia)
                .HasComment("Indica si tiene Guarderia")
                .HasColumnName("guarderia");
            entity.Property(e => e.Impuesto)
                .HasComment("Impuesto.")
                .HasColumnName("impuesto");
            entity.Property(e => e.Log1)
                .HasComment("Campo adicional lógico 1.")
                .HasColumnName("log1");
            entity.Property(e => e.Log2)
                .HasComment("Campo adicional lógico 2.")
                .HasColumnName("log2");
            entity.Property(e => e.Log3)
                .HasComment("Campo adicional lógico 3.")
                .HasColumnName("log3");
            entity.Property(e => e.Log4)
                .HasComment("Campo adicional lógico 4.")
                .HasColumnName("log4");
            entity.Property(e => e.Nac)
                .HasComment("Nacionalidad del empleado. Identifica la nacionalidad del empleado: 1: Venezolano, 2: extranjero")
                .HasColumnName("nac");
            entity.Property(e => e.Nombre)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Nombre. Nombre de la persona que integra el grupo familiar del trabajador.")
                .HasColumnName("nombre");
            entity.Property(e => e.Num1)
                .HasComment("Campo adicional numérico 1.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("num1");
            entity.Property(e => e.Num2)
                .HasComment("Campo adicional numérico 2.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("num2");
            entity.Property(e => e.Num3)
                .HasComment("Campo adicional numérico 3.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("num3");
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Ocupación. Ocupación de la persona que integra el grupo familiar del trabajador")
                .HasColumnName("ocupacion");
            entity.Property(e => e.Peso)
                .HasComment("Peso. Peso de la persona que integra el grupo familiar del trabajador")
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("peso");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Sexo)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Sexo. Sexo de la persona que integra el grupo familiar del trabajador.")
                .HasColumnName("sexo");
            entity.Property(e => e.Sso)
                .HasComment("Indica si tiene Seguro Social Obligatorio.")
                .HasColumnName("sso");
            entity.Property(e => e.TipGruFa)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo del grupo familiar. Identifica de que tipo de grupo familiar es la persona ingresada: E: esposa(o), HI: hijo(a), HE: hermana(o), P: padres u O: otro.")
                .HasColumnName("tip_gru_fa");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SngruFa)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sngru_fa_snemple");
        });

        modelBuilder.Entity<Sngrupadi>(entity =>
        {
            entity.HasKey(e => e.CoGrupadi);

            entity.ToTable("sngrupadi");

            entity.Property(e => e.CoGrupadi)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de grupo adicional")
                .HasColumnName("co_grupadi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesGrupadi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del grupo adicional")
                .HasColumnName("des_grupadi");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sngrupo>(entity =>
        {
            entity.HasKey(e => e.CoGru).HasName("PK_grupo");

            entity.ToTable("sngrupo");

            entity.HasIndex(e => e.DesGru, "IX_grupo_des_gru");

            entity.Property(e => e.CoGru)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de conceptos.")
                .HasColumnName("co_gru");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adiciona 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesGru)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del grupo de conceptos.")
                .HasColumnName("des_gru");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasMany(d => d.CoVar).WithMany(p => p.CoGru)
                .UsingEntity<Dictionary<string, object>>(
                    "SngrVa",
                    r => r.HasOne<Snvaria>().WithMany()
                        .HasForeignKey("CoVar")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_sngr_va_snvaria"),
                    l => l.HasOne<Sngrupo>().WithMany()
                        .HasForeignKey("CoGru")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_sngr_va_sngrupo"),
                    j =>
                    {
                        j.HasKey("CoGru", "CoVar");
                        j.ToTable("sngr_va");
                        j.HasIndex(new[] { "CoGru" }, "IX_sngr_va_co_gru");
                        j.HasIndex(new[] { "CoVar" }, "IX_sngr_va_co_var");
                        j.IndexerProperty<string>("CoGru")
                            .HasMaxLength(12)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasComment("Código del grupo del trabajador. Este campo se relaciona a la tabla SNGRUPO  a través del campo CO_GRU de la tabla.")
                            .HasColumnName("co_gru");
                        j.IndexerProperty<string>("CoVar")
                            .HasMaxLength(12)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasComment("Código del campo de trabajador. Este campo se relaciona a la tabla SNVARIA  a través del campo CO_VAR de la tabla.")
                            .HasColumnName("co_var");
                    });
        });

        modelBuilder.Entity<Snhistor>(entity =>
        {
            entity.HasKey(e => new { e.CodEmp, e.CoCont, e.CoVar, e.Fecha });

            entity.ToTable("snhistor");

            entity.HasIndex(e => e.CoCont, "IX_snhistor_co_cont");

            entity.HasIndex(e => e.CoVar, "IX_snhistor_co_var");

            entity.HasIndex(e => e.CodEmp, "IX_snhistor_cod_emp");

            entity.HasIndex(e => e.Fecha, "IX_snhistor_fecha");

            entity.HasIndex(e => new { e.CoVar, e.CodEmp, e.CoCont, e.Fechaunica }, "UK_snhistor").IsUnique();

            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoVar)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo de trabajador. Este campo se relaciona a la tabla SNVARIA  a través del campo CO_VAR de la tabla.")
                .HasColumnName("co_var");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha del histórico. Fecha en que fue almacenado el valor del campo histórico.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario del campo histórico.")
                .HasColumnName("comentario");
            entity.Property(e => e.Fechaunica)
                .HasComputedColumnSql("((datepart(year,[fecha])+datepart(month,[fecha])*(10000))+datepart(day,[fecha])*(1000000))", true)
                .HasComment("Campo calculado (uso interno)")
                .HasColumnName("fechaunica");
            entity.Property(e => e.ValC)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Valor del campo histórico si es de tipo carácter.")
                .HasColumnName("val_c");
            entity.Property(e => e.ValF)
                .HasComment("Valor del campo histórico si es de tipo fecha.")
                .HasColumnType("smalldatetime")
                .HasColumnName("val_f");
            entity.Property(e => e.ValN)
                .HasComment("Valor del campo histórico si es de tipo numérico.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("val_n");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Snhistor)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snhistor_sncont");

            entity.HasOne(d => d.CoVarNavigation).WithMany(p => p.Snhistor)
                .HasForeignKey(d => d.CoVar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snhistor_snvaria");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snhistor)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snhistor_snemple");
        });

        modelBuilder.Entity<Snintegr>(entity =>
        {
            entity.HasKey(e => e.InteNum);

            entity.ToTable("snintegr");

            entity.HasIndex(e => e.CoCont, "IX_snintegr_co_cont");

            entity.HasIndex(e => e.DesInte, "IX_snintegr_des_inte");

            entity.HasIndex(e => e.FecEmis, "IX_snintegr_fec_emis");

            entity.HasIndex(e => e.FecNomi, "IX_snintegr_fec_nomi");

            entity.HasIndex(e => e.MovbNum, "IX_snintegr_movb_num");

            entity.HasIndex(e => e.OrdeNum, "IX_snintegr_orde_num");

            entity.Property(e => e.InteNum)
                .ValueGeneratedNever()
                .HasComment("Número de la transferencia al sistema administrativo.")
                .HasColumnName("inte_num");
            entity.Property(e => e.Agrupa)
                .HasComment("Campo que determina si la transferencia se realizará agrupando los recibos de nómina por la información administrativa.")
                .HasColumnName("agrupa");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoBensocial)
                .HasComment("Código del Beneficio Social")
                .HasColumnName("co_bensocial");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Conseid01)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo que determina el identificador del consecutivo - 01.")
                .HasColumnName("conseid01");
            entity.Property(e => e.Conseid02)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo que determina el identificador del consecutivo - 02.")
                .HasColumnName("conseid02");
            entity.Property(e => e.Conseid03)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo que determina el identificador del consecutivo - 03.")
                .HasColumnName("conseid03");
            entity.Property(e => e.Conseid04)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo que determina el identificador del consecutivo - 04.")
                .HasColumnName("conseid04");
            entity.Property(e => e.Conseid05)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo que determina el identificador del consecutivo - 05.")
                .HasColumnName("conseid05");
            entity.Property(e => e.Conseid06)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo que determina el identificador del consecutivo - 06.")
                .HasColumnName("conseid06");
            entity.Property(e => e.Consenu01)
                .HasComment("Campo que determina el número de identificadores del consecutivo - 01.")
                .HasColumnName("consenu01");
            entity.Property(e => e.Consenu02)
                .HasComment("Campo que determina el número de identificadores del consecutivo - 02.")
                .HasColumnName("consenu02");
            entity.Property(e => e.Consenu03)
                .HasComment("Campo que determina el número de identificadores del consecutivo - 03.")
                .HasColumnName("consenu03");
            entity.Property(e => e.Consenu04)
                .HasComment("Campo que determina el número de identificadores del consecutivo - 04.")
                .HasColumnName("consenu04");
            entity.Property(e => e.Consenu05)
                .HasComment("Campo que determina el número de identificadores del consecutivo - 05.")
                .HasColumnName("consenu05");
            entity.Property(e => e.Consenu06)
                .HasComment("Campo que determina el número de identificadores del consecutivo - 06.")
                .HasColumnName("consenu06");
            entity.Property(e => e.DesInte)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la transferencia al sistema administrativo.")
                .HasColumnName("des_inte");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de la transferencia. Fecha en que fue realizada la transferencia al sistema administrativo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.FecNomi)
                .HasComment("Fecha de la nómina transferida al sistema administrativo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_nomi");
            entity.Property(e => e.MovbNum)
                .HasComment("Movimiento de banco. Número del primer movimiento de banco generado en el sistema administrativo al ser transferidos los recibos de pago.")
                .HasColumnName("movb_num");
            entity.Property(e => e.MovbNum2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("movb_num2");
            entity.Property(e => e.OrdeNum)
                .HasComment("Número de la orden de pago. Número de la primera orden de pago generada en el sistema administrativo al ser transferidos los recibos de pago.")
                .HasColumnName("orde_num");
            entity.Property(e => e.OrdeNum2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Orde_num2");
            entity.Property(e => e.Procesada)
                .HasComment("Determina si la transferencia fue procesada o no.")
                .HasColumnName("procesada");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.TipoTransf)
                .HasComment("Número de la primera Orden de Pago generada durante la transferencia.")
                .HasColumnName("tipo_transf");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoBensocialNavigation).WithMany(p => p.Snintegr)
                .HasForeignKey(d => d.CoBensocial)
                .HasConstraintName("FK_snintegr_snbensocial");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Snintegr)
                .HasForeignKey(d => d.CoCont)
                .HasConstraintName("FK_snintegr_sncont");
        });

        modelBuilder.Entity<Snintegra>(entity =>
        {
            entity.HasKey(e => e.ContNum);

            entity.ToTable("snintegra");

            entity.HasIndex(e => e.FecEmis, "IX_snintegra_fec_emis");

            entity.Property(e => e.ContNum)
                .ValueGeneratedNever()
                .HasComment("Código del contabilización")
                .HasColumnName("cont_num");
            entity.Property(e => e.ActUltf)
                .HasComment("Actualizar última fecha de contabilización")
                .HasColumnName("act_ultf");
            entity.Property(e => e.Agrupam)
                .HasComment("Tipo de agrupación")
                .HasColumnName("agrupam");
            entity.Property(e => e.Ajustexdif)
                .HasComment("Ajuste por diferencia")
                .HasColumnName("ajustexdif");
            entity.Property(e => e.AuxiliarNom)
                .HasComment("Orden de la contabilización")
                .HasColumnName("auxiliar_nom");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoContDesde)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de contrato inicial")
                .HasColumnName("co_cont_desde");
            entity.Property(e => e.CoContHasta)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de contrato final")
                .HasColumnName("co_cont_hasta");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Compxfec)
                .HasComment("Indicar si se generan los comprobantes por fecha")
                .HasColumnName("compxfec");
            entity.Property(e => e.DesCont)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del contabilización")
                .HasColumnName("des_cont");
            entity.Property(e => e.Desde)
                .HasComment("Fecha de inicio de la contabilización")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde");
            entity.Property(e => e.Docnoint)
                .HasComment("Número del documento contabilizado")
                .HasColumnName("docnoint");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de la contabilización")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.Feccom)
                .HasComment("Fecha de comprobante generado por la contabilización")
                .HasColumnType("smalldatetime")
                .HasColumnName("feccom");
            entity.Property(e => e.Hasta)
                .HasComment("Fecha final de la contabilización")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta");
            entity.Property(e => e.Marcar)
                .HasComment("Indicar si se marcan los documentos contabilizados")
                .HasColumnName("marcar");
            entity.Property(e => e.Nomina)
                .HasComment("Contabiliza la nómina")
                .HasColumnName("nomina");
            entity.Property(e => e.Numcom)
                .HasComment("Número del comprobante generado por la contabilización")
                .HasColumnName("numcom");
            entity.Property(e => e.Orden)
                .HasComment("Orden de la contabilización")
                .HasColumnName("orden");
            entity.Property(e => e.Procesado)
                .HasComputedColumnSql("(case when [feccom] IS NULL then (0) else case when [numcom] IS NULL then (0) else (1) end end)", false)
                .HasComment("Procesado. Identificador de que el registro esta procesado.(no se encuentra actualmente en uso).")
                .HasColumnName("procesado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValCuad)
                .HasComment("Indicar si se valida que el comprobante generado este cuadrado")
                .HasColumnName("val_cuad");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoContDesdeNavigation).WithMany(p => p.SnintegraCoContDesdeNavigation)
                .HasForeignKey(d => d.CoContDesde)
                .HasConstraintName("FK_snintegra_sncont_desde");

            entity.HasOne(d => d.CoContHastaNavigation).WithMany(p => p.SnintegraCoContHastaNavigation)
                .HasForeignKey(d => d.CoContHasta)
                .HasConstraintName("FK_snintegra_sncont_hasta");
        });

        modelBuilder.Entity<Snnomi>(entity =>
        {
            entity.HasKey(e => new { e.ReciNum, e.RengNum }).IsClustered(false);

            entity.ToTable("snnomi");

            entity.HasIndex(e => e.CoConce, "IX_snnomi_co_conce");

            entity.HasIndex(e => e.CoCont, "IX_snnomi_co_cont");

            entity.HasIndex(e => e.CodEmp, "IX_snnomi_cod_emp");

            entity.HasIndex(e => e.FecEmis, "IX_snnomi_fec_emis");

            entity.HasIndex(e => new { e.FecEmis, e.CoConce, e.CoCont, e.CodEmp }, "IX_snnomi_fec_emis_co_conce_co_nomi_cod_emp");

            entity.HasIndex(e => e.FecInic, "IX_snnomi_fec_inic");

            entity.HasIndex(e => e.ReciNum, "IX_snnomi_reci_num");

            entity.HasIndex(e => e.RengNum, "IX_snnomi_reng_num");

            entity.HasIndex(e => new { e.Fechaunica, e.CoCont, e.CodEmp, e.CoConce, e.RengNum }, "UK_snnomi").IsUnique();

            entity.Property(e => e.ReciNum)
                .HasComment("Número del recibo de pago.")
                .HasColumnName("reci_num");
            entity.Property(e => e.RengNum)
                .HasComment("Número del renglón del recibo de pago.")
                .HasColumnName("reng_num");
            entity.Property(e => e.AuxiCha)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Valor del auxiliar de tipo carácter.")
                .HasColumnName("auxi_cha");
            entity.Property(e => e.AuxiNum)
                .HasComment("Valor del auxiliar de tipo numérico.")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("auxi_num");
            entity.Property(e => e.CoConce)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del concepto. Este campo se relaciona a la tabla SNCONCEP  a través del campo CO_CONCE de la tabla.")
                .HasColumnName("co_conce");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoNovedadDia)
                .HasComment("Código que identifica el Reposo o Permiso por día.")
                .HasColumnName("co_novedad_dia");
            entity.Property(e => e.CoNovedadHora)
                .HasComment("Código que identifica el Reposo o Permiso por hora.")
                .HasColumnName("co_novedad_hora");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código al trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario del renglón del recibo de pago.")
                .HasColumnName("comentario");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del recibo de pago. Identificará adicionalmente la fecha final de la nómina generada para el recibo de pago.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.FecInic)
                .HasComment("Fecha de inicio del recibo de pago. Identificará adicionalmente la fecha inicial de la nómina generada para el recibo de pago.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_inic");
            entity.Property(e => e.Feccom)
                .HasComment("Fecha del comprobante. Fecha del comprobante generado en la integración contable del recibo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("feccom");
            entity.Property(e => e.FecfinPago)
                .HasComment("Fecha final del pago")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecfin_pago");
            entity.Property(e => e.Fechaunica)
                .HasComputedColumnSql("((datepart(year,[fec_emis])+datepart(month,[fec_emis])*(10000))+datepart(day,[fec_emis])*(1000000))", true)
                .HasComment("campo calculado (uso interno)")
                .HasColumnName("fechaunica");
            entity.Property(e => e.FeciniPago)
                .HasComment("Fecha inicial de pago")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecini_pago");
            entity.Property(e => e.Monto)
                .HasComment("Monto del concepto por renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.NumContpres)
                .HasComment("Número de control de préstamo")
                .HasColumnName("num_contpres");
            entity.Property(e => e.NumPres)
                .HasComment("Número del registro de préstamos procesado en el renglón.")
                .HasColumnName("num_pres");
            entity.Property(e => e.NumVac)
                .HasComment("Número del registro de vacaciones procesado en el renglón.")
                .HasColumnName("num_vac");
            entity.Property(e => e.Numcom)
                .HasComment("Número del comprobante. Número del comprobante generado en la integración contable del recibo.")
                .HasColumnName("numcom");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo del concepto. Identifica si el concepto es de tipo: 1: asignación, 2: deducción, 3: retención o 4: otro.")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoConceNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.CoConce)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnomi_snconcep");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnomi_sncont");

            entity.HasOne(d => d.CoNovedadDiaNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.CoNovedadDia)
                .HasConstraintName("FK_snnomi_snnovedad_dia");

            entity.HasOne(d => d.CoNovedadHoraNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.CoNovedadHora)
                .HasConstraintName("FK_snnomi_snnovedad_hora");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnomi_snemple");

            entity.HasOne(d => d.NumContpresNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.NumContpres)
                .HasConstraintName("FK_snnomi_snpresdet");

            entity.HasOne(d => d.NumPresNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.NumPres)
                .HasConstraintName("FK_snnomi_snpresta");

            entity.HasOne(d => d.NumVacNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.NumVac)
                .HasConstraintName("FK_snnomi_snvacaci");

            entity.HasOne(d => d.ReciNumNavigation).WithMany(p => p.Snnomi)
                .HasForeignKey(d => d.ReciNum)
                .HasConstraintName("FK_snnomi_snrecibo");
        });

        modelBuilder.Entity<SnnovedadDia>(entity =>
        {
            entity.HasKey(e => e.CoNovedadDia);

            entity.ToTable("snnovedad_dia");

            entity.Property(e => e.CoNovedadDia)
                .ValueGeneratedNever()
                .HasComment("Código que identifica el Reposo o Permiso.")
                .HasColumnName("co_novedad_dia");
            entity.Property(e => e.AutorizadoPor)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador que autorizó las Vacaciones.")
                .HasColumnName("autorizado_por");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Causa)
                .HasComment("0- Reposo. 1-Permiso justificado. 2-Inasistencia injustificada. 3-Suspension. 4-Otros 1. 5-Otros2. 6-Dia adicional lab. diurno. 7- Dia adicional Lab. nocturno. 8-Otros3. 9-Otros4")
                .HasColumnName("causa");
            entity.Property(e => e.CoTipoaus)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de ausencia del trabajador.")
                .HasColumnName("co_tipoaus");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario con respecto al reposo o permiso.")
                .HasColumnName("comentario");
            entity.Property(e => e.DesNovedadDia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción que identifica el Reposo o Permiso.")
                .HasColumnName("des_novedad_dia");
            entity.Property(e => e.Desde)
                .HasComment("Fecha de inicio del Reposo o Permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde");
            entity.Property(e => e.Dias)
                .HasComment("Dias de Vacación.")
                .HasColumnName("dias");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaRegistro)
                .HasComment("Fecha de regisgro del Reposo o Permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Hasta)
                .HasComment("Fecha fin del Reposo o Permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta");
            entity.Property(e => e.Remunerado)
                .HasComment("Indica si la vacación o permiso será remunerado")
                .HasColumnName("remunerado");
            entity.Property(e => e.ReportarSs)
                .HasComment("Indica si el reposo o permiso se reportara al seguro social")
                .HasColumnName("reportar_ss");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.AutorizadoPorNavigation).WithMany(p => p.SnnovedadDiaAutorizadoPorNavigation).HasForeignKey(d => d.AutorizadoPor);

            entity.HasOne(d => d.CoTipoausNavigation).WithMany(p => p.SnnovedadDia)
                .HasForeignKey(d => d.CoTipoaus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnovedad_dia_sntipoaus");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnnovedadDiaCodEmpNavigation)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnovedad_dia_snemple");
        });

        modelBuilder.Entity<SnnovedadHora>(entity =>
        {
            entity.HasKey(e => e.CoNovedadHora);

            entity.ToTable("snnovedad_hora");

            entity.Property(e => e.CoNovedadHora)
                .ValueGeneratedNever()
                .HasComment("Código que identifica el Reposo o Permiso.")
                .HasColumnName("co_novedad_hora");
            entity.Property(e => e.AutorizadoPor)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador que autorizó las Vacaciones.")
                .HasColumnName("autorizado_por");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.6")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Causa)
                .HasComment("0-Extra diurna. 1-Extra nocturna. 2-Otros1.3-Otros2. 4-No trabajada diurna. 5-No trabajada nocturna. 6-Otros3. 7-Otros4")
                .HasColumnName("causa");
            entity.Property(e => e.CoTipoaus)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de ausencia del trabajador.")
                .HasColumnName("co_tipoaus");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario con respecto al reposo o permiso.")
                .HasColumnName("comentario");
            entity.Property(e => e.DesNovedadHora)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción que identifica el Reposo o Permiso.")
                .HasColumnName("des_novedad_hora");
            entity.Property(e => e.Desde)
                .HasComment("Fecha de inicio del Reposo o Permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaRegistro)
                .HasComment("Fecha de regisgro del Reposo o Permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Hasta)
                .HasComment("Fecha fin del Reposo o Permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta");
            entity.Property(e => e.Horas)
                .HasComment("Horas de Vacación.")
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("horas");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.AutorizadoPorNavigation).WithMany(p => p.SnnovedadHoraAutorizadoPorNavigation)
                .HasForeignKey(d => d.AutorizadoPor)
                .HasConstraintName("FK_snnovedad_hora_snempleAutoriza");

            entity.HasOne(d => d.CoTipoausNavigation).WithMany(p => p.SnnovedadHora)
                .HasForeignKey(d => d.CoTipoaus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnovedad_hora_sntipoaus");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnnovedadHoraCodEmpNavigation)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snnovedad_hora_snemple");
        });

        modelBuilder.Entity<Snplanifcurso>(entity =>
        {
            entity.HasKey(e => e.CoPlanifcurso);

            entity.ToTable("snplanifcurso");

            entity.Property(e => e.CoPlanifcurso)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Adiestramiento")
                .HasColumnName("co_planifcurso");
            entity.Property(e => e.Asistentegrupo)
                .HasComment("Indicará si el costo es por persona o por grupo de persona. (0) Por asistente. (1) Por grupo")
                .HasColumnName("asistentegrupo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("campo8");
            entity.Property(e => e.CoCurso)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo del Adiestramiento: Interno (1) y Externo (2)")
                .HasColumnName("co_curso");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .IsUnicode(false)
                .HasColumnName("comentarios");
            entity.Property(e => e.Costoxhora)
                .HasComment("Tiempo de duración en horas que tendrá el curso")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costoxhora");
            entity.Property(e => e.DesPlanifcurso)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del Adiestramiento")
                .HasColumnName("des_planifcurso");
            entity.Property(e => e.Duracion)
                .HasComment("Tiempo de duración en horas que tendrá el curso")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("duracion");
            entity.Property(e => e.EstCur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("est_cur");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecFin)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_fin");
            entity.Property(e => e.FecInic)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_inic");
            entity.Property(e => e.HorFin)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("hor_fin");
            entity.Property(e => e.HorInic)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("hor_inic");
            entity.Property(e => e.Instructor)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Contenido del Adiestramiento")
                .HasColumnName("instructor");
            entity.Property(e => e.MaxPar).HasColumnName("max_par");
            entity.Property(e => e.MinPar).HasColumnName("min_par");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.TodoDia).HasColumnName("todo_dia");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.UbicFis)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("ubic_fis");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCursoNavigation).WithMany(p => p.Snplanifcurso)
                .HasForeignKey(d => d.CoCurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snplanifcurso_sncurso");
        });

        modelBuilder.Entity<Snpolifam>(entity =>
        {
            entity.HasKey(e => new { e.NumContrpol, e.RengNum });

            entity.ToTable("snpolifam");

            entity.HasIndex(e => new { e.NumContrpol, e.CodEmp, e.CoGruFa }, "UK_snpolifam").IsUnique();

            entity.Property(e => e.NumContrpol)
                .HasComment("Código del control de póliza")
                .HasColumnName("num_contrpol");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoGruFa)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo familiar. Código que identifica a la persona dentro del grupo familiar del trabajador.")
                .HasColumnName("co_gru_fa");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Desincorporac)
                .HasComment("Fecha de Desincorporación de la Póliza.")
                .HasColumnType("smalldatetime")
                .HasColumnName("desincorporac");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Incorporacion)
                .HasComment("Fecha de Incorporacion a la Póliza")
                .HasColumnType("smalldatetime")
                .HasColumnName("incorporacion");
            entity.Property(e => e.MontMentrab)
                .HasComment("Monto Mensual a pagar de parte del Trabajador.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("mont_mentrab");
            entity.Property(e => e.MontoPoliza)
                .HasComment("Monto Total de la Póliza.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_poliza");
            entity.Property(e => e.PorcentPat)
                .HasComment("Porcentaje del Patrono a pagar por la Póliza.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("porcent_pat");
            entity.Property(e => e.PorcentTrab)
                .HasComment("Porcentaje del Trabajador a descontar de la Póliza.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("porcent_trab");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.NumContrpolNavigation).WithMany(p => p.Snpolifam)
                .HasForeignKey(d => d.NumContrpol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpolifam_sncontr_pol");

            entity.HasOne(d => d.SngruFa).WithMany(p => p.Snpolifam)
                .HasPrincipalKey(p => new { p.CodEmp, p.CoGruFa })
                .HasForeignKey(d => new { d.CodEmp, d.CoGruFa })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpolifam_sngrupo_fa");
        });

        modelBuilder.Entity<Snpolitrab>(entity =>
        {
            entity.HasKey(e => new { e.NumContrpol, e.RengNum });

            entity.ToTable("snpolitrab");

            entity.HasIndex(e => new { e.NumContrpol, e.CodEmp }, "UK_snpolitrab").IsUnique();

            entity.Property(e => e.NumContrpol)
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("num_contrpol");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón.")
                .HasColumnName("reng_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Desincorp)
                .HasComment("Fecha de Desincorporación de la Póliza")
                .HasColumnType("smalldatetime")
                .HasColumnName("desincorp");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Incorp)
                .HasComment("Fecha de Incorporacion a la Póliza")
                .HasColumnType("smalldatetime")
                .HasColumnName("incorp");
            entity.Property(e => e.MontPoltrab)
                .HasComment("Monto Mensual del Trabajador a pagar por la Póliza")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("mont_poltrab");
            entity.Property(e => e.MontoPol)
                .HasComment("Monto Total de la Póliza.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_pol");
            entity.Property(e => e.PorcPat)
                .HasComment("Porcentaje del Patrono a pagar por la Póliza.")
                .HasColumnName("porc_pat");
            entity.Property(e => e.PorcTrab)
                .HasComment("Porcentaje del Trabajador a pagar por la Póliza")
                .HasColumnName("porc_trab");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snpolitrab)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpolitrab_snemple");

            entity.HasOne(d => d.NumContrpolNavigation).WithMany(p => p.Snpolitrab)
                .HasForeignKey(d => d.NumContrpol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpolitrab_sncontr_pol");
        });

        modelBuilder.Entity<Snpresdet>(entity =>
        {
            entity.HasKey(e => e.CoPresdet);

            entity.ToTable("snpresdet");

            entity.Property(e => e.CoPresdet)
                .ValueGeneratedNever()
                .HasComment("Número del préstamo.")
                .HasColumnName("co_presdet");
            entity.Property(e => e.Abonado)
                .HasComment("Monto total abonado en el préstamo. Este monto incluye las cuotas canceladas por la nómina y las cuotas adicionales abonadas al saldo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abonado");
            entity.Property(e => e.Asignanomi)
                .HasComment("Indica si el préstamo fue asignado por nómina")
                .HasColumnName("asignanomi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Canceladas)
                .HasComment("Número de cuotas canceladas del préstamo.")
                .HasColumnName("canceladas");
            entity.Property(e => e.CoTipoprest)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de Préstamo. Este campo se relaciona a la tabla SNTIPOPREST a través del campo CO_TIPOPREST de la tabla.")
                .HasColumnName("co_tipoprest");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario del préstamo.")
                .HasColumnName("comentario");
            entity.Property(e => e.Cuotas)
                .HasComment("Cantidad de cuotas del préstamo. Será una cantidad aproximada de cuotas en las cuales será cancelado el préstamo.")
                .HasColumnName("cuotas");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha a partir de la cual será deducido el préstamo al trabajador. (Fecha de la primera cuota)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaPres)
                .HasComment("Fecha de asignación del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_pres");
            entity.Property(e => e.Frecuencia)
                .HasComment("Indica la frecuencia de pago del prestamo, Semanal (1), Quincenal (2), Mensual (3)")
                .HasColumnName("frecuencia");
            entity.Property(e => e.Interes)
                .HasComment("Porcentaje de interés. Servirá para calcular el interés a cancelar sobre el préstamo.")
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("interes");
            entity.Property(e => e.Interespag)
                .HasComment("Monto de los intereses pagados")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("interespag");
            entity.Property(e => e.Monto)
                .HasComment("Monto del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.Montocuota)
                .HasComment("Monto de las cuotas a cancelar del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montocuota");
            entity.Property(e => e.Montointeres)
                .HasComment("Monto de interés.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montointeres");
            entity.Property(e => e.Neto)
                .HasComment("Monto neto del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("neto");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("rowguid");
            entity.Property(e => e.Saldo)
                .HasComment("Monto del saldo del préstamo")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldo");
            entity.Property(e => e.Status)
                .HasComment("Status del préstamo. Identificador si el préstamo se encuentra suspendido o no. Cuando este campo se encuentre marcado el préstamo no será tomado en cuenta en el momento de la generación de la nómina.")
                .HasColumnName("status");
            entity.Property(e => e.Suspenfecha)
                .HasComment("Suspendido hasta la fecha")
                .HasColumnType("smalldatetime")
                .HasColumnName("suspenfecha");
            entity.Property(e => e.TipInte)
                .HasComment("Tipo de interés. Identificará si el cálculo del interés del préstamo en base al metodo: 1=Frances ,2=Americano Simple")
                .HasColumnName("tip_inte");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoTipoprestNavigation).WithMany(p => p.Snpresdet)
                .HasForeignKey(d => d.CoTipoprest)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpresdet_sntipoprest");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snpresdet)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpresdet_snemple");
        });

        modelBuilder.Entity<Snpresta>(entity =>
        {
            entity.HasKey(e => e.CoPresta);

            entity.ToTable("snpresta");

            entity.HasIndex(e => e.CodEmp, "IX_snpresta_cod_emp");

            entity.Property(e => e.CoPresta)
                .ValueGeneratedNever()
                .HasComment("Número del préstamo.")
                .HasColumnName("co_presta");
            entity.Property(e => e.Abonado)
                .HasComment("Monto total abonado en el préstamo. Este monto incluye las cuotas canceladas por la nómina y las cuotas adicionales abonadas al saldo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abonado");
            entity.Property(e => e.Abono1)
                .HasComment("Monto  1.  Monto adicionalmente abonado al saldo del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abono1");
            entity.Property(e => e.Abono2)
                .HasComment("Monto  2.  Monto adicionalmente abonado al saldo del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abono2");
            entity.Property(e => e.Abono3)
                .HasComment("Monto  3.  Monto adicionalmente abonado al saldo del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abono3");
            entity.Property(e => e.Abono4)
                .HasComment("Monto  4.  Monto adicionalmente abonado al saldo del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abono4");
            entity.Property(e => e.Abono5)
                .HasComment("Monto  5.  Monto adicionalmente abonado al saldo del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("abono5");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Canceladas)
                .HasComment("Número de cuotas canceladas del préstamo.")
                .HasColumnName("canceladas");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Comentario)
                .IsUnicode(false)
                .HasComment("Comentario del préstamo.")
                .HasColumnName("comentario");
            entity.Property(e => e.Cuotaesp)
                .HasComment("Monto especial de la cuota. Monto especial a cancelar por la cuota del préstamo en la nómina a generar.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cuotaesp");
            entity.Property(e => e.Cuotas)
                .HasComment("Cantidad de cuotas del préstamo. Será una cantidad aproximada de cuotas en las cuales será cancelado el préstamo.")
                .HasColumnName("cuotas");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha a partir de la cual será deducido el préstamo al trabajador. (Fecha de la primera cuota)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Fecha1)
                .HasComment("Fecha  1.  Fecha en que fué hecho el abono adicional al saldo del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha1");
            entity.Property(e => e.Fecha2)
                .HasComment("Fecha  2.  Fecha en que fué hecho el abono adicional al saldo del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha2");
            entity.Property(e => e.Fecha3)
                .HasComment("Fecha  3.  Fecha en que fué hecho el abono adicional al saldo del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha3");
            entity.Property(e => e.Fecha4)
                .HasComment("Fecha  4.  Fecha en que fué hecho el abono adicional al saldo del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha4");
            entity.Property(e => e.Fecha5)
                .HasComment("Fecha  5.  Fecha en que fué hecho el abono adicional al saldo del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha5");
            entity.Property(e => e.FechaPres)
                .HasComment("Fecha de asignación del préstamo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_pres");
            entity.Property(e => e.Interes)
                .HasComment("Porcentaje de interés. Servirá para calcular el interés a cancelar sobre el préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("interes");
            entity.Property(e => e.Monto)
                .HasComment("Monto del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.Montocuota)
                .HasComment("Monto de las cuotas a cancelar del préstamo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montocuota");
            entity.Property(e => e.Montointeres)
                .HasComment("Monto de interés.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montointeres");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Status)
                .HasComment("Status del préstamo. Identificador si el préstamo se encuentra suspendido o no. Cuando este campo se encuentre marcado el préstamo no será tomado en cuenta en el momento de la generación de la nómina.")
                .HasColumnName("status");
            entity.Property(e => e.TipInte)
                .HasComment("Tipo de interés. Identificará si el cálculo del interés del préstamo será sobre: 1: el monto, 2:  sobre el saldo.")
                .HasColumnName("tip_inte");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de Préstamo. Identifica si el  préstamo es de tipo: 1: estudio, 2: compra de vivienda, 3: personal, 4: remodelacion de vivienda, 5: otro 1, 6: otro 2 o 7: otro 3.")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snpresta)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snpresta_snemple");
        });

        modelBuilder.Entity<Snrecibo>(entity =>
        {
            entity.HasKey(e => e.ReciNum);

            entity.ToTable("snrecibo");

            entity.HasIndex(e => e.CheqNum, "IX_snrecibo_cheq_num");

            entity.HasIndex(e => e.CoCont, "IX_snrecibo_co_cont");

            entity.HasIndex(e => e.CoIngr, "IX_snrecibo_co_ingr");

            entity.HasIndex(e => e.CodBen, "IX_snrecibo_cod_ben");

            entity.HasIndex(e => e.CodCaja, "IX_snrecibo_cod_caja");

            entity.HasIndex(e => e.CodCta, "IX_snrecibo_cod_cta");

            entity.HasIndex(e => e.CodEmp, "IX_snrecibo_cod_emp");

            entity.HasIndex(e => e.FecEmis, "IX_snrecibo_fec_emis");

            entity.HasIndex(e => e.FecInic, "IX_snrecibo_fec_inic");

            entity.HasIndex(e => e.FormaPag, "IX_snrecibo_forma_pag");

            entity.HasIndex(e => e.InteNum, "IX_snrecibo_inte_num");

            entity.HasIndex(e => e.OrdeNum, "IX_snrecibo_orde_num");

            entity.HasIndex(e => new { e.FecEmis, e.CodEmp, e.CoCont }, "UK_snrecibo_2").IsUnique();

            entity.HasIndex(e => new { e.Fechaunica, e.CoCont, e.CodEmp }, "UK_snrecibo_contrato_empleado_fecha").IsUnique();

            entity.Property(e => e.ReciNum)
                .ValueGeneratedNever()
                .HasComment("Número del recibo de pago.")
                .HasColumnName("reci_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CheqNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de cheque. Identifica el número que se le colocará en la orden de pago al ser transferido el recibo de pago al sistema administrativo.")
                .HasColumnName("cheq_num");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato.   Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de departamento.")
                .HasColumnName("co_depart");
            entity.Property(e => e.CoGennomi)
                .HasComment("Código de la generación asociada")
                .HasColumnName("co_gennomi");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del beneficiario. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la caja. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_suc");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del recibo de pago. Identificará adicionalmente la fecha final de la nómina generada para el recibo de pago.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.FecInic)
                .HasComment("Fecha de inicio del recibo de pago. Identificará adicionalmente la fecha inicial de la nómina generada para el recibo de pago.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_inic");
            entity.Property(e => e.Feccom)
                .HasComment("Fecha del comprobante. Fecha del comprobante generado en la integración contable del recibo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("feccom");
            entity.Property(e => e.Fechaunica)
                .HasComputedColumnSql("((datepart(year,[fec_emis])+datepart(month,[fec_emis])*(10000))+datepart(day,[fec_emis])*(1000000))", true)
                .HasComment("Campo calculado (uso interno)")
                .HasColumnName("fechaunica");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la forma de pago. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("forma_pag");
            entity.Property(e => e.InteNum)
                .HasComment("Número de la Transferencia. Identifica el número de transferencia al administrativo en la cual fue procesado el recibo de pago")
                .HasColumnName("inte_num");
            entity.Property(e => e.Numcom)
                .HasComment("Número del comprobante. Número del comprobante generado en la integración contable del recibo.")
                .HasColumnName("numcom");
            entity.Property(e => e.OrdeNum)
                .HasComment("Número de Orden de Pago o Movimiento de Banco. Identificará el número generado en el sistema administrativo cuando fue transferido el recibo de pago.")
                .HasColumnName("orde_num");
            entity.Property(e => e.OrdeNum2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Orde_num2");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Snrecibo)
                .HasForeignKey(d => d.CoCont)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snrecibo_sncont");

            entity.HasOne(d => d.CoDepartNavigation).WithMany(p => p.Snrecibo)
                .HasForeignKey(d => d.CoDepart)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snrecibo_sndepart");

            entity.HasOne(d => d.CoGennomiNavigation).WithMany(p => p.Snrecibo)
                .HasForeignKey(d => d.CoGennomi)
                .HasConstraintName("FK_snrecibo_sngennomi");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.Snrecibo)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snrecibo_snemple");
        });

        modelBuilder.Entity<Snrecibopdfgen>(entity =>
        {
            entity.HasKey(e => e.CoReciboPdf).HasName("PK_snrecibo_pdf");

            entity.ToTable("snrecibopdfgen");

            entity.Property(e => e.CoReciboPdf)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del proceso.")
                .HasColumnName("co_recibo_pdf");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoContDesde)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_cont_desde");
            entity.Property(e => e.CoContHasta)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_cont_hasta");
            entity.Property(e => e.CoDepartDesde)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("", "DF_snrecibopdfgen_co_depart_desde")
                .HasColumnName("co_depart_desde");
            entity.Property(e => e.CoDepartHasta)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("", "DF_snrecibopdfgen_co_depart_hasta")
                .HasColumnName("co_depart_hasta");
            entity.Property(e => e.CoReporte)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_reporte");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesReciboPdf)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del proceso.")
                .HasColumnName("des_recibo_pdf");
            entity.Property(e => e.Enviarcorreo).HasColumnName("enviarcorreo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmisDesde)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis_desde");
            entity.Property(e => e.FecEmisHasta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis_hasta");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Log).HasColumnType("xml");
            entity.Property(e => e.Mantenerarchivos).HasColumnName("mantenerarchivos");
            entity.Property(e => e.Procesado).HasColumnName("procesado");
            entity.Property(e => e.ReciNumDesde).HasColumnName("reci_num_desde");
            entity.Property(e => e.ReciNumHasta).HasColumnName("reci_num_hasta");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.RutaArch)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("ruta_arch");
            entity.Property(e => e.TipoDocSalida).HasDefaultValue(1, "DF_snrecibopdfgen_TipoDocSalida");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<SnreglaInt>(entity =>
        {
            entity.HasKey(e => e.CoReg);

            entity.ToTable("snregla_int");

            entity.HasIndex(e => e.CoReg, "IX_snregla_int_co_reg");

            entity.HasIndex(e => e.DesReg, "IX_snregla_int_des_reg_int");

            entity.HasIndex(e => e.Tipo, "IX_snregla_int_tipo_int");

            entity.Property(e => e.CoReg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la regla de integración.")
                .HasColumnName("co_reg");
            entity.Property(e => e.Aplica)
                .IsUnicode(false)
                .HasComment("Aplicar cuando. Expresión que refleja en que momento se debe aplicar la regla.")
                .HasColumnName("aplica");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.vvv")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Cuenta)
                .IsUnicode(false)
                .HasComment("Código de la cuenta contable. Expresión en donde se selecciona el código de la cuenta asociada a la regla de integración.")
                .HasColumnName("cuenta");
            entity.Property(e => e.Debehaber)
                .HasComment("Destino. Identificador de que el monto se coloque por el debe o haber de la cuenta.1(Debe), 2(Haber).")
                .HasColumnName("debehaber");
            entity.Property(e => e.DesReg)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la regla de integración.")
                .HasColumnName("des_reg");
            entity.Property(e => e.Descrip)
                .IsUnicode(false)
                .HasComment("Descripción del asiento.Expresión en donde se coloca la descripción del asiento.")
                .HasColumnName("descrip");
            entity.Property(e => e.Distri)
                .IsUnicode(false)
                .HasComment("Distribución por centro de costo.Expresión que determina la distribución por el centro de costo asociado a la regla de integración.")
                .HasColumnName("distri");
            entity.Property(e => e.Encabezado)
                .IsUnicode(false)
                .HasComment("Expresión en donde se selecciona el código de la cuenta asociada a la regla de integración.")
                .HasColumnName("encabezado");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Gasto)
                .IsUnicode(false)
                .HasComment("Cuenta de Gasto.Expresión en donde se determina el código de la cuenta de gastos  asociada a la regla de integración.")
                .HasColumnName("gasto");
            entity.Property(e => e.Monto)
                .IsUnicode(false)
                .HasComment("Monto. Expresión que refleja el monto del asiento contable.")
                .HasColumnName("monto");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de documento involucrado en la regla de integración.")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");
            entity.Property(e => e.Version)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Campo que indica la versión en la cual fue creada la regla de integración.")
                .HasColumnName("version");
        });

        modelBuilder.Entity<SnrenCa>(entity =>
        {
            entity.HasKey(e => new { e.CoCalen, e.Fecha });

            entity.ToTable("snren_ca");

            entity.HasIndex(e => e.CoCalen, "IX_snren_ca_co_calen");

            entity.HasIndex(e => new { e.CoCalen, e.Fechaunica }, "UK_snren_ca_co_calen_fechaunica").IsUnique();

            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.")
                .HasColumnName("co_calen");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha del renglón del calendario.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la fecha del calendario.")
                .HasColumnName("descripcion");
            entity.Property(e => e.Fechaunica)
                .HasComputedColumnSql("((datepart(year,[fecha])+datepart(month,[fecha])*(10000))+datepart(day,[fecha])*(1000000))", true)
                .HasColumnName("fechaunica");
            entity.Property(e => e.Feriado)
                .HasComment("Feriado. Identifica si la fecha seleccionada es feriada.")
                .HasColumnName("feriado");
            entity.Property(e => e.Laboral)
                .HasComment("Laboral. Identifica si la fecha seleccionada es laboral.")
                .HasColumnName("laboral");
            entity.Property(e => e.Turno1)
                .HasComment("Identifica si la fecha seleccionada pertenece al primer turno del dia.")
                .HasColumnName("turno_1");
            entity.Property(e => e.Turno2)
                .HasComment("Identifica si la fecha seleccionada pertenece al segundo turno del dia.")
                .HasColumnName("turno_2");
            entity.Property(e => e.Turno3)
                .HasComment("Identifica si la fecha seleccionada pertenece al tercer turno del dia.")
                .HasColumnName("turno_3");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCalenNavigation).WithMany(p => p.SnrenCa)
                .HasForeignKey(d => d.CoCalen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snren_ca_sncalen");
        });

        modelBuilder.Entity<SnrenCf>(entity =>
        {
            entity.HasKey(e => new { e.CoCalen, e.Fecha, e.CoFecha });

            entity.ToTable("snren_cf");

            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.")
                .HasColumnName("co_calen");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de registro")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.CoFecha)
                .HasComment("Código de la fecha")
                .HasColumnName("co_fecha");
            entity.Property(e => e.Descanso)
                .HasComment("Indica si es Descanso o no")
                .HasColumnName("descanso");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción")
                .HasColumnName("descripcion");
            entity.Property(e => e.Feriado)
                .HasComment("Indica si es Feriado o no")
                .HasColumnName("feriado");
            entity.Property(e => e.FeriadoManual)
                .HasComment("Indica si el feriado fue agregado manualmente o proviene de calendario feriado")
                .HasColumnName("feriado_manual");
            entity.Property(e => e.Turno1)
                .HasComment("Indica si es turno 1")
                .HasColumnName("turno1");
            entity.Property(e => e.Turno2)
                .HasComment("Indica si es turno 2")
                .HasColumnName("turno2");
            entity.Property(e => e.Turno3)
                .HasComment("Indica si es turno 3")
                .HasColumnName("turno3");
            entity.Property(e => e.Turno4)
                .HasComment("Indica si es turno 4")
                .HasColumnName("turno4");
            entity.Property(e => e.Turno5)
                .HasComment("Indica si es turno 5")
                .HasColumnName("turno5");
            entity.Property(e => e.Turno6)
                .HasComment("Indica si es turno 6")
                .HasColumnName("turno6");
            entity.Property(e => e.Turno7)
                .HasComment("Indica si es turno 7")
                .HasColumnName("turno7");
            entity.Property(e => e.Turno8)
                .HasComment("Indica si es turno 8")
                .HasColumnName("turno8");

            entity.HasOne(d => d.CoCalenNavigation).WithMany(p => p.SnrenCf)
                .HasForeignKey(d => d.CoCalen)
                .HasConstraintName("FK_snren_cf_sncalenfijo1");
        });

        modelBuilder.Entity<SnrenContrpol>(entity =>
        {
            entity.HasKey(e => new { e.NumContrpol, e.RengNum });

            entity.ToTable("snren_contrpol");

            entity.HasIndex(e => e.NumContrpol, "IX_snren_contrpol_num_contrpol");

            entity.Property(e => e.NumContrpol)
                .HasComment("Código del control de póliza")
                .HasColumnName("num_contrpol");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Cobertura)
                .HasComment("Monto total de la póliza")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cobertura");
            entity.Property(e => e.CostoTotal)
                .HasComment("Costo total de la póliza")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costo_total");
            entity.Property(e => e.Desde)
                .HasComment("Fecha inicio")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Hasta)
                .HasComment("Fecha final")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.NumContrpolNavigation).WithMany(p => p.SnrenContrpol)
                .HasForeignKey(d => d.NumContrpol)
                .HasConstraintName("FK_snren_contrpoliza_sncontr_pol");
        });

        modelBuilder.Entity<SnrenCr>(entity =>
        {
            entity.HasKey(e => new { e.CoCalen, e.Fecha, e.CoFecha }).HasName("PK_snren_cr_1");

            entity.ToTable("snren_cr");

            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.")
                .HasColumnName("co_calen");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de registro")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.CoFecha)
                .HasComment("Código de la fecha")
                .HasColumnName("co_fecha");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento. Este campo se relaciona a la tabla SNDEPART  a través del campo CO_DEPART de la tabla.")
                .HasColumnName("co_depart");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Descanso)
                .HasComment("Indica si es Descanso o no")
                .HasColumnName("descanso");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción")
                .HasColumnName("descripcion");
            entity.Property(e => e.Feriado)
                .HasComment("Indica si es Feriado o no")
                .HasColumnName("feriado");
            entity.Property(e => e.FeriadoManual)
                .HasComment("Indica si el feriado fue agregado manualmente o proviene de calendario feriado")
                .HasColumnName("feriado_manual");
            entity.Property(e => e.Turno1)
                .HasComment("Indica si es turno 1")
                .HasColumnName("turno1");
            entity.Property(e => e.Turno2)
                .HasComment("Indica si es turno 2")
                .HasColumnName("turno2");
            entity.Property(e => e.Turno3)
                .HasComment("Indica si es turno 3")
                .HasColumnName("turno3");
            entity.Property(e => e.Turno4)
                .HasComment("Indica si es turno 4")
                .HasColumnName("turno4");
            entity.Property(e => e.Turno5)
                .HasComment("Indica si es turno 5")
                .HasColumnName("turno5");
            entity.Property(e => e.Turno6)
                .HasComment("Indica si es turno 6")
                .HasColumnName("turno6");
            entity.Property(e => e.Turno7)
                .HasComment("Indica si es turno 7")
                .HasColumnName("turno7");
            entity.Property(e => e.Turno8)
                .HasComment("Indica si es turno 8")
                .HasColumnName("turno8");

            entity.HasOne(d => d.CoCalenNavigation).WithMany(p => p.SnrenCr)
                .HasForeignKey(d => d.CoCalen)
                .HasConstraintName("FK_snren_cr_sncalenrota");
        });

        modelBuilder.Entity<SnrenGenbensocial>(entity =>
        {
            entity.HasKey(e => new { e.CoGenbensocial, e.RengNum });

            entity.ToTable("snren_genbensocial");

            entity.Property(e => e.CoGenbensocial).HasColumnName("co_genbensocial");
            entity.Property(e => e.RengNum).HasColumnName("reng_num");
            entity.Property(e => e.CheqNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de cheque. Identifica el número que se le colocará en la orden de pago al ser transferido el recibo de pago al sistema administrativo.")
                .HasColumnName("cheq_num");
            entity.Property(e => e.CoBensocial)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_bensocial");
            entity.Property(e => e.CoEmpserv)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_empserv");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoTipobensoc)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_tipobensoc");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del beneficiario. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la caja. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cod_emp");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("cod_suc");
            entity.Property(e => e.DisCen)
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fechaemision)
                .HasColumnType("smalldatetime")
                .HasColumnName("fechaemision");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la forma de pago. Este campo forma parte de la información administrativa del registro.")
                .HasColumnName("forma_pag");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.MovNum).HasColumnName("mov_num");
            entity.Property(e => e.MovNum2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("mov_num2");
            entity.Property(e => e.NroDoc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("nro_doc");
            entity.Property(e => e.OrdeNum).HasColumnName("orde_num");
            entity.Property(e => e.OrdeNum2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("orde_num2");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");

            entity.HasOne(d => d.CoBensocialNavigation).WithMany(p => p.SnrenGenbensocial)
                .HasForeignKey(d => d.CoBensocial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snren_genbensocial_snbensocial");

            entity.HasOne(d => d.CoEmpservNavigation).WithMany(p => p.SnrenGenbensocial)
                .HasForeignKey(d => d.CoEmpserv)
                .HasConstraintName("FK_snren_genbensocial_snempserv");

            entity.HasOne(d => d.CoGenbensocialNavigation).WithMany(p => p.SnrenGenbensocial)
                .HasForeignKey(d => d.CoGenbensocial)
                .HasConstraintName("FK_snren_genbensocial_sngenbensocial");

            entity.HasOne(d => d.CoTipobensocNavigation).WithMany(p => p.SnrenGenbensocial)
                .HasForeignKey(d => d.CoTipobensoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snren_genbensocial_sntipobensoc");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnrenGenbensocial)
                .HasForeignKey(d => d.CodEmp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snren_genbensocial_snemple");
        });

        modelBuilder.Entity<SnrenPd>(entity =>
        {
            entity.HasKey(e => new { e.CoPresdet, e.RengNum });

            entity.ToTable("snren_pd");

            entity.HasIndex(e => e.CoPresdet, "IX_snren_pd");

            entity.Property(e => e.CoPresdet)
                .HasComment("Número de prestamo detallado")
                .HasColumnName("co_presdet");
            entity.Property(e => e.RengNum)
                .HasComment("Numero del renglon del prestamo detallado")
                .HasColumnName("reng_num");
            entity.Property(e => e.Amortizacion)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amortizacion");
            entity.Property(e => e.Capital)
                .HasComment("Monto abonado al prestamo")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("capital");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fechavenc)
                .HasComment("Fecha del renglon")
                .HasColumnType("smalldatetime")
                .HasColumnName("fechavenc");
            entity.Property(e => e.Montointeres)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("montointeres");
            entity.Property(e => e.Numerorecibo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Numero del recibo asociado al renglon detallado del prestamo")
                .HasColumnName("numerorecibo");
            entity.Property(e => e.Pagado)
                .HasComment("Estatus del renglon, indica si el renglon fue cancelado o no")
                .HasColumnName("pagado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("rowguid");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de renglon: Cuota (1), Abono (2)")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");
            entity.Property(e => e.Valorcuota)
                .HasComment("Monto total del prestamo")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("valorcuota");

            entity.HasOne(d => d.CoPresdetNavigation).WithMany(p => p.SnrenPd)
                .HasForeignKey(d => d.CoPresdet)
                .HasConstraintName("FK_snren_pd_snpresdet");
        });

        modelBuilder.Entity<SnrenTa>(entity =>
        {
            entity.HasKey(e => new { e.CoTabla, e.RengNum });

            entity.ToTable("snren_ta");

            entity.Property(e => e.CoTabla)
                .HasComment("Código de la tabla de valores.")
                .HasColumnName("co_tabla");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón.")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesdeF)
                .HasComment("Fecha inicial para el Rango Fecha")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde_f");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.HastaF)
                .HasComment("Fecha final para el Rango Fecha")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta_f");
            entity.Property(e => e.HastaN)
                .HasComment("Número final para el Rango Numérico")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("hasta_n");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValorC)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Determina el valor tipo numérico del registro")
                .HasColumnName("valor_c");
            entity.Property(e => e.ValorF)
                .HasComment("Determina el valor tipo fecha del registro")
                .HasColumnType("smalldatetime")
                .HasColumnName("valor_f");
            entity.Property(e => e.ValorN)
                .HasComment("Determina el valor tipo numérico del registro")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("valor_n");

            entity.HasOne(d => d.CoTablaNavigation).WithMany(p => p.SnrenTa)
                .HasForeignKey(d => d.CoTabla)
                .HasConstraintName("FK_snren_ta_sntabla");
        });

        modelBuilder.Entity<SnrenTar>(entity =>
        {
            entity.HasKey(e => new { e.CoTar, e.RengNum }).HasName("PK_scren_tar");

            entity.ToTable("snren_tar");

            entity.HasIndex(e => e.CoTar, "ico_tar");

            entity.HasIndex(e => e.RengNum, "ireng_num");

            entity.Property(e => e.CoTar)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la tarifa ISRL")
                .HasColumnName("co_tar");
            entity.Property(e => e.RengNum)
                .HasComment("Número del renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Descrip)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasComment("Descripción del renglón")
                .HasColumnName("descrip");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.PorcImp)
                .HasComment("Porcentaje calculado del ISRL segun el rango dado")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("porc_imp");
            entity.Property(e => e.RanDesde)
                .HasComment("Rango desde el cual se toma la unidad tributaria")
                .HasColumnName("ran_desde");
            entity.Property(e => e.RanHasta)
                .HasComment("Rango hasta lal cual se toma la unidad tributaria")
                .HasColumnName("ran_hasta");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Sustraendo)
                .HasComment("Cantidad de unidades tributarias a deducir del calculo del ISRL")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("sustraendo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoTarNavigation).WithMany(p => p.SnrenTar)
                .HasForeignKey(d => d.CoTar)
                .HasConstraintName("FK_snren_tar_sntar_islr");
        });

        modelBuilder.Entity<Snreqpers>(entity =>
        {
            entity.HasKey(e => e.CoReqpers);

            entity.ToTable("snreqpers");

            entity.Property(e => e.CoReqpers)
                .ValueGeneratedNever()
                .HasComment("Código de la requisición de personal")
                .HasColumnName("co_reqpers");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Cantidad)
                .HasComment("Cantidad de la requisición de personal")
                .HasColumnName("cantidad");
            entity.Property(e => e.CoCargo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del cargo solicitado en la requisición de personal")
                .HasColumnName("co_cargo");
            entity.Property(e => e.CoDepart)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento solicitado en la requisición de personal")
                .HasColumnName("co_depart");
            entity.Property(e => e.CoSolic)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Solicitante de la requisición de personal")
                .HasColumnName("co_solic");
            entity.Property(e => e.CoUbicacion)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento solicitado en la requisición de personal")
                .HasColumnName("co_ubicacion");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.Comentarios)
                .IsUnicode(false)
                .HasComment("Comentarios de la requisición de personal")
                .HasColumnName("comentarios");
            entity.Property(e => e.DesReqpers)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la requisición de personal")
                .HasColumnName("des_reqpers");
            entity.Property(e => e.EstatusCom)
                .IsUnicode(false)
                .HasComment("Comentarios para el estatus de la requisición de personal")
                .HasColumnName("estatus_com");
            entity.Property(e => e.EstatusFe)
                .HasComment("Fecha para el estatus de la requisición de personal")
                .HasColumnType("smalldatetime")
                .HasColumnName("estatus_fe");
            entity.Property(e => e.EstatusTipo)
                .HasComment("Tipo para el estatus de la requisición de personal")
                .HasColumnName("estatus_tipo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FechaDes)
                .HasComment("Fecha deseada de la requisición de personal")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_des");
            entity.Property(e => e.FechaReg)
                .HasComment("Fecha de registro de la requisición de personal")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_reg");
            entity.Property(e => e.MotivoSolic)
                .HasComment("Motivo de la solicitud de la requisición de personal")
                .HasColumnName("motivo_solic");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.TipoCont)
                .HasComment("Tipo de contrato del candidato de la requisición de personal")
                .HasColumnName("tipo_cont");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCargoNavigation).WithMany(p => p.Snreqpers)
                .HasForeignKey(d => d.CoCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snreqpers_sncargo");

            entity.HasOne(d => d.CoDepartNavigation).WithMany(p => p.Snreqpers)
                .HasForeignKey(d => d.CoDepart)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snreqpers_sndepart");

            entity.HasOne(d => d.CoSolicNavigation).WithMany(p => p.Snreqpers)
                .HasForeignKey(d => d.CoSolic)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snreqpers_snemple");

            entity.HasOne(d => d.CoUbicacionNavigation).WithMany(p => p.Snreqpers)
                .HasForeignKey(d => d.CoUbicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snreqpers_snubicacion");
        });

        modelBuilder.Entity<SnreqpersAsp>(entity =>
        {
            entity.HasKey(e => new { e.CoReqpers, e.RengNum }).HasName("PK_snreqpers_res");

            entity.ToTable("snreqpers_asp");

            entity.Property(e => e.CoReqpers)
                .HasComment("Código de la requisicion de personal")
                .HasColumnName("co_reqpers");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón")
                .HasColumnName("reng_num");
            entity.Property(e => e.CoCandi)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Obtiene o establece el código del candidato")
                .HasColumnName("co_candi");
            entity.Property(e => e.CoResp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Obtiene o establece el código del responsable")
                .HasColumnName("co_resp");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Obtiene o establece el código del trabajador")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Comenta)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Establece los comentarios")
                .HasColumnName("comenta");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecfin)
                .HasComment("Obtiene o establece la fecha final")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecfin");
            entity.Property(e => e.Fecini)
                .HasComment("Obtiene o establece la fecha inicial")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecini");
            entity.Property(e => e.Result)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Describe el resultado de la operación con el aspirante y puede tomar tres valores posibles: ELEJIBLE (ELEG), NO ELEJIBLE (NELE) y SELECCIONADO (SELE)")
                .HasColumnName("result");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCandiNavigation).WithMany(p => p.SnreqpersAsp)
                .HasForeignKey(d => d.CoCandi)
                .HasConstraintName("FK_snreqpers_asp_sncandi");

            entity.HasOne(d => d.CoReqpersNavigation).WithMany(p => p.SnreqpersAsp)
                .HasForeignKey(d => d.CoReqpers)
                .HasConstraintName("FK_snreqpers_asp_snreqpers");

            entity.HasOne(d => d.CoRespNavigation).WithMany(p => p.SnreqpersAspCoRespNavigation)
                .HasForeignKey(d => d.CoResp)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnreqpersAspCodEmpNavigation)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snreqpers_asp_snemple");
        });

        modelBuilder.Entity<SnreqpersCo>(entity =>
        {
            entity.HasKey(e => e.CoReqpers);

            entity.ToTable("snreqpers_co");

            entity.Property(e => e.CoReqpers)
                .ValueGeneratedNever()
                .HasComment("Código de la requisición de personal")
                .HasColumnName("co_reqpers");
            entity.Property(e => e.XmlCond)
                .HasComment("XML que contiene el resumen de las condiciones de la requisición de personal")
                .HasColumnType("xml")
                .HasColumnName("xml_cond");

            entity.HasOne(d => d.CoReqpersNavigation).WithOne(p => p.SnreqpersCo)
                .HasForeignKey<SnreqpersCo>(d => d.CoReqpers)
                .HasConstraintName("FK_snreqpers_co_snreqpers");
        });

        modelBuilder.Entity<SnreqpersEv>(entity =>
        {
            entity.HasKey(e => e.CoReqpers);

            entity.ToTable("snreqpers_ev");

            entity.Property(e => e.CoReqpers)
                .ValueGeneratedNever()
                .HasComment("Código de la requisicion de personal")
                .HasColumnName("co_reqpers");
            entity.Property(e => e.XmlEval)
                .HasComment("XML que contiene el resumen de la evaluacion de pre-empleo de la requisición de personal")
                .HasColumnType("xml")
                .HasColumnName("xml_eval");

            entity.HasOne(d => d.CoReqpersNavigation).WithOne(p => p.SnreqpersEv)
                .HasForeignKey<SnreqpersEv>(d => d.CoReqpers)
                .HasConstraintName("FK_snreqpers_ev_snreqpers");
        });

        modelBuilder.Entity<Sntabla>(entity =>
        {
            entity.HasKey(e => e.CoTabla);

            entity.ToTable("sntabla");

            entity.HasIndex(e => e.DesTabla, "IX_sntabla_des_tabla");

            entity.Property(e => e.CoTabla)
                .ValueGeneratedNever()
                .HasComment("Código de la tabla de valores.")
                .HasColumnName("co_tabla");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTabla)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la tabla de valores.")
                .HasColumnName("des_tabla");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Rango)
                .HasComment("Tipo de rango de la tabla. Identifica el tipo de rango de la tabla: 1: rango numérico o 2: rango por fecha.")
                .HasColumnName("rango");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Valor)
                .HasComment("Tipo de los valores de la tabla. Identifica el tipo de valores: 1: numérico, 2: carácter, 3: fecha.")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<SntarIslr>(entity =>
        {
            entity.HasKey(e => e.CoTar).IsClustered(false);

            entity.ToTable("sntar_islr");

            entity.HasIndex(e => e.CoTar, "IX_sntar_islr_co_tar");

            entity.HasIndex(e => e.DesTar, "IX_sntar_islr_des_tar");

            entity.HasIndex(e => e.TipoTar, "IX_sntar_islr_tipo_tar");

            entity.HasIndex(e => e.CoTar, "UK_sntar_islr_co_tar")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => e.TipoTar, "UK_sntar_islr_tipo_tar").IsUnique();

            entity.Property(e => e.CoTar)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la tarifa del ISRL")
                .HasColumnName("co_tar");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTar)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la tarifa del ISRL")
                .HasColumnName("des_tar");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.TipoTar)
                .HasComment("Tipo de la tarifa del ISRL: Tarifa1 (1), Tarifa2 (2), Tarifa3 (3)")
                .HasColumnName("tipo_tar");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sntipo>(entity =>
        {
            entity.HasKey(e => e.CoTipo).HasName("PK_sntipo_var");

            entity.ToTable("sntipo");

            entity.Property(e => e.CoTipo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Tipo de Constante")
                .HasColumnName("co_tipo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTipo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del Tipo de Constante")
                .HasColumnName("des_tipo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<SntipoDocDigital>(entity =>
        {
            entity.HasKey(e => e.CoTipoDoc).HasName("PK_satipo_documento_digital");

            entity.ToTable("sntipoDocDigital");

            entity.Property(e => e.CoTipoDoc)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de tipo de documento digital")
                .HasColumnName("co_tipo_doc");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTipoDoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del tipo de documento digital")
                .HasColumnName("des_tipo_doc");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sntipoaus>(entity =>
        {
            entity.HasKey(e => e.CoTipoaus);

            entity.ToTable("sntipoaus");

            entity.Property(e => e.CoTipoaus)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de ausencia del trabajador")
                .HasColumnName("co_tipoaus");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTipoaus)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del tipo de ausencia del trabajador")
                .HasColumnName("des_tipoaus");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sntipobensoc>(entity =>
        {
            entity.HasKey(e => e.CoTipobensoc).HasName("PK_sntipbensoc");

            entity.ToTable("sntipobensoc");

            entity.Property(e => e.CoTipobensoc)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Tipo de beneficio social")
                .HasColumnName("co_tipobensoc");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTipobensoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del Tipo de beneficio social")
                .HasColumnName("des_tipobensoc");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia.")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sntipocurso>(entity =>
        {
            entity.HasKey(e => e.CoTipocurso);

            entity.ToTable("sntipocurso");

            entity.Property(e => e.CoTipocurso)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Tipo de Curso")
                .HasColumnName("co_tipocurso");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTipocurso)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del Tipo de Curso")
                .HasColumnName("des_tipocurso");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Sntipoprest>(entity =>
        {
            entity.HasKey(e => e.CoTipoprest);

            entity.ToTable("sntipoprest");

            entity.Property(e => e.CoTipoprest)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de préstamo")
                .HasColumnName("co_tipoprest");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesTipoprest)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del tipo de préstamo")
                .HasColumnName("des_tipoprest");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de ocurrencia.")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Snubicacion>(entity =>
        {
            entity.HasKey(e => e.CoUbicacion);

            entity.ToTable("snubicacion");

            entity.Property(e => e.CoUbicacion)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la ubicación")
                .HasColumnName("co_ubicacion");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoIngr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la Cuenta de Ingreso del Contrato")
                .HasColumnName("co_ingr");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodBen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del Beneficiario")
                .HasColumnName("cod_ben");
            entity.Property(e => e.CodCaja)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de caja")
                .HasColumnName("cod_caja");
            entity.Property(e => e.CodCta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta bancaria")
                .HasColumnName("cod_cta");
            entity.Property(e => e.CodSuc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la sucursal")
                .HasColumnName("cod_suc");
            entity.Property(e => e.DesUbicacion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la ubicación")
                .HasColumnName("des_ubicacion");
            entity.Property(e => e.DisCen)
                .HasComment("Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.")
                .HasColumnType("xml")
                .HasColumnName("dis_cen");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FormaPag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Forma de pago")
                .HasColumnName("forma_pag");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
        });

        modelBuilder.Entity<SnuniTrib>(entity =>
        {
            entity.HasKey(e => e.CoFec).IsClustered(false);

            entity.ToTable("snuni_trib");

            entity.HasIndex(e => e.CoFec, "IX_snuni_trib_co_fec");

            entity.Property(e => e.CoFec)
                .HasComment("Permite el ingreso de varias tasas, solo una tasa por día.")
                .HasColumnType("smalldatetime")
                .HasColumnName("co_fec");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.UniFecp)
                .HasComment("Fecha de promulgación de la unidad tributaria")
                .HasColumnType("datetime")
                .HasColumnName("uni_fecp");
            entity.Property(e => e.UniGact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Gaceta oficial en la que fue publicada la puesta en vigencia de la unidad tributaria")
                .HasColumnName("uni_gact");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Valor)
                .HasComment("Valor de la unidad tributaria ( Monto ).")
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<Snvacaci>(entity =>
        {
            entity.HasKey(e => e.CoVacaci);

            entity.ToTable("snvacaci");

            entity.HasIndex(e => e.CodEmp, "IX_snvacaci_cod_emp");

            entity.Property(e => e.CoVacaci)
                .ValueGeneratedNever()
                .HasComment("Número de la vacación, reposo o permiso.")
                .HasColumnName("co_vacaci");
            entity.Property(e => e.AutorizadoPor)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador que autorizó las Vacaciones.")
                .HasColumnName("autorizado_por");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCalen)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del calendario. Código del calendario asociado al contrato. Este campo se relaciona con la tabla SNCALEN a través del campo CO_CALEN.")
                .HasColumnName("co_calen");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoDepartDesde)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento (rango inicial)")
                .HasColumnName("co_depart_desde");
            entity.Property(e => e.CoDepartHasta)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del departamento (rango final)")
                .HasColumnName("co_depart_hasta");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.CodEmp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.")
                .HasColumnName("cod_emp");
            entity.Property(e => e.Colectiva)
                .HasComment("Indica si la vacacion es colectiva")
                .HasColumnName("colectiva");
            entity.Property(e => e.Desde)
                .HasComment("Fecha de inicio de la vacación, reposo o permiso a registrar.")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde");
            entity.Property(e => e.DiaLaborable)
                .HasComment("True: cuando el criterio de los días calculados es en base a dias laborables / False: cuando el criterio de los días calculados es en base a días contínuos")
                .HasColumnName("dia_laborable");
            entity.Property(e => e.Dias)
                .HasComment("Cantidad de días de la vacación,  reposo o permiso.")
                .HasColumnName("dias");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de registro de la vacación, reposo o permiso.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Hasta)
                .HasComment("Fecha final de la vacación, reposo o permiso a registrar.")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta");
            entity.Property(e => e.Motivo)
                .IsUnicode(false)
                .HasComment("Motivo de la vacación, reposo o permiso.")
                .HasColumnName("motivo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Trabajadores)
                .HasComment(" Lista de trabajadores a los cuales se les definen las Vacaciones colectivas.")
                .HasColumnType("xml")
                .HasColumnName("trabajadores");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.AutorizadoPorNavigation).WithMany(p => p.SnvacaciAutorizadoPorNavigation)
                .HasForeignKey(d => d.AutorizadoPor)
                .HasConstraintName("FK_snvacaci_snemple1");

            entity.HasOne(d => d.CoCalenNavigation).WithMany(p => p.Snvacaci)
                .HasForeignKey(d => d.CoCalen)
                .HasConstraintName("FK_snvacaci_sncalen");

            entity.HasOne(d => d.CoContNavigation).WithMany(p => p.Snvacaci)
                .HasForeignKey(d => d.CoCont)
                .HasConstraintName("FK_snvacaci_sncont");

            entity.HasOne(d => d.CodEmpNavigation).WithMany(p => p.SnvacaciCodEmpNavigation)
                .HasForeignKey(d => d.CodEmp)
                .HasConstraintName("FK_snvacaci_snemple");
        });

        modelBuilder.Entity<Snvaria>(entity =>
        {
            entity.HasKey(e => e.CoVar);

            entity.ToTable("snvaria");

            entity.HasIndex(e => e.DesVar, "IX_snvaria_des_var");

            entity.Property(e => e.CoVar)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo de trabajador.")
                .HasColumnName("co_var");
            entity.Property(e => e.Campo1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoTipo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de Constante")
                .HasColumnName("co_tipo");
            entity.Property(e => e.CoUsIn)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que incluyó el registro.")
                .HasColumnName("co_us_in");
            entity.Property(e => e.CoUsMo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario que hizo la última modificación en el registro.")
                .HasColumnName("co_us_mo");
            entity.Property(e => e.DesVar)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del campo de trabajador")
                .HasColumnName("des_var");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Historico)
                .HasComment("Histórico. Identificador que el campo es usado en los históricos.")
                .HasColumnName("historico");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo del campo de trabajador. Identifica si el campo es de tipo: Numérico (1), Carácter (2), Fecha (3) o Entero (4)")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Uso)
                .HasComment("Uso del campo del trabajador. Identifica si el campo es de uso: Variacion Ocasional (1), Variacion Frecuente (2) o No Editable (3)")
                .HasColumnName("uso");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoTipoNavigation).WithMany(p => p.Snvaria)
                .HasForeignKey(d => d.CoTipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_snvaria_sntipo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
