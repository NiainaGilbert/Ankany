// Ankany.Application/Entities/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace Ankany.Application.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string Nom { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public bool CompteActif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    // Navigation (inchangé)
    public ICollection<Reservation> ReservationsDemandees { get; set; } = new List<Reservation>();
    public ICollection<Reservation> ReservationsTraitees { get; set; } = new List<Reservation>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<IndisponibiliteSalle> IndisponibilitesDeclarees { get; set; } = new List<IndisponibiliteSalle>();
}