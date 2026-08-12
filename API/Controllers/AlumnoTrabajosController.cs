using Back_end_clases.Domain.Enums;
using Back_end_clases.Infrastructure.Data;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Back_end_clases.API.Controllers;

[ApiController]
[Route("api/v1/alumno/trabajos")]
[Authorize(Roles = "TUTOR, ALUMNO")]
public class AlumnoTrabajosController(MaterialsDbContext db, IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyAssignments([FromQuery] Guid? alumnoId)
    {
        var allowedIds = GetAllowedStudentIds();
        if (allowedIds.Count == 0) return Unauthorized();

        var targetId = alumnoId.HasValue && allowedIds.Contains(alumnoId.Value)
            ? alumnoId.Value
            : allowedIds.First();

        var rows = await db.AsignacionAlumnos
            .Where(aa => aa.AlumnoId == targetId)
            .Include(aa => aa.Asignacion)
                .ThenInclude(a => a.Material)
                    .ThenInclude(m => m.Tipo)
            .OrderByDescending(aa => aa.Asignacion.FechaAsignacion)
            .Select(aa => new TrabajoRow(
                aa.Id,
                aa.AsignacionId,
                aa.AlumnoId,
                aa.Estado,
                aa.FechaInicio,
                aa.FechaCompletado,
                aa.Retroalimentacion,
                aa.Asignacion.FechaAsignacion,
                aa.Asignacion.FechaLimite,
                aa.Asignacion.Instrucciones,
                aa.Asignacion.AsignadoPor,
                aa.Asignacion.Material.Id,
                aa.Asignacion.Material.Titulo,
                aa.Asignacion.Material.Descripcion,
                aa.Asignacion.Material.Tipo.Nombre,
                aa.Asignacion.Material.Tipo.Clave,
                aa.Asignacion.Material.ArchivoUrl,
                aa.Asignacion.Material.ThumbnailUrl,
                aa.Asignacion.Material.ContenidoJson,
                null))
            .ToListAsync();

        var names = await GetAsignadoPorNombresAsync(rows.Select(r => r.AsignadoPorId));
        var trabajos = rows.Select(r => MapListItem(r, names)).ToList();

        return Ok(trabajos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAssignment(int id)
    {
        var allowedIds = GetAllowedStudentIds();
        if (allowedIds.Count == 0) return Unauthorized();

        var row = await db.AsignacionAlumnos
            .Where(aa => aa.Id == id && allowedIds.Contains(aa.AlumnoId))
            .Include(aa => aa.Asignacion)
                .ThenInclude(a => a.Material)
                    .ThenInclude(m => m.Tipo)
            .Select(aa => new TrabajoDetailRow(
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
                aa.Asignacion.FechaAsignacion,
                aa.Asignacion.FechaLimite,
                aa.Asignacion.Instrucciones,
                aa.Asignacion.AsignadoPor,
                aa.Asignacion.Material.Id,
                aa.Asignacion.Material.Titulo,
                aa.Asignacion.Material.Descripcion,
                aa.Asignacion.Material.Tipo.Nombre,
                aa.Asignacion.Material.Tipo.Clave,
                aa.Asignacion.Material.ArchivoUrl,
                aa.Asignacion.Material.ThumbnailUrl,
                aa.Asignacion.Material.ContenidoJson,
                aa.Asignacion.Material.CriteriosJson))
            .FirstOrDefaultAsync();

        if (row == null) return NotFound();

        var names = await GetAsignadoPorNombresAsync([row.AsignadoPorId]);
        return Ok(MapDetail(row, names));
    }

    // Iniciar/completar estaban restringidos a rol ALUMNO (con un Forbid() explícito para
    // TUTOR), pero no existe ningún alta de cuentas ALUMNO en el sistema — el tutor es hoy
    // el único usuario real que llega a este controlador. Se abre a ambos roles (heredado
    // del [Authorize] de la clase) para que la funcionalidad sea usable mientras no exista
    // un login propio del alumno.
    [HttpPost("{id}/iniciar")]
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

    private async Task<IReadOnlyDictionary<Guid, string>> GetAsignadoPorNombresAsync(IEnumerable<Guid> userIds)
    {
        var ids = userIds.Distinct().ToArray();
        if (ids.Length == 0)
            return new Dictionary<Guid, string>();

        var connectionString = configuration.GetConnectionString("MaterialsDb")
            ?? throw new InvalidOperationException("Connection string 'MaterialsDb' is not configured.");

        await using var conn = new NpgsqlConnection(connectionString);
        const string sql = """
            SELECT
                id AS Id,
                TRIM(CONCAT(name, ' ', father_last_name)) AS Nombre
            FROM "user"
            WHERE id = ANY(@Ids);
            """;

        var rows = await conn.QueryAsync<(Guid Id, string Nombre)>(sql, new { Ids = ids });
        return rows.ToDictionary(r => r.Id, r => r.Nombre);
    }

    private static object MapListItem(TrabajoRow r, IReadOnlyDictionary<Guid, string> names) => new
    {
        r.Id,
        r.AsignacionId,
        r.AlumnoId,
        Estado = r.Estado.ToString(),
        r.FechaInicio,
        r.FechaCompletado,
        r.Retroalimentacion,
        Asignacion = new
        {
            r.FechaAsignacion,
            r.FechaLimite,
            r.Instrucciones,
            asignadoPorId = r.AsignadoPorId,
            asignadoPorNombre = names.GetValueOrDefault(r.AsignadoPorId),
            Material = new
            {
                Id = r.MaterialId,
                Titulo = r.MaterialTitulo,
                Descripcion = r.MaterialDescripcion,
                Tipo = r.MaterialTipoNombre,
                TipoClave = r.MaterialTipoClave,
                ArchivoUrl = r.MaterialArchivoUrl,
                ThumbnailUrl = r.MaterialThumbnailUrl,
                ContenidoJson = r.MaterialContenidoJson
            }
        }
    };

    private static object MapDetail(TrabajoDetailRow r, IReadOnlyDictionary<Guid, string> names) => new
    {
        r.Id,
        r.AsignacionId,
        r.AlumnoId,
        Estado = r.Estado.ToString(),
        r.FechaInicio,
        r.FechaCompletado,
        r.RespuestaJson,
        r.EvidenciaUrls,
        r.Retroalimentacion,
        r.EvaluacionAutoJson,
        r.CalificacionManual,
        Asignacion = new
        {
            r.FechaAsignacion,
            r.FechaLimite,
            r.Instrucciones,
            asignadoPorId = r.AsignadoPorId,
            asignadoPorNombre = names.GetValueOrDefault(r.AsignadoPorId),
            Material = new
            {
                Id = r.MaterialId,
                Titulo = r.MaterialTitulo,
                Descripcion = r.MaterialDescripcion,
                Tipo = r.MaterialTipoNombre,
                TipoClave = r.MaterialTipoClave,
                ArchivoUrl = r.MaterialArchivoUrl,
                ThumbnailUrl = r.MaterialThumbnailUrl,
                ContenidoJson = r.MaterialContenidoJson,
                CriteriosJson = r.MaterialCriteriosJson
            }
        }
    };

    private sealed record TrabajoRow(
        int Id,
        int AsignacionId,
        Guid AlumnoId,
        EstadoAsignacion Estado,
        DateTime? FechaInicio,
        DateTime? FechaCompletado,
        string? Retroalimentacion,
        DateTime FechaAsignacion,
        DateTime? FechaLimite,
        string? Instrucciones,
        Guid AsignadoPorId,
        int MaterialId,
        string MaterialTitulo,
        string? MaterialDescripcion,
        string MaterialTipoNombre,
        string MaterialTipoClave,
        string? MaterialArchivoUrl,
        string? MaterialThumbnailUrl,
        string? MaterialContenidoJson,
        string? MaterialCriteriosJson);

    private sealed record TrabajoDetailRow(
        int Id,
        int AsignacionId,
        Guid AlumnoId,
        EstadoAsignacion Estado,
        DateTime? FechaInicio,
        DateTime? FechaCompletado,
        string? RespuestaJson,
        List<string>? EvidenciaUrls,
        string? Retroalimentacion,
        string? EvaluacionAutoJson,
        string? CalificacionManual,
        DateTime FechaAsignacion,
        DateTime? FechaLimite,
        string? Instrucciones,
        Guid AsignadoPorId,
        int MaterialId,
        string MaterialTitulo,
        string? MaterialDescripcion,
        string MaterialTipoNombre,
        string MaterialTipoClave,
        string? MaterialArchivoUrl,
        string? MaterialThumbnailUrl,
        string? MaterialContenidoJson,
        string? MaterialCriteriosJson);
}
