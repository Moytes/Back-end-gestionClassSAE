using Back_end_clases.Domain.Enums;

namespace Back_end_clases.Domain.Entities;

public class AsignacionAlumno
{
    public int Id { get; set; }
    public int AsignacionId { get; set; }
    public Asignacion Asignacion { get; set; } = null!;
    public Guid AlumnoId { get; set; } // UUID
    public EstadoAsignacion Estado { get; set; } = EstadoAsignacion.PENDIENTE;
    
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaCompletado { get; set; }
    
    public string? RespuestaJson { get; set; } // JSONB
    public List<string> EvidenciaUrls { get; set; } = new List<string>(); // text[]
    public string? EvaluacionAutoJson { get; set; } // JSONB
    public string? CalificacionManual { get; set; } // JSONB
    
    public Guid? EvaluadoPor { get; set; } // UUID
    public DateTime? FechaEvaluacion { get; set; }
    public string? Retroalimentacion { get; set; }
}
