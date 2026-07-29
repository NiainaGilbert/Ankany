// Ankany.Shared/Models/Dtos/Salles/SalleCreateDto.cs
namespace Ankany.Shared.Models.Dtos.Salles;

public class SalleCreateDto
{
    public string Nom { get; set; } = string.Empty;
    public int Capacite { get; set; }
    public string Batiment { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;
    public List<int> EquipementIds { get; set; } = [];
}