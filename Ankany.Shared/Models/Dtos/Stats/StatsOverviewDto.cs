// Ankany.Shared/Models/Dtos/Stats/StatsOverviewDto.cs
namespace Ankany.Shared.Models.Dtos.Stats;

public class StatsOverviewDto
{
    public int TauxOccupationPercent { get; set; }
    public int TotalReservations { get; set; }
    public string CreneauPointe { get; set; } = string.Empty; // ex: "14:00 - 16:00"
    public List<RoomOccupancyDto> OccupationParSalle { get; set; } = [];
}