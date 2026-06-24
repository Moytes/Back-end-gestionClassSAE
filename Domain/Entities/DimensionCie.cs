namespace Back_end_clases.Domain.Entities;

public class DimensionCie
{
    public int Id { get; set; }
    public string Clave { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? ColorHex { get; set; }
    public string? Descripcion { get; set; }
    public short Orden { get; set; }

    public ICollection<IndicadorCie> Indicadores { get; set; } = new List<IndicadorCie>();
    public ICollection<Material> Materiales { get; set; } = new List<Material>();
}
