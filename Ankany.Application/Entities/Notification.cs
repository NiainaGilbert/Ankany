// Ankany.Application/Entities/Notification.cs
namespace Ankany.Application.Entities;

public class Notification
{
    public int Id { get; set; }

    public int ReservationId { get; set; }
    public Guid DestinataireId { get; set; }

    public string Contenu { get; set; } = string.Empty;
    public DateTime DateEnvoi { get; set; } = DateTime.UtcNow;
    public bool EnvoyeAvecSucces { get; set; }

    // Navigation
    public Reservation Reservation { get; set; } = null!;
    public ApplicationUser Destinataire { get; set; } = null!;
}