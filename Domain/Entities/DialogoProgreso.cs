namespace Back_end_clases.Domain.Entities;

public class DialogoProgreso
{
    public int Id { get; set; }
    public int DialogoId { get; set; }
    public Dialogo Dialogo { get; set; } = null!;
    public Guid AlumnoId { get; set; } // UUID
    public short EscenaActual { get; set; } = 0;
    public string? RespuestasJson { get; set; } // JSONB
    public decimal? Puntaje { get; set; }
    public bool Completado { get; set; } = false;
    public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
    public DateTime? FechaFin { get; set; }
}
