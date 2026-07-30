using Back_end_clases.Domain.Entities;
using Back_end_clases.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.Application.Commands;

public enum CreateAsignacionStatus
{
    Ok,
    MaterialNotFound,
    MaterialNotPublished
}

public record CreateAsignacionResult(CreateAsignacionStatus Status, int? AsignacionId = null);

public record CreateAsignacionCommand(
    int MaterialId,
    List<Guid> AlumnosIds,
    int CicloId,
    int? SuscripcionAcademiaId,
    DateTime? FechaLimite,
    string? Instrucciones,
    Guid AsignadoPor
) : IRequest<CreateAsignacionResult>;

public class CreateAsignacionCommandHandler : IRequestHandler<CreateAsignacionCommand, CreateAsignacionResult>
{
    private readonly MaterialsDbContext _context;

    public CreateAsignacionCommandHandler(MaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<CreateAsignacionResult> Handle(CreateAsignacionCommand request, CancellationToken cancellationToken)
    {
        var material = await _context.Materiales
            .Where(m => m.Id == request.MaterialId && m.DeletedAt == null)
            .Select(m => new { m.Publicado })
            .FirstOrDefaultAsync(cancellationToken);

        if (material is null)
            return new CreateAsignacionResult(CreateAsignacionStatus.MaterialNotFound);

        if (!material.Publicado)
            return new CreateAsignacionResult(CreateAsignacionStatus.MaterialNotPublished);

        var asignacion = new Asignacion
        {
            MaterialId = request.MaterialId,
            CicloId = request.CicloId,
            SuscripcionAcademiaId = request.SuscripcionAcademiaId,
            // Npgsql exige Kind=Utc para columnas timestamptz; una fecha simple
            // (ej. "2026-08-15") llega deserializada con Kind=Unspecified.
            FechaLimite = request.FechaLimite.HasValue
                ? DateTime.SpecifyKind(request.FechaLimite.Value, DateTimeKind.Utc)
                : null,
            Instrucciones = request.Instrucciones,
            AsignadoPor = request.AsignadoPor,
            Activa = true,
            Alumnos = request.AlumnosIds.Select(id => new AsignacionAlumno { AlumnoId = id }).ToList()
        };

        _context.Asignaciones.Add(asignacion);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateAsignacionResult(CreateAsignacionStatus.Ok, asignacion.Id);
    }
}
