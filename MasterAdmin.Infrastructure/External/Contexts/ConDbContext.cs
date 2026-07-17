using Microsoft.EntityFrameworkCore;
using MasterAdmin.Infrastructure.External.Models.ModelsCon;

namespace MasterAdmin.Infrastructure.External.Contexts;

public partial class ConDbContext : DbContext
{
    public ConDbContext()
    {
    }

    public ConDbContext(DbContextOptions<ConDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ParEmp> ParEmp { get; set; }

    public virtual DbSet<Pistas> Pistas { get; set; }

    public virtual DbSet<ScAsociarNotaCuenta> ScAsociarNotaCuenta { get; set; }

    public virtual DbSet<ScNotaRevelatoria> ScNotaRevelatoria { get; set; }

    public virtual DbSet<Scactivo> Scactivo { get; set; }

    public virtual DbSet<Scaux> Scaux { get; set; }

    public virtual DbSet<Sccampadi> Sccampadi { get; set; }

    public virtual DbSet<Sccentro> Sccentro { get; set; }

    public virtual DbSet<Scclasif> Scclasif { get; set; }

    public virtual DbSet<Sccompro> Sccompro { get; set; }

    public virtual DbSet<Scconsecutivo> Scconsecutivo { get; set; }

    public virtual DbSet<Scctaint> Scctaint { get; set; }

    public virtual DbSet<Sccuenta> Sccuenta { get; set; }

    public virtual DbSet<Scdeprec> Scdeprec { get; set; }

    public virtual DbSet<Scgastos> Scgastos { get; set; }

    public virtual DbSet<Scgrupadi> Scgrupadi { get; set; }

    public virtual DbSet<Scgrupo> Scgrupo { get; set; }

    public virtual DbSet<Scinprco> Scinprco { get; set; }

    public virtual DbSet<ScintTi> ScintTi { get; set; }

    public virtual DbSet<Scintegr> Scintegr { get; set; }

    public virtual DbSet<Scmapeo> Scmapeo { get; set; }

    public virtual DbSet<Scmodelo> Scmodelo { get; set; }

    public virtual DbSet<Scmoneda> Scmoneda { get; set; }

    public virtual DbSet<ScpfisDpj26> ScpfisDpj26 { get; set; }

    public virtual DbSet<ScpfisEpj28> ScpfisEpj28 { get; set; }

    public virtual DbSet<ScpfisRar23> ScpfisRar23 { get; set; }

    public virtual DbSet<Scpresu> Scpresu { get; set; }

    public virtual DbSet<ScrenCo> ScrenCo { get; set; }

    public virtual DbSet<ScrenMapeo> ScrenMapeo { get; set; }

    public virtual DbSet<ScrenMo> ScrenMo { get; set; }

    public virtual DbSet<ScrenPr> ScrenPr { get; set; }

    public virtual DbSet<ScrenTar> ScrenTar { get; set; }

    public virtual DbSet<Sctabadi> Sctabadi { get; set; }

    public virtual DbSet<SctarIslr> SctarIslr { get; set; }

    public virtual DbSet<Sctasa> Sctasa { get; set; }

    public virtual DbSet<Sctipdoc> Sctipdoc { get; set; }

    public virtual DbSet<Sctiptab> Sctiptab { get; set; }

    public virtual DbSet<Scubica> Scubica { get; set; }

    public virtual DbSet<ScuniTrib> ScuniTrib { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<ParEmp>(entity =>
        {
            entity.HasKey(e => e.CodEmp).IsClustered(false);

            entity.ToTable("par_emp");

            entity.Property(e => e.CodEmp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la empresa...")
                .HasDefaultValueSql("(space((1)))", "DF__par_emp__cod_emp__4D9F7493")
                .HasColumnName("cod_emp");
            entity.Property(e => e.CarSep)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("caracter de separación de los grupos de las cuentas")
                .HasDefaultValueSql("(space((1)))", "DF__par_emp__car_sep__666B225D")
                .HasColumnName("car_sep");
            entity.Property(e => e.CfxgNum)
                .HasComment("Para futuras implementaciones")
                .HasColumnName("cfxg_num");
            entity.Property(e => e.CoCueExc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuenta de exclusión fiscal  ( Ajuste Fiscal )")
                .HasColumnName("co_cue_exc");
            entity.Property(e => e.CoCuePat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuenta de actualización de patrimonio(Ajuste Fiscal)")
                .HasColumnName("co_cue_pat");
            entity.Property(e => e.CoTar)
                .HasComment("Tipo de tarifa para I.S.R.L.")
                .HasDefaultValue(1, "DF_par_emp_co_tar")
                .HasColumnName("co_tar");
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
            entity.Property(e => e.CuActivo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuentas de la empresa (Activo)")
                .HasColumnName("cu_activo");
            entity.Property(e => e.CuAdicional)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuentas de la empresa (Reales adicionales)")
                .HasColumnName("cu_adicional");
            entity.Property(e => e.CuAjuste)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuentas de Reajuste por inflación (Ajuste Fiscal)")
                .HasColumnName("cu_ajuste");
            entity.Property(e => e.CuAjuste1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuenta utilidad no distribuida ( DPC-10 )")
                .HasColumnName("cu_ajuste1");
            entity.Property(e => e.CuCapital)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuentas de la empresa (Capital)")
                .HasColumnName("cu_capital");
            entity.Property(e => e.CuPasivo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuentas de la empresa(Pasivo)")
                .HasColumnName("cu_pasivo");
            entity.Property(e => e.CuPrimaria)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuenta de orden primario")
                .HasColumnName("cu_primaria");
            entity.Property(e => e.CuSecundaria)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuenta de orden secundario")
                .HasColumnName("cu_secundaria");
            entity.Property(e => e.EmpImp)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasComment("Integración con Administrativo (Ruta a la empresa)")
                .HasColumnName("emp_imp");
            entity.Property(e => e.EmpImpName)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasComment("Ruta donde se encuentra el sevidor Administrativo")
                .HasColumnName("emp_imp_name");
            entity.Property(e => e.EmpNom)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasComment("Integracion con Nómina (Ruta a la empresa)")
                .HasColumnName("emp_nom");
            entity.Property(e => e.EmpNomName)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasComment("Ruta donde se encuentra el sevidor de Nomina")
                .HasColumnName("emp_nom_name");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecCont)
                .HasComment("Fecha del último procesamiento de comprobantes")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__fec_con__69478F08")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_cont");
            entity.Property(e => e.FecRei)
                .HasComment("Fecha de la ultima reindexación")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__fec_rei__5CE1B823")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_rei");
            entity.Property(e => e.FechaRes)
                .HasComment("Fecha del ultimo respaldo")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__fecha_r__5BED93EA")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_res");
            entity.Property(e => e.FinEje)
                .HasComment("Fecha de fin de ejercicio")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__fin_eje__68536ACF")
                .HasColumnType("smalldatetime")
                .HasColumnName("fin_eje");
            entity.Property(e => e.ImpLiq1)
                .HasComment("Impuesto liquidable 1")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_liq1");
            entity.Property(e => e.ImpLiq2)
                .HasComment("Impuesto liquidable 2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_liq2");
            entity.Property(e => e.ImporSys)
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnName("impor_sys");
            entity.Property(e => e.Importar)
                .HasComment("Compatibilidad con versiones anteriores")
                .HasColumnName("importar");
            entity.Property(e => e.InicCon)
                .HasComment("Fecha de inicio de la contabilidad")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__inic_co__6A3BB341")
                .HasColumnType("smalldatetime")
                .HasColumnName("inic_con");
            entity.Property(e => e.InicEje)
                .HasComment("fecha de inicio del ejercicio")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__inic_ej__675F4696")
                .HasColumnType("smalldatetime")
                .HasColumnName("inic_eje");
            entity.Property(e => e.LimiteUt)
                .HasComment("Unidades tributarias limite para la declaración")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("limite_ut");
            entity.Property(e => e.Logo)
                .HasComment("Logo")
                .HasColumnName("logo");
            entity.Property(e => e.MesDec)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Mes de la declaración")
                .HasColumnName("mes_dec");
            entity.Property(e => e.Moneda)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda base que se maneja en la empresa")
                .HasColumnName("moneda");
            entity.Property(e => e.Niv1)
                .HasComment("Numero digitos de plan de cuentas nivel 1")
                .HasColumnName("niv1");
            entity.Property(e => e.Niv10)
                .HasComment("Numero digitos de plan de cuentas nivel 10")
                .HasColumnName("niv10");
            entity.Property(e => e.Niv2)
                .HasComment("Numero digitos de plan de cuentas nivel 2.")
                .HasColumnName("niv2");
            entity.Property(e => e.Niv3)
                .HasComment("Numero digitos de plan de cuentas nivel 3")
                .HasColumnName("niv3");
            entity.Property(e => e.Niv4)
                .HasComment("Numero digitos de plan de cuentas nivel 4")
                .HasColumnName("niv4");
            entity.Property(e => e.Niv5)
                .HasComment("Numero digitos de plan de cuentas nivel 5")
                .HasColumnName("niv5");
            entity.Property(e => e.Niv6)
                .HasComment("Numero digitos de plan de cuentas nivel 6")
                .HasColumnName("niv6");
            entity.Property(e => e.Niv7)
                .HasComment("Numero digitos de plan de cuentas nivel 7")
                .HasColumnName("niv7");
            entity.Property(e => e.Niv8)
                .HasComment("Numero digitos de plan de cuentas nivel 8")
                .HasColumnName("niv8");
            entity.Property(e => e.Niv9)
                .HasComment("Numero digitos de plan de cuentas nivel 9")
                .HasColumnName("niv9");
            entity.Property(e => e.Niveles)
                .HasComment("Niveles de las Cta")
                .HasColumnName("niveles");
            entity.Property(e => e.NumVer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Número de la versión")
                .HasColumnName("num_ver");
            entity.Property(e => e.PEntNew)
                .HasComment("Cuando entra en una pantalla entra automaticamente en modo incluir")
                .HasColumnName("p_ent_new");
            entity.Property(e => e.PInvDet)
                .HasComment("Maneja inventario detallado")
                .HasColumnName("p_inv_det");
            entity.Property(e => e.PInvPer)
                .HasComment("Maneja inventario permanente")
                .HasColumnName("p_inv_per");
            entity.Property(e => e.PSalRep)
                .HasComment("Parametros para la funcion bus_sal (buscar saldo) y optimizar reportes.")
                .HasColumnName("p_sal_rep");
            entity.Property(e => e.Param1)
                .HasComment("Parámetro lógico extendido(1) para uso de requerimientos adicionales.")
                .HasColumnName("param1");
            entity.Property(e => e.Param2)
                .HasComment("Parámetro lógico extendido(2) para uso de requerimientos adicionales.")
                .HasColumnName("param2");
            entity.Property(e => e.Param3)
                .HasComment("Parámetro lógico extendido (3) para uso de requerimientos adicionales.")
                .HasColumnName("param3");
            entity.Property(e => e.Param4)
                .HasComment("Parámetro lógico extendido(4) para uso de requerimientos adicionales.")
                .HasColumnName("param4");
            entity.Property(e => e.Param5)
                .HasComment("Parámetro lógico extendido(5) para uso de requerimientos adicionales.")
                .HasColumnName("param5");
            entity.Property(e => e.PorcNeto)
                .HasComment("Porcentaje neto")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("porc_neto");
            entity.Property(e => e.PorcRar23)
                .HasComment("Porcentaje de RAR23")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("porc_rar23");
            entity.Property(e => e.ServerAdmin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Nombre del servidor donde se encuentra el Administrativo")
                .HasColumnName("server_admin");
            entity.Property(e => e.ServerNomi)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Nombre del servidor donde se encuentra Nomina")
                .HasColumnName("server_nomi");
            entity.Property(e => e.Tabla1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Nombre del primer Atributo")
                .HasColumnName("tabla1");
            entity.Property(e => e.Tabla2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Nombre del segundo Atributo")
                .HasColumnName("tabla2");
            entity.Property(e => e.Tabla3)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Nombre del tercer Atributo")
                .HasColumnName("tabla3");
            entity.Property(e => e.TempChar1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Valor 1 en parametros especiales")
                .HasColumnName("temp_char1");
            entity.Property(e => e.TempChar2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Valor 2 en parametros especiales")
                .HasColumnName("temp_char2");
            entity.Property(e => e.TempChar3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parámetro alfanúmerico extendido(3) para uso de requerimientos adicionales.")
                .HasColumnName("temp_char3");
            entity.Property(e => e.TempChar4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parámetro alfanúmerico extendido(4) para uso de requerimientos adicionales.")
                .HasColumnName("temp_char4");
            entity.Property(e => e.TempChar5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parámetro alfanúmerico extendido(5) para uso de requerimientos adicionales.")
                .HasColumnName("temp_char5");
            entity.Property(e => e.TempChar6)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parámetro alfanúmerico extendido(6) para uso de requerimientos adicionales.")
                .HasColumnName("temp_char6");
            entity.Property(e => e.TempChar7)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parámetro alfanúmerico extendido(7) para uso de requerimientos adicionales.")
                .HasColumnName("temp_char7");
            entity.Property(e => e.TempChar8)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Parámetro alfanúmerico extendido(8) para uso de requerimientos adicionales.")
                .HasColumnName("temp_char8");
            entity.Property(e => e.TempFech)
                .HasComment("Parámetro DateTime extendido(1) para uso de requerimientos adicionales.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__par_emp__temp_fe__0307610B")
                .HasColumnType("smalldatetime")
                .HasColumnName("temp_fech");
            entity.Property(e => e.TempNum)
                .HasComment("Parámetro númerico extendido(8) para uso de requerimientos adicionales.")
                .HasColumnName("temp_num");
            entity.Property(e => e.Tempor1)
                .HasComment("Código para identificar clientes particulares")
                .HasColumnName("tempor1");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.CoCueExcNavigation).WithMany(p => p.ParEmpCoCueExcNavigation)
                .HasForeignKey(d => d.CoCueExc)
                .HasConstraintName("FK_par_emp_sccuenta_exclusion");

            entity.HasOne(d => d.CoCuePatNavigation).WithMany(p => p.ParEmpCoCuePatNavigation)
                .HasForeignKey(d => d.CoCuePat)
                .HasConstraintName("FK_par_emp_sccuenta_patrimonio");

            entity.HasOne(d => d.CuActivoNavigation).WithMany(p => p.ParEmpCuActivoNavigation)
                .HasForeignKey(d => d.CuActivo)
                .HasConstraintName("FK_par_emp_sccuenta_activo");

            entity.HasOne(d => d.CuAdicionalNavigation).WithMany(p => p.ParEmpCuAdicionalNavigation)
                .HasForeignKey(d => d.CuAdicional)
                .HasConstraintName("FK_par_emp_sccuenta_adicional");

            entity.HasOne(d => d.CuAjusteNavigation).WithMany(p => p.ParEmpCuAjusteNavigation)
                .HasForeignKey(d => d.CuAjuste)
                .HasConstraintName("FK_par_emp_sccuenta_ajuste");

            entity.HasOne(d => d.CuAjuste1Navigation).WithMany(p => p.ParEmpCuAjuste1Navigation)
                .HasForeignKey(d => d.CuAjuste1)
                .HasConstraintName("FK_par_emp_sccuenta_ajuste1");

            entity.HasOne(d => d.CuCapitalNavigation).WithMany(p => p.ParEmpCuCapitalNavigation)
                .HasForeignKey(d => d.CuCapital)
                .HasConstraintName("FK_par_emp_sccuenta_capital");

            entity.HasOne(d => d.CuPasivoNavigation).WithMany(p => p.ParEmpCuPasivoNavigation)
                .HasForeignKey(d => d.CuPasivo)
                .HasConstraintName("FK_par_emp_sccuenta_pasivo");

            entity.HasOne(d => d.CuPrimariaNavigation).WithMany(p => p.ParEmpCuPrimariaNavigation)
                .HasForeignKey(d => d.CuPrimaria)
                .HasConstraintName("FK_par_emp_sccuenta_primaria");

            entity.HasOne(d => d.CuSecundariaNavigation).WithMany(p => p.ParEmpCuSecundariaNavigation)
                .HasForeignKey(d => d.CuSecundaria)
                .HasConstraintName("FK_par_emp_sccuenta_secundaria");

            entity.HasOne(d => d.MonedaNavigation).WithMany(p => p.ParEmp)
                .HasForeignKey(d => d.Moneda)
                .HasConstraintName("FK_par_emp_scmoneda");
        });

        modelBuilder.Entity<Pistas>(entity =>
        {
            entity.HasKey(e => new { e.Tabla, e.Codigo, e.Fecha });

            entity.ToTable("pistas");

            entity.HasIndex(e => e.UsuarioId, "IX_pistas_usuarioId");

            entity.Property(e => e.Tabla)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tabla a la que pertenece el registro auditado")
                .HasDefaultValueSql("(space((1)))", "DF__pistas__tabla__30CEF712")
                .HasColumnName("tabla");
            entity.Property(e => e.Codigo)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasComment("Código del registro auditado(string compuesto)")
                .HasDefaultValueSql("(space((1)))", "DF__pistas__codigo__32B73F84")
                .HasColumnName("codigo");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha y Hora de la operación")
                .HasDefaultValueSql("(getdate())", "DF__pistas__fecha__2DF28A67")
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Aux01)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("aux01");
            entity.Property(e => e.Aux02)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("aux02");
            entity.Property(e => e.Campos)
                .HasComment("Campos de los campos modificados. Valor viejo -> Valor nuevo")
                .HasDefaultValueSql("(space((1)))", "DF__pistas__campos__3593AC2F")
                .HasColumnName("campos");
            entity.Property(e => e.Maquina)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Máquina del usuario")
                .HasDefaultValueSql("(space((1)))", "DF__pistas__maquina__349F87F6")
                .HasColumnName("maquina");
            entity.Property(e => e.TipoOp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de operacion: M- Modificar, I- Insertar, E- Eliminar")
                .HasDefaultValueSql("(space((1)))", "DF__pistas__tipo_op__33AB63BD")
                .HasColumnName("tipo_op");
            entity.Property(e => e.UsuarioId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del usuario")
                .HasDefaultValueSql("(space((1)))", "DF__pistas__usuario___2C0A41F5")
                .HasColumnName("usuario_id");
        });

        modelBuilder.Entity<ScAsociarNotaCuenta>(entity =>
        {
            entity.HasKey(e => new { e.CoNotarev, e.CoCue });

            entity.ToTable("scAsociarNotaCuenta");

            entity.Property(e => e.CoNotarev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_notarev");
            entity.Property(e => e.CoCue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_cue");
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
            entity.Property(e => e.DesCueNota)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("des_cue_nota");
            entity.Property(e => e.Escuenta).HasColumnName("escuenta");
            entity.Property(e => e.Esnota).HasColumnName("esnota");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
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

            entity.HasOne(d => d.CoCueNavigation).WithMany(p => p.ScAsociarNotaCuenta)
                .HasForeignKey(d => d.CoCue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scAsociarNotaCuenta_sccuenta");

            entity.HasOne(d => d.CoNotarevNavigation).WithMany(p => p.ScAsociarNotaCuenta)
                .HasForeignKey(d => d.CoNotarev)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scAsociarNotaCuenta_scnotarevelatoria");
        });

        modelBuilder.Entity<ScNotaRevelatoria>(entity =>
        {
            entity.HasKey(e => e.CoNotarev);

            entity.ToTable("scNotaRevelatoria");

            entity.Property(e => e.CoNotarev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_notarev");
            entity.Property(e => e.ArcAsociado).HasColumnName("arc_asociado");
            entity.Property(e => e.Archivo).HasColumnName("archivo");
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
            entity.Property(e => e.ClasifNota).HasColumnName("clasif_nota");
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
            entity.Property(e => e.DesNotarev)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("des_notarev");
            entity.Property(e => e.Encabezado)
                .IsUnicode(false)
                .HasColumnName("encabezado");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecDesde)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_desde");
            entity.Property(e => e.FecEmis)
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF_scNotaRevelatoria_fec_emis")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.FecHasta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_hasta");
            entity.Property(e => e.NroNota)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("nro_nota");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.TamArchivo).HasColumnName("tam_archivo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");
        });

        modelBuilder.Entity<Scactivo>(entity =>
        {
            entity.HasKey(e => e.CoActi).HasName("scactivo_co_acti");

            entity.ToTable("scactivo");

            entity.HasIndex(e => e.CoActi, "ico_acti");

            entity.HasIndex(e => e.CoCen, "ico_cen");

            entity.HasIndex(e => e.CoGru, "ico_gru");

            entity.HasIndex(e => e.CoMone, "ico_mone");

            entity.HasIndex(e => e.CoUbic, "ico_ubic");

            entity.HasIndex(e => e.CtaActivo, "icta_activo");

            entity.HasIndex(e => e.CtaDepact, "icta_depact");

            entity.HasIndex(e => e.CtaDepacu, "icta_depacu");

            entity.HasIndex(e => e.DesActi, "ides_acti");

            entity.Property(e => e.CoActi)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del activo. ")
                .HasColumnName("co_acti");
            entity.Property(e => e.Acumulado)
                .HasComment("Monto acumulado.Monto acumulado de la depreciación del activo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("acumulado");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo Adicional 1")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Caract)
                .HasComment("Característica del Activo / Pasivo. Valores:0  Depreciable 1  NoDepreciable 2  Amortizable 3  Realizable")
                .HasColumnName("caract");
            entity.Property(e => e.CoCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de centro de costo. Este campo se relaciona a la tabla SCCENTRO a través del campo CO_CEN de la tabla.")
                .HasDefaultValueSql("(space((1)))", "DF__scactivo__co_cen__0B9CA70C")
                .HasColumnName("co_cen");
            entity.Property(e => e.CoGru)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de activos.Este campo se relaciona a la tabla SCGRUPO  a través de el campo CO_GRU de la tabla.")
                .HasColumnName("co_gru");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda.Este campo se relaciona a la tabla SCMONEDA  a través de el campo CO_MONEDA de la tabla.")
                .HasColumnName("co_mone");
            entity.Property(e => e.CoUbic)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de ubicación del activo.Este campo se relaciona a la tabla SCUBICA  a través de el campo CO_UBIC de la tabla.")
                .HasColumnName("co_ubic");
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
            entity.Property(e => e.CtaActivo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta del activo. Este campo se relaciona a la tabla ")
                .HasColumnName("cta_activo");
            entity.Property(e => e.CtaDepact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de depreciación del activo. Este campo se relaciona a la tabla SCCUENTA a través del campo CO_CUE de la tabla.")
                .HasColumnName("cta_depact");
            entity.Property(e => e.CtaDepacu)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de depreciación acumulada. Este campo se relaciona a la tabla SCCUENTA a través del campo CO_CUE de la tabla.")
                .HasColumnName("cta_depacu");
            entity.Property(e => e.DeprInic)
                .HasComment("Depreciación inicial.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("depr_inic");
            entity.Property(e => e.DesActi)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasComment("Descripción del activo.")
                .HasColumnName("des_acti");
            entity.Property(e => e.Desin)
                .HasComment("Desincorporar. Identificador de que  el activo se encuentra  desincorporación o no. ")
                .HasColumnName("desin");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecAdq)
                .HasComment("Fecha de adquisición")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scactivo__fec_ad__0F6D37F0")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_adq");
            entity.Property(e => e.FecDepIni)
                .HasComment("Fecha de la depreciación inicial.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scactivo__fec_de__11558062")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_dep_ini");
            entity.Property(e => e.FecIni)
                .HasComment("Fecha de inicio de la depreciación.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scactivo__fec_in__10615C29")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ini");
            entity.Property(e => e.FecUlt)
                .HasComment("Fecha de la última depreciación.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scactivo__fec_ul__1249A49B")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ult");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de inclusión. Fecha de inclusión del activo dentro de la empresa.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scactivo__fecha__133DC8D4")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.MensFij)
                .HasComment("Monto de la última depreciación.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("mens_fij");
            entity.Property(e => e.Metodo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Método de depreciación. Método utilizado para el cálculo de la depreciación del activo: L(línea recta), C(progresivo creciente),D(progresivo decreciente).")
                .HasDefaultValueSql("(space((1)))", "DF__scactivo__metodo__18F6A22A")
                .HasColumnName("metodo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Serial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Serial")
                .HasColumnName("serial");
            entity.Property(e => e.Tasa)
                .HasComment("Tasa de cambio.")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValAdq)
                .HasComment("Valor de adquisición.Monto de adquisición del activo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("val_adq");
            entity.Property(e => e.ValSal)
                .HasComment("Valor de salvamento.Monto de salvamento del activo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("val_sal");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.VidaUtilA)
                .HasComment("Vida útil anual.Cantidad  de años de vida útil del activo.")
                .HasColumnName("vida_util_a");
            entity.Property(e => e.VidaUtilM)
                .HasComment("Vida útil mensual.Cantidad  de meses adicionales a los años de vida útil del activo.")
                .HasColumnName("vida_util_m");

            entity.HasOne(d => d.CoCenNavigation).WithMany(p => p.Scactivo)
                .HasForeignKey(d => d.CoCen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_sccentro");

            entity.HasOne(d => d.CoGruNavigation).WithMany(p => p.Scactivo)
                .HasForeignKey(d => d.CoGru)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_scgrupo");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.Scactivo)
                .HasForeignKey(d => d.CoMone)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_scmoneda");

            entity.HasOne(d => d.CoUbicNavigation).WithMany(p => p.Scactivo)
                .HasForeignKey(d => d.CoUbic)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_scubica");

            entity.HasOne(d => d.CtaActivoNavigation).WithMany(p => p.ScactivoCtaActivoNavigation)
                .HasForeignKey(d => d.CtaActivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_sccuenta");

            entity.HasOne(d => d.CtaDepactNavigation).WithMany(p => p.ScactivoCtaDepactNavigation)
                .HasForeignKey(d => d.CtaDepact)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_sccuenta1");

            entity.HasOne(d => d.CtaDepacuNavigation).WithMany(p => p.ScactivoCtaDepacuNavigation)
                .HasForeignKey(d => d.CtaDepacu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scactivo_sccuenta2");
        });

        modelBuilder.Entity<Scaux>(entity =>
        {
            entity.HasKey(e => e.CoAux).HasName("scaux_co_aux");

            entity.ToTable("scaux");

            entity.HasIndex(e => e.CoAux, "ico_aux");

            entity.HasIndex(e => e.DesAux, "ides_aux");

            entity.Property(e => e.CoAux)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del auxiliar.")
                .HasColumnName("co_aux");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesAux)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del auxiliar.")
                .HasColumnName("des_aux");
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
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo del auxiliar.Identifica si el auxiliar es de tipo: C(cliente), P(proveedor), O(otros) o T(trabajador).")
                .HasDefaultValueSql("(space((1)))", "DF__scaux__tipo__6ADAD1BF")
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
        });

        modelBuilder.Entity<Sccampadi>(entity =>
        {
            entity.HasKey(e => new { e.CoCampadi, e.CoGrupadi }).HasName("PK_campadi");

            entity.ToTable("sccampadi");

            entity.Property(e => e.CoCampadi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del campo adicional")
                .HasColumnName("co_campadi");
            entity.Property(e => e.CoGrupadi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo adicional")
                .HasColumnName("co_grupadi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de campo adicional: C- Caracter, D- Fecha, N- Numerico ,I- Entero")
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

            entity.HasOne(d => d.CoGrupadiNavigation).WithMany(p => p.Sccampadi)
                .HasForeignKey(d => d.CoGrupadi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_campadi_grupadi");
        });

        modelBuilder.Entity<Sccentro>(entity =>
        {
            entity.HasKey(e => e.CoCen).HasName("sccentro_co_cen");

            entity.ToTable("sccentro");

            entity.HasIndex(e => e.CoCen, "ico_cen");

            entity.HasIndex(e => e.DesCen, "ides_cen");

            entity.Property(e => e.CoCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de centro de costo.")
                .HasColumnName("co_cen");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesCen)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del centro de costo.")
                .HasColumnName("des_cen");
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

        modelBuilder.Entity<Scclasif>(entity =>
        {
            entity.HasKey(e => e.CoClasif).HasName("scclasif_co_clasif");

            entity.ToTable("scclasif");

            entity.Property(e => e.CoClasif)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la clasificación")
                .HasColumnName("co_clasif");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesClasif)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la clasificación")
                .HasColumnName("des_clasif");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fijo)
                .HasComment("Especifica registro del sistema que tiene capacidad edición limitada al usuario fiscal")
                .HasColumnName("fijo");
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

        modelBuilder.Entity<Sccompro>(entity =>
        {
            entity.HasKey(e => new { e.CompNum, e.FecEmis }).HasName("sccompro_comp_num");

            entity.ToTable("sccompro");

            entity.HasIndex(e => e.CompNum, "icomp_num");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.HasIndex(e => new { e.Anho, e.Mes, e.CompNum }, "sccompro_fecha_num").IsUnique();

            entity.Property(e => e.CompNum)
                .HasComment("Número del comprobante.")
                .HasColumnName("comp_num");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del comprobante.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.AjuFisIni)
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("aju_fis_ini");
            entity.Property(e => e.Anho)
                .HasComputedColumnSql("(datepart(year,[fec_emis]))", true)
                .HasComment("Campo calculado (No actualizable) que representa el anio de emision del comprobante.")
                .HasColumnName("anho");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.Descrip)
                .IsUnicode(false)
                .HasComment("Descripción del comprobante.")
                .HasColumnName("descrip");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.InteNum)
                .HasComment("Número de integración.Este campo se relaciona a la tabla SCINTEGR  a través de el campo INTE_NUM de la tabla.")
                .HasColumnName("inte_num");
            entity.Property(e => e.InteNum2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("inte_num2");
            entity.Property(e => e.Mes)
                .HasComputedColumnSql("(datepart(month,[fec_emis]))", true)
                .HasComment("Campo calculado (No actualizable) que representa el mes de emision del comprobante.")
                .HasColumnName("mes");
            entity.Property(e => e.Origen)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Origen. Identificador que señala  que proceso originó el comprobante: CON(contabilidad), CIE(cierre), DEP(depreciación) o AJU(ajuste).")
                .HasColumnName("origen");
            entity.Property(e => e.Procesado)
                .HasComment("Procesado. Identificador de que el registro esta procesado o no.")
                .HasColumnName("procesado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de comprobante.Tipo de comprobantes: 1 (diario), 2(ajuste fiscal), 3(ajuste por DPC10) o 4(otros ajustes).")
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
        });

        modelBuilder.Entity<Scconsecutivo>(entity =>
        {
            entity.HasKey(e => e.Campo);

            entity.ToTable("scconsecutivo");

            entity.HasIndex(e => e.Campo, "icampo");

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
                .HasComment("Valor del ultimo cosecutivo almacenado para un campo")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<Scctaint>(entity =>
        {
            entity.HasKey(e => e.Numero).HasName("scctaint_numero");

            entity.ToTable("scctaint");

            entity.HasIndex(e => e.DesCue, "ides_cue");

            entity.HasIndex(e => e.Numero, "inumero");

            entity.Property(e => e.Numero)
                .HasComment("Número de la cuenta de integración.")
                .HasColumnName("numero");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.Cuenta)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta contable. Este campo se relaciona a la tabla SCCUENTA a través de el campo CO_CUE de la tabla.")
                .HasColumnName("cuenta");
            entity.Property(e => e.DesCue)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la cuenta de integración.")
                .HasColumnName("des_cue");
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
            entity.Property(e => e.Version)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Version. Campo que indica la versión en la cual fue creada la cuenta de integración")
                .HasColumnName("version");

            entity.HasOne(d => d.CuentaNavigation).WithMany(p => p.Scctaint)
                .HasForeignKey(d => d.Cuenta)
                .HasConstraintName("FK_scctaint_sccuenta");
        });

        modelBuilder.Entity<Sccuenta>(entity =>
        {
            entity.HasKey(e => e.CoCue).HasName("sccuenta_co_cue");

            entity.ToTable("sccuenta");

            entity.HasIndex(e => e.CentroCo, "icentro_co");

            entity.HasIndex(e => e.CoCue, "ico_cue");

            entity.HasIndex(e => e.CoCuepadre, "ico_cuepadre");

            entity.HasIndex(e => e.CoTab, "ico_tab");

            entity.HasIndex(e => e.CoTab2, "ico_tab2");

            entity.HasIndex(e => e.CoTab3, "ico_tab3");

            entity.HasIndex(e => e.CueGasto, "icue_gasto");

            entity.HasIndex(e => e.DesCue, "ides_cue");

            entity.Property(e => e.CoCue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta contable")
                .HasColumnName("co_cue");
            entity.Property(e => e.AfectaPm)
                .HasComment("Campo lógico utilizado para indicar si la cuenta afecta la posesión monetaria.")
                .HasDefaultValue(true, "DF_sccuenta_afecta_pm")
                .HasColumnName("afecta_pm");
            entity.Property(e => e.AjDpc)
                .HasComment("Ajuste DPC10.Identificador de que la cuenta contable se le aplicará el ajuste DPC10.")
                .HasColumnName("aj_dpc");
            entity.Property(e => e.AjIslr)
                .HasComment("Ajuste fiscal .Identificador de que a la cuenta contable se le aplicará el ajuste fiscal.")
                .HasColumnName("aj_islr");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CentroCo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del centro de costo.Este campo se relaciona a la tabla SCCENTRO  a través de el campo CO_CEN de la tabla.")
                .HasColumnName("centro_co");
            entity.Property(e => e.CoCuepadre)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Cuenta Padre")
                .HasColumnName("co_cuepadre");
            entity.Property(e => e.CoGas)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de gasto.Este campo se relaciona a la tabla SCGASTOS  a través de el campo CO_GAS de la tabla.")
                .HasColumnName("co_gas");
            entity.Property(e => e.CoTab)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de atributo.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_TAB de la tabla.")
                .HasColumnName("co_tab");
            entity.Property(e => e.CoTab2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de atributo 2.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_TAB de la tabla.")
                .HasColumnName("co_tab2");
            entity.Property(e => e.CoTab3)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de atributo 3.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_TAB de la tabla.")
                .HasColumnName("co_tab3");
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
            entity.Property(e => e.CueGasto)
                .HasComment("Cuenta de gasto.Identificador de que las cuentas contables  manejan cuentas de gasto .")
                .HasColumnName("cue_gasto");
            entity.Property(e => e.DesCue)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la cuenta contable.")
                .HasColumnName("des_cue");
            entity.Property(e => e.Detalle)
                .HasComment("Detalle.Identificador de que la cuenta es de movimiento o no.")
                .HasColumnName("detalle");
            entity.Property(e => e.ExcPat)
                .HasComment("Exclusiones fiscales historicas al patrimonio")
                .HasColumnName("exc_pat");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecInac)
                .HasComment("Fecha en la que se colocá inactiva una cuenta contable.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_inac");
            entity.Property(e => e.FlujoEfe)
                .HasComment("Campo lögico utilizado para indicar si la cuenta maneja flujo de efectivo.")
                .HasColumnName("flujo_efe");
            entity.Property(e => e.Inactivo)
                .HasComment("Inactivo.Identificador de que la cuenta está inactiva.")
                .HasColumnName("inactivo");
            entity.Property(e => e.IpcDpc)
                .HasComment("Tipo de IPC empleado en el ajuste por DPC-10")
                .HasColumnName("ipc_dpc");
            entity.Property(e => e.IpcIslr)
                .HasComment("Tipo de IPC empleado en el ajuste fiscal")
                .HasColumnName("ipc_islr");
            entity.Property(e => e.ManAdi)
                .HasComment("Maneja atributos 1.Identificador de que se manejan atributo 1.")
                .HasColumnName("man_adi");
            entity.Property(e => e.ManAdi2)
                .HasComment("Maneja atributos 2.Identificador de que se manejan atributo 2.")
                .HasColumnName("man_adi2");
            entity.Property(e => e.ManAdi3)
                .HasComment("Maneja atributos 3.Identificador de que se manejan atributo 3.")
                .HasColumnName("man_adi3");
            entity.Property(e => e.ManAux)
                .HasComment("Maneja auxiliar. Identificador de que la cuenta contable maneja auxiliares.")
                .HasColumnName("man_aux");
            entity.Property(e => e.ManDoc)
                .HasComment("Maneja documento.Identificador de que las cuentas manejan documentos. .")
                .HasColumnName("man_doc");
            entity.Property(e => e.ManFecdoc)
                .HasComment("Maneja fecha de documento.Identificador de que las cuentas manejan fecha de documento.")
                .HasColumnName("man_fecdoc");
            entity.Property(e => e.MeDpc)
                .HasComment("Método para el cálculo del ajuste DPC10.Tipo de método utilizado para el cálculo del ajuste  DPC10:  1(normal), 2(simple) o 3(otro).")
                .HasColumnName("me_dpc");
            entity.Property(e => e.MeIslr)
                .HasComment("Método del ajuste fiscal.Identificador de el tipo de método que se utilizará para el cálculo de el ajuste: 1(normal), 2(simple) o 3(otro).")
                .HasColumnName("me_islr");
            entity.Property(e => e.MesesRotacion)
                .HasComment("Número de meses por rotación de inventario utilizados para el ajuste por inflación")
                .HasColumnName("meses_rotacion");
            entity.Property(e => e.MonedaAdi)
                .HasComment("Moneda adicional.Identificador de que la cuenta contable utilizará moneda adicional.")
                .HasColumnName("moneda_adi");
            entity.Property(e => e.Opciones)
                .HasComment("Tipo de cuenta.Tipo de cuenta : 0(Monetario) ,1 (No monetaria).")
                .HasColumnName("opciones");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Saldan)
                .HasComment("Saldo anterior.Monto anterior inicial de la cuenta contable .(no se encuentra actualmente en uso).")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldan");
            entity.Property(e => e.SaldoIni)
                .HasComment("Saldo inicial.Monto inicial de la cuenta .")
                .HasDefaultValue(0m, "DF__sccuenta__saldo___25077354")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldo_ini");
            entity.Property(e => e.TipoInv)
                .HasComment("Tipo de inventario")
                .HasColumnName("tipo_inv");
            entity.Property(e => e.TipoPat)
                .HasComment("Tipo de patrimonio: 1.Capital social y otras cuentas similares 2.Utilidades no distribuidas 3.Otras cuentas de patrimonio")
                .HasColumnName("tipo_pat");
            entity.Property(e => e.Tipoaux)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de auxiliar.Tipos de auxiliar: C(cliente),P(proveedor),O(otro),T(trabajador).")
                .HasColumnName("tipoaux");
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

            entity.HasOne(d => d.CentroCoNavigation).WithMany(p => p.Sccuenta)
                .HasForeignKey(d => d.CentroCo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sccuenta_sccentro");

            entity.HasOne(d => d.CoCuepadreNavigation).WithMany(p => p.InverseCoCuepadreNavigation)
                .HasForeignKey(d => d.CoCuepadre)
                .HasConstraintName("FK_sccuenta_sccuenta");

            entity.HasOne(d => d.CoGasNavigation).WithMany(p => p.Sccuenta)
                .HasForeignKey(d => d.CoGas)
                .HasConstraintName("FK_sccuenta_scgastos");

            entity.HasOne(d => d.CoTabNavigation).WithMany(p => p.SccuentaCoTabNavigation)
                .HasForeignKey(d => d.CoTab)
                .HasConstraintName("FK_sccuenta_sctiptab");

            entity.HasOne(d => d.CoTab2Navigation).WithMany(p => p.SccuentaCoTab2Navigation)
                .HasForeignKey(d => d.CoTab2)
                .HasConstraintName("FK_sccuenta_sctiptab1");

            entity.HasOne(d => d.CoTab3Navigation).WithMany(p => p.SccuentaCoTab3Navigation)
                .HasForeignKey(d => d.CoTab3)
                .HasConstraintName("FK_sccuenta_sctiptab2");
        });

        modelBuilder.Entity<Scdeprec>(entity =>
        {
            entity.HasKey(e => e.DeprNum).HasName("scdeprec_depr_num");

            entity.ToTable("scdeprec");

            entity.HasIndex(e => e.DeprNum, "idepr_num");

            entity.HasIndex(e => e.DesDepr, "ides_depr");

            entity.Property(e => e.DeprNum)
                .HasComment("Número de depreciación.")
                .HasColumnName("depr_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Caract)
                .HasComment("0: Depreciable, 1: No Depreciable, 2: Amortizable, 3: Realizable")
                .HasColumnName("caract");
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
            entity.Property(e => e.DesDepr)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la depreciación.")
                .HasColumnName("des_depr");
            entity.Property(e => e.DesIncor)
                .HasComment("Desincorporar. Identificador de que el activo se encuentra desincorporado o no.")
                .HasColumnName("des_incor");
            entity.Property(e => e.DesdeAct)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del activo en donde comienza la depreciación.Este campo se relaciona a la tabla SCACTIVO  a través del campo CO_ACTI de la tabla. ")
                .HasColumnName("desde_act");
            entity.Property(e => e.DesdeCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del centro de costo en donde comienza la depreciación.Este campo se relaciona a la tabla SCCENTRO  a través del campo CO_CEN de la tabla.")
                .HasColumnName("desde_cen");
            entity.Property(e => e.DesdeGru)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de activos donde comienza la depreciación.Este campo se relaciona a la tabla SCGRUPO  a través del campo CO_GRU de la tabla.")
                .HasColumnName("desde_gru");
            entity.Property(e => e.DesdeUbi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la ubicación del activo en donde se comienza la depreciación.Este campo se relaciona a la tabla SCUBICA  a través del campo CO_UBIC de la tabla.")
                .HasColumnName("desde_ubi");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Feccom)
                .HasComment("Fecha del comprobante.Fecha de la generación del comprobante por la depreciación.")
                .HasColumnType("smalldatetime")
                .HasColumnName("feccom");
            entity.Property(e => e.FeccomProcesado)
                .HasComputedColumnSql("(case when [procesado]=(1) then [feccom]  end)", true)
                .HasComment("Fecha de generación del comprobante cuando se encuentra procesado.")
                .HasColumnType("smalldatetime")
                .HasColumnName("feccomProcesado");
            entity.Property(e => e.Fecha)
                .HasComment("Fecha de la depresiación.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scdeprec__fecha__475C8B58")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaCal)
                .HasComment("Fecha del cálculo de la depreciación.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scdeprec__fecha___50E5F592")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_cal");
            entity.Property(e => e.HastaAct)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del activo en donde termina la depreciación.Este campo se relaciona a la tabla SCACTIVO  a través del campo CO_ACTI de la tabla. ")
                .HasColumnName("hasta_act");
            entity.Property(e => e.HastaCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del centro de costo en donde termina la depreciación.Este campo se relaciona a la tabla SCCENTRO  a través del campo CO_CEN de la tabla.")
                .HasColumnName("hasta_cen");
            entity.Property(e => e.HastaGru)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de activos donde termina la depreciación.Este campo se relaciona a la tabla SCGRUPO  a través del campo CO_GRU de la tabla.")
                .HasColumnName("hasta_gru");
            entity.Property(e => e.HastaUbi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la ubicación del activo en donde se termina la depreciación.Este campo se relaciona a la tabla SCUBICA  a través del campo CO_UBIC de la tabla.")
                .HasColumnName("hasta_ubi");
            entity.Property(e => e.Numcom)
                .HasComment("Número de comprobante.Número de comprobante generado por la depreciación.")
                .HasColumnName("numcom");
            entity.Property(e => e.NumcomProcesado)
                .HasComputedColumnSql("(case when [procesado]=(1) then [numcom]  end)", true)
                .HasComment("Número de comprobante generado cuando se encuentra procesado.")
                .HasColumnName("numcomProcesado");
            entity.Property(e => e.ProcComp)
                .HasComment("Comprobante procesado. Identificador de que el comprobante se encuentra procesado o no.")
                .HasColumnName("proc_comp");
            entity.Property(e => e.Procesado)
                .HasComment("0: no procesada, 1: procesada.")
                .HasColumnName("procesado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de depreciación.Método de depreciación utilizada para los cálculos.L(línea recta), D(progresiva decreciente),C(progresiva creciente).")
                .HasColumnName("tipo");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tranferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");

            entity.HasOne(d => d.DesdeActNavigation).WithMany(p => p.ScdeprecDesdeActNavigation)
                .HasForeignKey(d => d.DesdeAct)
                .HasConstraintName("FK_scdeprec_scactivo");

            entity.HasOne(d => d.DesdeCenNavigation).WithMany(p => p.ScdeprecDesdeCenNavigation)
                .HasForeignKey(d => d.DesdeCen)
                .HasConstraintName("FK_scdeprec_sccentro");

            entity.HasOne(d => d.DesdeGruNavigation).WithMany(p => p.ScdeprecDesdeGruNavigation)
                .HasForeignKey(d => d.DesdeGru)
                .HasConstraintName("FK_scdeprec_scgrupo");

            entity.HasOne(d => d.DesdeUbiNavigation).WithMany(p => p.ScdeprecDesdeUbiNavigation)
                .HasForeignKey(d => d.DesdeUbi)
                .HasConstraintName("FK_scdeprec_scubica");

            entity.HasOne(d => d.HastaActNavigation).WithMany(p => p.ScdeprecHastaActNavigation)
                .HasForeignKey(d => d.HastaAct)
                .HasConstraintName("FK_scdeprec_scactivo1");

            entity.HasOne(d => d.HastaCenNavigation).WithMany(p => p.ScdeprecHastaCenNavigation)
                .HasForeignKey(d => d.HastaCen)
                .HasConstraintName("FK_scdeprec_sccentro1");

            entity.HasOne(d => d.HastaGruNavigation).WithMany(p => p.ScdeprecHastaGruNavigation)
                .HasForeignKey(d => d.HastaGru)
                .HasConstraintName("FK_scdeprec_scgrupo1");

            entity.HasOne(d => d.HastaUbiNavigation).WithMany(p => p.ScdeprecHastaUbiNavigation)
                .HasForeignKey(d => d.HastaUbi)
                .HasConstraintName("FK_scdeprec_scubica1");

            entity.HasOne(d => d.Sccompro).WithMany(p => p.Scdeprec)
                .HasForeignKey(d => new { d.NumcomProcesado, d.FeccomProcesado })
                .HasConstraintName("FK_scdeprec_sccompro_procesado");
        });

        modelBuilder.Entity<Scgastos>(entity =>
        {
            entity.HasKey(e => e.CoGas).HasName("scgastos_co_gas");

            entity.ToTable("scgastos");

            entity.HasIndex(e => e.CoGas, "ico_gas");

            entity.HasIndex(e => e.DesGas, "ides_gas");

            entity.Property(e => e.CoGas)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de gasto.")
                .HasColumnName("co_gas");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesGas)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción  de la cuenta de gasto.")
                .HasColumnName("des_gas");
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

        modelBuilder.Entity<Scgrupadi>(entity =>
        {
            entity.HasKey(e => e.CoGrupadi).HasName("PK_grupadi");

            entity.ToTable("scgrupadi");

            entity.Property(e => e.CoGrupadi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de grupo adicional")
                .HasColumnName("co_grupadi");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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

        modelBuilder.Entity<Scgrupo>(entity =>
        {
            entity.HasKey(e => e.CoGru).HasName("scgrupo_co_gru");

            entity.ToTable("scgrupo");

            entity.HasIndex(e => e.CoGru, "ico_gru");

            entity.HasIndex(e => e.DesGru, "ides_gru");

            entity.Property(e => e.CoGru)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del grupo de activos.")
                .HasColumnName("co_gru");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesGru)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del grupo de activos.")
                .HasColumnName("des_gru");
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

        modelBuilder.Entity<Scinprco>(entity =>
        {
            entity.HasKey(e => e.Year).HasName("scinprco_year");

            entity.ToTable("scinprco");

            entity.HasIndex(e => e.Year, "iyear");

            entity.Property(e => e.Year)
                .HasComment("Año del índice de precios al consumidor.")
                .HasColumnName("year");
            entity.Property(e => e.AbrMont)
                .HasComment("Monto de inflación de Abril.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("abr_mont");
            entity.Property(e => e.AgoMont)
                .HasComment("Monto del IPC de Agosto.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("ago_mont");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DicMont)
                .HasComment("Monto del IPC de Diciembre.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("dic_mont");
            entity.Property(e => e.EneMont)
                .HasComment("Monto del IPC de enero.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("ene_mont");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FebMont)
                .HasComment("Monto de inflación de Febrero.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("feb_mont");
            entity.Property(e => e.JulMont)
                .HasComment("Monto del IPC de Julio.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("jul_mont");
            entity.Property(e => e.JunMont)
                .HasComment("Monto de inflación de Junio.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("jun_mont");
            entity.Property(e => e.MarMont)
                .HasComment("Monto del IPC de Marzo.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("mar_mont");
            entity.Property(e => e.MayMont)
                .HasComment("Monto del IPC de Mayo.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("may_mont");
            entity.Property(e => e.NovMont)
                .HasComment("Monto del IPC de Noviembre.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("nov_mont");
            entity.Property(e => e.OctMont)
                .HasComment("Monto del IPC de Octubre.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("oct_mont");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.SepMont)
                .HasComment("Monto del IPC de Septiembre.")
                .HasColumnType("decimal(29, 8)")
                .HasColumnName("sep_mont");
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

        modelBuilder.Entity<ScintTi>(entity =>
        {
            entity.HasKey(e => e.CoIntTi);

            entity.ToTable("scint_ti");

            entity.HasIndex(e => e.CoIntTi, "ico_int_ti");

            entity.HasIndex(e => e.DesIntTi, "ides_int_ti");

            entity.HasIndex(e => e.Tipo, "itipo_ti");

            entity.Property(e => e.CoIntTi)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la regla de integración.")
                .HasColumnName("co_int_ti");
            entity.Property(e => e.Aplica)
                .IsUnicode(false)
                .HasComment("Aplicar cuando. Expresión que refleja en que momento se debe aplicar la regla.")
                .HasColumnName("aplica");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.Cuenta)
                .IsUnicode(false)
                .HasComment("Código de la cuenta contable. Expresión en donde se selecciona el codigo de la cuenta asociada ala regla de integración.")
                .HasColumnName("cuenta");
            entity.Property(e => e.Debehabe)
                .HasComment("Destino. Identificador de que el monto se coloque por el debe o haber de la cuenta.0(Debe), 1(Haber).")
                .HasColumnName("debehabe");
            entity.Property(e => e.DesIntTi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la regla de integración.")
                .HasColumnName("des_int_ti");
            entity.Property(e => e.Descrip)
                .IsUnicode(false)
                .HasComment("Descripción del asiento.Expresión en donde se coloca la descripción del asiento.")
                .HasColumnName("descrip");
            entity.Property(e => e.Distri)
                .IsUnicode(false)
                .HasComment("Distribución por centro de costo.Expresión que determina la distribución por el centro de costo asociado a la regla de integración.")
                .HasColumnName("distri");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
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
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Version)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Version. Campo que indica la versión en la cual fue creada la regla de integración")
                .HasColumnName("version");
        });

        modelBuilder.Entity<Scintegr>(entity =>
        {
            entity.HasKey(e => e.InteNum).HasName("scintegr_inte_num");

            entity.ToTable("scintegr");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.HasIndex(e => e.InteNum, "iinte_num");

            entity.Property(e => e.InteNum)
                .ValueGeneratedNever()
                .HasComment("Número de integración.")
                .HasColumnName("inte_num");
            entity.Property(e => e.ActUltf)
                .HasComment("Actualizar última fecha de integración.Identificador de que se actualizará la fecha de la última integración .")
                .HasColumnName("act_ultf");
            entity.Property(e => e.AdelCli)
                .HasComment("Adelantos del cliente.No se encuentran actualmente en uso , se procesan como cobros.")
                .HasColumnName("adel_cli");
            entity.Property(e => e.AdelPro)
                .HasComment("Adelantos del proveedor.No se encuentra actualmente en uso ,se procesan como cobros.")
                .HasColumnName("adel_pro");
            entity.Property(e => e.Agrupam)
                .HasComment("Agrupamiento.Identificador de que la contabilización se agrupará por: 1(ninguno),2(inventario),3(trabajador), 4(inventario y trabajador) o 5(global).")
                .HasDefaultValue(1, "DF__scintegr__agrupa__386F4D83")
                .HasColumnName("agrupam");
            entity.Property(e => e.Ajucl)
                .HasComment("Doc. de ajustes clientes Identificador de que se proserán los documentos de Doc. de ajustes clientes")
                .HasColumnName("ajucl");
            entity.Property(e => e.Ajupr)
                .HasComment("Doc. de ajustes proveedores Identificador de que se proserán los documentos de Doc. de ajustes prov.")
                .HasColumnName("ajupr");
            entity.Property(e => e.Ajustes)
                .HasComment("Ajustes. Identificador de que se procesarán los documentos de ajuste.")
                .HasColumnName("ajustes");
            entity.Property(e => e.Ajustexdif)
                .HasComment("Generar renglón de ajuste por diferencia. Valores: Si/No ")
                .HasColumnName("ajustexdif");
            entity.Property(e => e.AuxiliarNom)
                .HasComment("Contabilizar Nomina con auxiliar “O” (Beneficiario). Valores: Si/No")
                .HasColumnName("auxiliar_nom");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.ChdevCli)
                .HasComment("Cheques devueltos del cliente. Identificador de que se procesarán los documentos de los cheques devueltos del cliente .")
                .HasColumnName("chdev_cli");
            entity.Property(e => e.ChdevPro)
                .HasComment("Cheques devueltos de proveedores. Identificador de que se procesarán los documentos de los cheques devueltos de proveedores.")
                .HasColumnName("chdev_pro");
            entity.Property(e => e.CoContDesde)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Valor del contrato. Por defecto “Todos” y guarda null en el campo.")
                .HasColumnName("co_cont_desde");
            entity.Property(e => e.CoContHasta)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_cont_hasta");
            entity.Property(e => e.CoSucuDesde)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("valor de la sucursal. Por defecto “Todos” y guarda null en el campo")
                .HasColumnName("co_sucu_desde");
            entity.Property(e => e.CoSucuHasta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_sucu_hasta");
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
            entity.Property(e => e.Cobros)
                .HasComment("Cobros.Identificador de que se procesarán los documentos de cobros .")
                .HasColumnName("cobros");
            entity.Property(e => e.ComGen)
                .HasComment("Compuestos Generados. Identificador de que procesarán los documentos de  compuestos generados.")
                .HasColumnName("com_gen");
            entity.Property(e => e.Compras)
                .HasComment("Compras. Identificador de que se procesarán los documentos de compras .")
                .HasColumnName("compras");
            entity.Property(e => e.Compxfec)
                .HasComment("Comprobante por fecha. Identificador de que el comprobante de integración se generará  por fecha.")
                .HasColumnName("compxfec");
            entity.Property(e => e.Compxtip)
                .HasComment("Comprobante por tipo. Identificador de que el comprobante de integración se generará por tipo de documento.")
                .HasColumnName("compxtip");
            entity.Property(e => e.Criterio)
                .HasComment("Criterio de Costeo. Identificador de que el criterio que se va ha utilizar en la contabilización es por: 1(costo promedio) o  2(último costo).")
                .HasDefaultValue(1, "DF__scintegr__criter__377B294A")
                .HasColumnName("criterio");
            entity.Property(e => e.DesInte)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la integración.")
                .HasColumnName("des_inte");
            entity.Property(e => e.Desde)
                .HasComment("Fecha  de inicio de la integración.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scintegr__desde__2DF1BF10")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde");
            entity.Property(e => e.DevCli)
                .HasComment("Devolución de clientes.Identificador de que se procesarán los documentos de las devoluciones de clientes.")
                .HasColumnName("dev_cli");
            entity.Property(e => e.DevPro)
                .HasComment("Devoluciones de proveedores.Identificador de que se procesarán los documentos de las devoluciones de proveedores. .")
                .HasColumnName("dev_pro");
            entity.Property(e => e.Docnoint)
                .HasComment("Documentos no integrados. Identificador de que se realizará la integración en aquellos documentos no  integrados con anterioridad.")
                .HasColumnName("docnoint");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión de la integración.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scintegr__fec_em__2CFD9AD7")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.Feccom)
                .HasComment("Fecha del comprobante.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scintegr__feccom__2FDA0782")
                .HasColumnType("smalldatetime")
                .HasColumnName("feccom");
            entity.Property(e => e.GirCli)
                .HasComment("Giros del cliente. Identificador de que se procesarán los documentos de los giros del  clientes.")
                .HasColumnName("gir_cli");
            entity.Property(e => e.GirPro)
                .HasComment("Giros de proveedores.Identificador de que se procesarán los documentos de los giros de los proveedores.")
                .HasColumnName("gir_pro");
            entity.Property(e => e.Hasta)
                .HasComment("Fecha final de la integración.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scintegr__hasta__2EE5E349")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta");
            entity.Property(e => e.IslrCli)
                .HasComment("ISLR del cliente.No se encuentra actualmente en uso, se encuentra unido a la N_DB(nota de debito).")
                .HasColumnName("islr_cli");
            entity.Property(e => e.IslrPro)
                .HasComment("ISLR del proveedor.No se encuentra actualmente en uso, se encuentra unido a N_DB(nota de debito).")
                .HasColumnName("islr_pro");
            entity.Property(e => e.Marcar)
                .HasComment("Marcar. Identificador que los documentos se marcarán como contabilizados.")
                .HasColumnName("marcar");
            entity.Property(e => e.MovBanco)
                .HasComment("Movimientos de banco.Identificador de que se procesarán los documentos de los movimientos de banco .")
                .HasColumnName("mov_banco");
            entity.Property(e => e.MovCaja)
                .HasComment("Movimientos de caja. Identificador de que se procesarán los documentos de los movimientos de caja .")
                .HasColumnName("mov_caja");
            entity.Property(e => e.NcrCli)
                .HasComment("Notas de crédito del cliente. Identificador de que se procesarán los documentos de las notas de crédito del cliente .")
                .HasColumnName("ncr_cli");
            entity.Property(e => e.NcrPro)
                .HasComment("Nota de credito de proveedores.Identificador de que se procesarán los documentos de  las notas de creditos de proveedores .")
                .HasColumnName("ncr_pro");
            entity.Property(e => e.NdbCli)
                .HasComment("Notas de debito del cliente. Identificador de que se procesarán los documentos de las notas de debito del cliente .")
                .HasColumnName("ndb_cli");
            entity.Property(e => e.NdbPro)
                .HasComment("Nota de debito de proveedores. Identificador de que se procesarán los documentos de las notas de debito de proveedores. ")
                .HasColumnName("ndb_pro");
            entity.Property(e => e.Nomina)
                .HasComment("Nomina.Identificador de que se procesarán los  documentos generados por la nomina.")
                .HasColumnName("nomina");
            entity.Property(e => e.NotEnt)
                .HasComment("Notas de entrega.Identificador de que se procesarán los documentos de las notas de entrega.")
                .HasColumnName("not_ent");
            entity.Property(e => e.NotRec)
                .HasComment("Notas de recepción.Identificador de que se procesarán los documentos de notas de recepción .")
                .HasColumnName("not_rec");
            entity.Property(e => e.Numcom)
                .HasComment("Número de comprobante.Número de comprobante generado por la integración con administrativo.")
                .HasDefaultValue(0, "DF__scintegr__numcom__30CE2BBB")
                .HasColumnName("numcom");
            entity.Property(e => e.OrdPago)
                .HasComment("Orden de pago. Identificador de que se procesarán los comprobantes de las ordenes de pago .")
                .HasColumnName("ord_pago");
            entity.Property(e => e.Orden)
                .HasComment("Ordenar por Tipo - Doc Ref. - Fecha /  Fecha – Tipo – Doc Ref. Valores: 0 Tipo - Doc Ref. - Fecha 1 Fecha – Tipo – Doc")
                .HasColumnName("orden");
            entity.Property(e => e.Ordenes)
                .HasComment("Ordenes de compra Identificador de que se proserán los documentos de Ordenes de compra")
                .HasColumnName("ordenes");
            entity.Property(e => e.Pagos)
                .HasComment("Pagos. Identificador de que se procesarán los documentos de pagos .")
                .HasColumnName("pagos");
            entity.Property(e => e.Pedidos)
                .HasComment("Pedidos Identificador de que se proserán los documentos de pedidos")
                .HasColumnName("pedidos");
            entity.Property(e => e.Placom)
                .HasComment("Plantillas de Compras Identificador de que se proserán los documentos de plantillas de compras")
                .HasColumnName("placom");
            entity.Property(e => e.Plavent)
                .HasComment("Plantillas de Venta Identificador de que se proserán los documentos de plantillas de ventas")
                .HasColumnName("plavent");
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
            entity.Property(e => e.Todos)
                .HasComment("Todos.Identificador de que se procesarán todos los tipos de documentos.")
                .HasColumnName("todos");
            entity.Property(e => e.TrasAlm)
                .HasComment("Traslados entre almacenes Identificador de que se proserán los documentos de traslados entre almacen")
                .HasColumnName("tras_alm");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.ValCuad)
                .HasComment("Validar cuadrado. Identificador de que se validará si el comprobante se encuentra cuadrado o no.")
                .HasColumnName("val_cuad");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.Ventas)
                .HasComment("Ventas.Identificador de que se procesarán los documentos de ventas.")
                .HasColumnName("ventas");
        });

        modelBuilder.Entity<Scmapeo>(entity =>
        {
            entity.HasKey(e => new { e.CoMapeo, e.CoClasif }).HasName("PK_scmapeo_1");

            entity.ToTable("scmapeo");

            entity.HasIndex(e => e.CoMapeo, "ico_mapa");

            entity.HasIndex(e => e.DepCoMapeo, "idep_co_mapa");

            entity.Property(e => e.CoMapeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de Mapeo")
                .HasColumnName("co_mapeo");
            entity.Property(e => e.CoClasif)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la clasificación a la cual pertenece el mapeo \r\n<FK scclasif.co_clasif>")
                .HasColumnName("co_clasif");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoCueMapeo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Código en el nuevo plan de cuenta")
                .HasColumnName("co_cue_mapeo");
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
            entity.Property(e => e.DepCoClasif)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de clasificación padre del registro")
                .HasColumnName("dep_co_clasif");
            entity.Property(e => e.DepCoMapeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del mapeo padre del registro (Dependencia)")
                .HasColumnName("dep_co_mapeo");
            entity.Property(e => e.DesMapeo)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasComment("Descripción en el nuevo plan de cuenta")
                .HasColumnName("des_mapeo");
            entity.Property(e => e.Detalle)
                .HasComment("La cuenta de mapeo representa una cuenta de detalle")
                .HasColumnName("detalle");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Fijo)
                .HasComment("Especifica registro del sistema que tiene capacidad edición limitada al usuario fiscal")
                .HasColumnName("fijo");
            entity.Property(e => e.Identificador)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasComment("Identificar mnemonico del mapeo")
                .HasColumnName("identificador");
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

            entity.HasOne(d => d.CoClasifNavigation).WithMany(p => p.Scmapeo)
                .HasForeignKey(d => d.CoClasif)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scmapeo_scclasif");

            entity.HasOne(d => d.ScmapeoNavigation).WithMany(p => p.InverseScmapeoNavigation)
                .HasForeignKey(d => new { d.DepCoMapeo, d.DepCoClasif })
                .HasConstraintName("FK_scmapeo_scmapeo");
        });

        modelBuilder.Entity<Scmodelo>(entity =>
        {
            entity.HasKey(e => e.CompNum).HasName("PK_scmodelo_1");

            entity.ToTable("scmodelo");

            entity.HasIndex(e => e.CompNum, "icomp_num");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.HasIndex(e => e.CompNum, "scmodelo_modenum").IsUnique();

            entity.Property(e => e.CompNum)
                .ValueGeneratedNever()
                .HasComment("Número del comprobante.")
                .HasColumnName("comp_num");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.Descrip)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del comprobante modelo.")
                .HasColumnName("descrip");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del comprobante modelo.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scmodelo__fec_em__39CD8610")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.Origen)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Origen. Identificador de que proceso originó el comprobante.Origen: CON(contabilidad), CIE(cierre), DEP(depreciación) o AJU(ajuste).")
                .HasColumnName("origen");
            entity.Property(e => e.Procesado)
                .HasComment("Procesado. Identificador de que el registro esta procesado.(no se encuentra actualmente en uso).")
                .HasColumnName("procesado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de comprobante.(no se encuentra actualmente en uso).")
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
        });

        modelBuilder.Entity<Scmoneda>(entity =>
        {
            entity.HasKey(e => e.CoMone).HasName("scmoneda_co_mone");

            entity.ToTable("scmoneda");

            entity.HasIndex(e => e.CoMone, "ico_mone");

            entity.HasIndex(e => e.MoneDes, "imone_des");

            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda.")
                .HasColumnName("co_mone");
            entity.Property(e => e.Cambio)
                .HasComment("Tasa  de cambio.")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("cambio");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.MoneDes)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la moneda.")
                .HasColumnName("mone_des");
            entity.Property(e => e.Relacion).HasColumnName("relacion");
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

        modelBuilder.Entity<ScpfisDpj26>(entity =>
        {
            entity.HasKey(e => e.CoPlan).HasName("PK_scpfisEPJ26");

            entity.ToTable("scpfisDPJ26");

            entity.Property(e => e.CoPlan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la planilla")
                .HasColumnName("co_plan");
            entity.Property(e => e.ActEco)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("act_eco");
            entity.Property(e => e.AntiEnajeInmuIap)
                .HasComment("(230) Anticipo por enajenación de Inmuebles (Impuesto acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("anti_enaje_inmu_iap");
            entity.Property(e => e.AntiEnajeInmuIpp)
                .HasComment("Anticipo por enajenación de Inmuebles (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("anti_enaje_inmu_ipp");
            entity.Property(e => e.AntiImpDeclEstiIap)
                .HasComment("(231) Anticipo de Impuestos Declaración Estimada.(Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("anti_imp_decl_esti_iap");
            entity.Property(e => e.AntiImpDeclEstiIpp)
                .HasComment("Anticipo de Impuestos Declaración Estimada. (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("anti_imp_decl_esti_ipp");
            entity.Property(e => e.ArrendSubarrend)
                .HasComment("(708) Arrendamientos y subarrendamientos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("arrend_subarrend");
            entity.Property(e => e.BaseFijaVzla).HasColumnName("base_fija_vzla");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo8");
            entity.Property(e => e.Cancelada).HasColumnName("cancelada");
            entity.Property(e => e.CiCont)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("Cédula de Identidad del Contador")
                .HasColumnName("ci_cont");
            entity.Property(e => e.CiRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("Cedula de Identidad del Representante Legal")
                .HasColumnName("ci_rl");
            entity.Property(e => e.CiRlVeneOExtr)
                .HasComment("Nacionalidad del Representante Legal ")
                .HasColumnName("ci_rl_vene_o_extr");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Ciudad (Planilla Forma de Pago)")
                .HasColumnName("ciudad");
            entity.Property(e => e.CiudadRl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Ciudad (Representante Legal)")
                .HasColumnName("ciudad_rl");
            entity.Property(e => e.CoCiiu)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_ciiu");
            entity.Property(e => e.CoGeo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_geo");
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
            entity.Property(e => e.CompNetExt)
                .HasComment("(714) Compras Netas Exterior (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("comp_net_ext");
            entity.Property(e => e.CompNetNac)
                .HasComment("(713) Compras Netas Nacionales (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("comp_net_nac");
            entity.Property(e => e.ComprBienServi)
                .HasComment("(726) Compra de bienes y Servicios (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("compr_bien_servi");
            entity.Property(e => e.ComprNetMp)
                .HasComment("(720) Compras Netas de Materia Prima (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("compr_net_mp");
            entity.Property(e => e.Contri)
                .HasComment("(725) Contribuciones (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("contri");
            entity.Property(e => e.ContriSociNopag)
                .HasComment("(745) Tributos No pagados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("contri_soci_nopag");
            entity.Property(e => e.ContriSocia)
                .HasComment("(737) Tributos Transladables  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("contri_socia");
            entity.Property(e => e.CostoPrimo)
                .HasComment("(723) Costo Primo  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costo_primo");
            entity.Property(e => e.CostoVentMerVend)
                .HasComment("(718) Costo de Ventas mercancias Vendidas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costo_vent_mer_vend");
            entity.Property(e => e.CostoVentProdTermi)
                .HasComment("(731) Costo de Ventas productos Terminados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costo_vent_prod_termi");
            entity.Property(e => e.Costos)
                .HasComment("(781) Costos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costos");
            entity.Property(e => e.CostosServicios)
                .HasComment("(733) Costos de Prestaciones de servicios  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("costos_servicios");
            entity.Property(e => e.CpcCont)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Numero de registro en el colegio de contadores de Vzla")
                .HasColumnName("cpc_cont");
            entity.Property(e => e.CredImpActiEmprAcuIap)
                .HasComment("(242) Crédito de impuesto a los Activos Empresariales Acumulados (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cred_imp_acti_empr_acu_iap");
            entity.Property(e => e.CredImpActiEmprAcuIpp)
                .HasComment("(8) Crédito de impuesto a los Activos Empresariales Acumulados (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cred_imp_acti_empr_acu_ipp");
            entity.Property(e => e.CredImpAeAEjerIap)
                .HasComment("(243) Créditos de impuesto a los Activos Empresariales Aplicable en el ejercicio (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cred_imp_AE_a_ejer_iap");
            entity.Property(e => e.CredImpAeAEjerIpp)
                .HasComment("Créditos de impuesto a los Activos Empresariales Aplicable en el ejercicio (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cred_imp_AE_a_ejer_ipp");
            entity.Property(e => e.CredImpTraslaEjerIap)
                .HasComment("(245) Créditos de impuestos a los Activos empresariales Transladable para el ejercicio siguiente (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cred_imp_trasla_ejer_iap");
            entity.Property(e => e.CredImpTraslaEjerIpp)
                .HasComment("(5) Créditos de impuestos a los Activos empresariales Transladable para el ejercicio siguiente (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("cred_imp_trasla_ejer_ipp");
            entity.Property(e => e.CrediEjer)
                .HasComment("(297) Crédito del ejercicio")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("credi_ejer");
            entity.Property(e => e.DeclaFisc1)
                .HasComment("Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decla_fisc_1");
            entity.Property(e => e.DeclaFisc2)
                .HasComment("Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decla_fisc_2");
            entity.Property(e => e.DepreAmortOtros)
                .HasComment("(758) Depreciones, Amortizaciones y otros  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("depre_amort_otros");
            entity.Property(e => e.DepreAmortizaGastos)
                .HasComment("(741) Depreciaciones y Amortizaciones  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("depre_amortiza_gastos");
            entity.Property(e => e.DepreAmortizaMas)
                .HasComment("(751) Depreciaciones, Amortizaciones y otros  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("depre_amortiza_mas");
            entity.Property(e => e.DesPlan)
                .HasMaxLength(69)
                .IsUnicode(false)
                .HasComment("Descripción de la planilla")
                .HasColumnName("des_plan");
            entity.Property(e => e.Desde1)
                .HasComment("(190) Fecha del Ejercicio desde (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde_1");
            entity.Property(e => e.Desde2)
                .HasComment("(196) Fecha del Ejercicio desde (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde_2");
            entity.Property(e => e.Desde3)
                .HasComment("(197) Fecha del Ejercicio desde (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("smalldatetime")
                .HasColumnName("desde_3");
            entity.Property(e => e.DirFis)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("(06) Dirección o Domicilio Fiscal (Datos del Contribuyente)")
                .HasColumnName("dir_fis");
            entity.Property(e => e.DirFisRl)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("Dirección Fiscal del Representante Legal")
                .HasColumnName("dir_fis_rl");
            entity.Property(e => e.DivMin)
                .HasComment("(791) Impuesto Pagado: Dividendos Mineros  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("div_min");
            entity.Property(e => e.DivPetro)
                .HasComment("(792) Impuesto Pagado: Dividendos Petroleros  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("div_petro");
            entity.Property(e => e.DomicEnElPais)
                .HasComment("Domicilio")
                .HasColumnName("domic_en_el_pais");
            entity.Property(e => e.Ejercicio1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)")
                .HasColumnName("ejercicio_1");
            entity.Property(e => e.Ejercicio11)
                .HasComment("(313) Ejercicio (Compensaciones con Créditos Propios)")
                .HasColumnType("smalldatetime")
                .HasColumnName("ejercicio1");
            entity.Property(e => e.Ejercicio2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)")
                .HasColumnName("ejercicio_2");
            entity.Property(e => e.Ejercicio21)
                .HasComment("(318) Ejercicio (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnType("smalldatetime")
                .HasColumnName("ejercicio2");
            entity.Property(e => e.Ejercicio3)
                .HasComment("(324) Ejercicio  (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnType("smalldatetime")
                .HasColumnName("ejercicio3");
            entity.Property(e => e.EnriqNetPerdiFiscalMenos)
                .HasComment("(763) Enriquecimiento Neto o pérdida Fiscal  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enriq_net_perdi_fiscal_menos");
            entity.Property(e => e.EnriqNeto)
                .HasComment("(795) Impuesto Pagado: Enriquesimiento Neto  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enriq_neto");
            entity.Property(e => e.EnriqNetoPerdiFiscal)
                .HasComment("(788) Enriquecimiento Neto o Pérdida fiscal (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enriq_neto_perdi_fiscal");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Estado")
                .HasColumnName("estado");
            entity.Property(e => e.EstadoRl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Estado (Representante Legal)")
                .HasColumnName("estado_rl");
            entity.Property(e => e.ExcRebXInvActPetroMn)
                .HasComment("Excedentes de Rebajas por inversiones en actividades petroleras monto Neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("exc_reb_x_inv_act_petro_mn");
            entity.Property(e => e.ExcRebXInvActPetroTr)
                .HasComment("(861) Excedentes de Rebajas por inversiones en actividades petroleras Total rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("exc_reb_x_inv_act_petro_tr");
            entity.Property(e => e.ExceRebInvOtrasActMn)
                .HasComment("Excedentes de rebajas por inversiones en otras actividades monto neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("exce_reb_inv_otras_act_mn");
            entity.Property(e => e.ExceRebInvOtrasActTr)
                .HasComment("(863)Excedentes de rebajas por inversiones en otras actividades Total Rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("exce_reb_inv_otras_act_tr");
            entity.Property(e => e.ExceSueldosDirec)
                .HasComment("(750) Excedente de Sueldos a Directivos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("exce_sueldos_direc");
            entity.Property(e => e.Exportaciones)
                .HasComment("(701) Exportaciones (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("exportaciones");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEjerGvbD)
                .HasComment("(15) Fecha de inicio del Ejercicio Gravable")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_gvb_d");
            entity.Property(e => e.FecEjerGvbH)
                .HasComment("(16) Fecha final Ejercicio Gravable")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_gvb_h");
            entity.Property(e => e.FecEmisPlan)
                .HasComment("Fecha de emisión de la planilla")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis_plan");
            entity.Property(e => e.FecFinPerPag)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_fin_per_pag");
            entity.Property(e => e.FecIniPerPag)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ini_per_pag");
            entity.Property(e => e.FecResol)
                .HasComment("Fecha de Resolución")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_resol");
            entity.Property(e => e.Fecha1)
                .HasComment("(329) Fecha (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha1");
            entity.Property(e => e.Fecha2)
                .HasComment("(334) Fecha (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha2");
            entity.Property(e => e.Fecha3)
                .HasComment("(339) Fecha (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha3");
            entity.Property(e => e.Fecha4)
                .HasComment("(344) Fecha (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha4");
            entity.Property(e => e.FechaCanc)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_canc");
            entity.Property(e => e.FechaDeclaracion)
                .HasComment("Fecha de Declaración")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha_declaracion");
            entity.Property(e => e.FetDivMinerosBi)
                .HasComment("(465) Fuente Extra territorial: Dividendos mineros (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_mineros_bi");
            entity.Property(e => e.FetDivMinerosIap)
                .HasComment("(467) Fuente Extra Territorial: Dividendos mineros (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_mineros_iap");
            entity.Property(e => e.FetDivMinerosIba)
                .HasComment("(466) Fuente Extra Territorial: Dividendos Mineros (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_mineros_iba");
            entity.Property(e => e.FetDivMinerosIpp)
                .HasComment("(468) Fuente Extra Territorial: Dividendos Mineros (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_mineros_ipp");
            entity.Property(e => e.FetDivPetroBi)
                .HasComment("(470) Fuente Extra territorial: Dividendos petroleros (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_petro_bi");
            entity.Property(e => e.FetDivPetroIap)
                .HasComment("(472) Fuente Extra Territorial: Dividendos Petroleros (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_petro_iap");
            entity.Property(e => e.FetDivPetroIba)
                .HasComment("(471) Fuente Extra Territorial: Dividendos Petroleros (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_petro_iba");
            entity.Property(e => e.FetDivPetroIpp)
                .HasComment("(473) Fuente Extra Territorial: Dividendos Pëtroleros (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_div_petro_ipp");
            entity.Property(e => e.FetEnriGravBi)
                .HasComment("(460) Fuente Extra Territorial: Enriquecimiento Gravable (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_enri_grav_bi");
            entity.Property(e => e.FetEnriGravIap)
                .HasComment("(462) Fuente Extra Territorial: Enriquesimiento gravable (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_enri_grav_iap");
            entity.Property(e => e.FetEnriGravIba)
                .HasComment("(461) Fuente  Extra Territorial: Enriquesimiento gravable (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_enri_grav_iba");
            entity.Property(e => e.FetEnriGravIpp)
                .HasComment("(463) Fuente Extra Territorial: Enriquesimiento gravable (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_enri_grav_ipp");
            entity.Property(e => e.FetEnriNeto2)
                .HasComment("(401) Fuente Extra Territorial:Enriquecimiento Gravable o pérdida fiscal con tarifa No.2  ")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_enri_neto_2");
            entity.Property(e => e.FetEnriNeto3)
                .HasComment("(406) Fuente Extra Territorial:Enriquecimiento Gravable o pérdida fiscal con tarifa No.3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_enri_neto_3");
            entity.Property(e => e.FetGanForBi)
                .HasComment("(480) Fuente Extra territorial: Ganancias fortuitas (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_gan_for_bi");
            entity.Property(e => e.FetGanForIap)
                .HasComment("(482) Fuente Extra Territorial: Ganancias Fortuitas (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_gan_for_iap");
            entity.Property(e => e.FetGanForIba)
                .HasComment("(481) Fuente Extra Territorial: Ganancias Fortiutas (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_gan_for_iba");
            entity.Property(e => e.FetGanForIpp)
                .HasComment("(483) Fuente Extra Territorial: Ganancias Fortuitas (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_gan_for_ipp");
            entity.Property(e => e.FetOtrosDivBi)
                .HasComment("(475) Fuente Extra territorial: Otros dividendos  (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_otros_div_bi");
            entity.Property(e => e.FetOtrosDivIap)
                .HasComment("(477) Fuente Extra Territorial: Otros Dividendos (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_otros_div_iap");
            entity.Property(e => e.FetOtrosDivIba)
                .HasComment("(476) Fuente Extra Territorial: Otros Dividendos (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_otros_div_iba");
            entity.Property(e => e.FetOtrosDivIpp)
                .HasComment("(478) Fuente Extra Territorial: Otros dividendos (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fet_otros_div_ipp");
            entity.Property(e => e.FtEnriGrav2)
                .HasComment("(178) Fuente Territorial:Enriquecimiento Gravable con tarifa No.2 (Fuente Territorial:Enriquecimiento neto - Fuente Territorial:Pérdidas años anteriores) ")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enri_grav_2");
            entity.Property(e => e.FtEnriGrav3)
                .HasComment("(170) Fuente Territorial:Enriquecimiento Gravable con tarifa No.3 ")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enri_grav_3");
            entity.Property(e => e.FtEnriGravBi)
                .HasComment("(445) Fuente Territorial: Enriquecimiento Gravable (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enri_grav_bi");
            entity.Property(e => e.FtEnriGravIap)
                .HasComment("Fuente Territorial: Enriquesimiento gravable (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enri_grav_iap");
            entity.Property(e => e.FtEnriGravIba)
                .HasComment("(446) Fuente territorial: Enriquesimiento gravable (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enri_grav_iba");
            entity.Property(e => e.FtEnriGravIpp)
                .HasComment("(448) Fuente Territorial: Enriquesimiento gravable (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enri_grav_ipp");
            entity.Property(e => e.FtEnriqueNet2)
                .HasComment("Fuente Territorial: Enriquecimiento Neto con Tarifa No. 2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enrique_net_2");
            entity.Property(e => e.FtEnriqueNet3)
                .HasComment("Fuente Territorial: Enriquecimiento Neto con Tarifa No. 3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_enrique_net_3");
            entity.Property(e => e.FtGanForEspeBi)
                .HasComment("(455) Fuente territorial: Ganancias fortuitas en especies (Base Imponible)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_gan_for_espe_bi");
            entity.Property(e => e.FtGanForEspeIap)
                .HasComment("Fuente Territorial: Ganancias Fortuitas en especies (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_gan_for_espe_iap");
            entity.Property(e => e.FtGanForEspeIba)
                .HasComment("(456) Fuente territorial: Ganancias fortuitas en especies (Impuesto Base Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_gan_for_espe_iba");
            entity.Property(e => e.FtGanForEspeIpp)
                .HasComment("(295) Fuente Territorial: Ganancias fortuitas en especies (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_gan_for_espe_ipp");
            entity.Property(e => e.FtPerdAntes2)
                .HasComment("Fuente Territorial: Pérdidas Años Anteriores con Tarifa No. 2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_perd_antes_2");
            entity.Property(e => e.FtPerdAntes3)
                .HasComment("Fuente Territorial: Pérdidas Años Anteriores con Tarifa No. 3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ft_perd_antes_3");
            entity.Property(e => e.GananFortu)
                .HasComment("(794) Impuesto Pagado: Ganancias Fortuitas  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ganan_fortu");
            entity.Property(e => e.GastCausPerioAnt)
                .HasComment("(757) Gastos Causados en periodos anteriores y Pagados en el ejercicio  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("gast_caus_perio_ant");
            entity.Property(e => e.Gastos)
                .HasComment("(782) Gastos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("gastos");
            entity.Property(e => e.GastosAdminiConse)
                .HasComment("(739) Gastos Administrativos y Conservación de Inmuebles  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("gastos_admini_conse");
            entity.Property(e => e.GastosAdminis)
                .HasComment("(740) Gastos de Administración de Regalias  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("gastos_adminis");
            entity.Property(e => e.GastosDeduciEjerAnt)
                .HasComment("(748) Gastos Deducidos en Ejercicios Anteriores No Pagados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("gastos_deduci_ejer_ant");
            entity.Property(e => e.Hasta1)
                .HasComment("(190) Fecha de Ejercicio Hasta  (Pérdidas de Años anteriores de compensación: fuente Territorial)")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta_1");
            entity.Property(e => e.Hasta2)
                .HasComment("(196) Fecha de Ejercicio Hasta  (Pérdidas de Años anteriores de compensación: fuente Territorial)")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta_2");
            entity.Property(e => e.Hasta3)
                .HasComment("(197) Fecha de Ejercicio Hasta  (Pérdidas de Años anteriores de compensación: fuente Territorial)")
                .HasColumnType("smalldatetime")
                .HasColumnName("hasta_3");
            entity.Property(e => e.IaeDesde1)
                .HasComment("(167) Fecha Ejercicio Desde (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("smalldatetime")
                .HasColumnName("IAE_desde_1");
            entity.Property(e => e.IaeDesde2)
                .HasComment("(165) Fecha Ejercicio Desde (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("smalldatetime")
                .HasColumnName("IAE_desde_2");
            entity.Property(e => e.IaeDesde3)
                .HasComment("(166) Fecha Ejercicio Desde (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("smalldatetime")
                .HasColumnName("IAE_desde_3");
            entity.Property(e => e.IaeHasta1)
                .HasComment("(167) Fecha Ejercicio Hasta (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("smalldatetime")
                .HasColumnName("IAE_hasta_1");
            entity.Property(e => e.IaeHasta2)
                .HasComment("(165) Fecha Ejercicio Hasta (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("smalldatetime")
                .HasColumnName("IAE_hasta_2");
            entity.Property(e => e.IaeHasta3)
                .HasComment("(166) Fecha Ejercicio Hasta (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("smalldatetime")
                .HasColumnName("IAE_hasta_3");
            entity.Property(e => e.IaeMonto1)
                .HasComment("(212) Monto (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("IAE_monto_1");
            entity.Property(e => e.IaeMonto2)
                .HasComment("(213)  Monto (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("IAE_monto_2");
            entity.Property(e => e.IaeMonto3)
                .HasComment("(214)  Monto (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("IAE_monto_3");
            entity.Property(e => e.ImpAcrePagExt2)
                .HasComment("(441) Impuesto acreditable pagado en el exterior gravable con tarifa No.2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_acre_pag_ext_2");
            entity.Property(e => e.ImpAcrePagExt3)
                .HasComment("Impuesto acreditable pagado en el exterior gravable con tarifa No.3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_acre_pag_ext_3");
            entity.Property(e => e.ImpDetSegunTarifa22)
                .HasComment("(185) Impuesto determinado según tarifa No.2 y Gravable con Tarifa No.2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_det_segun_tarifa2_2");
            entity.Property(e => e.ImpDetSegunTarifa23)
                .HasComment("Impuesto determinado según tarifa No.2 y Gravable con tarifa No.3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_det_segun_tarifa2_3");
            entity.Property(e => e.ImpEjerIgualCero)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_ejer_igual_cero");
            entity.Property(e => e.ImpEmprHidrocarburos)
                .HasComment("")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_empr_hidrocarburos");
            entity.Property(e => e.ImpEmprMineras)
                .HasComment("")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_empr_mineras");
            entity.Property(e => e.ImpPagDeclSustiIap)
                .HasComment("(233) Impuesto Pagado en Declaración Sustituída (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_decl_susti_iap");
            entity.Property(e => e.ImpPagDeclSustiIpp)
                .HasComment("Impuesto Pagado en Declaración Sustituída (Impuesto proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_decl_susti_ipp");
            entity.Property(e => e.ImpPagExceACompenIap)
                .HasComment("(241) Total impuesto Pagado en exceso de años anteriores (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exce_a_compen_iap");
            entity.Property(e => e.ImpPagExceACompenIpp)
                .HasComment("Total impuesto Pagado en exceso de años anteriores (Impuesto Porporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exce_a_compen_ipp");
            entity.Property(e => e.ImpPagExceNocompen)
                .HasComment("(87) Impuesto Pagado en Exceso no compensado")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exce_nocompen");
            entity.Property(e => e.ImpPagExcesoDesde1)
                .HasComment("(247) Fecha Inicial del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("smalldatetime")
                .HasColumnName("imp_pag_exceso_desde1");
            entity.Property(e => e.ImpPagExcesoDesde2)
                .HasComment("(246) Fecha Inicial del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("smalldatetime")
                .HasColumnName("imp_pag_exceso_desde2");
            entity.Property(e => e.ImpPagExcesoHasta1)
                .HasComment("(247) (247) Fecha Final del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("smalldatetime")
                .HasColumnName("imp_pag_exceso_hasta1");
            entity.Property(e => e.ImpPagExcesoHasta2)
                .HasComment("(246) Fecha Inicial del Ejercicio (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("smalldatetime")
                .HasColumnName("imp_pag_exceso_hasta2");
            entity.Property(e => e.ImpRetEjerIap)
                .HasComment("(221) Impuestos Retenidos en el ejercicio (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_ret_ejer_iap");
            entity.Property(e => e.ImpRetEjerIpp)
                .HasComment("Impuestos Retenidos en el ejercicio (Impuesto Proporcional a pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_ret_ejer_ipp");
            entity.Property(e => e.ImpSobrRentaPerJuri)
                .HasComment("")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_sobr_renta_per_juri");
            entity.Property(e => e.IngrCausEjerAnt)
                .HasComment("(749) Ingresos Causados en ejercicios anterirores Cobrados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ingr_caus_ejer_ant");
            entity.Property(e => e.IngrContNocobr)
                .HasComment("(756) Ingresos Contabilizados No cobrados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ingr_cont_nocobr");
            entity.Property(e => e.IngrPropActiv)
                .HasComment("(780) Ingresos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ingr_prop_activ");
            entity.Property(e => e.IntSobrCred)
                .HasComment("(736) Intereses sobre Créditos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("int_sobr_cred");
            entity.Property(e => e.InteSobrCred)
                .HasComment("(707) Intereses sobre Créditos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("inte_sobr_cred");
            entity.Property(e => e.InvIniMp)
                .HasComment("(719) Inventario Inicial de Materia Prima")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("inv_ini_mp");
            entity.Property(e => e.InvIniProdProc)
                .HasComment("(727) Inventario Inicial de productos en proceso (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("inv_ini_prod_proc");
            entity.Property(e => e.InvIniProdTermi)
                .HasComment("(729) Inventario inicial de productos Terminados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("inv_ini_prod_termi");
            entity.Property(e => e.InveIni)
                .HasComment("(712) Inventario Inicial (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("inve_ini");
            entity.Property(e => e.ManoObraDirecta)
                .HasComment("(722) Mano de Obra Directa (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("mano_obra_directa");
            entity.Property(e => e.MenosDevRebDesc)
                .HasComment("(710) Menos: Devoluciones, Rebajas y Descuentos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_dev_reb_desc");
            entity.Property(e => e.MenosInvFin)
                .HasComment("(717) Menos: Inventario Final (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_inv_fin");
            entity.Property(e => e.MenosInvFinMp)
                .HasComment("(721) Menos Inventario Final de materias primas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_inv_fin_mp");
            entity.Property(e => e.MenosInvFinProdProc)
                .HasComment("(728) Menos  Inventario Inicial de productos en proceso (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_inv_fin_prod_proc");
            entity.Property(e => e.MenosInvFinProdTermi)
                .HasComment("(730) Menos  Inventario inicial de productos Terminados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_inv_fin_prod_termi");
            entity.Property(e => e.MenosRegMineEnriqNetos)
                .HasComment("(786) Menos: Regalias Mineras y Demas enriquecimientos Netos (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_reg_mine_enriq_netos");
            entity.Property(e => e.MenosRegalMine)
                .HasComment("(762) Menos: Regalias Mineras y Demás enriquecimiento neto Gravables con tarifa No.3  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_regal_mine");
            entity.Property(e => e.MenosRentSujImpProp)
                .HasComment("(787) Menos Rentas sujetas a impuestos Proporcionales (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_rent_suj_imp_prop");
            entity.Property(e => e.MenosRentSujeImp)
                .HasComment("(764) Menos: Rentas Sujetas a Impuestos Proporcionales  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("menos_rent_suje_imp");
            entity.Property(e => e.Monto1)
                .HasComment("(248) Monto (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_1");
            entity.Property(e => e.Monto11)
                .HasComment("(314) Monto (Compensaciones con Créditos Propios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto1");
            entity.Property(e => e.Monto2)
                .HasComment("(250) Monto (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_2");
            entity.Property(e => e.Monto21)
                .HasComment("(319) Monto (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto2");
            entity.Property(e => e.Monto3)
                .HasComment("(325) Monto  (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto3");
            entity.Property(e => e.Monto4)
                .HasComment("(330) Monto (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto4");
            entity.Property(e => e.Monto5)
                .HasComment("(335) Monto (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto5");
            entity.Property(e => e.Monto6)
                .HasComment("(340) Monto (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto6");
            entity.Property(e => e.Monto7)
                .HasComment("(345) Monto (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto7");
            entity.Property(e => e.MultasSanc)
                .HasComment("(747) Multas y Sanciones Pecuniarias  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("multas_sanc");
            entity.Property(e => e.Nit)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("NIT")
                .HasColumnName("nit");
            entity.Property(e => e.NitRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("NIT del Representante Legal")
                .HasColumnName("nit_rl");
            entity.Property(e => e.NombreCont)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Nombre del contador")
                .HasColumnName("nombre_cont");
            entity.Property(e => e.NombreRl)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Nombre del Representante Legal")
                .HasColumnName("nombre_rl");
            entity.Property(e => e.Nro1)
                .HasComment("Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nro_1");
            entity.Property(e => e.Nro2)
                .HasComment("Campo No Utilizado (formaba parte de la Seccion J. Impuesto Pagado en Exceso)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nro_2");
            entity.Property(e => e.NuevasInvActPetroMn)
                .HasComment("Por nuevas inversiones petroleras monto neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nuevas_inv_act_petro_mn");
            entity.Property(e => e.NuevasInvActPetroTr)
                .HasComment("(862) Por nuevas inversiones petroleras Total Rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nuevas_inv_act_petro_tr");
            entity.Property(e => e.NuevasInvMn)
                .HasComment("Nuevas Inversiones Monto Neto (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nuevas_inv_mn");
            entity.Property(e => e.NuevasInvTr)
                .HasComment("(864) Nuevas Inversiones Total Rebajas (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nuevas_inv_tr");
            entity.Property(e => e.NumDecla1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("(311) Número Declaración (Compensaciones con Créditos Propios)")
                .HasColumnName("num_decla1");
            entity.Property(e => e.NumDecla2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("(316) Numero Declaración (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnName("num_decla2");
            entity.Property(e => e.NumDecla3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("(322) Numero Declaración (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("num_decla3");
            entity.Property(e => e.NumPlanilla)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("N° de planilla de la declaración anterior")
                .HasColumnName("num_planilla");
            entity.Property(e => e.NumResol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Numero de Resolución")
                .HasColumnName("num_resol");
            entity.Property(e => e.NumResol1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("(328) Numero Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("num_resol1");
            entity.Property(e => e.NumResol2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("(333) Número Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("num_resol2");
            entity.Property(e => e.NumResol3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("(338) Número Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("num_resol3");
            entity.Property(e => e.NumResol4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("(343) Número Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("num_resol4");
            entity.Property(e => e.NumSerialLiqui)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("num_serial_liqui");
            entity.Property(e => e.OtrasRebajasIap)
                .HasComment("(234) Otras Rebajas (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otras_rebajas_iap");
            entity.Property(e => e.OtrasRebajasIpp)
                .HasComment("Otras Rebajas (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otras_rebajas_ipp");
            entity.Property(e => e.OtrasRemune)
                .HasComment("(724) Otras Remuneraciones (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otras_remune");
            entity.Property(e => e.OtrosCostosVent)
                .HasComment("(732) Otros Costos de Ventas  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otros_costos_vent");
            entity.Property(e => e.OtrosDiv)
                .HasComment("(793) Impuesto Pagado: Otros Dividendos  (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otros_div");
            entity.Property(e => e.OtrosGastosGasots)
                .HasComment("(742) Otros Gastos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otros_gastos_gasots");
            entity.Property(e => e.OtrosIngresos)
                .HasComment("(709) Otros Ingresos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otros_ingresos");
            entity.Property(e => e.OtrosMas)
                .HasComment("(752) Otro  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otros_mas");
            entity.Property(e => e.Pagar301010102)
                .HasComment("(91) Impuesto a empresas de Hidrocarburos públicas operadoras y cormecializadoras (Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010102");
            entity.Property(e => e.Pagar301010103)
                .HasComment("(91) Impuesto a empresas de Hidrocarburos públicas petroleos de venezuela, casa matriz y otras (Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010103");
            entity.Property(e => e.Pagar301010107)
                .HasComment("(91) Impuesto a empresas mineras sector Hierro (Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010107");
            entity.Property(e => e.Pagar301010108)
                .HasComment("(91) Impuesto a empresas mineras sector otros minerales (Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010108");
            entity.Property(e => e.Pagar301010111)
                .HasComment("(91) Impuesto sobre la renta otras personas juridicas (Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010111");
            entity.Property(e => e.PagoBonoDpn)
                .HasComment("(23) Bonos de la Deuda Pública (forma de Pago en Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_bono_dpn");
            entity.Property(e => e.PagoBonoExp)
                .HasComment("(23) Bonos de Exportación(forma de Pago en Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_bono_exp");
            entity.Property(e => e.PagoCertTrib)
                .HasComment("(23) Certificado de Reintegro (forma de Pago en Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_cert_trib");
            entity.Property(e => e.PagoCheqGer)
                .HasComment("(23) Cheque de Gerencia (forma de Pago en Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_cheq_ger");
            entity.Property(e => e.PagoEfectivo)
                .HasComment("(23) Efectivo (forma de Pago en Planilla de Pago)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_efectivo");
            entity.Property(e => e.PerdiAjuInfla)
                .HasComment("(759) Perdida Ajuste Por Inflación")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("perdi_aju_infla");
            entity.Property(e => e.PresSocia)
                .HasComment("(738) Indemnizaciones Laborables  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pres_socia");
            entity.Property(e => e.RazSoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("(01) Razón Social (Datos del Contribuyente)")
                .HasColumnName("raz_soc");
            entity.Property(e => e.ReajuXInflaA)
                .HasComment("(955) Reajustes por inflación (Aumentos)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_a");
            entity.Property(e => e.ReajuXInflaAf)
                .HasComment("(912) Reajustes por inflación (Activo fijo)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_af");
            entity.Property(e => e.ReajuXInflaCpr)
                .HasComment("(933) Reajustes por inflación (Corto Plazo Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_cpr");
            entity.Property(e => e.ReajuXInflaCxc)
                .HasComment("(914) Reajustes por inflación (Cuentas por Cobrar Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_cxc");
            entity.Property(e => e.ReajuXInflaCxp)
                .HasComment("(932) Reajustes por inflación (Cuentas Por Pagar Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_cxp");
            entity.Property(e => e.ReajuXInflaD)
                .HasComment("(956) Reajustes por inflación (Disminuciones)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_d");
            entity.Property(e => e.ReajuXInflaI)
                .HasComment("(913) Reajustes por inflación (Inventarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_i");
            entity.Property(e => e.ReajuXInflaLpr)
                .HasComment("(934) Reajustes por inflación (Largo Plazo Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_lpr");
            entity.Property(e => e.ReajuXInflaOnm1)
                .HasComment("(915) Reajustes por inflación (Otros No Monetarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_onm1");
            entity.Property(e => e.ReajuXInflaOnm2)
                .HasComment("(935) Reajustes por inflación (Otros No monetarios, Pasivos No monetarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_onm2");
            entity.Property(e => e.ReajuXInflaPni)
                .HasComment("(854) Reajustes por inflación (Patrimonio Neto Inicial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reaju_x_infla_pni");
            entity.Property(e => e.RebInverIap)
                .HasComment("(211) Rebajas por Inversiones (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reb_inver_iap");
            entity.Property(e => e.RebInverIpp)
                .HasComment("Rebajas por Inversiones (Impuesto Proporcional a pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reb_inver_ipp");
            entity.Property(e => e.RegMinerPartiAnalo)
                .HasComment("(706) Regalias Minerales y Participaciones analogas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reg_miner_parti_analo");
            entity.Property(e => e.RegNoMinerasAnalo)
                .HasComment("(705) Regalias No Mineras y analogas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reg_no_mineras_analo");
            entity.Property(e => e.Regalias)
                .HasComment("(790) Impuesto Pagado: Regalias (Impuestos Pagados en Exceso en Ejercicios anteriores, No compensados Ni reintegrados)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("regalias");
            entity.Property(e => e.RenNetMundGrav2)
                .HasComment("(431) Renta Neta Mundial Gravable o pérdida Fiscal con tarifa No.2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ren_net_mund_grav_2");
            entity.Property(e => e.RenNetMundGrav3)
                .HasComment("Renta Neta Mundial Gravable o pérdida Fiscal con tarifa No.3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ren_net_mund_grav_3");
            entity.Property(e => e.RentExe).HasColumnName("rent_exe");
            entity.Property(e => e.ReserProviApar)
                .HasComment("(746) Provisiones, Reservas y Apartados  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("reser_provi_apar");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.Rif)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("RIF")
                .HasColumnName("rif");
            entity.Property(e => e.RifCedente1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(315)  RIF Cedente (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnName("rif_cedente1");
            entity.Property(e => e.RifCedente2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(321) RIF Cedente (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("rif_cedente2");
            entity.Property(e => e.RifCedente3)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(327) RIF Cedente  (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("rif_cedente3");
            entity.Property(e => e.RifCedente4)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment(" (332) RIF Cedente (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("rif_cedente4");
            entity.Property(e => e.RifCedente5)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("337")
                .HasColumnName("rif_cedente5");
            entity.Property(e => e.RifCedente6)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(342)  RIF Cedente (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("rif_cedente6");
            entity.Property(e => e.RifRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("RIF del Representante Legal")
                .HasColumnName("rif_rl");
            entity.Property(e => e.SaldosReajuA)
                .HasComment("(944) Saldos a Reajustar (Aumentos)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_a");
            entity.Property(e => e.SaldosReajuAf)
                .HasComment("(901) Saldos a Reajustar (Activo fijo)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_af");
            entity.Property(e => e.SaldosReajuCpr)
                .HasComment("(922) Saldos a Reajustar (Corto plazo Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_cpr");
            entity.Property(e => e.SaldosReajuCxc)
                .HasComment("(903) Saldos a Reajustar (Cuentas por cobrar Reajustables)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_cxc");
            entity.Property(e => e.SaldosReajuCxp)
                .HasComment("(921) Saldos a Reajustar (Cuentas por Pagar Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_cxp");
            entity.Property(e => e.SaldosReajuD)
                .HasComment("(945) Saldos a Reajustar (Disminuciones)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_d");
            entity.Property(e => e.SaldosReajuI)
                .HasComment("(902) Saldos a Reajustar (Inventarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_i");
            entity.Property(e => e.SaldosReajuLpr)
                .HasComment("(923) Saldos a Reajustar (Largp Plazo Reajustable)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_lpr");
            entity.Property(e => e.SaldosReajuOnm1)
                .HasComment("(904) Saldos a Reajustar (Otros No Monetarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_onm1");
            entity.Property(e => e.SaldosReajuOnm2)
                .HasComment("(924) Saldos a Reajustar (Otros no monetarios, Pasivos No Monetarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_onm2");
            entity.Property(e => e.SaldosReajuPni)
                .HasComment("(943) Saldos a Reajustar (Patrimonio Neto Inicial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("saldos_reaju_pni");
            entity.Property(e => e.SocSinLucros).HasColumnName("soc_sin_lucros");
            entity.Property(e => e.SueldosSalarios)
                .HasComment("(735) Sueldos y Salarios  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("sueldos_salarios");
            entity.Property(e => e.Tarifa21)
                .HasComment("(155) Tarifa No.2  (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tarifa2_1");
            entity.Property(e => e.Tarifa22)
                .HasComment("(157) Tarifa No.2  (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tarifa2_2");
            entity.Property(e => e.Tarifa23)
                .HasComment("(168) Tarifa No.2  (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tarifa2_3");
            entity.Property(e => e.Tarifa31)
                .HasComment("(156) Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tarifa3_1");
            entity.Property(e => e.Tarifa32)
                .HasComment("(158) Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tarifa3_2");
            entity.Property(e => e.Tarifa33)
                .HasComment("(169) Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tarifa3_3");
            entity.Property(e => e.Telefono)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Teléfono")
                .HasColumnName("telefono");
            entity.Property(e => e.TelefonoRl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Telefono  (Representante Legal)")
                .HasColumnName("telefono_rl");
            entity.Property(e => e.TipoPer)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo_per");
            entity.Property(e => e.TipoRes1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(326) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("tipo_res1");
            entity.Property(e => e.TipoRes2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(331) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("tipo_res2");
            entity.Property(e => e.TipoRes3)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(336) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("tipo_res3");
            entity.Property(e => e.TipoRes4)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("(341) Tipo Resolución (Resoluciones de Reconocimiento de Créditos)")
                .HasColumnName("tipo_res4");
            entity.Property(e => e.TipoSociedad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_sociedad");
            entity.Property(e => e.TotalAnti)
                .HasComment("(291) Total Anticipos")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_anti");
            entity.Property(e => e.TotalCompNet)
                .HasComment("(715) Total compras Netas (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_comp_net");
            entity.Property(e => e.TotalCostosVentas)
                .HasComment("(734) Total costos de Ventas  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_costos_ventas");
            entity.Property(e => e.TotalDeGastos)
                .HasComment("(743) Total Gastos  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_de_gastos");
            entity.Property(e => e.TotalExcedente)
                .HasComment("(242) Total Excedente Fuente Territorial (Crédito Acumulado de impuesto de Activos Empresariales)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_excedente");
            entity.Property(e => e.TotalImp)
                .HasComment("(290) Total Impuesto")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp");
            entity.Property(e => e.TotalImpAutoliq)
                .HasComment("(389) Total Impuesto autoliquidado ante de los anticipos")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_autoliq");
            entity.Property(e => e.TotalImpDespDeCredIap)
                .HasComment("Total Impuesto después de aplicar créditos de Activos empresariales (Impuesto Acreditable a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_desp_de_cred_iap");
            entity.Property(e => e.TotalImpDespDeCredIpp)
                .HasComment("(244) Total Impuesto después de aplicar créditos de Activos empresariales (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_desp_de_cred_ipp");
            entity.Property(e => e.TotalImpDeter3)
                .HasComment("(442) Total Impuesto Determinado gravable con tarifa No.3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_deter_3");
            entity.Property(e => e.TotalImpEjer)
                .HasComment("(220) Total Impuesto del ejercicio")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_ejer");
            entity.Property(e => e.TotalImpPagEnExceso)
                .HasComment("(241) Total impuesto Pagado en Exceso (Impuesto Pagado en Exceso en Ejercicios Anteriores)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pag_en_exceso");
            entity.Property(e => e.TotalImpPagExceSincompenIap)
                .HasComment("(249) Impuesto Pagado en Exceso a Rebajar (Impuesto Acreditable Pagado)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pag_exce_sincompen_iap");
            entity.Property(e => e.TotalImpPagExceSincompenIpp)
                .HasComment("(355) Total Impuesto a Pagar, antes de las compensaciones (Impuesto Proporcional a Pagar)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pag_exce_sincompen_ipp");
            entity.Property(e => e.TotalImpPagarDespComp)
                .HasComment("(90) Total Impuesto a Pagar despues de las Compensaciones")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pagar_desp_comp");
            entity.Property(e => e.TotalImpProp)
                .HasComment("(489) Total impuesto proporcional")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_prop");
            entity.Property(e => e.TotalIngrNetos)
                .HasComment("(711) Total Ingresos Netos (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_ingr_netos");
            entity.Property(e => e.TotalMas)
                .HasComment("(754) Total  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_mas");
            entity.Property(e => e.TotalMenos)
                .HasComment("(760) Total  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_menos");
            entity.Property(e => e.TotalMercDisp)
                .HasComment("(716) Total Mercancia disponible (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_merc_disp");
            entity.Property(e => e.TotalPerdiTarfN2)
                .HasComment("(193)Total pérdidas Fuente territorial con Tarifa No.2 (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_perdi_tarf_n2");
            entity.Property(e => e.TotalPerdiTarfN3)
                .HasComment("(194) Total pérdidas Fuente territorial con Tarifa No.3 (Pérdidas de Años anterirores de compensación: fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_perdi_tarf_n3");
            entity.Property(e => e.TotalReajInfEjer)
                .HasComment("Total Reajuste Por Inflación del ejercicio")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_reaj_inf_ejer");
            entity.Property(e => e.TotalReajuXInfla1)
                .HasComment("(916) Total Reajuste por Inflación (Activos No Monetarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_reaju_x_infla1");
            entity.Property(e => e.TotalReajuXInfla2)
                .HasComment("(936) Total Reajuste por Inflación (Pasivos no monetarios)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_reaju_x_infla2");
            entity.Property(e => e.TotalReajuXInfla3)
                .HasComment("(957) Total Reajuste por Inflación (Patrimonio Neto)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_reaju_x_infla3");
            entity.Property(e => e.TotalRebajas)
                .HasComment("(866) Total Rebajas")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_rebajas");
            entity.Property(e => e.TotalRebajasTr)
                .HasComment("(870) Total Rebajas  (Rebajas del impuesto por translado de exceso de rebajas de años anteriores y por nuevas inversiones hechas en venezuela)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_rebajas_tr");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.Tributo1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("(312) Tributo (Compensaciones con Créditos Propios)")
                .HasColumnName("tributo1");
            entity.Property(e => e.Tributo2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("(317) Tributo (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnName("tributo2");
            entity.Property(e => e.Tributo3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("(323) Tributo  (Compensaciones con Créditos Adquiridos (Cesion))")
                .HasColumnName("tributo3");
            entity.Property(e => e.UtiliAjusInfla)
                .HasComment("(753) Utilidad ajuste Por Inflación  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("utili_ajus_infla");
            entity.Property(e => e.UtiliOPerdidaFiscal)
                .HasComment("(785) Utilidad o Pérdida Fiscal (Estado Demostrativo de Ingresos, costos, Gastos y conciliacion fiscal de Rentas: Fuente Extraterritorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("utili_o_perdida_fiscal");
            entity.Property(e => e.UtiliPerdiFiscal)
                .HasComment("(761) Utilidad o Perdida fiscal  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("utili_perdi_fiscal");
            entity.Property(e => e.UtilidadPerdida)
                .HasComment("(744) Utilidad o Pérdida del Ejercicio contable  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("utilidad_perdida");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");
            entity.Property(e => e.VentasBrutSecPri)
                .HasComment("(703) Ventas Brutas al sector Privado (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ventas_brut_sec_pri");
            entity.Property(e => e.VentasBrutSecPub)
                .HasComment("(702)Ventas Brutas al sector Publico  (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ventas_brut_sec_pub");
            entity.Property(e => e.VentasInmCred)
                .HasComment("(704) Venta de Inmuebles (Estado Demostrativo de ingresos, Costos, Gastos y Conciliación Fiscal de Rentas:Fuente Territorial)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ventas_inm_cred");
            entity.Property(e => e.ZonPos)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Zona Postal")
                .HasColumnName("zon_pos");
        });

        modelBuilder.Entity<ScpfisEpj28>(entity =>
        {
            entity.HasKey(e => e.CoPlan).HasName("PK_scpfisEPJ28_1");

            entity.ToTable("scpfisEPJ28");

            entity.Property(e => e.CoPlan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la planilla")
                .HasColumnName("co_plan");
            entity.Property(e => e.ActEco)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("act_eco");
            entity.Property(e => e.AnhoEjerImpPagExcAnt1)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- ejercicio(245)")
                .HasColumnName("anho_ejer_imp_pag_exc_ant1");
            entity.Property(e => e.AnhoEjerImpPagExcAnt2)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- ejercicio(246)")
                .HasColumnName("anho_ejer_imp_pag_exc_ant2");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.Cancelado).HasColumnName("cancelado");
            entity.Property(e => e.CiCont)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ci_cont");
            entity.Property(e => e.CiRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ci_rl");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ciudad");
            entity.Property(e => e.CiudadRl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ciudad_rl");
            entity.Property(e => e.CoCiiu)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_ciiu");
            entity.Property(e => e.CoGeo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_geo");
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
            entity.Property(e => e.CpcCont)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cpc_cont");
            entity.Property(e => e.CrediEjer)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("credi_ejer");
            entity.Property(e => e.Crediae)
                .HasComment("Crédito de impuestos a los activos empresariales aplicables en el ejercicio (243)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("crediae");
            entity.Property(e => e.DesPlan)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción de la planilla")
                .HasColumnName("des_plan");
            entity.Property(e => e.DiaPlzoPago).HasColumnName("dia_plzo_pago");
            entity.Property(e => e.DirFis)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("Dirección o domicilio fiscal del contribuyente(06)")
                .HasColumnName("dir_fis");
            entity.Property(e => e.DirFisRl)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("dir_fis_rl");
            entity.Property(e => e.Ejercicio1)
                .HasComment("Ejercicio (313)")
                .HasColumnType("smalldatetime")
                .HasColumnName("ejercicio1");
            entity.Property(e => e.Ejercicio2)
                .HasComment("Ejercicio (318)")
                .HasColumnType("smalldatetime")
                .HasColumnName("ejercicio2");
            entity.Property(e => e.Ejercicio3)
                .HasComment("Ejercicio (324)")
                .HasColumnType("smalldatetime")
                .HasColumnName("ejercicio3");
            entity.Property(e => e.EnrqGlobNetoEsperExtraT2)
                .HasComment("Enriquecimiento neto estimado extra territorial - Tarifa 2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_glob_neto_esper_extra_t2");
            entity.Property(e => e.EnrqGlobNetoEsperExtraT3)
                .HasComment("Enriquecimiento neto estimado extra territorial - Tarifa 3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_glob_neto_esper_extra_t3");
            entity.Property(e => e.EnrqGlobNetoExtraT2)
                .HasComment("Enriquecimiento neto extra territorial - Tarifa 2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_glob_neto_extra_t2");
            entity.Property(e => e.EnrqGlobNetoExtraT3)
                .HasComment("Enriquecimiento neto extra territorial - Tarifa 3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_glob_neto_extra_t3");
            entity.Property(e => e.EnrqGlobNetoT2)
                .HasComment("Enriquecimiento neto territorial - Tarifa 2")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_glob_neto_t2");
            entity.Property(e => e.EnrqGlobNetoT3)
                .HasComment("Enriquecimiento neto territorial - Tarifa 3")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_glob_neto_t3");
            entity.Property(e => e.EnrqNetoEsperT2)
                .HasComment("Fuente territorial: Enriquecimiento Neto - Gravable con tarifa 2(181)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_neto_esper_t2");
            entity.Property(e => e.EnrqNetoEsperT3)
                .HasComment("Fuente territorial: Enriquecimiento Neto - Gravable con tarifa 3(182)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("enrq_neto_esper_t3");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.EstadoRl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado_rl");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecCancel)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_cancel");
            entity.Property(e => e.FecDecImpPagExcAnt1)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- fecha(245)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_dec_imp_pag_exc_ant1");
            entity.Property(e => e.FecDecImpPagExcAnt2)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- fecha(246)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_dec_imp_pag_exc_ant2");
            entity.Property(e => e.FecDeclAnt)
                .HasComment("Fecha de la declaración anterior")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_decl_ant");
            entity.Property(e => e.FecEjerGvbD)
                .HasComment("Fecha de inicio del ejercicio gravable(15)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_gvb_d");
            entity.Property(e => e.FecEjerGvbH)
                .HasComment("Fecha de culminación del ejercicio gravable(16)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_gvb_h");
            entity.Property(e => e.FecEjerPerAnt1D)
                .HasComment("Fecha de inicio del ejercicio(190)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_per_ant1_d");
            entity.Property(e => e.FecEjerPerAnt1H)
                .HasComment("Fecha de culminación del ejercicio(190)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_per_ant1_h");
            entity.Property(e => e.FecEjerPerAnt2D)
                .HasComment("Fecha de inicio del ejercicio(196)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_per_ant2_d");
            entity.Property(e => e.FecEjerPerAnt2H)
                .HasComment("Fecha de culminación del ejercicio(196)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_per_ant2_h");
            entity.Property(e => e.FecEjerPerAnt3D)
                .HasComment("Fecha de inicio del ejercicio(197)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_per_ant3_d");
            entity.Property(e => e.FecEjerPerAnt3H)
                .HasComment("Fecha de culminación del ejercicio(197)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_per_ant3_h");
            entity.Property(e => e.FecEmisPlan)
                .HasComment("Fecha de emisión de la planilla")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis_plan");
            entity.Property(e => e.FecExcImpAe1D)
                .HasComment("Excedente Impuestos de Activos Empresariales-ejercicio(167)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_exc_imp_ae1_d");
            entity.Property(e => e.FecExcImpAe1H)
                .HasComment("Excedente Impuestos de Activos Empresariales-ejercicio(167)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_exc_imp_ae1_h");
            entity.Property(e => e.FecExcImpAe2D)
                .HasComment("Excedente Impuestos de Activos Empresariales-ejercicio(165)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_exc_imp_ae2_d");
            entity.Property(e => e.FecExcImpAe2H)
                .HasComment("Excedente Impuestos de Activos Empresariales-ejercicio(165)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_exc_imp_ae2_h");
            entity.Property(e => e.FecExcImpAe3D)
                .HasComment("Excedente Impuestos de Activos Empresariales-ejercicio(166)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_exc_imp_ae3_d");
            entity.Property(e => e.FecExcImpAe3H)
                .HasComment("Excedente Impuestos de Activos Empresariales-ejercicio(166)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_exc_imp_ae3_h");
            entity.Property(e => e.FecGvbAntD)
                .HasComment("Fecha de inicio del ejercicio gravable anterior")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_gvb_ant_d");
            entity.Property(e => e.FecGvbAntH)
                .HasComment("Fecha de culminación del ejercicio gravable anterior")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_gvb_ant_h");
            entity.Property(e => e.FecResol)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_resol");
            entity.Property(e => e.Fecha1)
                .HasComment("Fecha (329)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha1");
            entity.Property(e => e.Fecha2)
                .HasComment("Fecha (334)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha2");
            entity.Property(e => e.Fecha3)
                .HasComment("Fecha (339)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha3");
            entity.Property(e => e.Fecha4)
                .HasComment("Fecha (344)")
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha4");
            entity.Property(e => e.IdhActApppIa)
                .HasComment("Actividades agricolas, pecuarias, pesqueras o piscicolas-Inversión Anterior(842)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_act_appp_ia");
            entity.Property(e => e.IdhActApppIe)
                .HasComment("Actividades agricolas, pecuarias, pesqueras o piscicolas-Inversión Estimada(843)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_act_appp_ie");
            entity.Property(e => e.IdhActApppRi)
                .HasComment("Actividades agricolas, pecuarias, pesqueras o piscicolas-Rebajas Impuestos(844)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_act_appp_ri");
            entity.Property(e => e.IdhActIatIa)
                .HasComment("Actividades industriales, agroindustriales y turisticas - Inversión Anterior(831)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_act_iat_ia");
            entity.Property(e => e.IdhActIatIe)
                .HasComment("Actividades industriales, agroindustriales y turisticas - Inversión Estimada(832)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_act_iat_ie");
            entity.Property(e => e.IdhActIatRi)
                .HasComment("Actividades industriales, agroindustriales y turisticas -Rebajas Impuestos(833)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_act_iat_ri");
            entity.Property(e => e.IdhExeRebAntIa)
                .HasComment("Excedente de rebajas de años anteriores-Inversión Anterior(820)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_exe_reb_ant_ia");
            entity.Property(e => e.IdhExeRebAntIe)
                .HasComment("Excedente de rebajas de años anteriores-Inversión Estimada(821)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_exe_reb_ant_ie");
            entity.Property(e => e.IdhExeRebAntRi)
                .HasComment("Excedente de rebajas de años anteriores-Rebajas Impuestos(822)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("idh_exe_reb_ant_ri");
            entity.Property(e => e.ImhcExeRebAntIa)
                .HasComment("Inversión de actividades de minas, hidrocarburos y conexas Excedente Anios Anteriores-Inversión Anterior(701)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imhc_exe_reb_ant_ia");
            entity.Property(e => e.ImhcExeRebAntIe)
                .HasComment("Inversión de actividades de minas, hidrocarburos y conexas Excedente Anios Anteriores-Inversión Estimada(702)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imhc_exe_reb_ant_ie");
            entity.Property(e => e.ImhcExeRebAntRi)
                .HasComment("Inversión de actividades de minas, hidrocarburos y conexas Excedente Anios Anteriores - Rebajas Impuestos(703)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imhc_exe_reb_ant_ri");
            entity.Property(e => e.ImhcNuevInvIa)
                .HasComment("Inversión de actividades de minas, hidrocarburos y conexas, Nuevas Inversiones- Inversión Anteriores(704)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imhc_nuev_inv_ia");
            entity.Property(e => e.ImhcNuevInvIe)
                .HasComment("Inversión de actividades de minas, hidrocarburos y conexas, Nuevas Inversiones- Inversión Estimada(705)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imhc_nuev_inv_ie");
            entity.Property(e => e.ImhcNuevInvRi)
                .HasComment("Inversión de actividades de minas, hidrocarburos y conexas, Nuevas Inversiones- Rebajas Impuestos(706)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imhc_nuev_inv_ri");
            entity.Property(e => e.ImpDeter)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_deter");
            entity.Property(e => e.ImpPagExceACompenIap)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exce_a_compen_iap");
            entity.Property(e => e.ImpPagExceACompenIpp)
                .HasComment("Compensación(356)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exce_a_compen_ipp");
            entity.Property(e => e.ImpPagExceNocompen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exce_nocompen");
            entity.Property(e => e.ImpPagExces)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_pag_exces");
            entity.Property(e => e.ImpRetAnt)
                .HasComment("Total impuestos retenidos hasta el mes anterior al plazo para declarar(221)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("imp_ret_ant");
            entity.Property(e => e.Impxpagar)
                .HasComment("Impuesto pagado en exceso a compensar(249)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("impxpagar");
            entity.Property(e => e.Monto1)
                .HasComment("Monto (314)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto1");
            entity.Property(e => e.Monto2)
                .HasComment("Monto (319)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto2");
            entity.Property(e => e.Monto3)
                .HasComment("Monto (325)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto3");
            entity.Property(e => e.Monto4)
                .HasComment("Monto (330)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto4");
            entity.Property(e => e.Monto5)
                .HasComment("Monto (335)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto5");
            entity.Property(e => e.Monto6)
                .HasComment("Monto (340)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto6");
            entity.Property(e => e.Monto7)
                .HasComment("Monto (345)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto7");
            entity.Property(e => e.MontoExcImpAe1)
                .HasComment("Excedente Impuestos de Activos Empresariales-Monto(212)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_exc_imp_ae1");
            entity.Property(e => e.MontoExcImpAe2)
                .HasComment("Excedente Impuestos de Activos Empresariales-Monto(213)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_exc_imp_ae2");
            entity.Property(e => e.MontoExcImpAe3)
                .HasComment("Excedente Impuestos de Activos Empresariales-Monto(214)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_exc_imp_ae3");
            entity.Property(e => e.MontoImpPagExcAnt1)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.-monto(243)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_imp_pag_exc_ant1");
            entity.Property(e => e.MontoImpPagExcAnt2)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.-monto(244)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_imp_pag_exc_ant2");
            entity.Property(e => e.Nit)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("NIT  del contribuyente")
                .HasColumnName("nit");
            entity.Property(e => e.NitRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("nit_rl");
            entity.Property(e => e.NombreCont)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre_cont");
            entity.Property(e => e.NombreRl)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Nombre del apoderado o representante legal")
                .HasColumnName("nombre_rl");
            entity.Property(e => e.NumDeclAnt)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de la declaración anterior")
                .HasColumnName("num_decl_ant");
            entity.Property(e => e.NumDecla1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Número de la declaración (311)")
                .HasColumnName("num_decla1");
            entity.Property(e => e.NumDecla2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Número de la declaración (316)")
                .HasColumnName("num_decla2");
            entity.Property(e => e.NumDecla3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Número de la declaración (322)")
                .HasColumnName("num_decla3");
            entity.Property(e => e.NumPlanExcImpAe1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_plan_exc_imp_ae1");
            entity.Property(e => e.NumPlanExcImpAe2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_plan_exc_imp_ae2");
            entity.Property(e => e.NumPlanExcImpAe3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_plan_exc_imp_ae3");
            entity.Property(e => e.NumPlanImpPagExcAnt1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- Número planilla(245)")
                .HasColumnName("num_plan_imp_pag_exc_ant1");
            entity.Property(e => e.NumPlanImpPagExcAnt2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Impuestos pagados en exceso en Ejerc. Anteriores no comp. ni reint.- Número planilla(246)")
                .HasColumnName("num_plan_imp_pag_exc_ant2");
            entity.Property(e => e.NumPlanilla)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Número de la planilla(07)")
                .HasColumnName("num_planilla");
            entity.Property(e => e.NumPorcionD)
                .HasComment("Número de la porción a cancelar(21)")
                .HasColumnName("num_porcion_d");
            entity.Property(e => e.NumPorcionH)
                .HasComment("Número total de porciones en la que se va a cancelar el tributo(21)")
                .HasColumnName("num_porcion_h");
            entity.Property(e => e.NumResol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_resol");
            entity.Property(e => e.NumResol1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de la resolución (328)")
                .HasColumnName("num_resol1");
            entity.Property(e => e.NumResol2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de la resolución (333)")
                .HasColumnName("num_resol2");
            entity.Property(e => e.NumResol3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de la resolución (338)")
                .HasColumnName("num_resol3");
            entity.Property(e => e.NumResol4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de la resolución (343)")
                .HasColumnName("num_resol4");
            entity.Property(e => e.OtrasReb)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("otras_reb");
            entity.Property(e => e.Pagar301010102)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010102");
            entity.Property(e => e.Pagar301010103)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010103");
            entity.Property(e => e.Pagar301010107)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010107");
            entity.Property(e => e.Pagar301010108)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010108");
            entity.Property(e => e.Pagar301010111)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pagar_301010111");
            entity.Property(e => e.PagoBonoDpn)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_bono_dpn");
            entity.Property(e => e.PagoBonoExp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_bono_exp");
            entity.Property(e => e.PagoCertTrib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_cert_trib");
            entity.Property(e => e.PagoCheqGer)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_cheq_ger");
            entity.Property(e => e.PagoEfectivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_efectivo");
            entity.Property(e => e.PerAnt1T2)
                .HasComment("Fuente territorial: Perdida de años anteriores - Gravable con tarifa 2(173)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("per_ant1_t2");
            entity.Property(e => e.PerAnt1T3)
                .HasComment("Fuente territorial: Perdida de años anteriores - Gravable con tarifa 3 (174)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("per_ant1_t3");
            entity.Property(e => e.PerAnt2T2)
                .HasComment("Fuente extra territorial: Enriquecimiento Neto o Perdida Fiscal - Gravable con tarifa 2 (401)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("per_ant2_t2");
            entity.Property(e => e.PerAnt2T3)
                .HasComment("Fuente extra territorial: Enriquecimiento Neto o Perdida Fiscal - Gravable con tarifa 3 (406)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("per_ant2_t3");
            entity.Property(e => e.PerAnt3T2)
                .HasComment("Perdida de anhos anteriores pendientes de compensación- Tarifa 2 (168)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("per_ant3_t2");
            entity.Property(e => e.PerAnt3T3)
                .HasComment("Perdida de anhos anteriores pendientes de compensación- Tarifa 3 (159)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("per_ant3_t3");
            entity.Property(e => e.PorAntInmb)
                .HasComment("Anticipo por enajenación de inmuebles(280)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("por_ant_inmb");
            entity.Property(e => e.PorImpGvbT2)
                .HasComment("75% del impuesto determinado en 6 - Tarifa 2 (183)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("por_imp_gvb_t2");
            entity.Property(e => e.PorImpGvbT3)
                .HasComment("96% del impuesto determinado en 6 - Tarifa 3 (184)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("por_imp_gvb_t3");
            entity.Property(e => e.PorImpPag)
                .HasComment("Impuesto pagado en declaración sustituida planilla N°(233)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("por_imp_pag");
            entity.Property(e => e.RazSoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Razón Social del contribuyente (01)")
                .HasColumnName("raz_soc");
            entity.Property(e => e.RentExe).HasColumnName("rent_exe");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Rif)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("RIF  del contribuyente(03)")
                .HasColumnName("rif");
            entity.Property(e => e.RifCedente1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("RIF cedente(315)")
                .HasColumnName("rif_cedente1");
            entity.Property(e => e.RifCedente2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("RIF cedente(321)")
                .HasColumnName("rif_cedente2");
            entity.Property(e => e.RifCedente3)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("RIF cedente(327)")
                .HasColumnName("rif_cedente3");
            entity.Property(e => e.RifCedente4)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("RIF cedente(332)")
                .HasColumnName("rif_cedente4");
            entity.Property(e => e.RifCedente5)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("RIF cedente(337)")
                .HasColumnName("rif_cedente5");
            entity.Property(e => e.RifCedente6)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("RIF cedente(342)")
                .HasColumnName("rif_cedente6");
            entity.Property(e => e.RifRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasComment("RIF del apoderado o representante legal")
                .HasColumnName("rif_rl");
            entity.Property(e => e.SocLuc).HasColumnName("soc_luc");
            entity.Property(e => e.Telefono)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.TipoPer).HasColumnName("tipo_per");
            entity.Property(e => e.TipoRes1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Tipo de Resolución(326)")
                .HasColumnName("tipo_res1");
            entity.Property(e => e.TipoRes2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Tipo de Resolución(331)")
                .HasColumnName("tipo_res2");
            entity.Property(e => e.TipoRes3)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Tipo de Resolución(336)")
                .HasColumnName("tipo_res3");
            entity.Property(e => e.TipoRes4)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Tipo de Resolución(341)")
                .HasColumnName("tipo_res4");
            entity.Property(e => e.TipoSoc).HasColumnName("tipo_soc");
            entity.Property(e => e.TotalImpPagExceSincompenIap)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pag_exce_sincompen_iap");
            entity.Property(e => e.TotalImpPagExceSincompenIpp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pag_exce_sincompen_ipp");
            entity.Property(e => e.TotalImpPagarDespComp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_imp_pagar_desp_comp");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.Tributo1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Tributo (312)")
                .HasColumnName("tributo1");
            entity.Property(e => e.Tributo2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Tributo (317)")
                .HasColumnName("tributo2");
            entity.Property(e => e.Tributo3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("Tributo (323)")
                .HasColumnName("tributo3");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasComment("Uso interno para manejo de concurrencia")
                .HasColumnName("validador");
            entity.Property(e => e.ZonPos)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("zon_pos");
        });

        modelBuilder.Entity<ScpfisRar23>(entity =>
        {
            entity.HasKey(e => e.CoPlan);

            entity.ToTable("scpfisRAR23");

            entity.Property(e => e.CoPlan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_plan");
            entity.Property(e => e.CAcMerCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mer_cos_neto_lib");
            entity.Property(e => e.CAcMerIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mer_inc_val");
            entity.Property(e => e.CAcMerValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mer_val_ajus_activo");
            entity.Property(e => e.CAcMpCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mp_cos_neto_lib");
            entity.Property(e => e.CAcMpIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mp_inc_val");
            entity.Property(e => e.CAcMpValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mp_val_ajus_activo");
            entity.Property(e => e.CAcMptCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mpt_cos_neto_lib");
            entity.Property(e => e.CAcMptIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mpt_inc_val");
            entity.Property(e => e.CAcMptValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mpt_val_ajus_activo");
            entity.Property(e => e.CAcMtCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mt_cos_neto_lib");
            entity.Property(e => e.CAcMtIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mt_inc_val");
            entity.Property(e => e.CAcMtValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_mt_val_ajus_activo");
            entity.Property(e => e.CAcOtrosCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_otros_cos_neto_lib");
            entity.Property(e => e.CAcOtrosIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_otros_inc_val");
            entity.Property(e => e.CAcOtrosValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_otros_val_ajus_activo");
            entity.Property(e => e.CAcPpCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_pp_cos_neto_lib");
            entity.Property(e => e.CAcPpIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_pp_inc_val");
            entity.Property(e => e.CAcPpValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_pp_val_ajus_activo");
            entity.Property(e => e.CAcPtCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_pt_cos_neto_lib");
            entity.Property(e => e.CAcPtIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_pt_inc_val");
            entity.Property(e => e.CAcPtValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ac_pt_val_ajus_activo");
            entity.Property(e => e.CAeInvmeCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_invme_cos_neto_lib");
            entity.Property(e => e.CAeInvmeIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_invme_inc_val");
            entity.Property(e => e.CAeInvmeValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_invme_val_ajus_activo");
            entity.Property(e => e.CAeInvprCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_invpr_cos_neto_lib");
            entity.Property(e => e.CAeInvprIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_invpr_inc_val");
            entity.Property(e => e.CAeInvprValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_invpr_val_ajus_activo");
            entity.Property(e => e.CAeOtrosCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_otros_cos_neto_lib");
            entity.Property(e => e.CAeOtrosIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_otros_inc_val");
            entity.Property(e => e.CAeOtrosValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ae_otros_val_ajus_activo");
            entity.Property(e => e.CAfdHerCantidad).HasColumnName("c_afd_her_cantidad");
            entity.Property(e => e.CAfdHerCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_her_cos_neto_lib");
            entity.Property(e => e.CAfdHerCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_her_costo_hist");
            entity.Property(e => e.CAfdHerValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_her_val_ajus_activo");
            entity.Property(e => e.CAfdHerValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_her_valor_axi");
            entity.Property(e => e.CAfdInmCantidad).HasColumnName("c_afd_inm_cantidad");
            entity.Property(e => e.CAfdInmCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_inm_cos_neto_lib");
            entity.Property(e => e.CAfdInmCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_inm_costo_hist");
            entity.Property(e => e.CAfdInmValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_inm_val_ajus_activo");
            entity.Property(e => e.CAfdInmValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_inm_valor_axi");
            entity.Property(e => e.CAfdInsCantidad).HasColumnName("c_afd_ins_cantidad");
            entity.Property(e => e.CAfdInsCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_ins_cos_neto_lib");
            entity.Property(e => e.CAfdInsCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_ins_costo_hist");
            entity.Property(e => e.CAfdInsValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_ins_val_ajus_activo");
            entity.Property(e => e.CAfdInsValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_ins_valor_axi");
            entity.Property(e => e.CAfdMaqCantidad).HasColumnName("c_afd_maq_cantidad");
            entity.Property(e => e.CAfdMaqCosNetLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_maq_cos_net_lib");
            entity.Property(e => e.CAfdMaqCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_maq_costo_hist");
            entity.Property(e => e.CAfdMaqValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_maq_val_ajus_activo");
            entity.Property(e => e.CAfdMaqValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_maq_valor_axi");
            entity.Property(e => e.CAfdMeCantidad).HasColumnName("c_afd_me_cantidad");
            entity.Property(e => e.CAfdMeCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_me_cos_neto_lib");
            entity.Property(e => e.CAfdMeCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_me_costo_hist");
            entity.Property(e => e.CAfdMeValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_me_val_ajus_activo");
            entity.Property(e => e.CAfdMeValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_me_valor_axi");
            entity.Property(e => e.CAfdOtrosCantidad).HasColumnName("c_afd_otros_cantidad");
            entity.Property(e => e.CAfdOtrosCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_otros_cos_neto_lib");
            entity.Property(e => e.CAfdOtrosCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_otros_costo_hist");
            entity.Property(e => e.CAfdOtrosValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_otros_val_ajus_activo");
            entity.Property(e => e.CAfdOtrosValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_otros_valor_axi");
            entity.Property(e => e.CAfdVehCantidad).HasColumnName("c_afd_veh_cantidad");
            entity.Property(e => e.CAfdVehCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_veh_cos_neto_lib");
            entity.Property(e => e.CAfdVehCostoHist)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_veh_costo_hist");
            entity.Property(e => e.CAfdVehValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_veh_val_ajus_activo");
            entity.Property(e => e.CAfdVehValorAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afd_veh_valor_axi");
            entity.Property(e => e.CAfndTerrCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afnd_terr_cos_neto_lib");
            entity.Property(e => e.CAfndTerrIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afnd_terr_inc_val");
            entity.Property(e => e.CAfndTerrValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_afnd_terr_val_ajus_activo");
            entity.Property(e => e.CAiCmCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_cm_cos_neto_lib");
            entity.Property(e => e.CAiCmIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_cm_inc_val");
            entity.Property(e => e.CAiCmValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_cm_val_ajus_activo");
            entity.Property(e => e.CAiDfCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_df_cos_neto_lib");
            entity.Property(e => e.CAiDfIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_df_inc_val");
            entity.Property(e => e.CAiDfValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_df_val_ajus_activo");
            entity.Property(e => e.CAiDmCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_dm_cos_neto_lib");
            entity.Property(e => e.CAiDmIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_dm_inc_val");
            entity.Property(e => e.CAiDmValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_dm_val_ajus_activo");
            entity.Property(e => e.CAiOtrosCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_otros_cos_neto_lib");
            entity.Property(e => e.CAiOtrosIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_otros_inc_val");
            entity.Property(e => e.CAiOtrosValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_otros_val_ajus_activo");
            entity.Property(e => e.CAiPiCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_pi_cos_neto_lib");
            entity.Property(e => e.CAiPiIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_pi_inc_val");
            entity.Property(e => e.CAiPiValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("c_ai_pi_val_ajus_activo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("campo8");
            entity.Property(e => e.Cancelada).HasColumnName("cancelada");
            entity.Property(e => e.CiRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ci_rl");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ciudad");
            entity.Property(e => e.CiudadRl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ciudad_rl");
            entity.Property(e => e.CoGeo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("co_geo");
            entity.Property(e => e.CoPlanunicocue)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("co_planunicocue");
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
            entity.Property(e => e.DDomeCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_dome_cos_neto_lib");
            entity.Property(e => e.DDomeIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_dome_inc_val");
            entity.Property(e => e.DDomeValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_dome_val_ajus_activo");
            entity.Property(e => e.DDoprCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_dopr_cos_neto_lib");
            entity.Property(e => e.DDoprIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_dopr_inc_val");
            entity.Property(e => e.DDoprValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_dopr_val_ajus_activo");
            entity.Property(e => e.DOtrosCosNetoLib)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_otros_cos_neto_lib");
            entity.Property(e => e.DOtrosIncVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_otros_inc_val");
            entity.Property(e => e.DOtrosValAjusActivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("d_otros_val_ajus_activo");
            entity.Property(e => e.DenomComercial)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("denom_comercial");
            entity.Property(e => e.DesPlan)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("des_plan");
            entity.Property(e => e.DiaPlazoPago).HasColumnName("dia_plazo_pago");
            entity.Property(e => e.DirFis)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("dir_fis");
            entity.Property(e => e.DirFisRl)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("dir_fis_rl");
            entity.Property(e => e.EDisPatNeto)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("e_dis_pat_neto");
            entity.Property(e => e.EIncPatNeto)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("e_inc_pat_neto");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.EstadoRl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado_rl");
            entity.Property(e => e.Extension)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("extension");
            entity.Property(e => e.FCantidadCompensar)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("f_cantidad_compensar");
            entity.Property(e => e.FCantidadPagar)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("f_cantidad_pagar");
            entity.Property(e => e.FMontoPagDeclSustituida)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("f_monto_pag_decl_sustituida");
            entity.Property(e => e.FTotalValAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("f_total_val_axi");
            entity.Property(e => e.FeUsIn)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecCancel)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_cancel");
            entity.Property(e => e.FecEjerGvbD)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_gvb_d");
            entity.Property(e => e.FecEjerGvbH)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ejer_gvb_h");
            entity.Property(e => e.FecEmis)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.FecFinPerPag)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_fin_per_pag");
            entity.Property(e => e.FecIniPerPag)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ini_per_pag");
            entity.Property(e => e.FecModificativa)
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_modificativa");
            entity.Property(e => e.ICiPn)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("i_ci_pn");
            entity.Property(e => e.IEstCivilPn).HasColumnName("i_est_civil_pn");
            entity.Property(e => e.IFecNacPn)
                .HasColumnType("smalldatetime")
                .HasColumnName("i_fec_nac_pn");
            entity.Property(e => e.INacionalidadPn).HasColumnName("i_nacionalidad_pn");
            entity.Property(e => e.INumPasaportePn)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("i_num_pasaporte_pn");
            entity.Property(e => e.IResPaisPn).HasColumnName("i_res_pais_pn");
            entity.Property(e => e.IRif1)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("i_rif1");
            entity.Property(e => e.IRif2)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("i_rif2");
            entity.Property(e => e.IRif3)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("i_rif3");
            entity.Property(e => e.IRmCiudad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("i_rm_ciudad");
            entity.Property(e => e.IRmDomiciliadoPais).HasColumnName("i_rm_domiciliado_pais");
            entity.Property(e => e.IRmFecConstitucion)
                .HasColumnType("smalldatetime")
                .HasColumnName("i_rm_fec_constitucion");
            entity.Property(e => e.IRmFecIniAct)
                .HasColumnType("smalldatetime")
                .HasColumnName("i_rm_fec_ini_act");
            entity.Property(e => e.IRmFecReg)
                .HasColumnType("smalldatetime")
                .HasColumnName("i_rm_fec_reg");
            entity.Property(e => e.IRmNacionalidad).HasColumnName("i_rm_nacionalidad");
            entity.Property(e => e.IRmNumReg)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("i_rm_num_reg");
            entity.Property(e => e.IRmOficReg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("i_rm_ofic_reg");
            entity.Property(e => e.ITipoSoc).HasColumnName("i_tipo_soc");
            entity.Property(e => e.IiApCantAccionesPref1).HasColumnName("ii_ap_cant_acciones_pref_1");
            entity.Property(e => e.IiApCantAccionesPref2).HasColumnName("ii_ap_cant_acciones_pref_2");
            entity.Property(e => e.IiApCantAccionesPref3).HasColumnName("ii_ap_cant_acciones_pref_3");
            entity.Property(e => e.IiApCantAccionesPref4).HasColumnName("ii_ap_cant_acciones_pref_4");
            entity.Property(e => e.IiApCantAccionesPref5).HasColumnName("ii_ap_cant_acciones_pref_5");
            entity.Property(e => e.IiApCantAccionesPref6).HasColumnName("ii_ap_cant_acciones_pref_6");
            entity.Property(e => e.IiApCiRif1)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ii_ap_ci_rif_1");
            entity.Property(e => e.IiApCiRif2)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ii_ap_ci_rif_2");
            entity.Property(e => e.IiApCiRif3)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ii_ap_ci_rif_3");
            entity.Property(e => e.IiApCiRif4)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ii_ap_ci_rif_4");
            entity.Property(e => e.IiApCiRif5)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ii_ap_ci_rif_5");
            entity.Property(e => e.IiApCiRif6)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ii_ap_ci_rif_6");
            entity.Property(e => e.IiApNombre1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ii_ap_nombre_1");
            entity.Property(e => e.IiApNombre2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ii_ap_nombre_2");
            entity.Property(e => e.IiApNombre3)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ii_ap_nombre_3");
            entity.Property(e => e.IiApNombre4)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ii_ap_nombre_4");
            entity.Property(e => e.IiApNombre5)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ii_ap_nombre_5");
            entity.Property(e => e.IiApNombre6)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ii_ap_nombre_6");
            entity.Property(e => e.IiApPorcentaje1)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_ap_porcentaje_1");
            entity.Property(e => e.IiApPorcentaje2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_ap_porcentaje_2");
            entity.Property(e => e.IiApPorcentaje3)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_ap_porcentaje_3");
            entity.Property(e => e.IiApPorcentaje4)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_ap_porcentaje_4");
            entity.Property(e => e.IiApPorcentaje5)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_ap_porcentaje_5");
            entity.Property(e => e.IiApPorcentaje6)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_ap_porcentaje_6");
            entity.Property(e => e.IiApTotalAcciones1).HasColumnName("ii_ap_total_acciones_1");
            entity.Property(e => e.IiApTotalAcciones2).HasColumnName("ii_ap_total_acciones_2");
            entity.Property(e => e.IiApTotalAcciones3).HasColumnName("ii_ap_total_acciones_3");
            entity.Property(e => e.IiApTotalAcciones4).HasColumnName("ii_ap_total_acciones_4");
            entity.Property(e => e.IiApTotalAcciones5).HasColumnName("ii_ap_total_acciones_5");
            entity.Property(e => e.IiApTotalAcciones6).HasColumnName("ii_ap_total_acciones_6");
            entity.Property(e => e.IiEActCom).HasColumnName("ii_e_act_com");
            entity.Property(e => e.IiEActEco1)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("ii_e_act_eco_1");
            entity.Property(e => e.IiEActEco2)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("ii_e_act_eco_2");
            entity.Property(e => e.IiEAgentePercepcion).HasColumnName("ii_e_agente_percepcion");
            entity.Property(e => e.IiEAgenteRetencion).HasColumnName("ii_e_agente_retencion");
            entity.Property(e => e.IiECoCiiu1)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ii_e_co_ciiu_1");
            entity.Property(e => e.IiECoCiiu2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ii_e_co_ciiu_2");
            entity.Property(e => e.IiENacionalidad).HasColumnName("ii_e_nacionalidad");
            entity.Property(e => e.IiEOperaciones).HasColumnName("ii_e_operaciones");
            entity.Property(e => e.IiETipoAct)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("ii_e_tipo_act");
            entity.Property(e => e.IiFCantAccionesCom).HasColumnName("ii_f_cant_acciones_com");
            entity.Property(e => e.IiFCantAccionesPref).HasColumnName("ii_f_cant_acciones_pref");
            entity.Property(e => e.IiFCantAccionistas).HasColumnName("ii_f_cant_accionistas");
            entity.Property(e => e.IiFCapAntAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_f_cap_ant_axi");
            entity.Property(e => e.IiFCapDespAxi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_f_cap_desp_axi");
            entity.Property(e => e.IiFPagado)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_f_pagado");
            entity.Property(e => e.IiFSuscrito)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ii_f_suscrito");
            entity.Property(e => e.IiiContCi)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("iii_cont_ci");
            entity.Property(e => e.IiiContCpc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("iii_cont_cpc");
            entity.Property(e => e.IiiContNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_cont_nombre");
            entity.Property(e => e.IiiOepCodPos1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("iii_oep_cod_pos_1");
            entity.Property(e => e.IiiOepCodPos2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("iii_oep_cod_pos_2");
            entity.Property(e => e.IiiOepDenomCom1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("iii_oep_denom_com_1");
            entity.Property(e => e.IiiOepDenomCom2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("iii_oep_denom_com_2");
            entity.Property(e => e.IiiOepDirFis1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("iii_oep_dir_fis_1");
            entity.Property(e => e.IiiOepDirFis2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("iii_oep_dir_fis_2");
            entity.Property(e => e.IiiOepTelefono1)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("iii_oep_telefono_1");
            entity.Property(e => e.IiiOepTelefono2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("iii_oep_telefono_2");
            entity.Property(e => e.IiiPoeCargo1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_cargo_1");
            entity.Property(e => e.IiiPoeCargo2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_cargo_2");
            entity.Property(e => e.IiiPoeCargo3)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_cargo_3");
            entity.Property(e => e.IiiPoeCargo4)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_cargo_4");
            entity.Property(e => e.IiiPoeCargo5)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_cargo_5");
            entity.Property(e => e.IiiPoeCi1)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("iii_poe_ci_1");
            entity.Property(e => e.IiiPoeCi2)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("iii_poe_ci_2");
            entity.Property(e => e.IiiPoeCi3)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("iii_poe_ci_3");
            entity.Property(e => e.IiiPoeCi4)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("iii_poe_ci_4");
            entity.Property(e => e.IiiPoeCi5)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("iii_poe_ci_5");
            entity.Property(e => e.IiiPoeNombre1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_nombre_1");
            entity.Property(e => e.IiiPoeNombre2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_nombre_2");
            entity.Property(e => e.IiiPoeNombre3)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_nombre_3");
            entity.Property(e => e.IiiPoeNombre4)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_nombre_4");
            entity.Property(e => e.IiiPoeNombre5)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("iii_poe_nombre_5");
            entity.Property(e => e.MontoIsrpj)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_isrpj");
            entity.Property(e => e.NacionalidadRl).HasColumnName("nacionalidad_rl");
            entity.Property(e => e.Nit)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("nit");
            entity.Property(e => e.NombreRl)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre_rl");
            entity.Property(e => e.NumModificativa)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_modificativa");
            entity.Property(e => e.NumPlanilla)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("num_planilla");
            entity.Property(e => e.NumPorcionD).HasColumnName("num_porcion_d");
            entity.Property(e => e.NumPorcionH).HasColumnName("num_porcion_h");
            entity.Property(e => e.PagoBono)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_bono");
            entity.Property(e => e.PagoCert)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_cert");
            entity.Property(e => e.PagoEfectivo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("pago_efectivo");
            entity.Property(e => e.RazSoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("raz_soc");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("revisado");
            entity.Property(e => e.Rif)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("rif");
            entity.Property(e => e.RifRl)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("rif_rl");
            entity.Property(e => e.Telefono)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.TelefonoRl)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("telefono_rl");
            entity.Property(e => e.TipoPer).HasColumnName("tipo_per");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("trasnfe");
            entity.Property(e => e.Validador)
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("validador");
            entity.Property(e => e.ZonPos)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("zon_pos");
        });

        modelBuilder.Entity<Scpresu>(entity =>
        {
            entity.HasKey(e => new { e.CompNum, e.FecEmis }).HasName("scpresu_fecha_num");

            entity.ToTable("scpresu");

            entity.HasIndex(e => new { e.Anho, e.Mes, e.CompNum }, "IX_scpresu");

            entity.HasIndex(e => e.CompNum, "icomp_num");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.Property(e => e.CompNum)
                .HasComment("Número del comprobante.")
                .HasColumnName("comp_num");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del comprobante.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scpresu__fec_emi__5E0AE686")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.Anho)
                .HasComputedColumnSql("(datepart(year,[fec_emis]))", false)
                .HasComment("Campo calculado (No actualizable) que representa el anio de emision del comprobante.")
                .HasColumnName("anho");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.Descrip)
                .IsUnicode(false)
                .HasComment("Descripción del comprobante.")
                .HasColumnName("descrip");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Mes)
                .HasComputedColumnSql("(datepart(month,[fec_emis]))", false)
                .HasComment("Campo calculado (No actualizable) que representa el mes de emision del comprobante.")
                .HasColumnName("mes");
            entity.Property(e => e.Origen)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Origen. Identificador de que proceso originó el comprobante.(no se encuentra actualmente en uso).")
                .HasColumnName("origen");
            entity.Property(e => e.Procesado)
                .HasComment("Procesado. Identificador de que el registro esta procesado o no.")
                .HasColumnName("procesado");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tipo)
                .HasComment("Tipo de comprobante.(no se encuentra actualmente en uso).")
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
        });

        modelBuilder.Entity<ScrenCo>(entity =>
        {
            entity.HasKey(e => new { e.CompNum, e.FecEmis, e.RengNum }).HasName("scren_co_comp_numr");

            entity.ToTable("scren_co", tb =>
                {
                    tb.HasTrigger("TrigI_scren_co");
                    tb.HasTrigger("TrigU_scren_co");
                });

            entity.HasIndex(e => new { e.CompNum, e.FecEmis }, "IX_scren_co");

            entity.HasIndex(e => new { e.CoCue, e.FecEmis }, "IX_scren_co_1");

            entity.HasIndex(e => e.CoActi, "ico_acti");

            entity.HasIndex(e => e.CoAdi, "ico_adi");

            entity.HasIndex(e => e.CoAdi2, "ico_adi2");

            entity.HasIndex(e => e.CoAdi3, "ico_adi3");

            entity.HasIndex(e => e.CoAux, "ico_aux");

            entity.HasIndex(e => e.CoCen, "ico_cen");

            entity.HasIndex(e => e.CoCont, "ico_cont");

            entity.HasIndex(e => e.CoCue, "ico_cue");

            entity.HasIndex(e => e.CoMone, "ico_mone");

            entity.HasIndex(e => e.CoSucu, "ico_sucu");

            entity.HasIndex(e => e.CompNum, "icomp_num");

            entity.HasIndex(e => e.CuGasto, "icu_gasto");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.HasIndex(e => e.RengNum, "ireng_num");

            entity.HasIndex(e => e.TipoDoc, "itipo_doc");

            entity.HasIndex(e => new { e.FecEmisAju, e.RengNumAju, e.CompNumAju }, "scren_co_comp_numr_aju");

            entity.Property(e => e.CompNum)
                .HasComment("Número del comprobante.")
                .HasColumnName("comp_num");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del comprobante.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scren_co__fec_em__6AFACD50")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón.")
                .HasColumnName("reng_num");
            entity.Property(e => e.AfectaEfectivo)
                .HasComment("Campo lógico que indica si el renglon afecta el flujo de efectivo")
                .HasColumnName("afecta_efectivo");
            entity.Property(e => e.AfectaPm)
                .HasComment("afecta la posición monetaria. Valores: Si/No.")
                .HasDefaultValue(true, "DF_scren_co_afecta_pm")
                .HasColumnName("afecta_pm");
            entity.Property(e => e.Anho)
                .HasComputedColumnSql("(datepart(year,[Fec_Emis]))", true)
                .HasComment("Campo calculado (No actualizable) que representa el anio de emision del comprobante.")
                .HasColumnName("anho");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo8");
            entity.Property(e => e.CoActi)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del activo. Este campo se relaciona a la tabla SCACTIVO  a través de el campo CO_ACTI de la tabla.")
                .HasColumnName("co_acti");
            entity.Property(e => e.CoAdi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo.Este campo se relaciona a la tabla SNTABADI a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi");
            entity.Property(e => e.CoAdi2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo2.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi2");
            entity.Property(e => e.CoAdi3)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo 3.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi3");
            entity.Property(e => e.CoAux)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del auxiliar.Este campo se relaciona a la tabla SCAUXILI  a través de el campo CO_AUX de la tabla.")
                .HasColumnName("co_aux");
            entity.Property(e => e.CoCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de centro de costo.Este campo se relaciona a la tabla SCCENTRO a través de el campo CO_CEN de la tabla.")
                .HasColumnName("co_cen");
            entity.Property(e => e.CoCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("valor del contrato. Por defecto “Todos” y guarda null en el campo.")
                .HasColumnName("co_cont");
            entity.Property(e => e.CoCue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta.Este campo se relaciona a la tabla SCCUENTA a través de el campo CO_CUE de la tabla.")
                .HasColumnName("co_cue");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda.Este campo se relaciona a la tabla SCMONEDA a través de el campo CO_MONE de la tabla.")
                .HasColumnName("co_mone");
            entity.Property(e => e.CoSucu)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("valor de la sucursal. Por defecto “Todos” y guarda null en el campo.")
                .HasColumnName("co_sucu");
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
            entity.Property(e => e.CompNumAju)
                .HasComment("Número de comprobante que generó el ajuste por inflación.")
                .HasColumnName("comp_num_aju");
            entity.Property(e => e.CuGasto)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de gasto.Este campo se relaciona a la tabla SCGASTOS  a través de el campo CU_GASTO de la tabla.")
                .HasColumnName("cu_gasto");
            entity.Property(e => e.Descri)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasComment("Descripción del renglón.")
                .HasColumnName("descri");
            entity.Property(e => e.Docref)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Documento de referencia.Número de documento físico relacionado con el renglón.")
                .HasColumnName("docref");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecDesde)
                .HasComment("Fecha inicio de depreciación. ")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_desde");
            entity.Property(e => e.FecDoc)
                .HasComment("Fecha del documento renglon de comprobante")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_doc");
            entity.Property(e => e.FecEmisAju)
                .HasComment("Fecha del comprobante que generó el ajuste por inflación.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis_aju");
            entity.Property(e => e.FecHasta)
                .HasComment("Fecha fin de depreciación. ")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_hasta");
            entity.Property(e => e.FecIniDep)
                .HasComment("Fecha de Inicio de la depreciación del Activo.")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_ini_dep");
            entity.Property(e => e.Mes)
                .HasComputedColumnSql("(datepart(month,[Fec_Emis]))", true)
                .HasComment("Campo calculado (No actualizable) que representa el mes de emision del comprobante.")
                .HasColumnName("mes");
            entity.Property(e => e.MontoD)
                .HasComment("Monto por el debe del renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_d");
            entity.Property(e => e.MontoDpc)
                .HasComment("Para futuras implementaciones")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_dpc");
            entity.Property(e => e.MontoExcPm)
                .HasComment("Es la diferencia entre el monto del renglón y el monto que afecta la posición monetaria. Por defecto es cero y se actualiza por renglones de comprobantes diario y por el proceso de ajuste tanto para fiscal como para DPC-10. En el caso de ajuste se guarda el monto de exclusión ajustado (Por JCR)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_exc_pm");
            entity.Property(e => e.MontoFis)
                .HasComment("Para futuras implementaciones")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_fis");
            entity.Property(e => e.MontoH)
                .HasComment("Monto por el haber del renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_h");
            entity.Property(e => e.MontoNoEfectivo)
                .HasComment("Es la diferencia entre el monto del renglón y el monto efectivo. Por defecto es cero y se actualiza por renglones de comprobantes diario y por el proceso de ajuste tanto para fiscal como para DPC-10. En el caso de ajuste se guarda el monto no efectivo ajustado (Por JCR)")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_no_efectivo");
            entity.Property(e => e.Regla)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Reglas de integracion")
                .HasColumnName("regla");
            entity.Property(e => e.RengNumAju)
                .HasComment("Número de renglón del comprobante que generó el ajuste por inflación.")
                .HasColumnName("reng_num_aju");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tasa)
                .HasComment("Tasa de cambio.")
                .HasDefaultValue(1m, "DF__scren_co__tasa__7484378A")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa");
            entity.Property(e => e.TipoDoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o  AN(anticipo).")
                .HasDefaultValueSql("(space((1)))", "DF__scren_co__tipo_d__75785BC3")
                .HasColumnName("tipo_doc");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");
            entity.Property(e => e.VarPatri)
                .HasComment("Indica si se modifica el patrimonio neto. Valores: Si/No.")
                .HasColumnName("var_patri");

            entity.HasOne(d => d.CoActiNavigation).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => d.CoActi)
                .HasConstraintName("FK_scren_co_scactivo");

            entity.HasOne(d => d.CoCenNavigation).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => d.CoCen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_co_sccentro");

            entity.HasOne(d => d.CoCueNavigation).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => d.CoCue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_co_sccuenta");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => d.CoMone)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_co_scmoneda");

            entity.HasOne(d => d.CuGastoNavigation).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => d.CuGasto)
                .HasConstraintName("FK_scren_co_scgastos");

            entity.HasOne(d => d.TipoDocNavigation).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => d.TipoDoc)
                .HasConstraintName("FK_scren_co_sctipdoc");

            entity.HasOne(d => d.Sccompro).WithMany(p => p.ScrenCo)
                .HasForeignKey(d => new { d.CompNum, d.FecEmis })
                .HasConstraintName("FK_scren_co_sccompro");
        });

        modelBuilder.Entity<ScrenMapeo>(entity =>
        {
            entity.HasKey(e => new { e.CoMapeo, e.CoClasif, e.CoCue, e.RengNum });

            entity.ToTable("scren_mapeo");

            entity.HasIndex(e => e.CoClasif, "ico_clasif");

            entity.HasIndex(e => e.CoCue, "ico_cue");

            entity.HasIndex(e => e.CoMapeo, "ico_mapeo");

            entity.Property(e => e.CoMapeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del mapeo")
                .HasColumnName("co_mapeo");
            entity.Property(e => e.CoClasif)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la clasificación")
                .HasColumnName("co_clasif");
            entity.Property(e => e.CoCue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta asociada")
                .HasColumnName("co_cue");
            entity.Property(e => e.RengNum)
                .HasComment("Número del renglon")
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

            entity.HasOne(d => d.CoCueNavigation).WithMany(p => p.ScrenMapeo)
                .HasForeignKey(d => d.CoCue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_mapeo_sccuenta");

            entity.HasOne(d => d.Scmapeo).WithMany(p => p.ScrenMapeo)
                .HasForeignKey(d => new { d.CoMapeo, d.CoClasif })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_mapeo_scmapeo");
        });

        modelBuilder.Entity<ScrenMo>(entity =>
        {
            entity.HasKey(e => new { e.CompNum, e.RengNum });

            entity.ToTable("scren_mo", tb =>
                {
                    tb.HasTrigger("TrigI_scren_mo");
                    tb.HasTrigger("TrigU_scren_mo");
                });

            entity.HasIndex(e => e.CoAdi, "ico_adi");

            entity.HasIndex(e => e.CoAdi2, "ico_adi2");

            entity.HasIndex(e => e.CoAdi3, "ico_adi3");

            entity.HasIndex(e => e.CoAux, "ico_aux");

            entity.HasIndex(e => e.CoCen, "ico_cen");

            entity.HasIndex(e => e.CoCue, "ico_cue");

            entity.HasIndex(e => e.CoMone, "ico_mone");

            entity.HasIndex(e => e.CompNum, "icomp_num");

            entity.HasIndex(e => e.CuGasto, "icu_gasto");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.HasIndex(e => e.RengNum, "ireng_num");

            entity.HasIndex(e => e.TipoDoc, "itipo_doc");

            entity.Property(e => e.CompNum)
                .HasComment("Número del comprobante.")
                .HasColumnName("comp_num");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón.")
                .HasColumnName("reng_num");
            entity.Property(e => e.AfectaEfectivo)
                .HasComment("Valor lógico que determina si el renglon afecta el flujo de efectivo")
                .HasColumnName("afecta_efectivo");
            entity.Property(e => e.AfectaPm)
                .HasComment("Afecta la posición monetaria. Valores: Si/No.")
                .HasColumnName("afecta_pm");
            entity.Property(e => e.CoAdi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi");
            entity.Property(e => e.CoAdi2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo2.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi2");
            entity.Property(e => e.CoAdi3)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo 3.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi3");
            entity.Property(e => e.CoAux)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del auxiliar.Este campo se relaciona a la tabla SCAUX  a través de el campo CO_AUX de la tabla.")
                .HasColumnName("co_aux");
            entity.Property(e => e.CoCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de centro de costo.Este campo se relaciona a la tabla SCCENTRO  a través de el campo CO_CEN de la tabla.")
                .HasColumnName("co_cen");
            entity.Property(e => e.CoCue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta.Este campo se relaciona a la tabla SCCUENTA  a través de el campo CO_CUE de la tabla.")
                .HasColumnName("co_cue");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda.Este campo se relaciona a la tabla SCMONEDA  a través de el campo CO_MONE de la tabla.")
                .HasColumnName("co_mone");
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
            entity.Property(e => e.CuGasto)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de gasto.Este campo se relaciona a la tabla SCGASTOS  a través de el campo CU_GASTO de la tabla.")
                .HasColumnName("cu_gasto");
            entity.Property(e => e.Descri)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasComment("Descripción del renglón.")
                .HasColumnName("descri");
            entity.Property(e => e.Docref)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Documento de referencia.Número de documento físico asociado a el renglón.")
                .HasColumnName("docref");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del comprobante.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scren_mo__fec_em__73FA27A5")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.MontoD)
                .HasComment("Monto por el debe del renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_d");
            entity.Property(e => e.MontoExcPm)
                .HasComment("Monto que afecta la posición monetaria.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_exc_pm");
            entity.Property(e => e.MontoH)
                .HasComment("Monto por el haber del renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_h");
            entity.Property(e => e.MontoNoEfectivo)
                .HasComment("Valor lógico que determina si el monto no afecta el flujo de efectivo.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_no_efectivo");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tasa)
                .HasComment("Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o AN(anticipo).")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa");
            entity.Property(e => e.TipoDoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o AN(anticipo).")
                .HasColumnName("tipo_doc");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoCenNavigation).WithMany(p => p.ScrenMo)
                .HasForeignKey(d => d.CoCen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_mo_sccentro");

            entity.HasOne(d => d.CoCueNavigation).WithMany(p => p.ScrenMo)
                .HasForeignKey(d => d.CoCue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_mo_sccuenta");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.ScrenMo)
                .HasForeignKey(d => d.CoMone)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_mo_scmoneda");

            entity.HasOne(d => d.CompNumNavigation).WithMany(p => p.ScrenMo)
                .HasForeignKey(d => d.CompNum)
                .HasConstraintName("FK_scren_mo_scmodelo");

            entity.HasOne(d => d.CuGastoNavigation).WithMany(p => p.ScrenMo)
                .HasForeignKey(d => d.CuGasto)
                .HasConstraintName("FK_scren_mo_scgastos");

            entity.HasOne(d => d.TipoDocNavigation).WithMany(p => p.ScrenMo)
                .HasForeignKey(d => d.TipoDoc)
                .HasConstraintName("FK_scren_mo_sctipdoc");
        });

        modelBuilder.Entity<ScrenPr>(entity =>
        {
            entity.HasKey(e => new { e.CompNum, e.FecEmis, e.RengNum }).HasName("scren_pr_pres_numr");

            entity.ToTable("scren_pr", tb =>
                {
                    tb.HasTrigger("TrigI_scren_pr");
                    tb.HasTrigger("TrigU_scren_pr");
                });

            entity.HasIndex(e => e.CoAdi, "ico_adi");

            entity.HasIndex(e => e.CoAdi2, "ico_adi2");

            entity.HasIndex(e => e.CoAdi3, "ico_adi3");

            entity.HasIndex(e => e.CoAux, "ico_aux");

            entity.HasIndex(e => e.CoCen, "ico_cen");

            entity.HasIndex(e => e.CoCue, "ico_cue");

            entity.HasIndex(e => e.CoMone, "ico_mone");

            entity.HasIndex(e => e.CompNum, "icomp_num");

            entity.HasIndex(e => e.CuGasto, "icu_gasto");

            entity.HasIndex(e => e.FecEmis, "ifec_emis");

            entity.HasIndex(e => new { e.Anho, e.Mes, e.CompNum }, "ifec_emis_comp_num");

            entity.HasIndex(e => e.RengNum, "ireng_num");

            entity.HasIndex(e => e.TipoDoc, "itipo_doc");

            entity.Property(e => e.CompNum)
                .HasComment("Número del comprobante.")
                .HasColumnName("comp_num");
            entity.Property(e => e.FecEmis)
                .HasComment("Fecha de emisión del comprobante.")
                .HasDefaultValueSql("(dateadd(millisecond,((( -(((datepart(hour,getdate())*(1000))*(60))*(60)))+( -((datepart(minute,getdate())*(1000))*(60))))+( -(datepart(second,getdate())*(1000))))-datepart(millisecond,getdate()),getdate()))", "DF__scren_pr__fec_em__0618D7E0")
                .HasColumnType("smalldatetime")
                .HasColumnName("fec_emis");
            entity.Property(e => e.RengNum)
                .HasComment("Número de renglón.")
                .HasColumnName("reng_num");
            entity.Property(e => e.Anho)
                .HasComputedColumnSql("(datepart(year,[Fec_Emis]))", true)
                .HasComment("Campo calculado (No actualizable) que representa el anio de emision del comprobante.")
                .HasColumnName("anho");
            entity.Property(e => e.CoAdi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi");
            entity.Property(e => e.CoAdi2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo2.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi2");
            entity.Property(e => e.CoAdi3)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo 3.Este campo se relaciona a la tabla SCTABADI  a través de el campo CO_ADI de la tabla.")
                .HasColumnName("co_adi3");
            entity.Property(e => e.CoAux)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del auxiliar.Este campo se relaciona a la tabla SCAUX a través de el campo CO_AUX de la tabla.")
                .HasColumnName("co_aux");
            entity.Property(e => e.CoCen)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de centro de costo.Este campo se relaciona a la tabla SCCENTRO  a través de el campo CO_CEN de la tabla.")
                .HasColumnName("co_cen");
            entity.Property(e => e.CoCue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta.Este campo se relaciona a la tabla SCCUENTA a través de el campo CO_CUE de la tabla.")
                .HasColumnName("co_cue");
            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda.Este campo se relaciona a la tabla SCMONEDA a través de el campo CO_MONE de la tabla.")
                .HasColumnName("co_mone");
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
            entity.Property(e => e.CuGasto)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la cuenta de gasto.Este campo se relaciona a la tabla SCGASTOS a través de el campo CU_GASTO de la tabla.")
                .HasColumnName("cu_gasto");
            entity.Property(e => e.Descri)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasComment("Descripción del renglón.")
                .HasColumnName("descri");
            entity.Property(e => e.Docref)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Documento de referencia.Número de documento físico asociado a el renglón.")
                .HasColumnName("docref");
            entity.Property(e => e.FeUsIn)
                .HasComment("Fecha de inclusión del registro.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_in");
            entity.Property(e => e.FeUsMo)
                .HasComment("Fecha de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("fe_us_mo");
            entity.Property(e => e.Mes)
                .HasComputedColumnSql("(datepart(month,[Fec_Emis]))", true)
                .HasComment("Campo calculado (No actualizable) que representa el mes de emision del comprobante.")
                .HasColumnName("mes");
            entity.Property(e => e.MontoD)
                .HasComment("Monto por el debe del renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_d");
            entity.Property(e => e.MontoH)
                .HasComment("Monto por el haber del renglón.")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("monto_h");
            entity.Property(e => e.Revisado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).")
                .HasColumnName("revisado");
            entity.Property(e => e.Tasa)
                .HasComment("Tasa de cambio.")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa");
            entity.Property(e => e.TipoDoc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Tipo de documento.Tipo de documento: FC(facturas), ND(notas de debito), NC(notas de crédito), CHD(cheque devuelto), CH(cheque) o AN(anticipo).")
                .HasColumnName("tipo_doc");
            entity.Property(e => e.Trasnfe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).")
                .HasColumnName("trasnfe");

            entity.HasOne(d => d.CoCenNavigation).WithMany(p => p.ScrenPr)
                .HasForeignKey(d => d.CoCen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_pr_sccentro");

            entity.HasOne(d => d.CoCueNavigation).WithMany(p => p.ScrenPr)
                .HasForeignKey(d => d.CoCue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_pr_sccuenta");

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.ScrenPr)
                .HasForeignKey(d => d.CoMone)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_pr_scmoneda");

            entity.HasOne(d => d.CuGastoNavigation).WithMany(p => p.ScrenPr)
                .HasForeignKey(d => d.CuGasto)
                .HasConstraintName("FK_scren_pr_scgastos");

            entity.HasOne(d => d.TipoDocNavigation).WithMany(p => p.ScrenPr)
                .HasForeignKey(d => d.TipoDoc)
                .HasConstraintName("FK_scren_pr_sctipdoc");

            entity.HasOne(d => d.Scpresu).WithMany(p => p.ScrenPr)
                .HasForeignKey(d => new { d.CompNum, d.FecEmis })
                .HasConstraintName("FK_scren_pr_scpresu");
        });

        modelBuilder.Entity<ScrenTar>(entity =>
        {
            entity.HasKey(e => new { e.CoTar, e.RengNum });

            entity.ToTable("scren_tar");

            entity.HasIndex(e => e.CoTar, "ico_tar");

            entity.HasIndex(e => e.RengNum, "ireng_num");

            entity.Property(e => e.CoTar)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la tarifa ISRL")
                .HasColumnName("co_tar");
            entity.Property(e => e.RengNum)
                .HasComment("Número del renglon")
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
                .HasComment("Descripción del renglon")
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

            entity.HasOne(d => d.CoTarNavigation).WithMany(p => p.ScrenTar)
                .HasForeignKey(d => d.CoTar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_scren_tar_sctar_islr");
        });

        modelBuilder.Entity<Sctabadi>(entity =>
        {
            entity.HasKey(e => new { e.CoAdi, e.CoTab }).HasName("sctabadi_co_adi");

            entity.ToTable("sctabadi");

            entity.HasIndex(e => e.CoAdi, "ico_adi");

            entity.HasIndex(e => e.CoTab, "ico_tab");

            entity.HasIndex(e => e.DesAdi, "ides_adi");

            entity.Property(e => e.CoAdi)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del atributo.")
                .HasColumnName("co_adi");
            entity.Property(e => e.CoTab)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de atributo.Este campo se relaciona a la tabla SCTIPTAB  a través de el campo CO_TAB de la tabla.")
                .HasColumnName("co_tab");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesAdi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del atributo.")
                .HasColumnName("des_adi");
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

            entity.HasOne(d => d.CoTabNavigation).WithMany(p => p.Sctabadi)
                .HasForeignKey(d => d.CoTab)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sctabadi_sctiptab");
        });

        modelBuilder.Entity<SctarIslr>(entity =>
        {
            entity.HasKey(e => e.CoTar).IsClustered(false);

            entity.ToTable("sctar_islr");

            entity.HasIndex(e => e.TipoTar, "UK_tipo_tar").IsUnique();

            entity.HasIndex(e => e.CoTar, "ico_tar");

            entity.HasIndex(e => e.DesTar, "ides_tar");

            entity.HasIndex(e => e.TipoTar, "itipo_tar");

            entity.HasIndex(e => e.CoTar, "sctar_islr")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.CoTar)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la tarifa del ISRL")
                .HasColumnName("co_tar");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
                .HasComment("Tipo de la tarifa del ISRL: 0- Tarifa1, 1-Tarifa2, 2-tarifa3 ")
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

        modelBuilder.Entity<Sctasa>(entity =>
        {
            entity.HasKey(e => new { e.CoMone, e.Fecha });

            entity.ToTable("sctasa");

            entity.HasIndex(e => e.CoMone, "IX_sctasa_co_mone");

            entity.HasIndex(e => e.Fecha, "IX_sctasa_fecha");

            entity.Property(e => e.CoMone)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de la moneda")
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
            entity.Property(e => e.TasaC)
                .HasComment("Tasa para la compra")
                .HasColumnType("decimal(21, 8)")
                .HasColumnName("tasa_c");
            entity.Property(e => e.TasaV)
                .HasComment("Tasa para la venta")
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

            entity.HasOne(d => d.CoMoneNavigation).WithMany(p => p.Sctasa)
                .HasForeignKey(d => d.CoMone)
                .HasConstraintName("FK_sctasa_scmoneda");
        });

        modelBuilder.Entity<Sctipdoc>(entity =>
        {
            entity.HasKey(e => e.CoTipdo).HasName("sctipdoc_co_tipdo");

            entity.ToTable("sctipdoc");

            entity.HasIndex(e => e.CoTipdo, "ico_tipdo");

            entity.HasIndex(e => e.DesTipdo, "ides_tipdo");

            entity.Property(e => e.CoTipdo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de documento.")
                .HasColumnName("co_tipdo");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesTipdo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del tipo de documento.")
                .HasColumnName("des_tipdo");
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

        modelBuilder.Entity<Sctiptab>(entity =>
        {
            entity.HasKey(e => e.CoTab).HasName("sctiptab_co_tab");

            entity.ToTable("sctiptab");

            entity.HasIndex(e => e.CoTab, "ico_tab");

            entity.HasIndex(e => e.DesTab, "ides_tab");

            entity.Property(e => e.CoTab)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código del tipo de atributo.")
                .HasColumnName("co_tab");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesTab)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción del tipo de atributo.")
                .HasColumnName("des_tab");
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

        modelBuilder.Entity<Scubica>(entity =>
        {
            entity.HasKey(e => e.CoUbic).HasName("scubica_co_ubic");

            entity.ToTable("scubica");

            entity.HasIndex(e => e.CoUbic, "ico_ubi");

            entity.HasIndex(e => e.DesUbic, "ides_ubic");

            entity.Property(e => e.CoUbic)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("Código de ubicación del activo.")
                .HasColumnName("co_ubic");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
            entity.Property(e => e.DesUbic)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasComment("Descripción  de la ubicación.")
                .HasColumnName("des_ubic");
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

        modelBuilder.Entity<ScuniTrib>(entity =>
        {
            entity.HasKey(e => e.CoFec).IsClustered(false);

            entity.ToTable("scuni_trib");

            entity.HasIndex(e => e.CoFec, "IX_scuni_trib_co_fec");

            entity.Property(e => e.CoFec)
                .HasComment("Permite el ingreso de varias tasas, solo una tasa por día.")
                .HasColumnType("smalldatetime")
                .HasColumnName("co_fec");
            entity.Property(e => e.Campo1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo1");
            entity.Property(e => e.Campo2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo2");
            entity.Property(e => e.Campo3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo3");
            entity.Property(e => e.Campo4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo4");
            entity.Property(e => e.Campo5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo5");
            entity.Property(e => e.Campo6)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo6");
            entity.Property(e => e.Campo7)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.")
                .HasColumnName("campo7");
            entity.Property(e => e.Campo8)
                .HasMaxLength(30)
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
                .HasDefaultValueSql("(dateadd(millisecond, -datepart(millisecond,getdate()),getdate()))", "DF_scuni_trib_uni_fecp")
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

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
