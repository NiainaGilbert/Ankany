// Ankany.Application/Entities/SalleEquipement.cs
namespace Ankany.Application.Entities;

public class SalleEquipement
{
    public int SalleId { get; set; }
    public int EquipementId { get; set; }

    // Navigation
    public Salle Salle { get; set; } = null!;
    public Equipement Equipement { get; set; } = null!;
}