using Back_end_clases.Domain.Enums;
using Back_end_clases.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Back_end_clases.API.Controllers;

[ApiController]
[Route("api/v1/alumno/trabajos")]
[Authorize(Roles = "TUTOR, ALUMNO")]
public class AlumnoTrabajosController(MaterialsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyAssignments([FromQuery] Guid? alumnoId)
    {
        var allowedIds = GetAllowedStudentIds();
        if (allowedIds.Count == 0) return Unauthorized();

        var targetId = alumnoId.HasValue && allowedIds.Contains(alumnoId.Value)
            ? alumnoId.Value
            : allowedIds.First();

        var trabajos = await db.AsignacionAlumnos
            .Where(aa => aa.AlumnoId == targetId)
            .Include(aa => aa.Asignacion)
                .ThenInclude(a => a.Material)
                    .ThenInclude(m => m.Tipo)
            .OrderByDescending(aa => aa.Asignacion.FechaAsignacion)
            .Select(aa => new
            {
                aa.Id,
                aa.AsignacionId,
                aa.AlumnoId,
                aa.Estado,
                aa.FechaInicio,
                aa.FechaCompletado,
                aa.Retroalimentacion,
                Asignacion = new
                {
                    aa.Asignacion.FechaAsignacion,
                    aa.Asignacion.FechaLimite,
                    aa.Asignacion.Instrucciones,
                    Material = new
                    {
                        aa.Asignacion.Material.Id,
                        aa.Asignacion.Material.Titulo,
                        aa.Asignacion.Material.Descripcion,
                        Tipo = aa.Asignacion.Material.Tipo.Nombre,
                        TipoClave = aa.Asignacion.Material.Tipo.Clave,
                        aa.Asignacion.Material.ArchivoUrl,
                        aa.Asignacion.Material.ThumbnailUrl,
                        aa.Asignacion.Material.ContenidoJson
                    }
                }
            })
            .ToListAsync();

        return Ok(trabajos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAssignment(int id)
    {
        var allowedIds = GetAllowedStudentIds();
        if (allowedIds.Count == 0) return Unauthorized();

        var trabajo = await db.AsignacionAlumnos
            .Where(aa => aa.Id == id && allowedIds.Contains(aa.AlumnoId))
            .Include(aa => aa.Asignacion)
                .ThenInclude(a => a.Material)
                    .ThenInclude(m => m.Tipo)
            .Select(aa => new
            {
                aa.Id,
                aa.AsignacionId,
                aa.AlumnoId,
                aa.Estado,
                aa.FechaInicio,
                aa.FechaCompletado,
                aa.RespuestaJson,
                aa.EvidenciaUrls,
                aa.Retroalimentacion,
                aa.EvaluacionAutoJson,
                aa.CalificacionManual,
                Asignacion = new
                {
                    aa.Asignacion.FechaAsignacion,
                    aa.Asignacion.FechaLimite,
                    aa.Asignacion.Instrucciones,
                    Material = new
                    {
                        aa.Asignacion.Material.Id,
                        aa.Asignacion.Material.Titulo,
                        aa.Asignacion.Material.Descripcion,
                        Tipo = aa.Asignacion.Material.Tipo.Nombre,
                        TipoClave = aa.Asignacion.Material.Tipo.Clave,
                        aa.Asignacion.Material.ArchivoUrl,
                        aa.Asignacion.Material.ThumbnailUrl,
                        aa.Asignacion.Material.ContenidoJson,
                        aa.Asignacion.Material.CriteriosJson
                    }
                }
            })
            .FirstOrDefaultAsync();

        if (trabajo == null) return NotFound();
        return Ok(trabajo);
    }

    [HttpPost("{id}/iniciar")]
    [Authorize(Roles = "TUTOR, ALUMNO")]
    public async Task<IActionResult> StartAssignment(int id)
    {
        var allowedIds = GetAllowedStudentIds();
        if (allowedIds.Count == 0) return Unauthorized();

        var aa = await db.AsignacionAlumnos
            .FirstOrDefaultAsync(x => x.Id == id && allowedIds.Contains(x.AlumnoId));

        if (aa == null) return NotFound();
        if (aa.Estado != EstadoAsignacion.PENDIENTE)
            return BadRequest(new { message = "Este trabajo ya fue iniciado." });

        aa.Estado = EstadoAsignacion.EN_PROGRESO;
        aa.FechaInicio = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new { message = "Trabajo iniciado.", estado = aa.Estado.ToString() });
    }

    public record CompletarTrabajoRequest(string? RespuestaJson, List<string>? EvidenciaUrls);

    [HttpPost("{id}/completar")]
    [Authorize(Roles = "TUTOR, ALUMNO")]
    public async Task<IActionResult> CompleteAssignment(int id, [FromBody] CompletarTrabajoRequest request)
    {
        var allowedIds = GetAllowedStudentIds();
        if (allowedIds.Count == 0) return Unauthorized();

        var aa = await db.AsignacionAlumnos
            .FirstOrDefaultAsync(x => x.Id == id && allowedIds.Contains(x.AlumnoId));

        if (aa == null) return NotFound();
        if (aa.Estado == EstadoAsignacion.COMPLETADO || aa.Estado == EstadoAsignacion.EVALUADO)
            return BadRequest(new { message = "Este trabajo ya fue completado." });

        aa.Estado = EstadoAsignacion.COMPLETADO;
        aa.FechaCompletado = DateTime.UtcNow;
        aa.RespuestaJson = request.RespuestaJson;
        if (request.EvidenciaUrls?.Count > 0)
            aa.EvidenciaUrls = request.EvidenciaUrls;

        if (aa.FechaInicio == null)
            aa.FechaInicio = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Ok(new { message = "Trabajo completado exitosamente.", estado = aa.Estado.ToString() });
    }

    private List<Guid> GetAllowedStudentIds()
    {
        return User.FindAll("student_id")
            .Select(c => Guid.TryParse(c.Value, out var id) ? id : Guid.Empty)
            .Where(id => id != Guid.Empty)
            .ToList();
    }
}
