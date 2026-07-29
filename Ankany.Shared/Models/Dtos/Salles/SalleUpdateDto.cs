// Ankany.Shared/Models/Dtos/Salles/SalleUpdateDto.cs
namespace Ankany.Shared.Models.Dtos.Salles;

public class SalleUpdateDto
{
    public string Nom { get; set; } = string.Empty;
    public int Capacite { get; set; }
    public string Batiment { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public List<int> EquipementIds { get; set; } = [];
}