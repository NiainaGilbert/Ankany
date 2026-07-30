// Ankany.Shared/Models/Dtos/Indisponibilites/IndisponibiliteDto.cs
namespace Ankany.Shared.Models.Dtos.Indisponibilites;

public class IndisponibiliteDto
{
    public int Id { get; set; }
    public int SalleId { get; set; }
    public string SalleNom { get; set; } = string.Empty;
    public string DeclareParEmail { get; set; } = string.Empty;
    public DateTime Periode { get; set; }
    public string Motif { get; set; } = string.Empty;
}