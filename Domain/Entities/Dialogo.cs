namespace Back_end_clases.Domain.Entities;

public class Dialogo
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public string Titulo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? PersonajeJson { get; set; } // JSONB
    public string? EscenasJson { get; set; } // JSONB
    public short? DuracionEstimadaMin { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DialogoProgreso> Progresos { get; set; } = new List<DialogoProgreso>();
}
