using Back_end_clases.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Back_end_clases.API.Controllers;

[ApiController]
[Route("api/v1/asignaciones")]
public class AsignacionesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AsignacionesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN, DIRECTOR_USAER, DOCENTE")]
    public async Task<IActionResult> CreateAsignacion([FromBody] CreateAsignacionCommand command)
    {
        // En un entorno real, AsignadoPor se extrae del JWT Claim
        var result = await _mediator.Send(command);
        return Created($"/api/v1/asignaciones/{result}", new { id = result });
    }
}
