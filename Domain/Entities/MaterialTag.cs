namespace Back_end_clases.Domain.Entities;

public class MaterialTag
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public string Tag { get; set; } = null!;
}
