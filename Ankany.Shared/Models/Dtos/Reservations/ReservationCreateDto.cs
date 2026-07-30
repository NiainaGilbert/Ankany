// Ankany.Shared/Models/Dtos/Reservations/ReservationCreateDto.cs
namespace Ankany.Shared.Models.Dtos.Reservations;

public class ReservationCreateDto
{
    public int SalleId { get; set; }
    public DateTime Periode { get; set; }
    public string Motif { get; set; } = string.Empty;
}