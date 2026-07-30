// Ankany.Shared/Models/Dtos/Indisponibilites/IndisponibiliteCreateDto.cs
namespace Ankany.Shared.Models.Dtos.Indisponibilites;

public class IndisponibiliteCreateDto
{
    public int SalleId { get; set; }
    public DateTime Periode { get; set; }
    public string Motif { get; set; } = string.Empty;
}