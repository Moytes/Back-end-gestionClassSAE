using Back_end_clases.Domain.Entities;
using Back_end_clases.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.Infrastructure.Data;

public class MaterialsDbContext : DbContext
{
    public MaterialsDbContext(DbContextOptions<MaterialsDbContext> options) : base(options)
    {
    }

    public DbSet<Material> Materiales { get; set; } = null!;
    public DbSet<MaterialTag> MaterialTags { get; set; } = null!;
    public DbSet<Dialogo> Dialogos { get; set; } = null!;
    public DbSet<DialogoProgreso> DialogoProgresos { get; set; } = null!;
    public DbSet<Asignacion> Asignaciones { get; set; } = null!;
    public DbSet<AsignacionAlumno> AsignacionAlumnos { get; set; } = null!;
    public DbSet<TipoMaterial> TiposMaterial { get; set; } = null!;
    public DbSet<RefNivelEducativo> RefNivelesEducativos { get; set; } = null!;
    public DbSet<DimensionCie> DimensionesCie { get; set; } = null!;
    public DbSet<IndicadorCie> IndicadoresCie { get; set; } = null!;
    public DbSet<SubindicadorCie> SubindicadoresCie { get; set; } = null!;
    public DbSet<TeaIndicador> TeaIndicadores { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Extension UUID (handled globally or here, but usually postgres does it automatically when using Npgsql)
        modelBuilder.HasPostgresExtension("uuid-ossp");

        // Material Configuration
        modelBuilder.Entity<Material>(entity =>
        {
            entity.ToTable("materiales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ContenidoJson).HasColumnType("jsonb");
            entity.Property(e => e.CriteriosJson).HasColumnType("jsonb");
            entity.Property(e => e.PerfilRecomendado).HasMaxLength(300);

            // CHECK constraints
            entity.ToTable(t => t.HasCheckConstraint("CK_Material_Grado", "grado_min BETWEEN 1 AND 6 AND grado_max BETWEEN 1 AND 6"));
        });

        // Dialogo Configuration
        modelBuilder.Entity<Dialogo>(entity =>
        {
            entity.ToTable("dialogos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PersonajeJson).HasColumnType("jsonb");
            entity.Property(e => e.EscenasJson).HasColumnType("jsonb");
            
            entity.HasOne(d => d.Material)
                  .WithOne(m => m.Dialogo)
                  .HasForeignKey<Dialogo>(d => d.MaterialId);
        });

        // DialogoProgreso Configuration
        modelBuilder.Entity<DialogoProgreso>(entity =>
        {
            entity.ToTable("dialogo_progreso");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RespuestasJson).HasColumnType("jsonb");
        });

        // Asignacion Configuration
        modelBuilder.Entity<Asignacion>(entity =>
        {
            entity.ToTable("asignaciones");
            entity.HasKey(e => e.Id);
        });

        // AsignacionAlumno Configuration
        modelBuilder.Entity<AsignacionAlumno>(entity =>
        {
            entity.ToTable("asignacion_alumnos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RespuestaJson).HasColumnType("jsonb");
            entity.Property(e => e.EvaluacionAutoJson).HasColumnType("jsonb");
            entity.Property(e => e.CalificacionManual).HasColumnType("jsonb");
            entity.Property(e => e.EvidenciaUrls).HasColumnType("text[]");
            entity.Property(e => e.Estado).HasConversion<string>();

            // Unique constraint
            entity.HasIndex(e => new { e.AsignacionId, e.AlumnoId }).IsUnique();
        });

        // Catalogos & Seed Data
        modelBuilder.Entity<TipoMaterial>(entity =>
        {
            entity.ToTable("cat_tipo_material");
            entity.HasIndex(e => e.Clave).IsUnique();
            entity.HasData(
                new TipoMaterial { Id = 1, Clave = "DIALOGO_ANIMADO", Nombre = "Diálogo animado interactivo" },
                new TipoMaterial { Id = 2, Clave = "ACTIVIDAD", Nombre = "Actividad didáctica" },
                new TipoMaterial { Id = 3, Clave = "JUEGO_DIGITAL", Nombre = "Juego digital educativo" },
                new TipoMaterial { Id = 4, Clave = "IMAGEN", Nombre = "Material visual / imagen" },
                new TipoMaterial { Id = 5, Clave = "AUDIO", Nombre = "Material de audio" },
                new TipoMaterial { Id = 6, Clave = "VIDEO", Nombre = "Video educativo" },
                new TipoMaterial { Id = 7, Clave = "DOCUMENTO", Nombre = "Documento / ficha de trabajo" }
            );
        });
        
        modelBuilder.Entity<RefNivelEducativo>(entity =>
        {
            entity.ToTable("ref_niveles_educativos");
            entity.HasIndex(e => e.Clave).IsUnique();
            entity.HasData(
                new RefNivelEducativo { Id = 1, Clave = "PREESCOLAR", Nombre = "Preescolar" },
                new RefNivelEducativo { Id = 2, Clave = "PRIMARIA", Nombre = "Primaria" },
                new RefNivelEducativo { Id = 3, Clave = "SECUNDARIA", Nombre = "Secundaria" },
                new RefNivelEducativo { Id = 4, Clave = "PREPARATORIA", Nombre = "Preparatoria" }
            );
        });

        modelBuilder.Entity<DimensionCie>(entity =>
        {
            entity.ToTable("cie_dimensiones");
            entity.HasIndex(e => e.Clave).IsUnique();
            entity.HasData(
                new DimensionCie { Id = 1, Clave = "FONOLOGIA", Nombre = "Fonología", ColorHex = "#FF6B6B", Orden = 1 },
                new DimensionCie { Id = 2, Clave = "SEMANTICA", Nombre = "Semántica (Contenido)", ColorHex = "#4ECDC4", Orden = 2 },
                new DimensionCie { Id = 3, Clave = "PRAGMATICA", Nombre = "Pragmática (Uso)", ColorHex = "#45B7D1", Orden = 3 },
                new DimensionCie { Id = 4, Clave = "MORFOSINTAXIS", Nombre = "Morfosintaxis (Forma)", ColorHex = "#96CEB4", Orden = 4 },
                new DimensionCie { Id = 5, Clave = "DISCURSO_ORAL", Nombre = "Discursos Orales", ColorHex = "#FFEAA7", Orden = 5 },
                new DimensionCie { Id = 6, Clave = "JUEGO", Nombre = "Juego", ColorHex = "#DDA0DD", Orden = 6 }
            );
        });

        modelBuilder.Entity<IndicadorCie>(entity =>
        {
            entity.ToTable("cie_indicadores");
            entity.HasData(
                new IndicadorCie { Id = 1, DimensionId = 1, Codigo = "FON_VOC", Nombre = "Realiza vocalizaciones", Orden = 1 },
                new IndicadorCie { Id = 2, DimensionId = 1, Codigo = "FON_PAL", Nombre = "Produce palabras con:", Orden = 2 },
                new IndicadorCie { Id = 3, DimensionId = 1, Codigo = "FON_PTO", Nombre = "Punto de articulación", Orden = 3 },
                new IndicadorCie { Id = 4, DimensionId = 1, Codigo = "FON_SIT", Nombre = "Situación fonológica", Orden = 4 },
                new IndicadorCie { Id = 5, DimensionId = 1, Codigo = "FON_APA", Nombre = "Aparato fonoarticulador", Orden = 5 }
            );
        });

        modelBuilder.Entity<SubindicadorCie>(entity =>
        {
            entity.ToTable("cie_subindicadores");
            entity.HasData(
                new SubindicadorCie { Id = 1, IndicadorId = 1, Codigo = "FON_VOC_A", Nombre = "Con intención comunicativa", Orden = 1 },
                new SubindicadorCie { Id = 2, IndicadorId = 2, Codigo = "FON_PAL_A", Nombre = "Una sílaba", Orden = 1 },
                new SubindicadorCie { Id = 3, IndicadorId = 2, Codigo = "FON_PAL_B", Nombre = "Dos sílabas", Orden = 2 },
                new SubindicadorCie { Id = 4, IndicadorId = 2, Codigo = "FON_PAL_C", Nombre = "Heterosilábicas", Orden = 3 },
                new SubindicadorCie { Id = 5, IndicadorId = 2, Codigo = "FON_PAL_D", Nombre = "Homosilábicas: /r/: tr, br, kr, gr; /l/: bl, pl, kl, fl", Orden = 4 },
                new SubindicadorCie { Id = 6, IndicadorId = 2, Codigo = "FON_PAL_E", Nombre = "Combinaciones: /mbr/, /str/", Orden = 5 },
                new SubindicadorCie { Id = 7, IndicadorId = 2, Codigo = "FON_PAL_F", Nombre = "Diptongos", Orden = 6 },
                new SubindicadorCie { Id = 8, IndicadorId = 3, Codigo = "FON_PTO_A", Nombre = "Vocales (SI al producir 3/5 o más)", Orden = 1 },
                new SubindicadorCie { Id = 9, IndicadorId = 3, Codigo = "FON_PTO_B", Nombre = "Velares /k/, /g/, /j/", Orden = 2 },
                new SubindicadorCie { Id = 10, IndicadorId = 3, Codigo = "FON_PTO_C", Nombre = "Bilabiales /p/, /b/, /m/", Orden = 3 },
                new SubindicadorCie { Id = 11, IndicadorId = 3, Codigo = "FON_PTO_D", Nombre = "Alveolares /s/, /l/, /r/, /n/", Orden = 4 },
                new SubindicadorCie { Id = 12, IndicadorId = 3, Codigo = "FON_PTO_E", Nombre = "Palatales /ch/, /ll/, /ñ/", Orden = 5 },
                new SubindicadorCie { Id = 13, IndicadorId = 3, Codigo = "FON_PTO_F", Nombre = "Dentales /d/, /t/", Orden = 6 },
                new SubindicadorCie { Id = 14, IndicadorId = 3, Codigo = "FON_PTO_G", Nombre = "Labiodentales /f/", Orden = 7 },
                new SubindicadorCie { Id = 15, IndicadorId = 3, Codigo = "FON_PTO_H", Nombre = "Laterales /l/", Orden = 8 },
                new SubindicadorCie { Id = 16, IndicadorId = 3, Codigo = "FON_PTO_I", Nombre = "Vibrantes /r/, /ṝ/", Orden = 9 },
                new SubindicadorCie { Id = 17, IndicadorId = 4, Codigo = "FON_SIT_A", Nombre = "Habla sin omisiones", Orden = 1 },
                new SubindicadorCie { Id = 18, IndicadorId = 4, Codigo = "FON_SIT_B", Nombre = "Habla sin adiciones", Orden = 2 },
                new SubindicadorCie { Id = 19, IndicadorId = 4, Codigo = "FON_SIT_C", Nombre = "Habla sin sustituciones", Orden = 3 },
                new SubindicadorCie { Id = 20, IndicadorId = 4, Codigo = "FON_SIT_D", Nombre = "Habla sin distorsiones", Orden = 4 },
                new SubindicadorCie { Id = 21, IndicadorId = 4, Codigo = "FON_SIT_E", Nombre = "Habla sin alteraciones globales", Orden = 5 },
                new SubindicadorCie { Id = 22, IndicadorId = 4, Codigo = "FON_SIT_F", Nombre = "Habla sin reducción silábica", Orden = 6 },
                new SubindicadorCie { Id = 23, IndicadorId = 5, Codigo = "FON_APA_LENGUA", Nombre = "Lengua", Orden = 1 },
                new SubindicadorCie { Id = 24, IndicadorId = 5, Codigo = "FON_APA_FRENILLO", Nombre = "Frenillo lingual", Orden = 2 },
                new SubindicadorCie { Id = 25, IndicadorId = 5, Codigo = "FON_APA_LABIOS", Nombre = "Labios", Orden = 3 },
                new SubindicadorCie { Id = 26, IndicadorId = 5, Codigo = "FON_APA_MANDIBULA", Nombre = "Mandíbula", Orden = 4 },
                new SubindicadorCie { Id = 27, IndicadorId = 5, Codigo = "FON_APA_MEJILLAS", Nombre = "Mejillas", Orden = 5 },
                new SubindicadorCie { Id = 28, IndicadorId = 5, Codigo = "FON_APA_DIENTES", Nombre = "Dientes", Orden = 6 },
                new SubindicadorCie { Id = 29, IndicadorId = 5, Codigo = "FON_APA_PALADAR", Nombre = "Paladar duro y velo", Orden = 7 }
            );
        });

        modelBuilder.Entity<MaterialTag>().ToTable("material_tags");
        
        modelBuilder.Entity<TeaIndicador>(entity =>
        {
            entity.ToTable("cat_tea_indicadores");
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.HasData(
                new TeaIndicador { Id = 1, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_01", Descripcion = "Dificultad para iniciar o mantener conversaciones", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 1 },
                new TeaIndicador { Id = 2, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_02", Descripcion = "Respuestas inusuales en interacciones sociales", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 2 },
                new TeaIndicador { Id = 3, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_03", Descripcion = "Contacto visual limitado o atípico", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 3 },
                new TeaIndicador { Id = 4, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_04", Descripcion = "Dificultad para comprender lenguaje no literal (ironía, chistes)", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 4 },
                new TeaIndicador { Id = 5, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_05", Descripcion = "Dificultad para hacer amigos o mantener relaciones", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 5 },
                new TeaIndicador { Id = 6, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_06", Descripcion = "Expresión emocional limitada o inadecuada al contexto", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 6 },
                new TeaIndicador { Id = 7, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_07", Descripcion = "Dificultad para tomar turnos en la conversación", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 7 },
                new TeaIndicador { Id = 8, Dominio = "COMUNICACION_SOCIAL", Codigo = "TEA_CS_08", Descripcion = "Prosodia inusual (tono monótono, volumen inadecuado)", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 8 },
                new TeaIndicador { Id = 9, Dominio = "CONDUCTA_REPETITIVA", Codigo = "TEA_CR_01", Descripcion = "Intereses intensos y restringidos", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 1 },
                new TeaIndicador { Id = 10, Dominio = "CONDUCTA_REPETITIVA", Codigo = "TEA_CR_02", Descripcion = "Inflexibilidad ante cambios de rutina", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 2 },
                new TeaIndicador { Id = 11, Dominio = "CONDUCTA_REPETITIVA", Codigo = "TEA_CR_03", Descripcion = "Movimientos repetitivos o estereotipados", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 3 },
                new TeaIndicador { Id = 12, Dominio = "CONDUCTA_REPETITIVA", Codigo = "TEA_CR_04", Descripcion = "Hiper o hipo reactividad sensorial", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 4 },
                new TeaIndicador { Id = 13, Dominio = "CONDUCTA_REPETITIVA", Codigo = "TEA_CR_05", Descripcion = "Adherencia excesiva a reglas o patrones", RangoEdadMin = 72, RangoEdadMax = 144, Orden = 5 }
            );
        });
    }
}
