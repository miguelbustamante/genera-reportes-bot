using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace MofRoboReport.Data
{
    public partial class EpaDbContext : DbContext
    {
        public DbSet<DatosComprobantePago> DatosComprobantesPago { get; set; }
        public DbSet<EmpEmpleo> EmpEmpleos { get; set; }
        public DbSet<TdcTrasferenciaDeComprobantes> TdcTrasferenciaDeComprobantes { get; set; }
        public DbSet<EdpEmpleosDePlanilla> EdpEmpleosDePlanillas { get; set; }
        public DbSet<DehDesprendiblesEnHumand> DehDesprendiblesEnHumands { get; set; }
        public DbSet<DatosDecimo> DatosDecimo { get; set; }
        public EpaDbContext(DbContextOptions<EpaDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EdpEmpleosDePlanilla>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("edp_empleos_de_planilla", "mof");
            });

            modelBuilder.Entity<DatosDecimo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("datos_decimo", "pa");

                entity.Property(e => e.AcuCodexpAlternativo).HasColumnName("acu_codexp_alternativo");
                entity.Property(e => e.AcuFechaFin).HasColumnName("acu_fecha_fin");
                entity.Property(e => e.AcuFechaIni).HasColumnName("acu_fecha_ini");
                entity.Property(e => e.AcuMesAno).HasColumnName("acu_mes_ano");
                entity.Property(e => e.AcuNombre).HasColumnName("acu_nombre");
                entity.Property(e => e.AcuTipo).HasColumnName("acu_tipo");
                entity.Property(e => e.AcuValor).HasColumnName("acu_valor");
                entity.Property(e => e.AcuCodcia).HasColumnName("acu_codcia");
                entity.Property(e => e.AcuCodemp).HasColumnName("acu_codemp");
                entity.Property(e => e.AcuCodppl).HasColumnName("acu_codppl");
                entity.Property(e => e.AcuCodtpl).HasColumnName("acu_codtpl");
                entity.Property(e => e.AcuCoduni).HasColumnName("acu_coduni");
                entity.Property(e => e.AcuAnio).HasColumnName("acu_anio");
                entity.Property(e => e.AcuMes).HasColumnName("acu_mes");

            });
            modelBuilder.Entity<DatosComprobantePago>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("datos_comprobante_pago", "pa");

                entity.Property(e => e.FichaDigital)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.MonedaPlanilla)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.RpeCentroNombre)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_centro_nombre");

                entity.Property(e => e.RpeCodexp)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_codexp");

                entity.Property(e => e.RpeCodpla)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_codpla");

                entity.Property(e => e.RpeCodpue).HasColumnName("rpe_codpue");

                entity.Property(e => e.RpeDescDeduccion)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_desc_deduccion");

                entity.Property(e => e.RpeFechaFin)
                    .HasColumnType("datetime")
                    .HasColumnName("rpe_fecha_fin");

                entity.Property(e => e.RpeFechaIni)
                    .HasColumnType("datetime")
                    .HasColumnName("rpe_fecha_ini");

                entity.Property(e => e.RpeMoneda)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_moneda");

                entity.Property(e => e.RpeNombreEmpleado)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_nombre_empleado");

                entity.Property(e => e.RpeNombreEmpresa)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_nombre_empresa");

                entity.Property(e => e.RpeNombreTipo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_nombre_tipo");

                entity.Property(e => e.RpeOr).HasColumnName("rpe_or");

                entity.Property(e => e.RpePercepcion)
                    .HasColumnType("numeric(2, 2)")
                    .HasColumnName("rpe_percepcion");

                entity.Property(e => e.RpePuesto)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_puesto");

                entity.Property(e => e.RpeSalario)
                    .HasColumnType("numeric(2, 2)")
                    .HasColumnName("rpe_salario");

                entity.Property(e => e.RpeTiempo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_tiempo");

                entity.Property(e => e.RpeTiempoDesc)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_tiempo_desc");

                entity.Property(e => e.RpeTipo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_tipo");

                entity.Property(e => e.RpeUnidad)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_unidad");

                entity.Property(e => e.RpeUnidadDesc)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_unidad_desc");

                entity.Property(e => e.RpeUnidadTiempo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("rpe_unidad_tiempo");

                entity.Property(e => e.RpeValorDeduccion)
                    .HasColumnType("numeric(2, 2)")
                    .HasColumnName("rpe_valor_deduccion");
            });

            OnModelCreatingPartial(modelBuilder);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
    public class DatosComprobantePago
    {
        public string? RpeUnidad { get; set; }
        public string? RpeCentroNombre { get; set; }
        public string? RpeCodexp { get; set; }
        public string? RpeNombreEmpleado { get; set; }
        public int? RpeCodpue { get; set; }
        public string? RpePuesto { get; set; }
        public string? RpeMoneda { get; set; }
        public string? RpeCodpla { get; set; }
        public DateTime? RpeFechaIni { get; set; }
        public DateTime? RpeFechaFin { get; set; }
        public string? RpeNombreTipo { get; set; }
        public string? RpeTiempo { get; set; }
        public string? RpeUnidadTiempo { get; set; }
        public string? MonedaPlanilla { get; set; }
        public decimal? RpePercepcion { get; set; }
        public string? RpeDescDeduccion { get; set; }
        public string? RpeTiempoDesc { get; set; }
        public string? RpeUnidadDesc { get; set; }
        public decimal? RpeValorDeduccion { get; set; }
        public string? RpeNombreEmpresa { get; set; }
        public string? RpeTipo { get; set; }
        public int? RpeOr { get; set; }
        public decimal? RpeSalario { get; set; }
        public int? Total { get; set; }
        public string? FichaDigital { get; set; }
    }
    public class DatosDecimo {
        public int AcuCodcia { get; set; }
        public int AcuCodtpl { get; set; }
        public int AcuCodppl { get; set; }
        public int AcuCoduni { get; set; }
        public int AcuCodemp { get; set; }
        public string? AcuNombre { get; set; }
        public DateTime? AcuFechaIni { get; set; }
        public DateTime? AcuFechaFin { get; set; }
        public int AcuMes { get; set; }
        public int AcuAnio { get; set; }
        public decimal AcuValor { get; set; }
        public string? AcuTipo { get; set; }
        public string? AcuCodexpAlternativo { get; set; }
        public string? AcuMesAno { get; set; }

    }
    [Table("deh_desprendibles_en_humand", Schema = "mof")]
    public class DehDesprendiblesEnHumand {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("deh_codigo")]
        public int DehCodigo { get; set; }
        [Required]
        [Column("deh_codemp")]
        public int DehCodemp { get; set; }
        [Required]
        [Column("deh_codtpl")]
        public int DehCodtpl { get; set; }
        [Required]
        [Column("deh_codigo_planilla")]
        public string DehCodigoPlanilla { get; set; } = null!;

        [Column("deh_fecha_grabacion")]
        public DateTime? DehFechaGrabacion { get; set; }
    }

    [Table("emp_empleos", Schema = "exp")]
    public class EmpEmpleo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("emp_codigo")]
        public int EmpCodigo { get; set; }

        [Required]
        [Column("emp_codplz")]
        public int EmpCodplz { get; set; }

        [Required]
        [Column("emp_codexp")]
        public int EmpCodexp { get; set; }

        [Required]
        [StringLength(1)]
        [Column("emp_estado")]
        public string EmpEstado { get; set; } = "A";

        [Required]
        [StringLength(1)]
        [Column("emp_estado_activo")]
        public string EmpEstadoActivo { get; set; } = "A";

        [Required]
        [Column("emp_fecha_ingreso")]
        public DateTime EmpFechaIngreso { get; set; }

        [Column("emp_fecha_retiro")]
        public DateTime? EmpFechaRetiro { get; set; }

        [Column("emp_codcmr")]
        public short? EmpCodcmr { get; set; }

        [Column("emp_codmrt")]
        public short? EmpCodmrt { get; set; }

        [Required]
        [Column("emp_codtco")]
        public short EmpCodtco { get; set; }

        [Column("emp_codjor")]
        public short? EmpCodjor { get; set; }

        [Required]
        [Column("emp_codtpl")]
        public int EmpCodtpl { get; set; }

        [Column("emp_contrato_ini")]
        public DateTime? EmpContratoIni { get; set; }

        [Column("emp_contrato_fin")]
        public DateTime? EmpContratoFin { get; set; }

        [Column("emp_fecha_ult_liquidacion")]
        public DateTime? EmpFechaUltLiquidacion { get; set; }

        [Column("emp_property_bag_data")]
        
        public string? EmpPropertyBagData { get; set; }

        [StringLength(50)]
        [Column("emp_usuario_grabacion")]
        public string? EmpUsuarioGrabacion { get; set; }

        [Column("emp_fecha_grabacion")]
        public DateTime? EmpFechaGrabacion { get; set; }

        [StringLength(50)]
        [Column("emp_usuario_modificacion")]
        public string? EmpUsuarioModificacion { get; set; }

        [Column("emp_fecha_modificacion")]
        public DateTime? EmpFechaModificacion { get; set; }
    }
    [Table("tdc_trasferencia_de_comprobantes", Schema = "mof")]
    public class TdcTrasferenciaDeComprobantes
    {
        [Key]
        [Column("tdc_codigo")]
        [StringLength(450)]
        public string TdcCodigo { get; set; } = Guid.NewGuid().ToString();

        [Column("tdc_codemp")]
        public int TdcCodemp { get; set; }

        [Column("tdc_codexp")]
        public int TdcCodexp { get; set; }

        [Column("tdc_codigo_alternativo")]
        [StringLength(150)]
        public string TdcCodigoAlternativo { get; set; } = null!;
        [Column("tdc_codigo_planilla")]
        [StringLength(150)]
        public string TdcCodigoPlanilla { get; set; } = null!;

        [Column("tdc_mes")]
        public int TdcMes { get; set; }

        [Column("tdc_anio")]
        public int TdcAnio { get; set; }

        [Column("tdc_frecuencia")]
        public int TdcFrecuencia { get; set; }

        [Column("tdc_codcia")]
        public int TdcCodcia { get; set; }

        [Column("tdc_codtpl")]
        public int TdcCodtpl { get; set; }

        [Column("tdc_uid")]
        public string? TdcUid { get; set; }
    }
    public class EdpEmpleosDePlanilla
    {
        [Column("edp_codemp")]
        public int EdpCodemp { get; set; }

        [Column("edp_codexp")]
        public int EdpCodexp { get; set; }

        [Column("edp_codigo_alternativo")]
        public string EdpCodigoAlternativo { get; set; } = null!;

        [Column("edp_codigo_planilla")]
        public string EdpCodigoPlanilla { get; set; } = null!;

        [Column("edp_mes")]
        public int EdpMes { get; set; }

        [Column("edp_anio")]
        public int EdpAnio { get; set; }

        [Column("edp_frecuencia")]
        public int EdpFrecuencia { get; set; }

        [Column("edp_codcia")]
        public int EdpCodcia { get; set; }

        [Column("edp_codtpl")]
        public int EdpCodtpl { get; set; }
        [Column("edp_uid")]
        public string? EdpUniqueId { get; set; }
    }
}
