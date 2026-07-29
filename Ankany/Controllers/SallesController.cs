// Ankany/Controllers/SallesController.cs
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Salles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SallesController : ControllerBase
{
    private readonly ISalleService _salleService;

    public SallesController(ISalleService salleService)
    {
        _salleService = salleService;
    }

    [HttpGet]
    public async Task<ActionResult<List<SalleDto>>> GetAll([FromQuery] SalleFilterDto filter)
    {
        return Ok(await _salleService.GetAllAsync(filter));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SalleDto>> GetById(int id)
    {
        var salle = await _salleService.GetByIdAsync(id);
        return salle is null ? NotFound() : Ok(salle);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<ActionResult<SalleDto>> Create([FromBody] SalleCreateDto dto)
    {
        var created = await _salleService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<IActionResult> Update(int id, [FromBody] SalleUpdateDto dto)
    {
        var updated = await _salleService.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _salleService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}