// Ankany.Shared/Models/Dtos/Salles/SalleFilterDto.cs
namespace Ankany.Shared.Models.Dtos.Salles;

public class SalleFilterDto
{
    public int? CapaciteMin { get; set; }
    public string? Batiment { get; set; }
    public List<int>? EquipementIds { get; set; }
    public bool? DisponibleUniquement { get; set; }
}