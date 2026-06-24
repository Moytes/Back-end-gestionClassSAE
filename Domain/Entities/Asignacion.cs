namespace Back_end_clases.Domain.Entities;

public class Asignacion
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public Guid AsignadoPor { get; set; } // UUID
    public int? SuscripcionAcademiaId { get; set; } // UUID
    public int CicloId { get; set; }
    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaLimite { get; set; }
    public string? Instrucciones { get; set; }
    public bool Activa { get; set; } = true;

    public ICollection<AsignacionAlumno> Alumnos { get; set; } = new List<AsignacionAlumno>();
}
