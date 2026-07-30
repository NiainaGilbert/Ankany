// Ankany/Controllers/IndisponibilitesController.cs
using System.Security.Claims;
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Indisponibilites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IndisponibilitesController : ControllerBase
{
    private readonly IIndisponibiliteService _indisponibiliteService;

    public IndisponibilitesController(IIndisponibiliteService indisponibiliteService)
    {
        _indisponibiliteService = indisponibiliteService;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<IndisponibiliteDto>>> GetBySalle([FromQuery] int salleId)
    {
        return Ok(await _indisponibiliteService.GetBySalleAsync(salleId));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<ActionResult<IndisponibiliteDto>> Create([FromBody] IndisponibiliteCreateDto dto)
    {
        var created = await _indisponibiliteService.CreateAsync(CurrentUserId, dto);
        return Ok(created);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _indisponibiliteService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}