using Back_end_clases.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Back_end_clases.API.Controllers;

[ApiController]
[Route("api/v1/catalogos")]
public class CatalogosController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("tipos-material")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTiposMaterial()
    {
        var result = await _mediator.Send(new GetTiposMaterialQuery());
        return Ok(result);
    }
}
