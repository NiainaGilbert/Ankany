// Ankany.Application/Entities/Salle.cs
namespace Ankany.Application.Entities;

public class Salle
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public int Capacite { get; set; }
    public string Batiment { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;

    // Navigation
    public ICollection<SalleEquipement> SalleEquipements { get; set; } = new List<SalleEquipement>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<IndisponibiliteSalle> Indisponibilites { get; set; } = new List<IndisponibiliteSalle>();
}