// Ankany/Controllers/StatsController.cs
using Ankany.Application.Common;
using Ankany.Application.Services.Interfaces;
using Ankany.Shared.Models.Dtos.Stats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ankany.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Logistique)]
public class StatsController : ControllerBase
{
    private readonly IStatsService _statsService;

    public StatsController(IStatsService statsService)
    {
        _statsService = statsService;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<StatsOverviewDto>> GetOverview([FromQuery] StatsFilterDto filter)
    {
        return Ok(await _statsService.GetOverviewAsync(filter));
    }
}