using Back_end_clases.Domain.Entities;
using Back_end_clases.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.Application.Queries;

public record GetTiposMaterialQuery : IRequest<List<TipoMaterial>>;

public class GetTiposMaterialQueryHandler : IRequestHandler<GetTiposMaterialQuery, List<TipoMaterial>>
{
    private readonly MaterialsDbContext _context;

    public GetTiposMaterialQueryHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<List<TipoMaterial>> Handle(GetTiposMaterialQuery request, CancellationToken cancellationToken)
    {
        return await _context.TiposMaterial.AsNoTracking().ToListAsync(cancellationToken);
    }
}
