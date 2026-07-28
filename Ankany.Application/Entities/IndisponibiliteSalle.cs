// Ankany.Application/Entities/IndisponibiliteSalle.cs
namespace Ankany.Application.Entities;

public class IndisponibiliteSalle
{
    public int Id { get; set; }

    public int SalleId { get; set; }
    public Guid DeclareId { get; set; }

    public DateTime Periode { get; set; }
    public string Motif { get; set; } = string.Empty;

    // Navigation
    public Salle Salle { get; set; } = null!;
    public ApplicationUser Declare { get; set; } = null!;
}