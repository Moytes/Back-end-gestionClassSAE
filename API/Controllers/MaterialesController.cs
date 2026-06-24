using Back_end_clases.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Back_end_clases.API.Controllers;

[ApiController]
[Route("api/v1/materiales")]
public class MaterialesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MaterialesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN, DIRECTOR_USAER, ESPECIALISTA_COM, ESPECIALISTA_PSI, ESPECIALISTA_APR")]
    public async Task<IActionResult> CreateMaterial([FromBody] CreateMaterialCommand command)
    {
        // En un entorno real, CreadorId se extrae del JWT Claim
        var result = await _mediator.Send(command);
        return Created($"/api/v1/materiales/{result}", new { id = result });
    }
}
