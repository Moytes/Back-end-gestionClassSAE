namespace Back_end_clases.Domain.Entities;

public class TipoMaterial
{
    public int Id { get; set; }
    public string Clave { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    
    public ICollection<Material> Materiales { get; set; } = new List<Material>();
}
