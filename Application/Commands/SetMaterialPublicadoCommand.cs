using Back_end_clases.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.Application.Commands;

public record SetMaterialPublicadoCommand(
    int Id,
    bool Publicado,
    Guid SolicitanteId,
    bool EsAdmin
) : IRequest<MaterialMutationResult>;

public class SetMaterialPublicadoCommandHandler : IRequestHandler<SetMaterialPublicadoCommand, MaterialMutationResult>
{
    private readonly MaterialsDbContext _context;

    public SetMaterialPublicadoCommandHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<MaterialMutationResult> Handle(SetMaterialPublicadoCommand request, CancellationToken cancellationToken)
    {
        var material = await _context.Materiales
            .FirstOrDefaultAsync(m => m.Id == request.Id && m.DeletedAt == null, cancellationToken);

        if (material is null)
            return new MaterialMutationResult(MaterialMutationStatus.NotFound);

        if (!request.EsAdmin && material.CreadorId != request.SolicitanteId)
            return new MaterialMutationResult(MaterialMutationStatus.Forbidden);

        material.Publicado = request.Publicado;
        material.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new MaterialMutationResult(MaterialMutationStatus.Ok);
    }
}
