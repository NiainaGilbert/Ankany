// Ankany.Shared/Models/Dtos/Reservations/PlanningRequestDto.cs
namespace Ankany.Shared.Models.Dtos.Reservations;

public class PlanningRequestDto
{
    public int? SalleId { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
}