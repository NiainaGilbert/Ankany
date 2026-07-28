// Ankany.Application/Entities/Equipement.cs
namespace Ankany.Application.Entities;

public class Equipement
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;

    // Navigation
    public ICollection<SalleEquipement> SalleEquipements { get; set; } = new List<SalleEquipement>();
}