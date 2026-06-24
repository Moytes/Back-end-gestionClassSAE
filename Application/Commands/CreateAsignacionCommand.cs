using Back_end_clases.Domain.Entities;
using Back_end_clases.Infrastructure.Data;
using MediatR;

namespace Back_end_clases.Application.Commands;

public record CreateAsignacionCommand(
    int MaterialId,
    List<Guid> AlumnosIds,
    int CicloId,
    int? SuscripcionAcademiaId,
    DateTime? FechaLimite,
    string? Instrucciones,
    Guid AsignadoPor
) : IRequest<int>;

public class CreateAsignacionCommandHandler : IRequestHandler<CreateAsignacionCommand, int>
{
    private readonly MaterialsDbContext _context;

    public CreateAsignacionCommandHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateAsignacionCommand request, CancellationToken cancellationToken)
    {
        var asignacion = new Asignacion
        {
            MaterialId = request.MaterialId,
            CicloId = request.CicloId,
            SuscripcionAcademiaId = request.SuscripcionAcademiaId,
            FechaLimite = request.FechaLimite,
            Instrucciones = request.Instrucciones,
            AsignadoPor = request.AsignadoPor,
            Activa = true,
            Alumnos = request.AlumnosIds.Select(id => new AsignacionAlumno { AlumnoId = id }).ToList()
        };

        _context.Asignaciones.Add(asignacion);
        await _context.SaveChangesAsync(cancellationToken);

        return asignacion.Id;
    }
}
