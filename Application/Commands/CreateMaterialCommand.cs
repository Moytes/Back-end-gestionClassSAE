using Back_end_clases.Domain.Entities;
using Back_end_clases.Infrastructure.Data;
using MediatR;

namespace Back_end_clases.Application.Commands;

public record CreateMaterialCommand(
    string Titulo,
    string Descripcion,
    int TipoId,
    int? NivelId,
    short? GradoMin,
    short? GradoMax,
    Guid CreadorId,
    string? ContenidoJson,
    string? CriteriosJson,
    string? ArchivoR2Key,
    string? ArchivoUrl,
    long? ArchivoSize,
    string? ArchivoMime,
    string? ThumbnailR2Key,
    string? ThumbnailUrl,
    List<string> Tags,
    int? DimensionId = null,
    int? AttentionAreaId = null,
    string? NivelDesempeno = null,
    string? InstruccionesAplicacion = null,
    string? MaterialesNecesarios = null,
    short? DuracionEstimadaMin = null,
    string? PerfilRecomendado = null,
    bool EvaluacionAuto = false,
    bool Publicado = false
) : IRequest<int>;

public class CreateMaterialCommandHandler : IRequestHandler<CreateMaterialCommand, int>
{
    private readonly MaterialsDbContext _context;

    public CreateMaterialCommandHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
    {
        var material = new Material
        {
            Titulo = request.Titulo,
            Descripcion = request.Descripcion,
            TipoId = request.TipoId,
            NivelId = request.NivelId,
            GradoMin = request.GradoMin,
            GradoMax = request.GradoMax,
            CreadorId = request.CreadorId,
            ContenidoJson = request.ContenidoJson,
            CriteriosJson = request.CriteriosJson,
            ArchivoR2Key = request.ArchivoR2Key,
            ArchivoUrl = request.ArchivoUrl,
            ArchivoSize = request.ArchivoSize,
            ArchivoMime = request.ArchivoMime,
            ThumbnailR2Key = request.ThumbnailR2Key,
            ThumbnailUrl = request.ThumbnailUrl,
            DimensionId = request.DimensionId,
            AttentionAreaId = request.AttentionAreaId,
            NivelDesempeno = request.NivelDesempeno,
            InstruccionesAplicacion = request.InstruccionesAplicacion,
            MaterialesNecesarios = request.MaterialesNecesarios,
            DuracionEstimadaMin = request.DuracionEstimadaMin,
            PerfilRecomendado = request.PerfilRecomendado,
            EvaluacionAuto = request.EvaluacionAuto,
            Publicado = request.Publicado,
            Tags = request.Tags.Select(t => new MaterialTag { Tag = t }).ToList()
        };

        _context.Materiales.Add(material);
        await _context.SaveChangesAsync(cancellationToken);

        return material.Id;
    }
}
