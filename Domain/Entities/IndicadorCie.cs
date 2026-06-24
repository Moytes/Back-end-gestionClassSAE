namespace Back_end_clases.Domain.Entities;

public class IndicadorCie
{
    public int Id { get; set; }
    public int DimensionId { get; set; }
    public DimensionCie Dimension { get; set; } = null!;
    public string? Codigo { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public short Orden { get; set; }

    public ICollection<SubindicadorCie> Subindicadores { get; set; } = new List<SubindicadorCie>();
}
