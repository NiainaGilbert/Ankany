// Ankany.Shared/Models/Dtos/Salles/SalleDto.cs
using Ankany.Shared.Models.Dtos.Equipements;

namespace Ankany.Shared.Models.Dtos.Salles;

public class SalleDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public int Capacite { get; set; }
    public string Batiment { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public List<EquipementDto> Equipements { get; set; } = [];
}