// Ankany.Shared/Models/Dtos/Stats/RoomOccupancyDto.cs
namespace Ankany.Shared.Models.Dtos.Stats;

public class RoomOccupancyDto
{
    public string SalleNom { get; set; } = string.Empty;
    public int Percent { get; set; }
}