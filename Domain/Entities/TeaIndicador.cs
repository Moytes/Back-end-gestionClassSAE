namespace Back_end_clases.Domain.Entities;

public class TeaIndicador
{
    public int Id { get; set; }
    public string Dominio { get; set; } = null!;
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public short? RangoEdadMin { get; set; } // meses
    public short? RangoEdadMax { get; set; } // meses
    public short Orden { get; set; }
}
