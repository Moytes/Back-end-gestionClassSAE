using System.Security.Claims;
using Back_end_clases.Application.Commands;
using Back_end_clases.Domain.Enums;
using Back_end_clases.Infrastructure.Data;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Back_end_clases.API.Controllers;

public record SetRetroalimentacionRequest(string Retroalimentacion, string? CalificacionManual);

public record SetEstadoAsignacionRequest(string Estado);

[ApiController]
[Route("api/v1/asignaciones")]
public class AsignacionesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly MaterialsDbContext _context;
    private readonly IConfiguration _configuration;

    public AsignacionesController(IMediator mediator, MaterialsDbContext context, IConfiguration configuration)
    {
        _mediator = mediator;
        _context = context;
        _configuration = configuration;
    }

    private Guid? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private bool IsAdmin => User.IsInRole("ADMIN");

    [HttpPost]
    [Authorize(Roles = "ADMIN, DOCENTE")]
    public async Task<IActionResult> CreateAsignacion([FromBody] CreateAsignacionCommand command)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        // AsignadoPor siempre se deriva del JWT; se ignora cualquier valor del body.
        var effectiveCommand = command with { AsignadoPor = userId.Value };

        if (!IsAdmin)
        {
            var fueraDeGrupo = await GetAlumnosFueraDeAlcance(userId.Value, effectiveCommand.AlumnosIds);
            if (fueraDeGrupo.Count > 0)
                return Forbid();
        }

        var result = await _mediator.Send(effectiveCommand);

        return result.Status switch
        {
            CreateAsignacionStatus.MaterialNotFound => NotFound(new { message = "El material no existe." }),
            CreateAsignacionStatus.MaterialNotPublished => BadRequest(new { message = "Solo se pueden asignar materiales publicados por un especialista." }),
            _ => Created($"/api/v1/asignaciones/{result.AsignacionId}", new { id = result.AsignacionId })
        };
    }

    /// <summary>Asignaciones creadas por el docente autenticado, con el estado de cada alumno.</summary>
    [HttpGet("mias")]
    [Authorize(Roles = "ADMIN, DOCENTE")]
    public async Task<IActionResult> GetMisAsignaciones()
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var asignaciones = await _context.Asignaciones
            .AsNoTracking()
            .Include(a => a.Material)
            .Include(a => a.Alumnos)
            .Where(a => a.AsignadoPor == userId.Value)
            .OrderByDescending(a => a.FechaAsignacion)
            .Select(a => new
            {
                a.Id,
                a.FechaAsignacion,
                a.FechaLimite,
                a.Instrucciones,
                Material = new { a.Material.Id, a.Material.Titulo },
                Alumnos = a.Alumnos.Select(al => new
                {
                    al.Id,
                    al.AlumnoId,
                    al.Estado,
                    al.FechaCompletado,
                    al.Retroalimentacion
                })
            })
            .ToListAsync();

        return Ok(asignaciones);
    }

    /// <summary>Filas de asignación-alumno para un alumno (catálogo / expediente docente).</summary>
    [HttpGet("alumno/{alumnoId:guid}")]
    [Authorize(Roles = "ADMIN, DOCENTE, ESPECIALISTA")]
    public async Task<IActionResult> GetAsignacionesPorAlumno(Guid alumnoId)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        if (User.IsInRole("DOCENTE") && !IsAdmin)
        {
            var fuera = await GetAlumnosFueraDeAlcance(userId.Value, [alumnoId]);
            if (fuera.Count > 0)
                return Forbid();
        }
        else if (!IsAdmin)
        {
            if (!await AlumnoTieneRegistroAsync(alumnoId))
                return Forbid();
        }

        var rows = await _context.AsignacionAlumnos
            .AsNoTracking()
            .Where(aa => aa.AlumnoId == alumnoId)
            .OrderByDescending(aa => aa.Asignacion.FechaAsignacion)
            .Select(aa => new
            {
                aa.Id,
                aa.AsignacionId,
                MaterialId = aa.Asignacion.MaterialId,
                MaterialTitulo = aa.Asignacion.Material.Titulo,
                aa.Asignacion.FechaAsignacion,
                aa.Asignacion.FechaLimite,
                aa.Asignacion.Instrucciones,
                Estado = aa.Estado.ToString(),
                aa.FechaCompletado,
                aa.Retroalimentacion,
                aa.CalificacionManual
            })
            .ToListAsync();

        return Ok(rows);
    }

    /// <summary>Conteos de estado de asignaciones-alumno (panel docente / especialistas).</summary>
    [HttpGet("resumen")]
    [Authorize(Roles = "ADMIN, DOCENTE, ESPECIALISTA")]
    public async Task<IActionResult> GetResumenAsignaciones([FromQuery] int? schoolYearId = null)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var query = _context.AsignacionAlumnos.AsNoTracking().AsQueryable();

        if (User.IsInRole("DOCENTE") && !IsAdmin)
            query = query.Where(aa => aa.Asignacion.AsignadoPor == userId.Value);

        if (schoolYearId.HasValue)
            query = query.Where(aa => aa.Asignacion.CicloId == schoolYearId.Value);

        var counts = await query
            .GroupBy(aa => aa.Estado)
            .Select(g => new { Estado = g.Key, Count = g.Count() })
            .ToListAsync();

        var byEstado = counts.ToDictionary(c => c.Estado, c => c.Count);

        return Ok(new
        {
            total = counts.Sum(c => c.Count),
            pendiente = byEstado.GetValueOrDefault(EstadoAsignacion.PENDIENTE),
            enProgreso = byEstado.GetValueOrDefault(EstadoAsignacion.EN_PROGRESO),
            completado = byEstado.GetValueOrDefault(EstadoAsignacion.COMPLETADO),
            evaluado = byEstado.GetValueOrDefault(EstadoAsignacion.EVALUADO)
        });
    }

    [HttpPatch("alumnos/{id:int}/retroalimentacion")]
    [Authorize(Roles = "ADMIN, DOCENTE")]
    public async Task<IActionResult> SetRetroalimentacion(int id, [FromBody] SetRetroalimentacionRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var asignacionAlumno = await _context.AsignacionAlumnos
            .Include(aa => aa.Asignacion)
            .FirstOrDefaultAsync(aa => aa.Id == id);

        if (asignacionAlumno is null)
            return NotFound();

        if (!IsAdmin && asignacionAlumno.Asignacion.AsignadoPor != userId.Value)
            return Forbid();

        asignacionAlumno.Retroalimentacion = request.Retroalimentacion;
        asignacionAlumno.CalificacionManual = request.CalificacionManual;
        asignacionAlumno.EvaluadoPor = userId.Value;
        asignacionAlumno.FechaEvaluacion = DateTime.UtcNow;
        if (asignacionAlumno.Estado == EstadoAsignacion.COMPLETADO)
            asignacionAlumno.Estado = EstadoAsignacion.EVALUADO;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Retroalimentación registrada.", estado = asignacionAlumno.Estado.ToString() });
    }

    [HttpPatch("alumnos/{id:int}/estado")]
    [Authorize(Roles = "ADMIN, DOCENTE")]
    public async Task<IActionResult> SetEstado(int id, [FromBody] SetEstadoAsignacionRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Estado) ||
            !Enum.TryParse<EstadoAsignacion>(request.Estado.Trim(), ignoreCase: false, out var nuevoEstado))
        {
            return BadRequest(new { message = "Estado no válido." });
        }

        var asignacionAlumno = await _context.AsignacionAlumnos
            .Include(aa => aa.Asignacion)
            .FirstOrDefaultAsync(aa => aa.Id == id);

        if (asignacionAlumno is null)
            return NotFound();

        if (!IsAdmin && asignacionAlumno.Asignacion.AsignadoPor != userId.Value)
            return Forbid();

        asignacionAlumno.Estado = nuevoEstado;

        if (nuevoEstado is EstadoAsignacion.COMPLETADO or EstadoAsignacion.EVALUADO)
        {
            asignacionAlumno.FechaCompletado ??= DateTime.UtcNow;
        }
        else if (nuevoEstado == EstadoAsignacion.PENDIENTE)
        {
            asignacionAlumno.FechaCompletado = null;
        }

        await _context.SaveChangesAsync();

        return Ok(new { id = asignacionAlumno.Id, estado = asignacionAlumno.Estado.ToString() });
    }

    /// <summary>
    /// Devuelve los AlumnosIds que NO pertenecen a ningún grupo del docente (base compartida
    /// con backend-core: user_group + registration, mismo patrón que backend-reportes usa
    /// para leer tablas de otros servicios).
    /// </summary>
    private async Task<List<Guid>> GetAlumnosFueraDeAlcance(Guid docenteUserId, List<Guid> alumnosIds)
    {
        if (alumnosIds.Count == 0)
            return [];

        var connectionString = _configuration.GetConnectionString("MaterialsDb")
            ?? throw new InvalidOperationException("Connection string 'MaterialsDb' is not configured.");

        await using var conn = new NpgsqlConnection(connectionString);
        const string sql = """
            SELECT r.student_id
            FROM "registration" r
            JOIN "user_group" ug ON ug.group_id = r.group_id AND ug.school_year_id = r.school_year_id
            WHERE ug.user_id = @DocenteUserId
              AND r.student_id = ANY(@AlumnosIds);
            """;

        var alumnosEnAlcance = (await conn.QueryAsync<Guid>(sql, new
        {
            DocenteUserId = docenteUserId,
            AlumnosIds = alumnosIds.ToArray()
        })).ToHashSet();

        return alumnosIds.Where(id => !alumnosEnAlcance.Contains(id)).ToList();
    }

    private async Task<bool> AlumnoTieneRegistroAsync(Guid alumnoId)
    {
        var connectionString = _configuration.GetConnectionString("MaterialsDb")
            ?? throw new InvalidOperationException("Connection string 'MaterialsDb' is not configured.");

        await using var conn = new NpgsqlConnection(connectionString);
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM "registration" r WHERE r.student_id = @AlumnoId
            );
            """;

        return await conn.ExecuteScalarAsync<bool>(sql, new { AlumnoId = alumnoId });
    }
}
