// Ankany.Shared/Models/Dtos/Stats/StatsFilterDto.cs
namespace Ankany.Shared.Models.Dtos.Stats;

public class StatsFilterDto
{
    public int? Annee { get; set; }
    public int? Mois { get; set; } // null = toute la période
}