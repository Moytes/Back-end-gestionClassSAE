using Microsoft.EntityFrameworkCore;
using Models.DB;

namespace Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Alumnos
    public DbSet<Student> Student { get; set; }
    public DbSet<Tutor> Tutor { get; set; }
    public DbSet<Registration> Registration { get; set; }

    // Catálogo de Discapacidades y BAP
    public DbSet<Disability> Disabilitie { get; set; }
    public DbSet<StudentDisability> StudentDisabilitie { get; set; }

    // Áreas de Atención
    public DbSet<AttentionArea> AttentionArea { get; set; }
    public DbSet<StudentAttentionAreas> StudentAttentionArea { get; set; }

    // Modalidad de Atención
    public DbSet<AttentionMode> AttentionMode { get; set; }

    // Material Didáctico
    public DbSet<MaterialType> MaterialType { get; set; }
    public DbSet<Material> Material { get; set; }
    public DbSet<MaterialTag> MaterialTag { get; set; }

    // Asignaciones
    public DbSet<Assignment> Assignment { get; set; }
    public DbSet<AssignmentStudent> AssignmentStudent { get; set; }
    
    // Diálogos
    public DbSet<Dialog> Dialog { get; set; }
    public DbSet<DialogProgress> DialogProgress { get; set; }

    // Sistema y Referencias
    public DbSet<AuditLog> AuditLog { get; set; }
    public DbSet<User> User { get; set; }
    public DbSet<School> School { get; set; }
    public DbSet<Group> Group { get; set; }
    public DbSet<SchoolYear> SchoolYear { get; set; }
    public DbSet<CIEDimension> CIEDimension { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AssignmentStudent>()
            .HasKey(as_ => new { as_.AssignmentId, as_.StudentId });

        modelBuilder.Entity<StudentAttentionAreas>()
            .HasKey(saa => new { saa.StudentId, saa.AttentionAreaId });

        modelBuilder.Entity<StudentDisability>()
            .HasKey(sd => new { sd.StudentId, sd.DisabilityId });

        modelBuilder.Entity<MaterialTag>()
            .HasKey(mt => new { mt.MaterialId, mt.Tag }); // En SAEV3 es .Tag no .TagName
    }
}
