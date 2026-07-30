// Ankany.Shared/Models/Dtos/Reservations/ReservationDto.cs
namespace Ankany.Shared.Models.Dtos.Reservations;

public class ReservationDto
{
    public int Id { get; set; }
    public int SalleId { get; set; }
    public string SalleNom { get; set; } = string.Empty;
    public string DemandeurId { get; set; } = string.Empty;
    public string DemandeurEmail { get; set; } = string.Empty;
    public DateTime Periode { get; set; }
    public string Statut { get; set; } = string.Empty;
    public string Motif { get; set; } = string.Empty;
    public string? MotifRefus { get; set; }
    public DateTime DateCreation { get; set; }
    public DateTime? DateDecision { get; set; }
}