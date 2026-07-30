// Ankany/Controllers/ReservationsController.cs
using System.Security.Claims;
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Create([FromBody] ReservationCreateDto dto)
    {
        var result = await _reservationService.CreateAsync(CurrentUserId, dto);

        return result.Succeeded
            ? Ok(result.Data)
            : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<ReservationDto>>> GetMine()
    {
        var result = await _reservationService.GetMineAsync(CurrentUserId);
        return result.Succeeded
            ? Ok(result.Data)
            : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("pending")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<ActionResult<List<ReservationDto>>> GetPending()
    {
        var result = await _reservationService.GetPendingAsync();
        return result.Succeeded
            ? Ok(result.Data)
            : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<ActionResult<List<ReservationDto>>> GetByStatut([FromQuery] string statut)
    {
        var result = await _reservationService.GetByStatutAsync(statut);
        return result.Succeeded
            ? Ok(result.Data)
            : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("planning")]
    public async Task<ActionResult<List<ReservationDto>>> GetPlanning([FromBody] PlanningRequestDto dto)
    {
        var result = await _reservationService.GetPlanningAsync(dto);
        return result.Succeeded
            ? Ok(result.Data)
            : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPatch("{id}/approve")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<IActionResult> Approve(int id)
    {
        var success = await _reservationService.ApproveAsync(id, CurrentUserId);
        return success ? NoContent() : NotFound();
    }

    [HttpPatch("{id}/reject")]
    [Authorize(Roles = Roles.Logistique)]
    public async Task<IActionResult> Reject(int id, [FromBody] ReservationDecisionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MotifRefus))
            return BadRequest(new { message = "Le motif de refus est requis." });

        var success = await _reservationService.RejectAsync(id, CurrentUserId, dto.MotifRefus);
        return success ? NoContent() : NotFound();
    }
}