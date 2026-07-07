using Back_end_clases.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.Application.Commands;

public record DeleteMaterialCommand(
    int Id,
    Guid SolicitanteId,
    bool EsAdmin
) : IRequest<MaterialMutationResult>;

public class DeleteMaterialCommandHandler : IRequestHandler<DeleteMaterialCommand, MaterialMutationResult>
{
    private readonly MaterialsDbContext _context;

    public DeleteMaterialCommandHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<MaterialMutationResult> Handle(DeleteMaterialCommand request, CancellationToken cancellationToken)
    {
        var material = await _context.Materiales
            .FirstOrDefaultAsync(m => m.Id == request.Id && m.DeletedAt == null, cancellationToken);

        if (material is null)
            return new MaterialMutationResult(MaterialMutationStatus.NotFound);

        if (!request.EsAdmin && material.CreadorId != request.SolicitanteId)
            return new MaterialMutationResult(MaterialMutationStatus.Forbidden);

        // Soft delete: el archivo en R2 se conserva porque las asignaciones
        // existentes de alumnos siguen apuntando a ArchivoUrl.
        material.DeletedAt = DateTime.UtcNow;
        material.Publicado = false;
        material.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new MaterialMutationResult(MaterialMutationStatus.Ok);
    }
}
