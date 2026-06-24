namespace Back_end_clases.Domain.Entities;

public class RefNivelEducativo
{
    public int Id { get; set; }
    public string Clave { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    
    public ICollection<Material> Materiales { get; set; } = new List<Material>();
}
