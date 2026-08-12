using Back_end_clases.Domain.Entities;
using Back_end_clases.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.Application.Commands;

public record UpdateMaterialCommand(
    int Id,
    string Titulo,
    string? Descripcion,
    int TipoId,
    int? NivelId,
    short? GradoMin,
    short? GradoMax,
    int? DimensionId,
    int? AttentionAreaId,
    string? NivelDesempeno,
    string? InstruccionesAplicacion,
    string? MaterialesNecesarios,
    short? DuracionEstimadaMin,
    string? PerfilRecomendado,
    string? ContenidoJson,
    string? CriteriosJson,
    string? ArchivoR2Key,
    string? ArchivoUrl,
    long? ArchivoSize,
    string? ArchivoMime,
    string? ThumbnailR2Key,
    string? ThumbnailUrl,
    bool EvaluacionAuto,
    List<string> Tags,
    Guid SolicitanteId = default,
    bool EsAdmin = false
) : IRequest<MaterialMutationResult>;

public class UpdateMaterialCommandHandler : IRequestHandler<UpdateMaterialCommand, MaterialMutationResult>
{
    private readonly MaterialsDbContext _context;

    public UpdateMaterialCommandHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<MaterialMutationResult> Handle(UpdateMaterialCommand request, CancellationToken cancellationToken)
    {
        var material = await _context.Materiales
            .Include(m => m.Tags)
            .FirstOrDefaultAsync(m => m.Id == request.Id && m.DeletedAt == null, cancellationToken);

        if (material is null)
            return new MaterialMutationResult(MaterialMutationStatus.NotFound);

        if (!request.EsAdmin && material.CreadorId != request.SolicitanteId)
            return new MaterialMutationResult(MaterialMutationStatus.Forbidden);

        // Detectar archivos reemplazados para que el controller los borre del bucket
        string? replacedArchivo = null;
        string? replacedThumbnail = null;

        if (!string.IsNullOrEmpty(material.ArchivoR2Key) && material.ArchivoR2Key != request.ArchivoR2Key)
            replacedArchivo = material.ArchivoR2Key;

        if (!string.IsNullOrEmpty(material.ThumbnailR2Key) && material.ThumbnailR2Key != request.ThumbnailR2Key)
            replacedThumbnail = material.ThumbnailR2Key;

        material.Titulo = request.Titulo;
        material.Descripcion = request.Descripcion;
        material.TipoId = request.TipoId;
        material.NivelId = request.NivelId;
        material.GradoMin = request.GradoMin;
        material.GradoMax = request.GradoMax;
        material.DimensionId = request.DimensionId;
        material.AttentionAreaId = request.AttentionAreaId;
        material.NivelDesempeno = request.NivelDesempeno;
        material.InstruccionesAplicacion = request.InstruccionesAplicacion;
        material.MaterialesNecesarios = request.MaterialesNecesarios;
        material.DuracionEstimadaMin = request.DuracionEstimadaMin;
        material.PerfilRecomendado = request.PerfilRecomendado;
        material.ContenidoJson = request.ContenidoJson;
        material.CriteriosJson = request.CriteriosJson;
        material.ArchivoR2Key = request.ArchivoR2Key;
        material.ArchivoUrl = request.ArchivoUrl;
        material.ArchivoSize = request.ArchivoSize;
        material.ArchivoMime = request.ArchivoMime;
        material.ThumbnailR2Key = request.ThumbnailR2Key;
        material.ThumbnailUrl = request.ThumbnailUrl;
        material.EvaluacionAuto = request.EvaluacionAuto;
        material.UpdatedAt = DateTime.UtcNow;

        _context.MaterialTags.RemoveRange(material.Tags);
        material.Tags = request.Tags.Select(t => new MaterialTag { MaterialId = material.Id, Tag = t }).ToList();

        await _context.SaveChangesAsync(cancellationToken);

        return new MaterialMutationResult(MaterialMutationStatus.Ok, replacedArchivo, replacedThumbnail);
    }
}
