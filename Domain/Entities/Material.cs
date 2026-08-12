namespace Back_end_clases.Domain.Entities;

public class Material
{
    public int Id { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public int TipoId { get; set; }
    public TipoMaterial Tipo { get; set; } = null!;
    public int? NivelId { get; set; }
    public RefNivelEducativo? Nivel { get; set; }
    public short? GradoMin { get; set; }
    public short? GradoMax { get; set; }
    public int? DimensionId { get; set; }
    public DimensionCie? Dimension { get; set; }
    public int? AttentionAreaId { get; set; } // sin FK física - referencia a attention_area (backend-core)
    public string? NivelDesempeno { get; set; } // "INICIAL" | "EN_PROCESO" | "LOGRADO"
    public string? InstruccionesAplicacion { get; set; }
    public string? MaterialesNecesarios { get; set; }
    public short? DuracionEstimadaMin { get; set; }
    public string? PerfilRecomendado { get; set; }
    public Guid CreadorId { get; set; } // UUID without physical FK
    
    // Cloudflare R2 Metadata
    public string? ArchivoR2Key { get; set; }
    public string? ArchivoUrl { get; set; }
    public long? ArchivoSize { get; set; }
    public string? ArchivoMime { get; set; }
    public string? ThumbnailR2Key { get; set; }
    public string? ThumbnailUrl { get; set; }

    public string? ContenidoJson { get; set; } // JSONB
    public string? CriteriosJson { get; set; } // JSONB
    public bool Publicado { get; set; } = false;
    public bool EvaluacionAuto { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; } // Soft delete: las asignaciones existentes siguen referenciando el material

    public ICollection<MaterialTag> Tags { get; set; } = new List<MaterialTag>();
    public Dialogo? Dialogo { get; set; }
}
