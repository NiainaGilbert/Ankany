// Ankany/Controllers/EquipementsController.cs
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Equipements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EquipementsController : ControllerBase
{
    private readonly IEquipementService _equipementService;

    public EquipementsController(IEquipementService equipementService)
    {
        _equipementService = equipementService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EquipementDto>>> GetAll()
    {
        return Ok(await _equipementService.GetAllAsync());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<ActionResult<EquipementDto>> Create([FromBody] EquipementCreateDto dto)
    {
        var created = await _equipementService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _equipementService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}