// Ankany.Application/Interfaces/IStatsService.cs
using Ankany.Shared.Models.Dtos.Stats;

namespace Ankany.Application.Services.Interfaces;

public interface IStatsService
{
    Task<StatsOverviewDto> GetOverviewAsync(StatsFilterDto filter);
}
