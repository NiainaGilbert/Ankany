// Ankany.Application/Entities/Reservation.cs
namespace Ankany.Application.Entities;

public enum StatutReservation
{
    EnAttente,
    Acceptee,
    Refusee,
    Annulee
}

public class Reservation
{
    public int Id { get; set; }

    public int SalleId { get; set; }
    public Guid DemandeurId { get; set; }
    public Guid? TraiteParId { get; set; }

    public DateTime Periode { get; set; }
    public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;
    public string Motif { get; set; } = string.Empty;
    public string? MotifRefus { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime? DateDecision { get; set; }

    // Navigation
    public Salle Salle { get; set; } = null!;
    public ApplicationUser Demandeur { get; set; } = null!;
    public ApplicationUser? TraitePar { get; set; }
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}