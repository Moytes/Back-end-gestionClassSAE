using System.Security.Claims;
using Back_end_clases.Application.Commands;
using Back_end_clases.Infrastructure.Data;
using Back_end_clases.Infrastructure.Storage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Back_end_clases.API.Controllers;

public record SetPublicadoRequest(bool Publicado);

[ApiController]
[Route("api/v1/materiales")]
public class MaterialesController : ControllerBase
{
    // Los 3 roles de especialista se unificaron en uno solo (ver ADR "MergeEspecialistaRoles"
    // en backend-core); ambas constantes quedaban con la misma lista de todas formas.
    private const string RolesCreadores = "ADMIN, ESPECIALISTA";
    private const string RolesValidadores = "ADMIN, ESPECIALISTA";
    private static readonly HashSet<string> NivelesDesempenoValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "INICIAL", "EN_PROCESO", "LOGRADO"
    };
    private const long MaxUploadBytes = 209_715_200; // 200 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg",
        ".mp3", ".wav", ".ogg", ".m4a",
        ".mp4", ".webm", ".mov",
        ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".zip"
    };

    private readonly IMediator _mediator;
    private readonly MaterialsDbContext _context;
    private readonly IR2StorageService _storage;
    private readonly ILogger<MaterialesController> _logger;

    public MaterialesController(
        IMediator mediator,
        MaterialsDbContext context,
        IR2StorageService storage,
        ILogger<MaterialesController> logger)
    {
        _mediator = mediator;
        _context = context;
        _storage = storage;
        _logger = logger;
    }

    private Guid? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private bool IsAdmin => User.IsInRole("ADMIN");

    /// <summary>
    /// Catálogo universal: cualquier usuario autenticado ve el material publicado
    /// (más sus propios borradores, para no romper los flujos de creación existentes).
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetMateriales(
        [FromQuery] string? tag = null,
        [FromQuery] int? tipoId = null,
        [FromQuery] short? grado = null,
        [FromQuery] int? nivelId = null,
        [FromQuery] int? attentionAreaId = null,
        [FromQuery] string? nivelDesempeno = null,
        [FromQuery] string? q = null)
    {
        var userId = GetCurrentUserId() ?? Guid.Empty;

        var query = _context.Materiales
            .AsNoTracking()
            .Include(m => m.Tipo)
            .Include(m => m.Tags)
            .Where(m => m.DeletedAt == null && (m.Publicado || m.CreadorId == userId));

        if (!string.IsNullOrWhiteSpace(tag))
            query = query.Where(m => m.Tags.Any(t => t.Tag == tag));

        if (tipoId.HasValue)
            query = query.Where(m => m.TipoId == tipoId.Value);

        if (nivelId.HasValue)
            query = query.Where(m => m.NivelId == nivelId.Value);

        if (attentionAreaId.HasValue)
            query = query.Where(m => m.AttentionAreaId == attentionAreaId.Value);

        if (!string.IsNullOrWhiteSpace(nivelDesempeno))
            query = query.Where(m => m.NivelDesempeno == nivelDesempeno);

        if (grado.HasValue)
            query = query.Where(m =>
                (!m.GradoMin.HasValue || m.GradoMin <= grado.Value) &&
                (!m.GradoMax.HasValue || m.GradoMax >= grado.Value));

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(m =>
                EF.Functions.ILike(m.Titulo, $"%{q}%") ||
                (m.Descripcion != null && EF.Functions.ILike(m.Descripcion, $"%{q}%")) ||
                (m.InstruccionesAplicacion != null && EF.Functions.ILike(m.InstruccionesAplicacion, $"%{q}%")) ||
                (m.PerfilRecomendado != null && EF.Functions.ILike(m.PerfilRecomendado, $"%{q}%")));

        var materiales = await query
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new
            {
                m.Id,
                m.Titulo,
                m.Descripcion,
                m.TipoId,
                TipoNombre = m.Tipo.Nombre,
                m.NivelId,
                m.GradoMin,
                m.GradoMax,
                m.DimensionId,
                m.AttentionAreaId,
                m.NivelDesempeno,
                m.InstruccionesAplicacion,
                m.MaterialesNecesarios,
                m.DuracionEstimadaMin,
                m.PerfilRecomendado,
                m.CreadorId,
                m.ArchivoUrl,
                m.ArchivoMime,
                m.ArchivoSize,
                m.ThumbnailUrl,
                m.ContenidoJson,
                m.CriteriosJson,
                m.Publicado,
                m.EvaluacionAuto,
                Tags = m.Tags.Select(t => t.Tag).ToList(),
                m.CreatedAt,
                m.UpdatedAt
            })
            .Take(100)
            .ToListAsync();

        return Ok(materiales);
    }

    /// <summary>Materiales del usuario autenticado (todos los estados).</summary>
    [HttpGet("mios")]
    [Authorize(Roles = RolesCreadores)]
    public async Task<IActionResult> GetMisMateriales([FromQuery] bool todos = false)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var query = _context.Materiales
            .AsNoTracking()
            .Include(m => m.Tipo)
            .Include(m => m.Tags)
            .Where(m => m.DeletedAt == null);

        // Un admin puede pedir el inventario completo con ?todos=true
        if (!(IsAdmin && todos))
            query = query.Where(m => m.CreadorId == userId.Value);

        var materiales = await query
            .OrderByDescending(m => m.UpdatedAt)
            .Select(m => new
            {
                m.Id,
                m.Titulo,
                m.Descripcion,
                m.TipoId,
                TipoNombre = m.Tipo.Nombre,
                m.NivelId,
                m.GradoMin,
                m.GradoMax,
                m.DimensionId,
                m.AttentionAreaId,
                m.NivelDesempeno,
                m.InstruccionesAplicacion,
                m.MaterialesNecesarios,
                m.DuracionEstimadaMin,
                m.PerfilRecomendado,
                m.CreadorId,
                m.ArchivoR2Key,
                m.ArchivoUrl,
                m.ArchivoMime,
                m.ArchivoSize,
                m.ThumbnailR2Key,
                m.ThumbnailUrl,
                m.ContenidoJson,
                m.CriteriosJson,
                m.Publicado,
                m.EvaluacionAuto,
                Tags = m.Tags.Select(t => t.Tag).ToList(),
                m.CreatedAt,
                m.UpdatedAt
            })
            .Take(500)
            .ToListAsync();

        return Ok(materiales);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetMaterial(int id)
    {
        var userId = GetCurrentUserId() ?? Guid.Empty;

        var material = await _context.Materiales
            .AsNoTracking()
            .Include(m => m.Tipo)
            .Include(m => m.Tags)
            .Where(m => m.Id == id && m.DeletedAt == null)
            .Select(m => new
            {
                m.Id,
                m.Titulo,
                m.Descripcion,
                m.TipoId,
                TipoNombre = m.Tipo.Nombre,
                m.NivelId,
                m.GradoMin,
                m.GradoMax,
                m.DimensionId,
                m.AttentionAreaId,
                m.NivelDesempeno,
                m.InstruccionesAplicacion,
                m.MaterialesNecesarios,
                m.DuracionEstimadaMin,
                m.PerfilRecomendado,
                m.CreadorId,
                m.ArchivoR2Key,
                m.ArchivoUrl,
                m.ArchivoMime,
                m.ArchivoSize,
                m.ThumbnailR2Key,
                m.ThumbnailUrl,
                m.ContenidoJson,
                m.CriteriosJson,
                m.Publicado,
                m.EvaluacionAuto,
                Tags = m.Tags.Select(t => t.Tag).ToList(),
                m.CreatedAt,
                m.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (material is null)
            return NotFound();

        // Los borradores solo son visibles para su creador o un admin
        if (!material.Publicado && material.CreadorId != userId && !IsAdmin)
            return Forbid();

        return Ok(material);
    }

    [HttpPost]
    [Authorize(Roles = RolesCreadores)]
    public async Task<IActionResult> CreateMaterial([FromBody] CreateMaterialCommand command)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        if (!string.IsNullOrEmpty(command.NivelDesempeno) && !NivelesDesempenoValidos.Contains(command.NivelDesempeno))
            return BadRequest(new { message = "nivelDesempeno debe ser INICIAL, EN_PROCESO o LOGRADO." });

        // El creador siempre se deriva del JWT; se ignora cualquier valor del body
        var result = await _mediator.Send(command with { CreadorId = userId.Value });
        return Created($"/api/v1/materiales/{result}", new { id = result });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RolesValidadores)]
    public async Task<IActionResult> UpdateMaterial(int id, [FromBody] UpdateMaterialCommand command)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        if (!string.IsNullOrEmpty(command.NivelDesempeno) && !NivelesDesempenoValidos.Contains(command.NivelDesempeno))
            return BadRequest(new { message = "nivelDesempeno debe ser INICIAL, EN_PROCESO o LOGRADO." });

        var result = await _mediator.Send(command with
        {
            Id = id,
            SolicitanteId = userId.Value,
            EsAdmin = IsAdmin
        });

        if (result.Status == MaterialMutationStatus.NotFound)
            return NotFound();
        if (result.Status == MaterialMutationStatus.Forbidden)
            return Forbid();

        await TryDeleteReplacedFiles(result);

        return NoContent();
    }

    [HttpPatch("{id:int}/publicado")]
    [Authorize(Roles = RolesValidadores)]
    public async Task<IActionResult> SetPublicado(int id, [FromBody] SetPublicadoRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var result = await _mediator.Send(new SetMaterialPublicadoCommand(id, request.Publicado, userId.Value, IsAdmin));

        if (result.Status == MaterialMutationStatus.NotFound)
            return NotFound();
        if (result.Status == MaterialMutationStatus.Forbidden)
            return Forbid();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RolesValidadores)]
    public async Task<IActionResult> DeleteMaterial(int id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var result = await _mediator.Send(new DeleteMaterialCommand(id, userId.Value, IsAdmin));

        if (result.Status == MaterialMutationStatus.NotFound)
            return NotFound();
        if (result.Status == MaterialMutationStatus.Forbidden)
            return Forbid();

        return NoContent();
    }

    /// <summary>
    /// Sube un archivo a Cloudflare R2 y devuelve { key, url, size, mime } para
    /// asociarlo después al material vía POST/PUT.
    /// </summary>
    [HttpPost("upload")]
    [Authorize(Roles = RolesValidadores)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> UploadFile(IFormFile file, [FromForm] string? kind = null)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "No se recibió ningún archivo." });

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            return BadRequest(new { message = $"Tipo de archivo no permitido ({extension}). Se aceptan imágenes, audio, video, PDF, Office y ZIP." });

        if (!_storage.IsConfigured)
            return StatusCode(503, new { message = "El almacenamiento de archivos (Cloudflare R2) aún no está configurado en el servidor. Configura la sección R2 de appsettings.json." });

        var folder = string.Equals(kind, "thumbnail", StringComparison.OrdinalIgnoreCase)
            ? "materiales/thumbnails"
            : "materiales";

        try
        {
            await using var stream = file.OpenReadStream();
            var uploaded = await _storage.UploadAsync(stream, file.FileName, file.ContentType, folder);

            return Ok(new
            {
                key = uploaded.Key,
                url = uploaded.Url,
                size = file.Length,
                mime = file.ContentType
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error subiendo archivo a R2");
            return StatusCode(502, new { message = "No se pudo subir el archivo al almacenamiento. Verifica las credenciales R2 y reintenta." });
        }
    }

    private async Task TryDeleteReplacedFiles(MaterialMutationResult result)
    {
        foreach (var key in new[] { result.ReplacedArchivoR2Key, result.ReplacedThumbnailR2Key })
        {
            if (string.IsNullOrEmpty(key) || !_storage.IsConfigured)
                continue;

            try
            {
                await _storage.DeleteAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo borrar el objeto R2 reemplazado {Key}", key);
            }
        }
    }
}
